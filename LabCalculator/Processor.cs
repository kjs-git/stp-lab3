using System;

namespace LabCalculator
{
    public enum TOprtn { None, Add, Sub, Mul, Div }
    public enum TFunc { Rev, Sqr }

    public class TProc
    {
        public ANumber LOp_Res { get; set; }
        public ANumber ROp { get; set; }
        public TOprtn Operation { get; set; }
        public string Error { get; private set; }

        public TProc() { Reset(); }

        public void Reset()
        {
            LOp_Res = new PNumber(0);
            ROp = new PNumber(0);
            Operation = TOprtn.None;
            Error = "";
        }

        public void RunOperation()
        {
            try
            {
                Error = "";
                switch (Operation)
                {
                    case TOprtn.Add: LOp_Res = LOp_Res.Add(ROp); break;
                    case TOprtn.Sub: LOp_Res = LOp_Res.Sub(ROp); break;
                    case TOprtn.Mul: LOp_Res = LOp_Res.Mul(ROp); break;
                    case TOprtn.Div: LOp_Res = LOp_Res.Div(ROp); break;
                }
            }
            catch (Exception ex) { Error = ex.Message; }
        }

        // НОВЫЙ МЕТОД: Выполнение функций Sqr и 1/x
        public void RunFunc(TFunc func)
        {
            try
            {
                Error = "";
                switch (func)
                {
                    case TFunc.Sqr: ROp = ROp.Sqr(); break;
                    case TFunc.Rev: ROp = ROp.Rev(); break;
                }
            }
            catch (Exception ex) { Error = ex.Message; }
        }
    }
}