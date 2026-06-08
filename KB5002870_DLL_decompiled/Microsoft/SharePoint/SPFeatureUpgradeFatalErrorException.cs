using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureUpgradeFatalErrorException : SPException
{
	public SPFeatureUpgradeFatalErrorException()
	{
	}

	public SPFeatureUpgradeFatalErrorException(string message)
		: base(message)
	{
	}

	public SPFeatureUpgradeFatalErrorException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPFeatureUpgradeFatalErrorException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
