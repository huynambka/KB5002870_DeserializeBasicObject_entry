using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureDependencyNotActivatedException : SPException
{
	public SPFeatureDependencyNotActivatedException()
	{
	}

	public SPFeatureDependencyNotActivatedException(string message)
		: base(message)
	{
	}

	public SPFeatureDependencyNotActivatedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPFeatureDependencyNotActivatedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
