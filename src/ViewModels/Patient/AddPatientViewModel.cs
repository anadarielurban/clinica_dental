using System;
using System.Linq;
using DentalClinicWPF.Data;
using DentalClinicWPF.ViewModels.Base;
using CommunityToolkit.Mvvm.Input;

using PatientModel = DentalClinicWPF.Models.Patient;

namespace DentalClinicWPF.ViewModels.Patient
{
    public partial class AddPatientViewModel : BaseViewModel
    {
        private readonly DentalClinicContext _context;

        private string _firstName = string.Empty;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        private string _lastName = string.Empty;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        private DateTime _dateOfBirth = DateTime.Today;
        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set { _dateOfBirth = value; OnPropertyChanged(nameof(DateOfBirth)); }
        }

        private string _gender = "Femenino";
        public string Gender
        {
            get => _gender;
            set { _gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        private string _phoneNumber = string.Empty;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        private string _address = string.Empty;
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }

        public AddPatientViewModel(DentalClinicContext context)
        {
            _context = context;
        }

        [RelayCommand]
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                System.Windows.MessageBox.Show("El Nombre y el Apellido son obligatorios.", "Aviso", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    // AQUÍ ESTÁ LA MAGIA: Traducimos al inglés si es necesario
                    string generoParaBD = Gender;
                    if (generoParaBD == "Femenino") generoParaBD = "Female";
                    if (generoParaBD == "Masculino") generoParaBD = "Male";
                    if (generoParaBD == "Otro") generoParaBD = "Other";

                    var nuevoPaciente = new PatientModel
                    {
                        FirstName = FirstName,
                        LastName = LastName,
                        DateOfBirth = DateOfBirth,
                        Gender = generoParaBD, // Se guarda como "Female" o "Male"
                        PhoneNumber = PhoneNumber ?? "",
                        Email = Email ?? "",
                        Address = Address ?? ""
                    };

                    ctx.Patient.Add(nuevoPaciente);
                    ctx.SaveChanges();
                }

                System.Windows.MessageBox.Show("¡Paciente guardado con éxito!", "Éxito", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                System.Windows.Application.Current.Windows.OfType<System.Windows.Window>().SingleOrDefault(w => w.DataContext == this)?.Close();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Error al guardar: " + ex.Message, "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            System.Windows.Application.Current.Windows.OfType<System.Windows.Window>().SingleOrDefault(w => w.DataContext == this)?.Close();
        }
    }
}
