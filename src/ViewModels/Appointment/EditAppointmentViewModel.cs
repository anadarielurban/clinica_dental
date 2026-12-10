using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using DentalClinicWPF.Data;
using DentalClinicWPF.Models;
using DentalClinicWPF.ViewModels.Base;
using CommunityToolkit.Mvvm.Input;

namespace DentalClinicWPF.ViewModels.Appointment
{
    public class EditAppointmentViewModel : BaseViewModel
    {
        private readonly DentalClinicContext _context;
        private bool _isInitializing = false;

        // Propiedades para los ComboBox (Objetos)
        private Models.Patient? _selectedPatient;
        public Models.Patient? SelectedPatient
        {
            get => _selectedPatient;
            set { SetProperty(ref _selectedPatient, value); NotifySaveCommand(); }
        }

        private Models.Dentist? _selectedDentist;
        public Models.Dentist? SelectedDentist
        {
            get => _selectedDentist;
            set { SetProperty(ref _selectedDentist, value); NotifySaveCommand(); }
        }

        private Models.Treatment? _selectedTreatment;
        public Models.Treatment? SelectedTreatment
        {
            get => _selectedTreatment;
            set { SetProperty(ref _selectedTreatment, value); NotifySaveCommand(); }
        }

        private DateTime _appointmentDate;
        public DateTime AppointmentDate
        {
            get => _appointmentDate;
            set { SetProperty(ref _appointmentDate, value); NotifySaveCommand(); }
        }

        private TimeOption? _selectedStartTime;
        public TimeOption? SelectedStartTime
        {
            get => _selectedStartTime;
            set
            {
                SetProperty(ref _selectedStartTime, value);
                // Solo aplicamos los 30 minutos si NO estamos inicializando la ventana
                if (!_isInitializing && value != null)
                {
                    var nuevaHoraFin = value.Value.Add(TimeSpan.FromMinutes(30));
                    SelectedEndTime = EndHours.FirstOrDefault(x => x.Value == nuevaHoraFin);
                }
                NotifySaveCommand();
            }
        }

        private TimeOption? _selectedEndTime;
        public TimeOption? SelectedEndTime
        {
            get => _selectedEndTime;
            set { SetProperty(ref _selectedEndTime, value); NotifySaveCommand(); }
        }

        private string _notes;
        public string Notes
        {
            get => _notes;
            set { SetProperty(ref _notes, value); NotifySaveCommand(); }
        }

        public ObservableCollection<TimeOption> StartHours { get; set; }
        public ObservableCollection<TimeOption> EndHours { get; set; }
        public ObservableCollection<Models.Patient> Patients { get; set; }
        public ObservableCollection<Models.Dentist> Dentists { get; set; }
        public ObservableCollection<Models.Treatment> Treatments { get; set; }

        public Models.Appointment Appointment { get; private set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand DeleteCommand { get; }

        public EditAppointmentViewModel(DentalClinicContext context, Models.Appointment appointment)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            if (appointment == null) throw new ArgumentNullException(nameof(appointment));

            // 1. Cargar listas
            StartHours = new ObservableCollection<TimeOption>();
            EndHours = new ObservableCollection<TimeOption>();
            for (int i = 8; i <= 18; i++)
            {
                StartHours.Add(new TimeOption { Value = new TimeSpan(i, 0, 0), Display = i.ToString("00") + ":00" });
                StartHours.Add(new TimeOption { Value = new TimeSpan(i, 30, 0), Display = i.ToString("00") + ":30" });
                EndHours.Add(new TimeOption { Value = new TimeSpan(i, 0, 0), Display = i.ToString("00") + ":00" });
                EndHours.Add(new TimeOption { Value = new TimeSpan(i, 30, 0), Display = i.ToString("00") + ":30" });
            }

            Patients = new ObservableCollection<Models.Patient>(_context.Patient.ToList());
            Dentists = new ObservableCollection<Models.Dentist>(_context.Dentist.ToList());
            Treatments = new ObservableCollection<Models.Treatment>(_context.Treatment.ToList());

            // 2. Cargar la cita actual
            Appointment = _context.Appointment.FirstOrDefault(a => a.AppointmentID == appointment.AppointmentID) 
                ?? throw new ArgumentException("Cita no encontrada en la base de datos.");

            // 3. Setear los datos originales (Activamos la bandera para que no se sumen los 30 min)
            _isInitializing = true;

            SelectedPatient = Patients.FirstOrDefault(p => p.PatientID == Appointment.PatientID);
            SelectedDentist = Dentists.FirstOrDefault(d => d.DentistID == Appointment.DentistID);
            SelectedTreatment = Treatments.FirstOrDefault(t => t.TreatmentID == Appointment.TreatmentID);
            AppointmentDate = Appointment.AppointmentDate;
            SelectedStartTime = StartHours.FirstOrDefault(x => x.Value == Appointment.StartTime);
            SelectedEndTime = EndHours.FirstOrDefault(x => x.Value == Appointment.EndTime);
            Notes = Appointment.Notes;

            _isInitializing = false;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            DeleteCommand = new RelayCommand(Delete);
        }

        private void Save()
        {
            if (!CanSave()) return;

            try
            {
                Appointment.PatientID = SelectedPatient.PatientID;
                Appointment.DentistID = SelectedDentist.DentistID;
                Appointment.TreatmentID = SelectedTreatment.TreatmentID;
                Appointment.AppointmentDate = AppointmentDate;
                
                if (SelectedStartTime != null) Appointment.StartTime = SelectedStartTime.Value;
                if (SelectedEndTime != null) Appointment.EndTime = SelectedEndTime.Value;
                
                Appointment.Notes = Notes;

                _context.Appointment.Update(Appointment);
                _context.SaveChanges();

                MessageBox.Show("¡Cita actualizada correctamente!", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                CloseWindow(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel() => CloseWindow(false);

        private void Delete()
        {
            try
            {
                if (MessageBox.Show("¿Seguro que quieres eliminar esta cita?", "Confirmar Eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _context.Appointment.Remove(Appointment);
                    _context.SaveChanges();
                    CloseWindow(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanSave()
        {
            return SelectedPatient != null && SelectedDentist != null && SelectedTreatment != null
                && SelectedStartTime != null && SelectedEndTime != null
                && SelectedStartTime.Value < SelectedEndTime.Value;
        }

        private void NotifySaveCommand()
        {
            ((RelayCommand)SaveCommand)?.NotifyCanExecuteChanged();
        }

        private void CloseWindow(bool dialogResult)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window.DataContext == this)
                {
                    window.DialogResult = dialogResult;
                    window.Close();
                    break;
                }
            }
        }
    }
}
