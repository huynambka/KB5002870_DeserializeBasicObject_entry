using System;

namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal class UnsynchedCertificateException : Exception
{
	internal UnsynchedCertificateException(string message)
		: base(message)
	{
	}
}
