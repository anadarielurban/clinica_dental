using System.Windows;
using DentalClinicWPF.Data;
using DentalClinicWPF.ViewModels.Patient;
using PatientModel = DentalClinicWPF.Models.Patient;

namespace DentalClinicWPF.Views.Patient
{
    public partial class EditPatientWindow : Window
    {
        public EditPatientWindow()
        {
            InitializeComponent();
        }

        // Este método asegura que el ViewModel se conecte correctamente
        public EditPatientWindow(DentalClinicContext context, PatientModel patient) : this()
        {
            this.DataContext = new EditPatientViewModel(context, patient);
        }
    }
}
