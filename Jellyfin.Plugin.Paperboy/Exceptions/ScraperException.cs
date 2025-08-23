using System;

namespace Jellyfin.Plugin.Paperboy.Exceptions
{
    /// <summary>
    /// Exception for errors that occur during the scraping and item parsing process.
    /// </summary>
    public class ScraperException : PaperboyPluginException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScraperException"/> class.
        /// </summary>
        public ScraperException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScraperException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ScraperException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScraperException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="inner">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
        public ScraperException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
