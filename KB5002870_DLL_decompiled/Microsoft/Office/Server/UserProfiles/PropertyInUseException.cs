using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PropertyInUseException : UserProfileException
{
	public string ExtraInfo
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PropertyInUseException(string msg)
	{
	}

	public PropertyInUseException(string msg, Exception e)
	{
	}

	public PropertyInUseException(string msg, string ExtraInfo)
	{
	}
}
