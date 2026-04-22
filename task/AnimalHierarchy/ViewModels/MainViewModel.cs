using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AnimalHierarchy.Core;
using AnimalHierarchy.Models;

namespace AnimalHierarchy.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public Panther Panther { get; }
        public Dog Dog { get; }
        public Turtle Turtle { get; }

        private string _statusMessage = "Добро пожаловать в симулятор животных.";
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand PantherMoveCommand { get; }
        public ICommand PantherStandCommand { get; }
        public ICommand PantherVoiceCommand { get; }
        public ICommand PantherTreeCommand { get; }

        public ICommand DogMoveCommand { get; }
        public ICommand DogStandCommand { get; }
        public ICommand DogVoiceCommand { get; }

        public ICommand TurtleMoveCommand { get; }
        public ICommand TurtleStandCommand { get; }

        public MainViewModel()
        {
            Panther = new Panther("Багира", 100, 0);
            Dog = new Dog("Шарик", 60, 0);
            Turtle = new Turtle("Тортилла", 10, 0);

            // Подписка на изменения
            Panther.PropertyChanged += (s, e) => OnPropertyChanged(nameof(Panther));
            Dog.PropertyChanged += (s, e) => OnPropertyChanged(nameof(Dog));
            Turtle.PropertyChanged += (s, e) => OnPropertyChanged(nameof(Turtle));

            Panther.VoiceEvent += OnAnimalVoice;
            Dog.VoiceEvent += OnAnimalVoice;

            PantherMoveCommand = new RelayCommand(_ => Panther.Move());
            PantherStandCommand = new RelayCommand(_ => Panther.Stand());
            PantherVoiceCommand = new RelayCommand(_ => Panther.MakeSound());
            PantherTreeCommand = new RelayCommand(_ => Panther.ClimbTree());

            DogMoveCommand = new RelayCommand(_ => Dog.Move());
            DogStandCommand = new RelayCommand(_ => Dog.Stand());
            DogVoiceCommand = new RelayCommand(_ => Dog.MakeSound());

            TurtleMoveCommand = new RelayCommand(_ => Turtle.Move());
            TurtleStandCommand = new RelayCommand(_ => Turtle.Stand());
        }

        private void OnAnimalVoice(string message)
        {
            StatusMessage = message;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}