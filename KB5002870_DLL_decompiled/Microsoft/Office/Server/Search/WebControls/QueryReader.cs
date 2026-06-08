namespace Microsoft.Office.Server.Search.WebControls;

internal abstract class QueryReader
{
	protected bool _Initialized;

	public QueryReader()
	{
	}

	protected virtual void EnsureInitialized()
	{
		if (!_Initialized)
		{
			_Initialized = true;
			Initialize();
		}
	}

	protected abstract void Initialize();
}
