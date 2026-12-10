using System;
using System.Collections.ObjectModel;
using System.Linq;
using DentalClinicWPF.Data;
using DentalClinicWPF.ViewModels.Base;
using CommunityToolkit.Mvvm.Input;

using AppointmentModel = DentalClinicWPF.Models.Appointment;
using PatientModel = DentalClinicWPF.Models.Patient;
using TreatmentModel = DentalClinicWPF.Models.Treatment;
using DentistModel = DentalClinicWPF.Models.Dentist;

namespace DentalClinicWPF.ViewModels.Appointment
{
    public class TimeOption
    {
        public TimeSpan Value { get; set; }
        public string Display { get; set; } = string.Empty;
    }

    public partial class AddAppointmentViewModel : BaseViewModel
    {
        public ObservableCollection<PatientModel> Patients { get; set; }
        public ObservableCollection<TreatmentModel> Treatments { get; set; }
        public ObservableCollection<TimeOption> StartHours { get; set; }
        public ObservableCollection<TimeOption> EndHours { get; set; }

        private PatientModel? _selectedPatient;
        public PatientModel? SelectedPatient
        {
            get => _selectedPatient;
            set { _selectedPatient = value; OnPropertyChanged(nameof(SelectedPatient)); }
        }

        private TreatmentModel? _selectedTreatment;
        public TreatmentModel? SelectedTreatment
        {
            get => _selectedTreatment;
            set { _selectedTreatment = value; OnPropertyChanged(nameof(SelectedTreatment)); }
        }

        private DateTime _appointmentDate = DateTime.Today;
        public DateTime AppointmentDate
        {
            get => _appointmentDate;
            set { _appointmentDate = value; OnPropertyChanged(nameof(AppointmentDate)); }
        }

        private TimeOption? _selectedStartTime;
        public TimeOption? SelectedStartTime
        {
            get => _selectedStartTime;
            set 
            { 
                _selectedStartTime = value; 
                OnPropertyChanged(nameof(SelectedStartTime)); 
                
                // LA MAGIA: Cuando cambie la hora de inicio, sumamos 30 minutos y actualizamos la hora de fin
                if (value != null)
                {
                    var nuevaHoraFin = value.Value.Add(TimeSpan.FromMinutes(30));
                    SelectedEndTime = EndHours.FirstOrDefault(x => x.Value == nuevaHoraFin);
                }
            }
        }

        private TimeOption? _selectedEndTime;
        public TimeOption? SelectedEndTime
        {
            get => _selectedEndTime;
            set { _selectedEndTime = value; OnPropertyChanged(nameof(SelectedEndTime)); }
        }

        private string? _notes;
        public string? Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(nameof(Notes)); }
        }

        public AddAppointmentViewModel(DentalClinicContext context)
        {
            Patients = new ObservableCollection<PatientModel>();
            Treatments = new ObservableCollection<TreatmentModel>();
            StartHours = new ObservableCollection<TimeOption>();
            EndHours = new ObservableCollection<TimeOption>();
            
            for (int i = 8; i <= 18; i++)
            {
                StartHours.Add(new TimeOption { Value = new TimeSpan(i, 0, 0), Display = $"{i:00}:00" });
                StartHours.Add(new TimeOption { Value = new TimeSpan(i, 30, 0), Display = $"{i:00}:30" });
                
                EndHours.Add(new TimeOption { Value = new TimeSpan(i, 0, 0), Display = $"{i:00}:00" });
                EndHours.Add(new TimeOption { Value = new TimeSpan(i, 30, 0), Display = $"{i:00}:30" });
            }

            // Seleccionamos 09:00 por defecto
            SelectedStartTime = StartHours.FirstOrDefault(x => x.Value.Hours == 9 && x.Value.Minutes == 0);

            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    foreach (var p in ctx.Patient.ToList()) Patients.Add(p);
                    foreach (var t in ctx.Treatment.ToList()) Treatments.Add(t);
                }
            }
            catch { }
        }

        [RelayCommand]
        private void Save()
        {
            if (SelectedPatient == null || SelectedTreatment == null || SelectedStartTime == null || SelectedEndTime == null)
            {
                System.Windows.MessageBox.Show("Por favor, complete todos los campos obligatorios.");
                return;
            }

            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    var dentista = ctx.Dentist.FirstOrDefault();
                    if (dentista == null) return;

                    var cita = new AppointmentModel
                    {
                        PatientID = SelectedPatient.PatientID,
                        TreatmentID = SelectedTreatment.TreatmentID,
                        DentistID = dentista.DentistID,
                        AppointmentDate = AppointmentDate.Date,
                        StartTime = SelectedStartTime.Value,
                        EndTime = SelectedEndTime.Value,
                        Notes = Notes ?? string.Empty
                    };
                    
                    ctx.Appointment.Add(cita);
                    ctx.SaveChanges();
                }
                
                System.Windows.MessageBox.Show("¡Cita guardada exitosamente!");
                System.Windows.Application.Current.Windows.OfType<System.Windows.Window>().SingleOrDefault(w => w.DataContext == this)?.Close();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Error al guardar:\n" + ex.Message);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            System.Windows.Application.Current.Windows.OfType<System.Windows.Window>().SingleOrDefault(w => w.DataContext == this)?.Close();
        }
    }
}
