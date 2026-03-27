using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MauiPerfil.Models;

namespace MauiPerfil.ViewModels
{
    
    public class ProfileViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private UserProfile _profile;
        private string _name = string.Empty;
        private string _ageText = string.Empty;   
        private string _description = string.Empty;
        private string _profileImageUrl = string.Empty;
        private string _statusMessage = string.Empty;
        private bool _hasError;
        public ProfileViewModel()
        {
           
            _profile = new UserProfile
            {
                Name        = "Camila Aquino",
                Age         = 23,
                Description = "Estudiante de Desarrollo de Apps Móviles II.\nMe apasiona la programación y los videojuegos.",
                ProfileImageUrl = "foto.png"
            };

           
            SaveCommand = new Command(ExecuteSave, CanExecuteSave);
            LoadFromModel();

            
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                OnPropertyChanged();
              
                ((Command)SaveCommand).ChangeCanExecute();
            }
        }

    
        public string AgeText
        {
            get => _ageText;
            set
            {
                if (_ageText == value) return;
                _ageText = value;
                OnPropertyChanged();
            }
        }

    
        public string Description
        {
            get => _description;
            set
            {
                if (_description == value) return;
                _description = value;
                OnPropertyChanged();
            }
        }
        public string ProfileImageUrl
        {
            get => _profileImageUrl;
            set
            {
                if (_profileImageUrl == value) return;
                _profileImageUrl = value;
                OnPropertyChanged();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage == value) return;
                _statusMessage = value;
                OnPropertyChanged();
            }
        }


        public bool HasError
        {
            get => _hasError;
            set
            {
                if (_hasError == value) return;
                _hasError = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSuccess));
            }
        }


        public bool IsSuccess => !_hasError;


        public ICommand SaveCommand { get; }

        private void LoadFromModel()
        {
            Name             = _profile.Name;
            AgeText          = _profile.Age.ToString();
            Description      = _profile.Description;
            ProfileImageUrl  = _profile.ProfileImageUrl;
            StatusMessage    = string.Empty;
        }


        private bool CanExecuteSave()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }

        private void ExecuteSave()
        {


            if (string.IsNullOrWhiteSpace(Name))
            {
                StatusMessage = "⚠ El nombre no puede estar vacío.";
                HasError = true;
                return;
            }

            if (!int.TryParse(AgeText, out int parsedAge) || parsedAge < 1 || parsedAge > 120)
            {
                StatusMessage = "⚠ Ingresá una edad válida (1-120).";
                HasError = true;
                return;
            }

            _profile.Name            = Name.Trim();
            _profile.Age             = parsedAge;
            _profile.Description     = Description.Trim();
            _profile.ProfileImageUrl = ProfileImageUrl.Trim();

            Name            = _profile.Name;
            Description     = _profile.Description;
            ProfileImageUrl = _profile.ProfileImageUrl;

            StatusMessage = "✔ Perfil guardado correctamente.";
            HasError      = false;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
