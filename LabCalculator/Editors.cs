using System;

namespace LabCalculator
{
    public abstract class AEditor
    {
        protected string currentString = "0";
        public string NumberString { get { return currentString; } set { currentString = value; } }

        public virtual bool IsZero() => currentString == "0" || string.IsNullOrEmpty(currentString);

        public virtual string AddSign()
        {
            if (currentString.StartsWith("-")) currentString = currentString.Substring(1);
            else if (currentString != "0") currentString = "-" + currentString;
            return currentString;
        }

        public virtual string AddDigit(int digit)
        {
            if (currentString == "0") currentString = digit.ToString();
            else currentString += digit.ToString();
            return currentString;
        }

        public virtual string AddZero() => AddDigit(0);

        public virtual string BackSpace()
        {
            if (currentString.Length > 1) currentString = currentString.Substring(0, currentString.Length - 1);
            else currentString = "0";
            return currentString;
        }

        public virtual string Clear()
        {
            currentString = "0";
            return currentString;
        }

        public abstract string AddSeparator();
    }

    public class PEditor : AEditor
    {
        public override string AddSeparator()
        {
            if (!currentString.Contains(",")) currentString += ",";
            return currentString;
        }
    }

    public class FEditor : AEditor
    {
        public override string AddSeparator()
        {
            if (!currentString.Contains("/")) currentString += "/";
            return currentString;
        }
    }

    public class CEditor : AEditor
    {
        public override string AddSeparator()
        {
            if (!currentString.Contains("+")) currentString += "+";
            return currentString;
        }
    }
}