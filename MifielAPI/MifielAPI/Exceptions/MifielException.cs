using MifielAPI.Objects;
using System;
using System.Runtime.Serialization;

namespace MifielAPI.Exceptions
{
    public class MifielException : Exception
    {
        public MifielError MifielError { get; set; }

        public MifielException() : base()
        {
        }

        public MifielException(string message) : base(message)
        {
        }

        public MifielException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public MifielException(string message, string httpResponse) : base(message)
        {
#pragma warning disable RCS1075 // Avoid empty catch clause that catches System.Exception
            try
            {
                MifielError = Utils.MifielUtils.ConvertJsonToObject<MifielError>(httpResponse);
            }
            catch (Exception) { }
#pragma warning restore RCS1075 // Avoid empty catch clause that catches System.Exception
        }
    }
}
