using MarathonSoundsPlayer;
using NAudio.Gui;

namespace MarathonSoundGen.Controls.BaseControls
{
    public abstract partial class PotControl<T> : UserControl
    {
        protected List<LabeledPot<T>> mPots;
        protected List<UserParameter<T, float>> mParameters { get; set; }

        private FlowLayoutPanel mPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
        };

        public PotControl()
        {
            InitializeComponent();
            mPots = new List<LabeledPot<T>>();
        }

        public Pot GetPot(T type)
        {
            return mPots.Where(p => p.ParamType.Equals(type)).FirstOrDefault().Pot;
        }

        protected void ConstructBase()
        {
            PopulateParameters();
            PopulateControls();
        }

        protected abstract void PopulateParameters();

        protected void PopulateControls()
        {
            foreach (UserParameter<T, float> p in mParameters)
            {
                LabeledPot<T> pot = new LabeledPot<T>(p);
                mPots.Add(pot);
                mPanel.Controls.Add(pot);
            }

            this.Controls.Add(mPanel);
        }

    }
}
