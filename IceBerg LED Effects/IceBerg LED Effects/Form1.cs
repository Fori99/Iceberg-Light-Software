namespace IceBerg_LED_Effects
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void snakeEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SnakeEffect snakeEffect = new SnakeEffect();
            panel1.Controls.Clear();
            panel1.Controls.Add(snakeEffect);
        }

        private void rainEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RainEffect rainEffect = new RainEffect();
            panel1.Controls.Clear();
            panel1.Controls.Add(rainEffect);
        }

        private void blitzEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BlitzEffect blitzEffect = new BlitzEffect();
            panel1.Controls.Clear();
            panel1.Controls.Add(blitzEffect);
        }

        private void pulseEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PulseEffect pulseEffect = new PulseEffect();
            panel1.Controls.Clear();
            panel1.Controls.Add(pulseEffect);
        }

        private void tetrisFillEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TetrisFill tetrisFill = new TetrisFill();
            panel1.Controls.Clear();
            panel1.Controls.Add(tetrisFill);
        }

        private void waveEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WaveEffect waveEffect = new WaveEffect();
            panel1.Controls.Clear();
            panel1.Controls.Add(waveEffect);
        }

        private void liquidFillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LiquidFill liquidFill = new LiquidFill();
            panel1.Controls.Clear();
            panel1.Controls.Add(liquidFill);
        }

        private void heartbeatEffectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HeartbeatEffect heartbeatEffect = new HeartbeatEffect();
            panel1.Controls.Clear();
            panel1.Controls.Add(heartbeatEffect);
        }

        private void champagneSparksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChampagneSparks champagneSparks = new ChampagneSparks();
            panel1.Controls.Clear();
            panel1.Controls.Add(champagneSparks);
        }

        private void heartSparksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HeartSparks heartSparks = new HeartSparks();
            panel1.Controls.Clear();
            panel1.Controls.Add(heartSparks);
        }

        private void candyCaneSpinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CandyCaneSpin candyCaneSpin = new CandyCaneSpin();
            panel1.Controls.Clear();
            panel1.Controls.Add(candyCaneSpin);
        }
    }
}
