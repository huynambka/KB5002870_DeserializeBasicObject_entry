using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SystemFilter : FilterBase
{
	protected SystemFilter(IFilterDescriptor fd)
		: base(fd)
	{
	}

	internal virtual void SetValue()
	{
	}
}
