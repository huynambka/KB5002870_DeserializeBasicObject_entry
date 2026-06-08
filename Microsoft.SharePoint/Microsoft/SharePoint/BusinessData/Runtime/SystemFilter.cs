using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E9 RID: 14057
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SystemFilter : FilterBase
	{
		// Token: 0x06020835 RID: 133173 RVA: 0x00B42C34 File Offset: 0x00B40E34
		protected SystemFilter(IFilterDescriptor fd)
			: base(fd)
		{
		}

		// Token: 0x06020836 RID: 133174 RVA: 0x00B42C3D File Offset: 0x00B40E3D
		internal virtual void SetValue()
		{
		}
	}
}
