using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using AppointmentSimulator.Models;

namespace AppointmentSimulator.ViewModels
{
    public class AppointmentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // ObservableCollection vinculada a la vista
        public ObservableCollection<Appointment> Appointments { get; } = GlobalData.Appointments;

        // Elemento seleccionado en la CollectionView
        private Appointment _selectedAppointment;
        public Appointment SelectedAppointment
        {
            get => _selectedAppointment;
            set { if (_selectedAppointment != value) { _selectedAppointment = value; OnPropertyChanged(); } }
        }

        // Comando para eliminar la cita seleccionada
        public ICommand DeleteAppointmentCommand { get; }

        public AppointmentViewModel()
        {
            DeleteAppointmentCommand = new Command(DeleteSelectedAppointment);
        }

        private void DeleteSelectedAppointment()
        {
            if (SelectedAppointment != null)
            {
                Appointments.Remove(SelectedAppointment);
                SelectedAppointment = null;
            }
        }
    }
}
