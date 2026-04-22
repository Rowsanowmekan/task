using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AnimalHierarchy.Models
{
    public abstract class LivingBeing : INotifyPropertyChanged
    {
        private int _speed;
        private readonly int _maxSpeed;

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public int Speed
        {
            get => _speed;
            protected set
            {
                if (value < 0) _speed = 0;
                else if (value > _maxSpeed) _speed = _maxSpeed;
                else _speed = value;
                
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public string DisplayText => $"{Name} (Скорость: {Speed} км/ч)";

        public LivingBeing(string name, int maxSpeed, int initialSpeed)
        {
            _name = name;
            _maxSpeed = maxSpeed;
            Speed = initialSpeed;
        }

        public abstract void Move();
        public abstract void Stand();

        public event PropertyChangedEventHandler? PropertyChanged;
        
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}