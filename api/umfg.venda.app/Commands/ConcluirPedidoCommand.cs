using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ConcluirPedidoCommand : AbstractCommand
    {
        public override bool CanExecute(object? parameter)
        {
            var vm = parameter as ReceberPedidoViewModel;
            if (vm == null) return false;

            return vm.FormularioValido();
        }

        public override void Execute(object? parameter)
        {
            var vm = parameter as ReceberPedidoViewModel;
            if (vm is null) return;

            MessageBox.Show("Recebimento concluído com sucesso!", "Sucesso",
                MessageBoxButton.OK, MessageBoxImage.Information);

            vm.IrParaHome();
        }
    }
}