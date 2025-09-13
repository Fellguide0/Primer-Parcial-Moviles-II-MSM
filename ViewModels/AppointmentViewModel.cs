using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using AppointmentSimulator.Models;

namespace AppointmentSimulator.ViewModels
{
    public partial class AppointmentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // --- Lista y selección ---
        public ObservableCollection<Appointment> Appointments { get; } = GlobalData.Appointments;

        private Appointment _selectedAppointment;
        public Appointment SelectedAppointment
        {
            get => _selectedAppointment;
            set { if (_selectedAppointment != value) { _selectedAppointment = value; OnPropertyChanged(); } }
        }

        // --- Campos para nueva cita ---
        private string _name = string.Empty;
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }

        private string _subject = string.Empty;
        public string Subject { get => _subject; set { _subject = value; OnPropertyChanged(); } }

        private DateTime _appointmentDate = DateTime.Today;
        public DateTime AppointmentDate { get => _appointmentDate; set { _appointmentDate = value; OnPropertyChanged(); } }

        private TimeSpan _startingTime = TimeSpan.FromHours(8);
        public TimeSpan StartingTime { get => _startingTime; set { _startingTime = value; OnPropertyChanged(); } }

        private TimeSpan _endingTime = TimeSpan.FromHours(9);
        public TimeSpan EndingTime { get => _endingTime; set { _endingTime = value; OnPropertyChanged(); } }

        // --- Comandos ---
        public ICommand DeleteAppointmentCommand { get; }
        public ICommand AddAppointmentCommand { get; }
        public ICommand NavigateToAddPageCommand { get; }

        public AppointmentViewModel()
        {
            DeleteAppointmentCommand = new Command(DeleteSelectedAppointment);
            AddAppointmentCommand = new Command(AddAppointment);
            NavigateToAddPageCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(AppointmentSimulator.Pages.AddNewAppointmentPage));
            });
        }

        // --- Métodos ---
        private void DeleteSelectedAppointment()
        {
            if (SelectedAppointment != null)
            {
                Appointments.Remove(SelectedAppointment);
                SelectedAppointment = null;
            }
        }

        private async void AddAppointment()
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Subject))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Nombre y asunto son obligatorios.", "OK");
                return;
            }

            var start = new DateTime(AppointmentDate.Year, AppointmentDate.Month, AppointmentDate.Day) + StartingTime;
            var end = new DateTime(AppointmentDate.Year, AppointmentDate.Month, AppointmentDate.Day) + EndingTime;

            if (start.Date < DateTime.Today)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "La fecha debe ser hoy o posterior.", "OK");
                return;
            }

            if (start >= end)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "La hora de inicio debe ser menor a la de término.", "OK");
                return;
            }

            // Validar traslapes
            foreach (var appt in Appointments)
            {
                var existingStart = new DateTime(appt.AppointmentDate.Year, appt.AppointmentDate.Month, appt.AppointmentDate.Day) + appt.StartingTime;
                var existingEnd = new DateTime(appt.AppointmentDate.Year, appt.AppointmentDate.Month, appt.AppointmentDate.Day) + appt.EndingTime;

                if (start < existingEnd && existingStart < end)
                {
                    await Application.Current.MainPage.DisplayAlert("Traslape", $"La cita se traslapa con {appt.Name} - {appt.Subject}", "OK");
                    return;
                }
            }

            // Agregar cita
            Appointments.Add(new Appointment
            {
                Name = Name.Trim(),
                Subject = Subject.Trim(),
                AppointmentDate = DateOnly.FromDateTime(start),
                StartingTime = StartingTime,
                EndingTime = EndingTime
            });

            // Limpiar formulario
            Name = string.Empty;
            Subject = string.Empty;
            AppointmentDate = DateTime.Today;
            StartingTime = TimeSpan.FromHours(8);
            EndingTime = TimeSpan.FromHours(9);

            await Application.Current.MainPage.DisplayAlert("Éxito", "Cita agregada correctamente.", "OK");

            // Regresar a MainPage
            try { await Shell.Current.GoToAsync(".."); } catch { }
        }
    }
}
