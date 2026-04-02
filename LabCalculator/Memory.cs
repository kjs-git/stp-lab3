namespace LabCalculator
{
    public enum MemoryState { Off, On }

    public class TMemory
    {
        private ANumber memoryValue;
        public MemoryState State { get; private set; }

        public TMemory()
        {
            memoryValue = new PNumber(0);
            State = MemoryState.Off;
        }

        public void Store(ANumber number)
        {
            memoryValue = number.Copy();
            State = MemoryState.On;
        }

        public ANumber Restore() => memoryValue.Copy();

        public void Add(ANumber number)
        {
            if (State == MemoryState.On) memoryValue = memoryValue.Add(number);
        }

        public void Clear()
        {
            memoryValue = new PNumber(0);
            State = MemoryState.Off;
        }
    }
}