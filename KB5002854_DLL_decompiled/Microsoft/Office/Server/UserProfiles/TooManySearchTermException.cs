using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TooManySearchTermException : UserProfileException
{
	public TooManySearchTermException()
	{
	}

	public TooManySearchTermException(string msg)
	{
	}

	public TooManySearchTermException(string msg, Exception e)
	{
	}

	protected TooManySearchTermException(SerializationInfo i, StreamingContext c)
	{
	}
}
