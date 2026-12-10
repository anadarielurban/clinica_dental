using System.Windows;
using DentalClinicWPF.Data;
using DentalClinicWPF.ViewModels.Patient;

namespace DentalClinicWPF.Views.Patient
{
    public partial class AddPatientWindow : Window
    {
        public AddPatientWindow()
        {
            InitializeComponent();
            
            // Aquí conectamos el ViewModel a la ventana (ESTO FALTABA)
            this.DataContext = new AddPatientViewModel(new DentalClinicContext());
        }
    }
}
