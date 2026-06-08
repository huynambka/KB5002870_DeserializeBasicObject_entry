namespace Microsoft.SharePoint.Utilities;

internal class AsyncSingletonWrapper<TObject> : AsyncSingleton<AsyncSingletonWrapper<TObject>> where TObject : new()
{
	private TObject m_object = new TObject();

	public new static TObject Singleton
	{
		get
		{
			if (AsyncSingleton<AsyncSingletonWrapper<TObject>>.Singleton == null)
			{
				return default(TObject);
			}
			return AsyncSingleton<AsyncSingletonWrapper<TObject>>.Singleton.m_object;
		}
	}
}
