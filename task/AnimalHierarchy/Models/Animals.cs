using System;

namespace AnimalHierarchy.Models
{
    public class Panther : LivingBeing
    {
        public event Action<string>? VoiceEvent;

        public Panther(string name, int maxSpeed, int initialSpeed)
            : base(name, maxSpeed, initialSpeed)
        {
        }

        public override void Move() => Speed += 15;
        public override void Stand() => Speed -= 15;

        public void MakeSound() => VoiceEvent?.Invoke($"{Name} рычит!");
        public void ClimbTree() => VoiceEvent?.Invoke($"{Name} залезла на дерево!");
    }

    public class Dog : LivingBeing
    {
        public event Action<string>? VoiceEvent;

        public Dog(string name, int maxSpeed, int initialSpeed)
            : base(name, maxSpeed, initialSpeed)
        {
        }

        public override void Move() => Speed += 10;
        public override void Stand() => Speed -= 10;

        public void MakeSound() => VoiceEvent?.Invoke($"{Name} лает!");
    }

    public class Turtle : LivingBeing
    {
        public Turtle(string name, int maxSpeed, int initialSpeed)
            : base(name, maxSpeed, initialSpeed)
        {
        }

        public override void Move() => Speed += 2;
        public override void Stand() => Speed -= 2;
    }
}