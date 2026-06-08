using System.Threading;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal static class NickNamesSearcherFactory
{
	private static NickNamesSearcher _singletonNickNamesSearcher;

	private static object lockObject;

	private static object LockObject
	{
		get
		{
			if (lockObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockObject, value, null);
			}
			return lockObject;
		}
	}

	public static INickNamesSearcher GetSearcher()
	{
		if (_singletonNickNamesSearcher == null)
		{
			lock (LockObject)
			{
				if (_singletonNickNamesSearcher == null)
				{
					_singletonNickNamesSearcher = new NickNamesSearcher();
				}
			}
		}
		return _singletonNickNamesSearcher;
	}
}
