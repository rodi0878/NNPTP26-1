using System;

namespace NNPTPZ1.Cli
{
    /// <summary>
    /// Thrown when the command line arguments are missing or invalid.
    /// </summary>
    public class CommandLineException : Exception
    {
        public CommandLineException(string message)
            : base(message)
        {
        }
    }
}
