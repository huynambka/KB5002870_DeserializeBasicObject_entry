using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CommunicationErrorException : IStorageException
{
	public CommunicationErrorException(string s)
		: base(s)
	{
	}

	public CommunicationErrorException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
