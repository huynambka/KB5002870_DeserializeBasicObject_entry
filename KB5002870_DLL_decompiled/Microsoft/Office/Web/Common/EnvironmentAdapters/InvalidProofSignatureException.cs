using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class InvalidProofSignatureException : IStorageException
{
	public InvalidProofSignatureException()
	{
	}

	public InvalidProofSignatureException(string s)
		: base(s)
	{
	}

	public InvalidProofSignatureException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
