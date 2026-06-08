using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ChangeTokenTooEarlyException : UserProfileException
{
	internal long FirstValidChangeNumber
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ChangeTokenTooEarlyException()
	{
	}

	public ChangeTokenTooEarlyException(string msg)
	{
	}

	public ChangeTokenTooEarlyException(long firstValidChangeNumber, string msg)
	{
	}

	public ChangeTokenTooEarlyException(long firstValidChangeNumber, string msg, Exception e)
	{
	}

	protected ChangeTokenTooEarlyException(SerializationInfo i, StreamingContext c)
	{
	}
}
