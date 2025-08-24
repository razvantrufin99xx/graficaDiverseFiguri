namespace graficaDiverseFiguri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public List<Panel> panels = new List<Panel>();
        public int lastPanelSelected = 0;
        void PanelClick(object sender, EventArgs e)
        {
            //Text = sender.ToString();
            string s = sender.ToString();
           // Text = s;
            Text = s.Substring(s.Length - 3,3);
            s = Text;
            if (s.Substring(0, 1) == ":") { Text = s.Substring(s.Length - 2, 2); }
            s = Text;
            if (s.Substring(1, 1) == ":") { Text = s.Substring(s.Length - 1, 1); }
            //Clipboard.SetText(Text);
            //System.Windows.Forms.Label, Text: P:61
            s = Text;
            this.panels[int.Parse(s)].BackColor = Color.Green;
            try { this.panels[lastPanelSelected].BackColor = Color.Red; }
            catch { };
            lastPanelSelected = int.Parse(s);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            int x = 0;
            for (int j = 0; j < 10; j++)
            {
                for (int i = 0; i < 20; i++)
                {
                    
                    panels.Add(new Panel());
                    panels[x].Left = 10*(j+1)*10;
                    panels[x].Top = 10 + (i * 30) ;
                    panels[x].Width = 90;
                    panels[x].Height = 25;
                    panels[x].BackColor = Color.Red;

                    this.Controls.Add(panels[x]);
                    this.panels[x].Controls.Add(new Label());
                    this.panels[x].Controls[0].Text = "P:" + (x).ToString();
                    this.panels[x].Controls[0].Click += new System.EventHandler(PanelClick);
                    x++;
                }
            }

        }
    }
}
