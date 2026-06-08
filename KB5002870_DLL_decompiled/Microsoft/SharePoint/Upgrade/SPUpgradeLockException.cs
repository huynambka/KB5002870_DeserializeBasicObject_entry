using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUpgradeLockException : SPUpgradeException
{
	public SPUpgradeLockException()
	{
	}

	public SPUpgradeLockException(string msg)
		: base(msg)
	{
	}

	public SPUpgradeLockException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPUpgradeLockException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
