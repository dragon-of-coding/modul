using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using WinRT;

namespace TemperatureConverter.WinUI;

// Точка входа WinUI и метаданные XAML-типов написаны на C# — файлов App.xaml в проекте нет.
public static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ComWrappersSupport.InitializeComWrappers();

        Microsoft.UI.Xaml.Application.Start(p =>
        {
            var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
            SynchronizationContext.SetSynchronizationContext(context);
            _ = new App();
        });
    }
}

public class App : MauiWinUIApplication, IXamlMetadataProvider
{
    // Без App.xaml XAML-компилятор не создаёт XamlTypeInfo.g.cs,
    // поэтому провайдер метаданных подключается вручную.
    static readonly IXamlMetadataProvider[] Providers =
    {
        new Microsoft.UI.Xaml.XamlTypeInfo.XamlControlsXamlMetaDataProvider(),
        new Microsoft.Maui.Controls.Controls_Core_XamlTypeInfo.XamlMetaDataProvider(),
        new Microsoft.Maui.Core_XamlTypeInfo.XamlMetaDataProvider(),
    };

    public App()
    {
    }

    public IXamlType GetXamlType(Type type)
    {
        IXamlType found = null;
        foreach (var provider in Providers)
        {
            var xamlType = provider.GetXamlType(type);
            if (xamlType != null)
            {
                if (xamlType.IsConstructible) return xamlType;
                found = xamlType;
            }
        }
        return found;
    }

    public IXamlType GetXamlType(string fullName)
    {
        IXamlType found = null;
        foreach (var provider in Providers)
        {
            var xamlType = provider.GetXamlType(fullName);
            if (xamlType != null)
            {
                if (xamlType.IsConstructible) return xamlType;
                found = xamlType;
            }
        }
        return found;
    }

    public XmlnsDefinition[] GetXmlnsDefinitions() => Array.Empty<XmlnsDefinition>();

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}