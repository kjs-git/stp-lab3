using System;

namespace LabCalculator
{
    public enum TCtrlState { Start, Editing, OpDone, ExpDone, Error }
    public enum CalcMode { Real, Fraction, Complex }

    public class TCtrl
    {
        public AEditor Editor { get; private set; }
        public TProc Processor { get; private set; }
        public TMemory Memory { get; private set; }
        public TCtrlState State { get; private set; }
        public CalcMode CurrentMode { get; private set; }

        public TCtrl()
        {
            Processor = new TProc();
            Memory = new TMemory();
            SetMode(CalcMode.Real);
        }

        public void SetMode(CalcMode mode)
        {
            CurrentMode = mode;
            switch (mode)
            {
                case CalcMode.Real: Editor = new PEditor(); break;
                case CalcMode.Fraction: Editor = new FEditor(); break;
                case CalcMode.Complex: Editor = new CEditor(); break;
            }
            Reset();
        }

        public void Reset()
        {
            Editor.Clear();
            Processor.Reset();
            State = TCtrlState.Start;
        }

        private ANumber ParseNumber(string str)
        {
            try
            {
                if (CurrentMode == CalcMode.Real) return new PNumber(double.Parse(str));
                if (CurrentMode == CalcMode.Fraction)
                {
                    var parts = str.Split('/');
                    return parts.Length == 2 ? new Frac(double.Parse(parts[0]), double.Parse(parts[1])) : new Frac(double.Parse(parts[0]), 1);
                }
                var cParts = str.Split('+');
                return cParts.Length == 2 ? new Comp(double.Parse(cParts[0]), double.Parse(cParts[1])) : new Comp(double.Parse(cParts[0]), 0);
            }
            catch { State = TCtrlState.Error; return new PNumber(0); }
        }

        public string ExecEditorCommand(int digit)
        {
            State = TCtrlState.Editing;
            return Editor.AddDigit(digit);
        }

        public string ExecOperation(TOprtn op)
        {
            if (State == TCtrlState.Editing || State == TCtrlState.Start)
            {
                Processor.ROp = ParseNumber(Editor.NumberString);
                if (Processor.Operation != TOprtn.None) Processor.RunOperation();
                else Processor.LOp_Res = Processor.ROp.Copy();
            }
            Processor.Operation = op;
            Editor.Clear();
            State = TCtrlState.OpDone;
            return Processor.LOp_Res.GetString();
        }

        // НОВЫЙ МЕТОД: Вычисление "на лету" и возврат результата в редактор
        public string ExecFunc(TFunc func)
        {
            Processor.ROp = ParseNumber(Editor.NumberString);
            Processor.RunFunc(func);

            if (!string.IsNullOrEmpty(Processor.Error))
            {
                State = TCtrlState.Error;
                return "Ошибка: " + Processor.Error;
            }

            // Сохраняем результат обратно в строку ввода, чтобы можно было продолжать вычисления
            Editor.NumberString = Processor.ROp.GetString();
            State = TCtrlState.Editing;
            return Editor.NumberString;
        }

        public string Calculate()
        {
            if (State == TCtrlState.Editing) Processor.ROp = ParseNumber(Editor.NumberString);
            Processor.RunOperation();
            if (!string.IsNullOrEmpty(Processor.Error))
            {
                State = TCtrlState.Error;
                return "Ошибка: " + Processor.Error;
            }
            Editor.Clear();
            State = TCtrlState.ExpDone;
            Editor.NumberString = Processor.LOp_Res.GetString();
            return Editor.NumberString;
        }
    }
}