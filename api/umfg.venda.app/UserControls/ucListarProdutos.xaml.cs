using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.UserControls
{
    public partial class ucListarProdutos : UserControl
    {
        public ucListarProdutos()
        {
        }

        private ucListarProdutos(IObserver observer)
        {
            InitializeComponent();
            DataContext = new ListarProdutosViewModel(observer, this);
        }

        internal static void Show(IObserver observer)
        {
            (new ucListarProdutos(observer).DataContext as ListarProdutosViewModel).Notify();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           
        }
    }
}
