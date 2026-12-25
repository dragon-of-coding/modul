using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Quiz;

public class App : Application
{
    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }
}
