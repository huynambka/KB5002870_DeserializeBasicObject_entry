using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class SignatureException : InvalidOperationException
{
	public SignatureException(string message)
		: base(message)
	{
	}

	public SignatureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
