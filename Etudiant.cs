namespace DevTP14
{
    class Etudiant : Personne
    {
        public string Formation { get; set; } = "BTS SIO";

        public override string ToString() => $"{Nom} ({Age} ans) - {Formation}";

        public override bool Equals(object? obj)
        {
            if (obj is Etudiant autre)
            {
                return base.Equals(autre) && Formation == autre.Formation;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Formation);
    }
}
