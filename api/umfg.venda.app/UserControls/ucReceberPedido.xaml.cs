using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using umfg.venda.app.Models;

namespace umfg.venda.app.UserControls
{
    public partial class ucReceberPedido : UserControl
    {
        private DatePicker? _activeDatePicker;
        private bool _selecionando = false;

        public ucReceberPedido()
        {
            InitializeComponent();
        }

        internal static void Exibir(Interfaces.IObserver observer, PedidoModel pedido)
        {
            var uc = new ucReceberPedido();
            var vm = new ViewModels.ReceberPedidoViewModel(uc, observer, pedido);
            uc.DataContext = vm;
            observer.Update(vm);
        }

        private void DatePicker_CalendarOpened(object sender, RoutedEventArgs e)
        {
            if (sender is not DatePicker datePicker) return;

            _activeDatePicker = datePicker;
            _selecionando = false;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (datePicker.Template.FindName("PART_Popup", datePicker) is not Popup popup) return;
                if (popup.Child is not Calendar calendar) return;

                calendar.DisplayModeChanged -= Calendar_DisplayModeChanged;
                calendar.PreviewMouseUp -= Calendar_PreviewMouseUp;

                calendar.DisplayModeChanged += Calendar_DisplayModeChanged;
                calendar.PreviewMouseUp += Calendar_PreviewMouseUp;

                calendar.DisplayMode = CalendarMode.Decade;

            }), DispatcherPriority.Loaded);
        }

        private void Calendar_PreviewMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is not Calendar calendar) return;
            if (calendar.DisplayMode != CalendarMode.Year) return;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (calendar.DisplayMode == CalendarMode.Month)
                {
                    CapturarMesSelecionado(calendar);
                }
            }), DispatcherPriority.ContextIdle);
        }

        private void DatePicker_CalendarClosed(object sender, RoutedEventArgs e)
        {
            if (sender is not DatePicker dp) return;
            if (!dp.SelectedDate.HasValue) return;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                AtualizarTextoDataPicker(dp, dp.SelectedDate.Value);
            }), DispatcherPriority.ContextIdle);
        }

        private void Calendar_DisplayModeChanged(object? sender, CalendarModeChangedEventArgs e)
        {
            if (sender is not Calendar calendar) return;
            if (_selecionando) return;

            if (e.OldMode == CalendarMode.Year && calendar.DisplayMode == CalendarMode.Month)
            {
                CapturarMesSelecionado(calendar);
            }
        }

        private void CapturarMesSelecionado(Calendar calendar)
        {
            if (_selecionando) return;
            _selecionando = true;

            var dataSelecionada = new DateTime(
                calendar.DisplayDate.Year,
                calendar.DisplayDate.Month,
                1);

            if (_activeDatePicker == null)
            {
                _selecionando = false;
                return;
            }

            var dp = _activeDatePicker;
            dp.SelectedDate = dataSelecionada;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                dp.IsDropDownOpen = false;
                AtualizarTextoDataPicker(dp, dataSelecionada);
                _selecionando = false;
            }), DispatcherPriority.ContextIdle);
        }

        private static void AtualizarTextoDataPicker(DatePicker dp, DateTime data)
        {
            dp.LostFocus -= DatePickerTextBox_LostFocus;

            if (dp.Template.FindName("PART_TextBox", dp) is DatePickerTextBox textBox)
            {
                textBox.Text = data.ToString("MM/yyyy");
            }
            else
            {
                dp.Text = data.ToString("MM/yyyy");
            }

            dp.LostFocus -= DatePickerTextBox_LostFocus;
            dp.LostFocus += DatePickerTextBox_LostFocus;
        }

        private static void DatePickerTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is not DatePicker dp) return;
            if (!dp.SelectedDate.HasValue) return;

            Dispatcher.FromThread(System.Threading.Thread.CurrentThread)?.BeginInvoke(new Action(() =>
            {
                AtualizarTextoDataPicker(dp, dp.SelectedDate.Value);
            }), DispatcherPriority.ContextIdle);
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}