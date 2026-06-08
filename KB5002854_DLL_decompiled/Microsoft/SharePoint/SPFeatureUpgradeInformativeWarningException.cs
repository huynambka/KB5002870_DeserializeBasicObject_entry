using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureUpgradeInformativeWarningException : SPException
{
	public SPFeatureUpgradeInformativeWarningException()
	{
	}

	public SPFeatureUpgradeInformativeWarningException(string message)
		: base(message)
	{
	}

	public SPFeatureUpgradeInformativeWarningException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPFeatureUpgradeInformativeWarningException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
