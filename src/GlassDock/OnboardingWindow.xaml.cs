using System.Windows;

namespace GlassDock;

public partial class OnboardingWindow : Window
{
    private int _step = 1;

    public OnboardingWindow() => InitializeComponent();

    private void RenderStep()
    {
        StepCounter.Text = $"{_step:00} / 03";
        BackButton.Visibility = _step == 1 ? Visibility.Collapsed : Visibility.Visible;
        NextButton.Content = _step == 3 ? "Finish setup" : _step == 1 ? "Get started" : "Continue";

        switch (_step)
        {
            case 1:
                Heading.Text = "Welcome to Glass Dock";
                Description.Text = "Your new dock, rebuilt in liquid glass. Let's set it up together, step by step.";
                StepTitle.Text = "A dock that stays within reach";
                StepDescription.Text = "Glass Dock sits above your windows. Open the app launcher to find installed apps, then pin your favourites.";
                break;
            case 2:
                Heading.Text = "Make it yours";
                Description.Text = "Your pinned apps live in the centre. Hover over an icon to magnify it, right-click to remove it.";
                StepTitle.Text = "Personalise your dock";
                StepDescription.Text = "Use the app launcher to pin shortcuts. Your choices are saved locally on this PC.";
                break;
            case 3:
                Heading.Text = "You're all set";
                Description.Text = "The dock is ready. You can open quick settings and start a focus timer from the Control Center.";
                StepTitle.Text = "One last thing";
                StepDescription.Text = "This first build is an early reconstruction. Some integrations are still being developed.";
                break;
        }
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_step < 3)
        {
            _step++;
            RenderStep();
            return;
        }

        App.CompleteSetup();
        new MainWindow().Show();
        Close();
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (_step > 1) _step--;
        RenderStep();
    }
}