using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal class X509StoreWrapper : IKeyStoreWrapper
{
	private readonly X509Store store;

	public ICertificateCollectionWrapper Certificates => new X509Certificate2CollectionWrapper(store.Certificates);

	internal X509StoreWrapper(X509Store store)
	{
		this.store = store;
	}

	public void Open(OpenFlags flags)
	{
		store.Open(flags);
	}

	public void Close()
	{
		store.Close();
	}

	public void Add(ICertificateWrapper cert)
	{
		store.Add(cert.Certificate);
	}

	public void Remove(ICertificateWrapper cert)
	{
		store.Remove(cert.Certificate);
	}
}
