using System.Numerics;

public struct V<T> 
{
    public T Value;
    public V(T value) => this.Value = value;
}

public static class Extensions
{
    extension<T>(V<T>) where T : IDivisionOperators<T, T, T>
    {
        public static V<T> operator /(V<T> a, V<T> b) => new V<T>(a.Value / b.Value);
        public static V<T> operator checked /(V<T> a, V<T> b) => new V<T>(checked(a.Value / b.Value));
    }
}
