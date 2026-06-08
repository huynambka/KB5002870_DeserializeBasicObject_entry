using System;
using System.Web;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedContext
{
	internal string AuthenticatedUserAccountName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext CurrentOrThrow
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Uri MySiteHostUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPServiceContext ServiceContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext GetContext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext SetContext(HttpContext caller)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext SetContext(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext SetContext(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext SetContext(UserProfile profile, SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedContext SetContext(UserProfile userProfile, HttpContext caller, SPServiceContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedContext(UserProfile userProfile = null, HttpContext caller = null, SPServiceContext serviceContext = null)
	{
	}
}
