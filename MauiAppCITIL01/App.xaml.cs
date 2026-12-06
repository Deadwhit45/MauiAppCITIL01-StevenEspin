using Microsoft.Extensions.DependencyInjection;
using MauiAppCITILSqlite01;

namespace MauiAppCITIL01
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new CategoriasPage()));
        }
    }
}