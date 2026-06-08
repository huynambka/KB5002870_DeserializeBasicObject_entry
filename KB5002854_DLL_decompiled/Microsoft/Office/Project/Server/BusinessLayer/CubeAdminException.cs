using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class CubeAdminException : ApplicationException
{
	public CubeAdminException()
	{
	}

	public CubeAdminException(string message)
		: base(message)
	{
	}

	public CubeAdminException(string message, ApplicationException innerException)
		: base(message, innerException)
	{
	}
}
