using System;

namespace Jellyfin.Plugin.Paperboy.Exceptions
{
    /// <summary>
    /// Base exception for the Paperboy plugin.
    /// </summary>
    public class PaperboyPluginException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaperboyPluginException"/> class.
        /// </summary>
        public PaperboyPluginException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperboyPluginException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public PaperboyPluginException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperboyPluginException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="inner">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
        public PaperboyPluginException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
