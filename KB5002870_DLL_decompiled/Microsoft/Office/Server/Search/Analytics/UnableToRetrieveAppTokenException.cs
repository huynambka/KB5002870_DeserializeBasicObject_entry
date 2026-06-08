using System;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class UnableToRetrieveAppTokenException : Exception
{
	internal const string ExceptionMessage = "Unable to retrieve app token from Active Directory.";

	internal UnableToRetrieveAppTokenException(Exception innerException)
		: base("Unable to retrieve app token from Active Directory.", innerException)
	{
	}

	internal UnableToRetrieveAppTokenException(string errorMessage)
		: base(errorMessage)
	{
	}
}
