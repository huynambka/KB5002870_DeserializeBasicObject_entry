using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B6 RID: 13750
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class AssociationGroupInvalidReverseError : AssociationGroupError
	{
		// Token: 0x0601FF6B RID: 130923 RVA: 0x00B13FC3 File Offset: 0x00B121C3
		internal AssociationGroupInvalidReverseError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
		}

		// Token: 0x0601FF6C RID: 130924 RVA: 0x00B13FCC File Offset: 0x00B121CC
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupInvalidReverse"), new object[]
			{
				base.ContainingAssociationGroupName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}
	}
}
