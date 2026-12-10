using System;
using System.Linq;
using System.Windows;
using DentalClinicWPF.Data;
using DentalClinicWPF.ViewModels.Base;
using CommunityToolkit.Mvvm.Input;

using PatientModel = DentalClinicWPF.Models.Patient;

namespace DentalClinicWPF.ViewModels.Patient
{
    public partial class EditPatientViewModel : BaseViewModel
    {
        private readonly DentalClinicContext _context;
        public PatientModel Patient { get; set; }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        private DateTime _dateOfBirth;
        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set { _dateOfBirth = value; OnPropertyChanged(nameof(DateOfBirth)); }
        }

        private string _gender;
        public string Gender
        {
            get => _gender;
            set { _gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        private string _address;
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }

        public EditPatientViewModel(DentalClinicContext context, PatientModel patient)
        {
            _context = context;
            Patient = patient;

            // Cargar los datos a los campos
            FirstName = patient.FirstName;
            LastName = patient.LastName;
            DateOfBirth = patient.DateOfBirth;
            PhoneNumber = patient.PhoneNumber;
            Email = patient.Email;
            Address = patient.Address;
            
            // Manejo del género para que se muestre correctamente en el ComboBox
            if (patient.Gender == "Female" || patient.Gender == "Femenino") Gender = "Femenino";
            else if (patient.Gender == "Male" || patient.Gender == "Masculino") Gender = "Masculino";
            else Gender = "Femenino";
        }

        [RelayCommand]
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                MessageBox.Show("El Nombre y el Apellido son obligatorios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    var p = ctx.Patient.FirstOrDefault(x => x.PatientID == Patient.PatientID);
                    if (p != null)
                    {
                        p.FirstName = FirstName;
                        p.LastName = LastName;
                        p.DateOfBirth = DateOfBirth;
                        p.PhoneNumber = PhoneNumber;
                        p.Email = Email;
                        p.Address = Address;
                        
                        // Traducción a inglés si es necesario para tu base de datos
                        p.Gender = Gender == "Femenino" ? "Female" : (Gender == "Masculino" ? "Male" : "Other");

                        ctx.SaveChanges();
                    }
                }

                MessageBox.Show("¡Paciente actualizado correctamente!", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                CloseWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Delete()
        {
            var result = MessageBox.Show("¿Estás seguro de que deseas eliminar este paciente? Se borrarán sus datos relacionados.", 
                                         "Confirmar Eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var ctx = new DentalClinicContext())
                    {
                        var p = ctx.Patient.FirstOrDefault(x => x.PatientID == Patient.PatientID);
                        if (p != null)
                        {
                            ctx.Patient.Remove(p);
                            ctx.SaveChanges();
                        }
                    }
                    MessageBox.Show("Paciente eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    CloseWindow();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            CloseWindow();
        }

        private void CloseWindow()
        {
            Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.DataContext == this)?.Close();
        }
    }
}
