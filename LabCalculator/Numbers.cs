using System;

namespace LabCalculator
{
    
    public abstract class ANumber
    {
        public abstract ANumber Add(ANumber b);
        public abstract ANumber Mul(ANumber b);
        public abstract ANumber Sub(ANumber b);
        public abstract ANumber Div(ANumber b);
        public abstract ANumber Sqr();
        public abstract ANumber Rev();
        public abstract bool EqZero();
        public abstract ANumber Copy();
        public abstract string GetString();
    }

    public class PNumber : ANumber
    {
        public double Value { get; private set; }
        public PNumber(double n) { Value = n; }

        public override ANumber Add(ANumber b) => new PNumber(this.Value + ((PNumber)b).Value);
        public override ANumber Sub(ANumber b) => new PNumber(this.Value - ((PNumber)b).Value);
        public override ANumber Mul(ANumber b) => new PNumber(this.Value * ((PNumber)b).Value);
        public override ANumber Div(ANumber b)
        {
            if (((PNumber)b).Value == 0) throw new DivideByZeroException("Деление на ноль");
            return new PNumber(this.Value / ((PNumber)b).Value);
        }
        public override ANumber Sqr() => new PNumber(this.Value * this.Value);
        public override ANumber Rev() => new PNumber(1.0 / this.Value);
        public override bool EqZero() => Value == 0;
        public override ANumber Copy() => new PNumber(this.Value);
        public override string GetString() => Value.ToString();
    }

    
    public class Frac : ANumber
    {
        public double Num { get; private set; }
        public double Denom { get; private set; }

        public Frac(double n, double d) { Num = n; Denom = d == 0 ? 1 : d; }

        public override ANumber Add(ANumber b)
        {
            var other = (Frac)b;
            return new Frac(this.Num * other.Denom + other.Num * this.Denom, this.Denom * other.Denom);
        }
        public override ANumber Sub(ANumber b)
        {
            var other = (Frac)b;
            return new Frac(this.Num * other.Denom - other.Num * this.Denom, this.Denom * other.Denom);
        }
        public override ANumber Mul(ANumber b)
        {
            var other = (Frac)b;
            return new Frac(this.Num * other.Num, this.Denom * other.Denom);
        }
        public override ANumber Div(ANumber b)
        {
            var other = (Frac)b;
            return new Frac(this.Num * other.Denom, this.Denom * other.Num);
        }
        public override ANumber Sqr() => new Frac(this.Num * this.Num, this.Denom * this.Denom);
        public override ANumber Rev() => new Frac(this.Denom, this.Num);
        public override bool EqZero() => Num == 0;
        public override ANumber Copy() => new Frac(this.Num, this.Denom);
        public override string GetString() => $"{Num}/{Denom}";
    }

    
    public class Comp : ANumber
    {
        public double Re { get; private set; }
        public double Im { get; private set; }

        public Comp(double r, double i) { Re = r; Im = i; }

        public override ANumber Add(ANumber b)
        {
            var other = (Comp)b;
            return new Comp(this.Re + other.Re, this.Im + other.Im);
        }
        public override ANumber Sub(ANumber b)
        {
            var other = (Comp)b;
            return new Comp(this.Re - other.Re, this.Im - other.Im);
        }
        public override ANumber Mul(ANumber b)
        {
            var other = (Comp)b;
            return new Comp(this.Re * other.Re - this.Im * other.Im, this.Re * other.Im + this.Im * other.Re);
        }
        public override ANumber Div(ANumber b)
        {
            var other = (Comp)b;
            double den = other.Re * other.Re + other.Im * other.Im;
            return new Comp((this.Re * other.Re + this.Im * other.Im) / den, (this.Im * other.Re - this.Re * other.Im) / den);
        }
        public override ANumber Sqr() => this.Mul(this);
        public override ANumber Rev() => new Comp(1, 0).Div(this);
        public override bool EqZero() => Re == 0 && Im == 0;
        public override ANumber Copy() => new Comp(this.Re, this.Im);
        public override string GetString() => $"{Re} + {Im}i";
    }
}