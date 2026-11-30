using System;

namespace Coding.Exercise
{
    public class TextFormatter
    {
        public virtual string Format(string message)
        {
            string processed = message.Trim();
            return $"Message: {processed}";
        }
    }

    public class ShoutFormatter : TextFormatter
    {
        public override string Format(string message)
        {
            //your code goes here
            return $"SHOUT: {base.Format(message).ToUpper()} !!!";
        }
    }

    public class WhisperFormatter : TextFormatter
    {
        public override string Format(string message)
        {
            //your code goes here
            return $"whisper: ({base.Format(message)[9..].ToLower()})";
        }
    }

}