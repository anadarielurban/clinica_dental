using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using DentalClinicWPF.Data;
using DentalClinicWPF.Models;
using DentalClinicWPF.ViewModels.Base;
using CommunityToolkit.Mvvm.Input;

using PatientModel = DentalClinicWPF.Models.Patient;
using AppointmentModel = DentalClinicWPF.Models.Appointment;
using PrescriptionModel = DentalClinicWPF.Models.Prescription;
using BudgetModel = DentalClinicWPF.Models.Budget;
using ToothViewModel = DentalClinicWPF.ViewModels.Patient.PatientDetail.ToothViewModel;

namespace DentalClinicWPF.ViewModels.Patient.PatientDetail
{
    public partial class PatientDetailViewModel : BaseViewModel
    {
        private readonly DentalClinicContext _context;

        public PatientModel Patient { get; set; }
        public string PatientFullName => Patient != null ? Patient.FirstName + " " + Patient.LastName : "Cargando...";
        public string PatientStatus => "Activo"; 
        public int TotalVisits { get; set; }
        
        public ObservableCollection<AppointmentModel> Appointments { get; set; }
        public ObservableCollection<PrescriptionModel> Prescriptions { get; set; }
        public ObservableCollection<BudgetModel> Budgets { get; set; }

        public ObservableCollection<ToothViewModel> TeethUpperRight { get; set; }
        public ObservableCollection<ToothViewModel> TeethUpperLeft { get; set; }
        public ObservableCollection<ToothViewModel> TeethLowerRight { get; set; }
        public ObservableCollection<ToothViewModel> TeethLowerLeft { get; set; }

        public PatientDetailViewModel(DentalClinicContext context, PatientModel patient)
        {
            _context = context;
            Patient = patient;

            TeethUpperRight = new ObservableCollection<ToothViewModel>();
            TeethUpperLeft = new ObservableCollection<ToothViewModel>();
            TeethLowerRight = new ObservableCollection<ToothViewModel>();
            TeethLowerLeft = new ObservableCollection<ToothViewModel>();

            LoadTeeth();
            LoadAppointments();
            LoadPrescriptions(); 
            LoadBudgets(); 
        }

        private void LoadBudgets()
        {
            try
            {
                Budgets = new ObservableCollection<BudgetModel>();
                using (var ctx = new DentalClinicContext())
                {
                    var presupuestos = ctx.Budgets
                        .Where(b => b.PatientId == Patient.PatientID)
                        .OrderByDescending(b => b.Date)
                        .ToList();

                    foreach (var b in presupuestos) 
                    {
                        // Limpieza del estado directamente aquí
                        if (b.Status != null && b.Status.Contains("ComboBoxItem"))
                            b.Status = "Pendiente"; // O el valor que prefieras
                            
                        Budgets.Add(b);
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        private void LoadPrescriptions()
        {
            try
            {
                Prescriptions = new ObservableCollection<PrescriptionModel>();
                using (var ctx = new DentalClinicContext())
                {
                    var recetas = ctx.Prescription
                        .Where(p => p.PatientID == Patient.PatientID)
                        .OrderByDescending(p => p.DateIssued)
                        .ToList();

                    foreach (var r in recetas) Prescriptions.Add(r);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        private void LoadTeeth()
        {
            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    var dientes = ctx.ToothRecord.Where(t => t.PatientID == Patient.PatientID).ToList();

                    if (dientes.Count == 0)
                    {
                        for (int i = 1; i <= 8; i++) { var tr = new ToothRecord { ToothNumber = i, PatientID = Patient.PatientID }; TeethUpperRight.Add(new ToothViewModel(tr)); }
                        for (int i = 9; i <= 16; i++) { var tr = new ToothRecord { ToothNumber = i, PatientID = Patient.PatientID }; TeethUpperLeft.Add(new ToothViewModel(tr)); }
                        for (int i = 17; i <= 24; i++) { var tr = new ToothRecord { ToothNumber = i, PatientID = Patient.PatientID }; TeethLowerLeft.Add(new ToothViewModel(tr)); }
                        for (int i = 25; i <= 32; i++) { var tr = new ToothRecord { ToothNumber = i, PatientID = Patient.PatientID }; TeethLowerRight.Add(new ToothViewModel(tr)); }
                    }
                    else
                    {
                        foreach (var d in dientes)
                        {
                            var vm = new ToothViewModel(d);
                            if (d.ToothNumber >= 1 && d.ToothNumber <= 8) TeethUpperRight.Add(vm);
                            else if (d.ToothNumber >= 9 && d.ToothNumber <= 16) TeethUpperLeft.Add(vm);
                            else if (d.ToothNumber >= 17 && d.ToothNumber <= 24) TeethLowerLeft.Add(vm);
                            else if (d.ToothNumber >= 25 && d.ToothNumber <= 32) TeethLowerRight.Add(vm);
                        }
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        private void LoadAppointments()
        {
            try
            {
                Appointments = new ObservableCollection<AppointmentModel>();
                using (var ctx = new DentalClinicContext())
                {
                    var citas = ctx.Appointment.Where(a => a.PatientID == Patient.PatientID).ToList();
                    foreach (var c in citas) Appointments.Add(c);
                    TotalVisits = Appointments.Count;
                    OnPropertyChanged(nameof(TotalVisits));
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        [RelayCommand]
        private void SaveOdontogram()
        {
            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    var todosLosDientes = TeethUpperRight.Concat(TeethUpperLeft).Concat(TeethLowerLeft).Concat(TeethLowerRight).ToList();
                    foreach (var dienteVm in todosLosDientes)
                    {
                        var record = dienteVm.Record;
                        if (record != null)
                        {
                            if (record.ToothRecordID == 0)
                            {
                                record.PatientID = Patient.PatientID;
                                ctx.ToothRecord.Add(record);
                            }
                            else
                            {
                                ctx.ToothRecord.Update(record);
                            }
                        }
                    }
                    ctx.SaveChanges();
                }
                MessageBox.Show("¡Odontograma guardado correctamente!", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar odontograma: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
