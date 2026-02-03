using JiraStoryAutomation.src;

namespace JiraStoryAutomation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            this.BackColor = Color.White;
            this.Size = new Size(500, 400);
            this.MinimumSize = new Size(500, 500);
            this.MaximumSize = new Size(500, 500);
            // Allow minimize and dragging
            this.MinimizeBox = true;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            InitializeComponent();
        }

        private async void proceedBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (userName.Text != "" && password.Text != "")
                {
                    proceedBtn.Enabled = false;
                    textBox1.ForeColor = Color.Green;
                    textBox1.AppendText("Upload started please wait...");
                    Thread.Sleep(5000);
                    var result = await EditJiraTicket.EditTicket(userName.Text, password.Text);
                    foreach (var ticket in result)
                    {
                        textBox1.AppendText(Environment.NewLine + "Updated Ticket : " + ticket.Key);
                    }
                    textBox1.AppendText(Environment.NewLine + "----------------------------------");
                    textBox1.AppendText(Environment.NewLine + "Upload completed....");
                    textBox1.AppendText(Environment.NewLine + "Total Tickets Updated : " + result.Count);
                    textBox1.AppendText(Environment.NewLine + "----------------------------------");
                    textBox1.AppendText(Environment.NewLine + "Please check Jira to verify the changes.");
                    textBox1.AppendText(Environment.NewLine + "To upload more tickets, please change the input values at the excel sheet.");

                }
                else
                {
                    //MessageBox.Show("Please enter both username and password.");
                    textBox1.ForeColor = Color.Red;
                    textBox1.Text = "Please enter both username and password.";
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("An error occurred: " + ex.Message);
                textBox1.ForeColor = Color.Red;
                textBox1.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                proceedBtn.Enabled = true;

            }
        }

    }
}
