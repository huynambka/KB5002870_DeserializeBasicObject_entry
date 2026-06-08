using System;

namespace Microsoft.Office.Project.Server.Errors;

[Serializable]
internal class InconsistentInternalStateException : ApplicationException
{
	public InconsistentInternalStateException()
	{
	}

	public InconsistentInternalStateException(string description)
		: base(description)
	{
	}
}
