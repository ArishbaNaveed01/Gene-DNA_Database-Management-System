using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SEARCH_ENGINE_PROJECT
{
    public partial class ManageDATABASE : Form
    {
        // Connection String - Apne SQL Server ke mutabiq change karein
        string connectionString = @"Server=.\SQLEXPRESS;Database=GeneDB;Trusted_Connection=True;";

        private string currentTab = "ORGANISMS";

        public ManageDATABASE()
        {
            InitializeComponent();
            LoadTabData("ORGANISMS");
        }

        // Tab Change Event
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentTab = tabControl1.SelectedTab.Text.ToUpper();
            LoadTabData(currentTab);
        }

        // DATA LOAD KARNE KA FUNCTION - Yehi wo function hai jo database se data layega
        private void LoadTabData(string tabName)
        {
            try
            {
                string query = "";

                switch (tabName)
                {
                    case "ORGANISMS":
                        query = "SELECT organism_id, kingdom, common_name, create_at, genome_size FROM Organisms";
                        break;
                    case "GENE":
                        query = "SELECT g.gene_id, g.gene_name, g.chromosome, g.strand, g.start_pos, g.end_pos, g.function_order, o.common_name AS Organism FROM Gene g JOIN Organisms o ON g.organism_id = o.organism_id";
                        break;
                    case "SEQUENCES":
                        query = "SELECT s.sequence_id, s.sequence_type, s.sequence_order, s.length, s.gc_content, s.version, s.record_at, g.gene_name FROM Sequence s JOIN Gene g ON s.gene_id = g.gene_id";
                        break;
                    case "MUTATION":
                        query = "SELECT m.mutation_id, m.mutation_type, m.position, m.original_base, m.mutated_base, m.diesease_link, s.sequence_type FROM Mutation m JOIN Sequence s ON m.sequence_id = s.sequence_id";
                        break;
                    case "PATHWAYS":
                        query = "SELECT p.pathway_id, p.interaction, g1.gene_name AS Gene, g2.gene_name AS Triggered_Gene FROM Path_ways p LEFT JOIN Gene g1 ON p.gene_id = g1.gene_id LEFT JOIN Gene g2 ON p.triggered_gene_id = g2.gene_id";
                        break;
                    case "SEQUENCE VERSION":
                        query = "SELECT sv.version_id, sv.Reason, sv.Changes_At, sv.old_seq, sv.new_seq, s.sequence_type FROM Sequence_Version sv JOIN Sequence s ON sv.sequence_id = s.sequence_id";
                        break;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ADD Button
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    switch (currentTab)
                    {
                        case "ORGANISMS":
                            cmd.CommandText = @"INSERT INTO Organisms (kingdom, common_name, create_at, genome_size) 
                                              VALUES (@kingdom, @commonName, @createdAt, @genomeSize)";
                            cmd.Parameters.AddWithValue("@kingdom", txtKingdom.Text);
                            cmd.Parameters.AddWithValue("@commonName", txtCommonName.Text);
                            cmd.Parameters.AddWithValue("@createdAt", dtpCreatedAt.Value);
                            cmd.Parameters.AddWithValue("@genomeSize", txtGenomeSize.Text);
                            break;

                        case "GENE":
                            cmd.CommandText = @"INSERT INTO Gene (gene_name, chromosome, strand, start_pos, end_pos, function_order, organism_id) 
                                              VALUES (@geneName, @chromosome, @strand, @startPos, @endPos, @funcOrder, @organismId)";
                            cmd.Parameters.AddWithValue("@geneName", txtGeneName.Text);
                            cmd.Parameters.AddWithValue("@chromosome", txtChromosome.Text);
                            cmd.Parameters.AddWithValue("@strand", txtStrand.Text);
                            cmd.Parameters.AddWithValue("@startPos", txtStartPos.Text);
                            cmd.Parameters.AddWithValue("@endPos", txtEndPos.Text);
                            cmd.Parameters.AddWithValue("@funcOrder", txtFuncOrder.Text);
                            cmd.Parameters.AddWithValue("@organismId", txtOrganismId.Text);
                            break;

                        case "SEQUENCES":
                            cmd.CommandText = @"INSERT INTO Sequence (sequence_type, sequence_order, length, gc_content, version, record_at, gene_id) 
                                              VALUES (@seqType, @seqOrder, @length, @gcContent, @version, @recordAt, @geneId)";
                            cmd.Parameters.AddWithValue("@seqType", txtSeqType.Text);
                            cmd.Parameters.AddWithValue("@seqOrder", txtSeqOrder.Text);
                            cmd.Parameters.AddWithValue("@length", txtSeqLength.Text);
                            cmd.Parameters.AddWithValue("@gcContent", txtGCContent.Text);
                            cmd.Parameters.AddWithValue("@version", txtVersion.Text);
                            cmd.Parameters.AddWithValue("@recordAt", dtpRecordAt.Value);
                            cmd.Parameters.AddWithValue("@geneId", txtGeneId.Text);
                            break;

                        case "MUTATION":
                            cmd.CommandText = @"INSERT INTO Mutation (mutation_type, position, original_base, mutated_base, diesease_link, sequence_id) 
                                              VALUES (@mutType, @position, @origBase, @mutBase, @diseaseLink, @seqId)";
                            cmd.Parameters.AddWithValue("@mutType", txtMutType.Text);
                            cmd.Parameters.AddWithValue("@position", txtMutPos.Text);
                            cmd.Parameters.AddWithValue("@origBase", txtOrigBase.Text);
                            cmd.Parameters.AddWithValue("@mutBase", txtMutBase.Text);
                            cmd.Parameters.AddWithValue("@diseaseLink", txtDiseaseLink.Text);
                            cmd.Parameters.AddWithValue("@seqId", txtSeqId.Text);
                            break;

                        case "PATHWAYS":
                            cmd.CommandText = @"INSERT INTO Path_ways (interaction, gene_id, triggered_gene_id) 
                                              VALUES (@interaction, @geneId, @triggeredGeneId)";
                            cmd.Parameters.AddWithValue("@interaction", txtInteraction.Text);
                            cmd.Parameters.AddWithValue("@geneId", txtPathGeneId.Text);
                            cmd.Parameters.AddWithValue("@triggeredGeneId", txtTriggeredGeneId.Text);
                            break;

                        case "SEQUENCE VERSION":
                            cmd.CommandText = @"INSERT INTO Sequence_Version (Reason, Changes_At, old_seq, new_seq, sequence_id) 
                                              VALUES (@reason, @changesAt, @oldSeq, @newSeq, @seqId)";
                            cmd.Parameters.AddWithValue("@reason", txtReason.Text);
                            cmd.Parameters.AddWithValue("@changesAt", dtpChangesAt.Value);
                            cmd.Parameters.AddWithValue("@oldSeq", txtOldSeq.Text);
                            cmd.Parameters.AddWithValue("@newSeq", txtNewSeq.Text);
                            cmd.Parameters.AddWithValue("@seqId", txtVerSeqId.Text);
                            break;
                    }

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTabData(currentTab);
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE Button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    switch (currentTab)
                    {
                        case "ORGANISMS":
                            cmd.CommandText = "DELETE FROM Organisms WHERE organism_id = @id";
                            break;
                        case "GENE":
                            cmd.CommandText = "DELETE FROM Gene WHERE gene_id = @id";
                            break;
                        case "SEQUENCES":
                            cmd.CommandText = "DELETE FROM Sequence WHERE sequence_id = @id";
                            break;
                        case "MUTATION":
                            cmd.CommandText = "DELETE FROM Mutation WHERE mutation_id = @id";
                            break;
                        case "PATHWAYS":
                            cmd.CommandText = "DELETE FROM Path_ways WHERE pathway_id = @id";
                            break;
                        case "SEQUENCE VERSION":
                            cmd.CommandText = "DELETE FROM Sequence_Version WHERE version_id = @id";
                            break;
                    }

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTabData(currentTab);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE Button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    switch (currentTab)
                    {
                        case "ORGANISMS":
                            cmd.CommandText = @"UPDATE Organisms SET kingdom=@kingdom, common_name=@commonName, create_at=@createdAt, genome_size=@genomeSize WHERE organism_id=@id";
                            cmd.Parameters.AddWithValue("@kingdom", txtKingdom.Text);
                            cmd.Parameters.AddWithValue("@commonName", txtCommonName.Text);
                            cmd.Parameters.AddWithValue("@createdAt", dtpCreatedAt.Value);
                            cmd.Parameters.AddWithValue("@genomeSize", txtGenomeSize.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            break;

                        case "GENE":
                            cmd.CommandText = @"UPDATE Gene SET gene_name=@geneName, chromosome=@chromosome, strand=@strand, start_pos=@startPos, end_pos=@endPos, function_order=@funcOrder, organism_id=@organismId WHERE gene_id=@id";
                            cmd.Parameters.AddWithValue("@geneName", txtGeneName.Text);
                            cmd.Parameters.AddWithValue("@chromosome", txtChromosome.Text);
                            cmd.Parameters.AddWithValue("@strand", txtStrand.Text);
                            cmd.Parameters.AddWithValue("@startPos", txtStartPos.Text);
                            cmd.Parameters.AddWithValue("@endPos", txtEndPos.Text);
                            cmd.Parameters.AddWithValue("@funcOrder", txtFuncOrder.Text);
                            cmd.Parameters.AddWithValue("@organismId", txtOrganismId.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            break;

                        case "SEQUENCES":
                            cmd.CommandText = @"UPDATE Sequence SET sequence_type=@seqType, sequence_order=@seqOrder, length=@length, gc_content=@gcContent, version=@version, record_at=@recordAt, gene_id=@geneId WHERE sequence_id=@id";
                            cmd.Parameters.AddWithValue("@seqType", txtSeqType.Text);
                            cmd.Parameters.AddWithValue("@seqOrder", txtSeqOrder.Text);
                            cmd.Parameters.AddWithValue("@length", txtSeqLength.Text);
                            cmd.Parameters.AddWithValue("@gcContent", txtGCContent.Text);
                            cmd.Parameters.AddWithValue("@version", txtVersion.Text);
                            cmd.Parameters.AddWithValue("@recordAt", dtpRecordAt.Value);
                            cmd.Parameters.AddWithValue("@geneId", txtGeneId.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            break;

                        case "MUTATION":
                            cmd.CommandText = @"UPDATE Mutation SET mutation_type=@mutType, position=@position, original_base=@origBase, mutated_base=@mutBase, diesease_link=@diseaseLink, sequence_id=@seqId WHERE mutation_id=@id";
                            cmd.Parameters.AddWithValue("@mutType", txtMutType.Text);
                            cmd.Parameters.AddWithValue("@position", txtMutPos.Text);
                            cmd.Parameters.AddWithValue("@origBase", txtOrigBase.Text);
                            cmd.Parameters.AddWithValue("@mutBase", txtMutBase.Text);
                            cmd.Parameters.AddWithValue("@diseaseLink", txtDiseaseLink.Text);
                            cmd.Parameters.AddWithValue("@seqId", txtSeqId.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            break;

                        case "PATHWAYS":
                            cmd.CommandText = @"UPDATE Path_ways SET interaction=@interaction, gene_id=@geneId, triggered_gene_id=@triggeredGeneId WHERE pathway_id=@id";
                            cmd.Parameters.AddWithValue("@interaction", txtInteraction.Text);
                            cmd.Parameters.AddWithValue("@geneId", txtPathGeneId.Text);
                            cmd.Parameters.AddWithValue("@triggeredGeneId", txtTriggeredGeneId.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            break;

                        case "SEQUENCE VERSION":
                            cmd.CommandText = @"UPDATE Sequence_Version SET Reason=@reason, Changes_At=@changesAt, old_seq=@oldSeq, new_seq=@newSeq, sequence_id=@seqId WHERE version_id=@id";
                            cmd.Parameters.AddWithValue("@reason", txtReason.Text);
                            cmd.Parameters.AddWithValue("@changesAt", dtpChangesAt.Value);
                            cmd.Parameters.AddWithValue("@oldSeq", txtOldSeq.Text);
                            cmd.Parameters.AddWithValue("@newSeq", txtNewSeq.Text);
                            cmd.Parameters.AddWithValue("@seqId", txtVerSeqId.Text);
                            cmd.Parameters.AddWithValue("@id", id);
                            break;
                    }

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTabData(currentTab);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CLEAR Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                    ((TextBox)ctrl).Clear();
                else if (ctrl is DateTimePicker)
                    ((DateTimePicker)ctrl).Value = DateTime.Now;
            }
        }

        // LOAD Button
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadTabData(currentTab);
        }

        // SEARCH Button
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    switch (currentTab)
                    {
                        case "ORGANISMS":
                            cmd.CommandText = "SELECT * FROM Organisms WHERE common_name LIKE @search OR kingdom LIKE @search";
                            break;
                        case "GENE":
                            cmd.CommandText = "SELECT * FROM Gene WHERE gene_name LIKE @search";
                            break;
                        case "SEQUENCES":
                            cmd.CommandText = "SELECT * FROM Sequence WHERE sequence_type LIKE @search";
                            break;
                        case "MUTATION":
                            cmd.CommandText = "SELECT * FROM Mutation WHERE mutation_type LIKE @search OR diesease_link LIKE @search";
                            break;
                        case "PATHWAYS":
                            cmd.CommandText = "SELECT * FROM Path_ways WHERE interaction LIKE @search";
                            break;
                        case "SEQUENCE VERSION":
                            cmd.CommandText = "SELECT * FROM Sequence_Version WHERE Reason LIKE @search";
                            break;
                        default:
                            return;
                    }

                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}