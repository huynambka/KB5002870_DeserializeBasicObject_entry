using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

[Serializable]
public class InvalidMeQueryException : Exception
{
	public InvalidMeQueryException()
	{
	}

	public InvalidMeQueryException(string message)
		: base(message)
	{
	}
}
