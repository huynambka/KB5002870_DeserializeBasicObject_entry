using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal class X509KeyStoreFactory : IKeyStoreFactory
{
	private const StoreName storeName = StoreName.My;

	private readonly StoreLocation storeLocation = StoreLocation.CurrentUser;

	public X509KeyStoreFactory(StoreLocation storeLocation)
	{
		this.storeLocation = storeLocation;
	}

	public IKeyStoreWrapper Create()
	{
		X509Store store = new X509Store(StoreName.My, storeLocation);
		return new X509StoreWrapper(store);
	}
}
