using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace DentalClinicWPF.Views.Appointment
{
    public partial class AddAppointmentView : Window
    {
        public AddAppointmentView()
        {
            InitializeComponent();
        }

        // Lógica para el botón de Cancelar
        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Cierra la ventana sin guardar
        }

        private void cbPacientes_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down || e.Key == Key.Up || e.Key == Key.Enter || e.Key == Key.Tab) return;
            var cb = sender as ComboBox;
            if (cb != null)
            {
                var text = cb.Text;
                var view = CollectionViewSource.GetDefaultView(cb.ItemsSource);
                if (view != null)
                {
                    view.Filter = (item) =>
                    {
                        if (item == null) return false;
                        var prop = item.GetType().GetProperty("DisplayInfo"); 
                        if (prop == null) return true;
                        var val = prop.GetValue(item)?.ToString() ?? "";
                        return val.IndexOf(text, System.StringComparison.OrdinalIgnoreCase) >= 0;
                    };
                    view.Refresh();
                }
                cb.IsDropDownOpen = true;
            }
        }

        private void cbTratamientos_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down || e.Key == Key.Up || e.Key == Key.Enter || e.Key == Key.Tab) return;
            var cb = sender as ComboBox;
            if (cb != null)
            {
                var text = cb.Text;
                var view = CollectionViewSource.GetDefaultView(cb.ItemsSource);
                if (view != null)
                {
                    view.Filter = (item) =>
                    {
                        if (item == null) return false;
                        var prop = item.GetType().GetProperty("Name"); 
                        if (prop == null) return true;
                        var val = prop.GetValue(item)?.ToString() ?? "";
                        return val.IndexOf(text, System.StringComparison.OrdinalIgnoreCase) >= 0;
                    };
                    view.Refresh();
                }
                cb.IsDropDownOpen = true;
            }
        }
    }
}
