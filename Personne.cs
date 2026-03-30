namespace DevTP14
{
    class Personne
    {
        public string Nom { get; set; } = string.Empty;
        public int Age { get; set; }

        public override string ToString() => $"{Nom} ({Age} ans)";

        public override bool Equals(object? obj)
        {
            if (obj is Personne autre)
            {
                return Nom == autre.Nom && Age == autre.Age;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Nom, Age);
    }
}
