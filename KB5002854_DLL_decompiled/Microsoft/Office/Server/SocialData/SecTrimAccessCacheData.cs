using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SecTrimAccessCacheData
{
	[Flags]
	internal enum AccessAuthorityType
	{
		External = 2,
		SecTrimProvider = 1,
		UnInitialized = 0
	}

	[Flags]
	internal enum AccessStateType
	{
		Access = 1,
		Indeterminate = 4,
		NoAccess = 2,
		UnInitialized = 0
	}

	[Flags]
	internal enum AccessTTLType
	{
		Long = 4,
		Medium = 2,
		Short = 1,
		UnInitialized = 0
	}

	internal AccessAuthorityType AccessAuthority
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal AccessStateType AccessState
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal AccessTTLType AccessTTL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int BackoffCnt
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime LastUpdateTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string Url
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int intAccessState
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int intAccessTTL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int intAuthority
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SecTrimAccessCacheData()
	{
	}

	internal SecTrimAccessCacheData(SecTrimAccessCacheData secTrimSecTrimAccessCacheData)
	{
	}
}
