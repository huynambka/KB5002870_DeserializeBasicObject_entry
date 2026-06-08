using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.UserProfiles;

internal class SPS2SAppContext
{
	internal class RecursiveSetting : IDisposable
	{
		public RecursiveSetting(Microsoft.Office.Server.UserProfiles.SPS2SAppContext context, bool newValue = true)
		{
		}

		public void Dispose()
		{
		}
	}

	internal class SPS2SAppContextStatistics
	{
		public int NumberOfClientsCreated;

		public int NumberOfQueries;

		public int NumberOfRemoteFarms;

		public void IncrementQueryCount(Uri farmUrl)
		{
		}

		public void IncrementClientCount()
		{
		}

		public void LogAndReset()
		{
		}
	}

	public const string InternalApplicationId_Name = "microsoft.sharepoint";

	public const string InternalApplicationId_Pid = "00000003-0000-0ff1-ce00-000000000000";

	public bool AllowRecursive
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		protected set
		{
		}
	}

	public static Microsoft.Office.Server.UserProfiles.SPS2SAppContext Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static Microsoft.Office.Server.UserProfiles.SPS2SAppContext CurrentOrThrow
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static bool HasFullControl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static string InternalApplicationId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static bool IsOAuthRequest
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPS2SAppContextStatistics Statistics
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static SPAppPrincipal GetAppPrincipal(SPWeb hostWeb)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static SPAppPrincipal GetAppPrincipal(SPWeb hostWeb, string appIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal ClientContext GetClientContext(Uri url, bool appOnly)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal ClientContext GetClientContext(Uri url, bool appOnly, SPServiceContext serviceContext, SPUserToken userToken)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public RecursiveSetting AllowRecursionScope(bool allow = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPS2SAppContext()
	{
	}

	public static Microsoft.Office.Server.UserProfiles.SPS2SAppContext GetContext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
