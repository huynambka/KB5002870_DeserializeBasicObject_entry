using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUpgradeException : Exception
{
	public SPUpgradeException()
	{
	}

	public SPUpgradeException(string msg)
		: base(msg)
	{
	}

	public SPUpgradeException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPUpgradeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
