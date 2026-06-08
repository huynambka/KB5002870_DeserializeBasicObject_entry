using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUpgradeCompatibilityException : SPUpgradeException
{
	public SPUpgradeCompatibilityException()
	{
	}

	public SPUpgradeCompatibilityException(string msg)
		: base(msg)
	{
	}

	public SPUpgradeCompatibilityException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPUpgradeCompatibilityException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
