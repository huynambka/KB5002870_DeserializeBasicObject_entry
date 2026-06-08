using System;

namespace Microsoft.Office.Project.Server.Administration;

internal class ProvisionException : ApplicationException
{
	internal ProvisionException(string message)
		: base(message)
	{
	}

	internal ProvisionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
