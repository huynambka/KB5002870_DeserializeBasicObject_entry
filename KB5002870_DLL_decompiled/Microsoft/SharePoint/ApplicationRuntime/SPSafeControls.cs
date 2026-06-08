using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSafeControls
{
	private SPSafeControls()
	{
	}

	public static bool IsSafeControl(Type type, SPWeb web)
	{
		if (null == type)
		{
			throw SPUtility.GetStandardArgumentException("type");
		}
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentException("web");
		}
		SafeControls safeControls = web.SafeControls;
		string unsafeErrorMessage;
		return safeControls.IsSafeControl(web.IsAppWeb, type, out unsafeErrorMessage);
	}
}
