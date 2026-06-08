using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.WebServices;

public class ChameleonDependencyResolver
{
	private static IElevatedExecutor<object> iElevatedExecutor;

	private static ISearchServiceApplication iSearchServerApplicationInstance;

	public static IElevatedExecutor<object> IElevatedExecutor
	{
		get
		{
			if (iElevatedExecutor == null)
			{
				iElevatedExecutor = new ElevatedExecutor<object>();
			}
			return iElevatedExecutor;
		}
		set
		{
			iElevatedExecutor = value;
		}
	}

	public static ISearchServiceApplication ISearchServerApplicationInstance
	{
		get
		{
			if (iSearchServerApplicationInstance != null)
			{
				return iSearchServerApplicationInstance;
			}
			return (ISearchServiceApplication)(object)SearchServiceApplication.GetApplicationByName("Search");
		}
		set
		{
			iSearchServerApplicationInstance = value;
		}
	}
}
