using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FileTransmissionException : IStorageException
{
	public FileTransmissionException()
	{
	}

	public FileTransmissionException(string s)
		: base(s)
	{
	}

	public FileTransmissionException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
