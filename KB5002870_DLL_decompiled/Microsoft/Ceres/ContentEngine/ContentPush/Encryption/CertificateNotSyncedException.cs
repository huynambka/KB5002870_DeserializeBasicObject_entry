using System;

namespace Microsoft.Ceres.ContentEngine.ContentPush.Encryption;

[Serializable]
public class CertificateNotSyncedException : Exception
{
	public CertificateNotSyncedException(string message)
		: base(message)
	{
	}
}
