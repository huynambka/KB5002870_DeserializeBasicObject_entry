using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B5 RID: 13749
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AssociationGroupIdEnumeratorCountMismatchError : AssociationGroupError
	{
		// Token: 0x0601FF69 RID: 130921 RVA: 0x00B13F63 File Offset: 0x00B12163
		internal AssociationGroupIdEnumeratorCountMismatchError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
		}

		// Token: 0x0601FF6A RID: 130922 RVA: 0x00B13F6C File Offset: 0x00B1216C
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupIdEnumeratorCountMismatch"), new object[]
			{
				base.ContainingAssociationGroupName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}
	}
}
