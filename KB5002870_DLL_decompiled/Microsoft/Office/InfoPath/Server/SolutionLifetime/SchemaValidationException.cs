using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class SchemaValidationException : ValidationException
{
	private List<ValidationEventArgs> _errors;

	public List<ValidationEventArgs> Errors => _errors;

	internal string ErrorMessage
	{
		get
		{
			string text = (string.IsNullOrEmpty(Message) ? "Message" : Message) + " : [";
			if (Errors == null)
			{
				return text + "]";
			}
			for (int i = 0; i < Errors.Count; i++)
			{
				text = (string.IsNullOrEmpty(Errors[i].Message) ? ((Errors[i].Exception == null) ? (text + "Unknown exception") : (text + Errors[i].Exception.ToString())) : (text + Errors[i].Message));
				text = ((i != Errors.Count - 1) ? (text + "; ") : (text + "]"));
			}
			return text;
		}
	}

	public SchemaValidationException(string message)
		: base(message)
	{
		_errors = new List<ValidationEventArgs>();
	}

	public SchemaValidationException(string message, List<ValidationEventArgs> errors)
		: base(message)
	{
		_errors = errors;
	}

	public SchemaValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
		_errors = new List<ValidationEventArgs>();
	}

	public SchemaValidationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
