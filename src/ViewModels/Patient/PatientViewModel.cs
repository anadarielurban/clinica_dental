using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using DentalClinicWPF.Data;
using DentalClinicWPF.ViewModels.Base;

using PatientModel = DentalClinicWPF.Models.Patient;

namespace DentalClinicWPF.ViewModels.Patient
{
    public partial class PatientViewModel : BaseViewModel
    {
        private readonly DentalClinicContext _context;

        public ObservableCollection<PatientModel> PatientsList { get; set; }
        public ICollectionView FilteredPatients { get; set; }

        private string? _searchText;
        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    FilteredPatients?.Refresh();
                }
            }
        }

        public string? ResultsLabel { get; set; }
        
        private PatientModel? _selectedPatient;
        public PatientModel? SelectedPatient
        {
            get => _selectedPatient;
            set { _selectedPatient = value; OnPropertyChanged(nameof(SelectedPatient)); }
        }

        public PatientViewModel(DentalClinicContext context)
        {
            _context = context;
            LoadData();
        }

        public PatientViewModel() : this(new DentalClinicContext()) { }
        public PatientViewModel(DentalClinicContext context, object? parameter) : this(context) { }

        private void LoadData()
        {
            PatientsList = new ObservableCollection<PatientModel>();
            
            try
            {
                using (var ctx = new DentalClinicContext())
                {
                    var pacientes = ctx.Patient.ToList();
                    foreach (var p in pacientes) PatientsList.Add(p);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }

            FilteredPatients = CollectionViewSource.GetDefaultView(PatientsList);
            FilteredPatients.Filter = FilterPatients;
            
            ResultsLabel = $"Total: {PatientsList.Count} pacientes";
        }

        private bool FilterPatients(object item)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (item is PatientModel p)
            {
                string text = SearchText.ToLower();
                return (p.FirstName != null && p.FirstName.ToLower().Contains(text)) ||
                       (p.LastName != null && p.LastName.ToLower().Contains(text));
            }
            return false;
        }

        [RelayCommand]
        private void Reload()
        {
            SearchText = string.Empty;
            LoadData();
        }

        [RelayCommand]
        private void OpenAddPatient()
        {
            try
            {
                var addWindow = new DentalClinicWPF.Views.Patient.AddPatientWindow();
                addWindow.ShowDialog();
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir ventana: " + ex.Message);
            }
        }

        [RelayCommand]
        private void OpenEditPatient(PatientModel patient)
        {
            if (patient == null) return;
            try
            {
                var editWindow = new DentalClinicWPF.Views.Patient.EditPatientWindow(_context, patient);
                editWindow.ShowDialog();
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir ventana: " + ex.Message);
            }
        }

        [RelayCommand]
        private void OpenPatientDetail(PatientModel patient)
        {
            if (patient == null) return;
            try
            {
                // Ruta correcta para la ventana de detalle
                var detailWindow = new DentalClinicWPF.Views.Patient.PatientDetail.PatientDetailView();
                
                // Si PatientDetailViewModel necesita contexto y paciente, lo asignamos aquí
                detailWindow.DataContext = new DentalClinicWPF.ViewModels.Patient.PatientDetail.PatientDetailViewModel(_context, patient);
                
                // Lo metemos en una ventana (porque es un UserControl)
                var window = new Window
                {
                    Title = "Detalle del Paciente",
                    Content = detailWindow,
                    Width = 950,
                    Height = 750,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    Background = System.Windows.Media.Brushes.White
                };
                
                window.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir detalle: " + ex.Message);
            }
        }
    }
}
