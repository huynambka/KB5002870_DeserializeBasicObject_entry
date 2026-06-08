using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B2 RID: 13746
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class AssociationGroupSourceMismatchError : AssociationGroupError
	{
		// Token: 0x0601FF63 RID: 130915 RVA: 0x00B13E42 File Offset: 0x00B12042
		internal AssociationGroupSourceMismatchError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
		}

		// Token: 0x0601FF64 RID: 130916 RVA: 0x00B13E4C File Offset: 0x00B1204C
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupSourceMismatch"), new object[]
			{
				base.ContainingAssociationGroupName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}
	}
}
