namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal class DatabaseCertificate
{
	internal string Thumbprint { get; private set; }

	internal byte[] Certificate { get; private set; }

	internal DatabaseCertificate(string thumbprint, byte[] certificate)
	{
		Thumbprint = thumbprint;
		Certificate = certificate;
	}
}
