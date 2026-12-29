using System;

namespace Vector2DLib
{
    public class Vector2D
    {
        private double _x;
        private double _y;

        public double X
        {
            get => _x;
            set => _x = value;
        }

        public double Y
        {
            get => _y;
            set => _y = value;
        }

        public double Length => Math.Sqrt(_x * _x + _y * _y);

        public Vector2D()
        {
            _x = 0.0;
            _y = 0.0;
        }

        public Vector2D(double x, double y)
        {
            _x = x;
            _y = y;
        }

        public Vector2D(Vector2D other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other));
            _x = other._x;
            _y = other._y;
        }

        public void Input()
        {
            Console.Write("Введіть координату X: ");
            while (!double.TryParse(Console.ReadLine(), out _x))
                Console.Write("Помилка! Введіть дійсне число для X: ");

            Console.Write("Введіть координату Y: ");
            while (!double.TryParse(Console.ReadLine(), out _y))
                Console.Write("Помилка! Введіть дійсне число для Y: ");
        }

        public override string ToString() => $"({_x:F2}; {_y:F2})";

        public static Vector2D operator +(Vector2D a, Vector2D b) =>
            new Vector2D(a._x + b._x, a._y + b._y);

        public static Vector2D operator -(Vector2D a, Vector2D b) =>
            new Vector2D(a._x - b._x, a._y - b._y);

        public static Vector2D operator *(Vector2D v, double k) =>
            new Vector2D(v._x * k, v._y * k);

        public static Vector2D operator *(double k, Vector2D v) => v * k;

        public static double operator *(Vector2D a, Vector2D b) =>
            a._x * b._x + a._y * b._y;

        public static bool operator true(Vector2D? v) =>
            v is not null && (v._x != 0 || v._y != 0);

        public static bool operator false(Vector2D? v) =>
            v is null || (v._x == 0 && v._y == 0);

        public static implicit operator double(Vector2D v) => v.Length;

        public static explicit operator Vector2D(double x) => new Vector2D(x, 0.0);

        public static bool operator ==(Vector2D? a, Vector2D? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return Math.Abs(a._x - b._x) < 1e-9 && Math.Abs(a._y - b._y) < 1e-9;
        }

        public static bool operator !=(Vector2D? a, Vector2D? b) => !(a == b);

        public static bool operator >(Vector2D a, Vector2D b) => a.Length > b.Length;
        public static bool operator <(Vector2D a, Vector2D b) => a.Length < b.Length;
        public static bool operator >=(Vector2D a, Vector2D b) => a.Length >= b.Length;
        public static bool operator <=(Vector2D a, Vector2D b) => a.Length <= b.Length;

        public override bool Equals(object? obj) => obj is Vector2D v && this == v;

        public override int GetHashCode() => HashCode.Combine(_x, _y);
    }
}