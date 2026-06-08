using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class CustomValidationException : ValidationException
{
	private bool _fromSubmit;

	internal bool FromSubmit
	{
		get
		{
			return _fromSubmit;
		}
		set
		{
			_fromSubmit = value;
		}
	}

	public CustomValidationException(string message)
		: base(message)
	{
	}

	public CustomValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
