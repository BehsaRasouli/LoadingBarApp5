namespace LoadingBarApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            timer1.Start();

            //without timer code:
            /* for (int i = 0; i < 100; i++)
             {
                 progressBar1.Value = i;
             }*/


            //another way:
           /* for (int i = 0; i < 100; i++)
            {
                progressBar1.Value = i;
                System.Threading.Thread.Sleep(100);
            }*/
        }


        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value += 1;
            }
            else
            {
                timer1.Stop();
            }
        }
    }
}
