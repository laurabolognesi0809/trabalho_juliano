using System;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido = new();
        private string _numeroCartao = string.Empty;
        private string _cvv = string.Empty;
        private DateTime? _dataValidade = null;
        private string _nomeCartao = string.Empty;
        private int _tipoCartaoIndex = 0;

        // Mensagens de erro de validação
        private string _numeroCartaoErro = string.Empty;
        private string _cvvErro = string.Empty;
        private string _dataValidadeErro = string.Empty;
        private string _nomeCartaoErro = string.Empty;
        private string _tipoCartaoErro = string.Empty;

        public ConcluirPedidoCommand Concluir { get; private set; } = new();

        // ── Tipo de Cartão ────────────────────────────────────────────────
        /// <summary>0 = não selecionado, 1 = Crédito, 2 = Débito</summary>
        public int TipoCartaoIndex
        {
            get => _tipoCartaoIndex;
            set
            {
                SetField(ref _tipoCartaoIndex, value);
                ValidarTipoCartao();
                Concluir.RaiseCanExecuteChanged();
            }
        }

        public string TipoCartaoErro
        {
            get => _tipoCartaoErro;
            private set { SetField(ref _tipoCartaoErro, value); NotifyPropertyChanged(nameof(TemErroTipoCartao)); }
        }

        public bool TemErroTipoCartao => !string.IsNullOrEmpty(_tipoCartaoErro);

        private void ValidarTipoCartao() =>
            TipoCartaoErro = _tipoCartaoIndex == 0 ? "Selecione o tipo de cartão." : string.Empty;

        // ── Número do Cartão ──────────────────────────────────────────────
        public string NumeroCartao
        {
            get => _numeroCartao;
            set
            {
                SetField(ref _numeroCartao, value);
                ValidarNumeroCartao();
                Concluir.RaiseCanExecuteChanged();
            }
        }

        public string NumeroCartaoErro
        {
            get => _numeroCartaoErro;
            private set { SetField(ref _numeroCartaoErro, value); NotifyPropertyChanged(nameof(TemErroNumeroCartao)); }
        }

        public bool TemErroNumeroCartao => !string.IsNullOrEmpty(_numeroCartaoErro);

        private void ValidarNumeroCartao()
        {
            string numero = _numeroCartao?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(numero))
            { NumeroCartaoErro = "O número do cartão é obrigatório."; return; }
            if (numero.Length != 16 || !long.TryParse(numero, out _))
            { NumeroCartaoErro = "O número deve conter exatamente 16 dígitos."; return; }
            if (!LuhnCheck(numero))
            { NumeroCartaoErro = "Número de cartão inválido."; return; }
            NumeroCartaoErro = string.Empty;
        }

        public bool ValidarCartao(string numero) =>
            !string.IsNullOrWhiteSpace(numero) && numero.Length == 16 && long.TryParse(numero, out _) && LuhnCheck(numero);

        private static bool LuhnCheck(string numero)
        {
            int soma = 0; bool dobrar = false;
            for (int i = numero.Length - 1; i >= 0; i--)
            {
                int n = int.Parse(numero[i].ToString());
                if (dobrar) { n *= 2; if (n > 9) n -= 9; }
                soma += n; dobrar = !dobrar;
            }
            return soma % 10 == 0;
        }
        public string CVV
        {
            get => _cvv;
            set
            {
                SetField(ref _cvv, value);
                ValidarCVVField();
                Concluir.RaiseCanExecuteChanged();
            }
        }

        public string CVVErro
        {
            get => _cvvErro;
            private set { SetField(ref _cvvErro, value); NotifyPropertyChanged(nameof(TemErroCVV)); }
        }

        public bool TemErroCVV => !string.IsNullOrEmpty(_cvvErro);

        private void ValidarCVVField()
        {
            string cvv = _cvv?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cvv))
            { CVVErro = "O CVV é obrigatório."; return; }
            if (cvv.Length != 3 || !int.TryParse(cvv, out _))
            { CVVErro = "O CVV deve conter exatamente 3 dígitos."; return; }
            CVVErro = string.Empty;
        }

        public bool ValidarCVV(string cvv) =>
            !string.IsNullOrWhiteSpace(cvv) && cvv.Length == 3 && int.TryParse(cvv, out _);

        public DateTime? DataValidade
        {
            get => _dataValidade;
            set
            {
                _dataValidade = value;
                ValidarDataValidade();
                NotifyPropertyChanged(nameof(DataValidade));
                Concluir.RaiseCanExecuteChanged();
            }
        }

        public string DataValidadeErro
        {
            get => _dataValidadeErro;
            private set { SetField(ref _dataValidadeErro, value); NotifyPropertyChanged(nameof(TemErroDataValidade)); }
        }

        public bool TemErroDataValidade => !string.IsNullOrEmpty(_dataValidadeErro);

        private void ValidarDataValidade()
        {
            if (!_dataValidade.HasValue)
            { DataValidadeErro = "A data de validade é obrigatória."; return; }

            var mesAtual = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var validade = new DateTime(_dataValidade.Value.Year, _dataValidade.Value.Month, 1);

            if (validade < mesAtual)
            { DataValidadeErro = "Cartão vencido! A validade deve ser maior ou igual ao mês atual."; return; }

            DataValidadeErro = string.Empty;
        }

        public string NomeCartao
        {
            get => _nomeCartao;
            set
            {
                SetField(ref _nomeCartao, value);
                ValidarNomeCartao();
                Concluir.RaiseCanExecuteChanged();
            }
        }

        public string NomeCartaoErro
        {
            get => _nomeCartaoErro;
            private set { SetField(ref _nomeCartaoErro, value); NotifyPropertyChanged(nameof(TemErroNomeCartao)); }
        }

        public bool TemErroNomeCartao => !string.IsNullOrEmpty(_nomeCartaoErro);

        private void ValidarNomeCartao()
        {
            if (string.IsNullOrWhiteSpace(_nomeCartao))
            { NomeCartaoErro = "O nome no cartão é obrigatório."; return; }
            if (_nomeCartao.Trim().Length < 3)
            { NomeCartaoErro = "O nome deve ter pelo menos 3 caracteres."; return; }
            NomeCartaoErro = string.Empty;
        }

        public PedidoModel Pedido
        {
            get => _pedido;
            set => SetField(ref _pedido, value);
        }

        public bool FormularioValido() =>
            _tipoCartaoIndex > 0
            && string.IsNullOrEmpty(_tipoCartaoErro)
            && ValidarCartao(_numeroCartao?.Trim() ?? string.Empty)
            && string.IsNullOrEmpty(_numeroCartaoErro)
            && ValidarCVV(_cvv?.Trim() ?? string.Empty)
            && string.IsNullOrEmpty(_cvvErro)
            && _dataValidade.HasValue
            && string.IsNullOrEmpty(_dataValidadeErro)
            && !string.IsNullOrWhiteSpace(_nomeCartao)
            && string.IsNullOrEmpty(_nomeCartaoErro);

        public void IrParaHome()
        {
            if (MainWindow is MainWindowViewModel mainVm)
                mainVm.UserControl = null;
        }

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido)
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));
            Add(observer);
        }
    }
}