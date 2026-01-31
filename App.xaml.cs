namespace Informatics.FinancingDepartmentClient
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {

            Window window = new Window(new AppShell());

            //Set better values for Laptop displays. Density = Window scaling
            double density = DeviceDisplay.Current.MainDisplayInfo.Density;

            double height;
            double width;

            if (density >= 1.25 && density < 1.5)
            {
                height = DeviceDisplay.Current.MainDisplayInfo.Height / 1.675;
                width = DeviceDisplay.Current.MainDisplayInfo.Width / 1.8;
                window.Height = height;
                window.Width = width;
                window.X = 75;
            }
            else if (density >= 1.5)
            {
                height = DeviceDisplay.Current.MainDisplayInfo.Height / 1.8;
                width = DeviceDisplay.Current.MainDisplayInfo.Width / 1.95;
                window.Height = height;
                window.Width = width;
                window.X = 40;
            }

            return window;
        }
    }
}