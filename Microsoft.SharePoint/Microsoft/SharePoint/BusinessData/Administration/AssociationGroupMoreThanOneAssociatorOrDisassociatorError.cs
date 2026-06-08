using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B4 RID: 13748
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class AssociationGroupMoreThanOneAssociatorOrDisassociatorError : AssociationGroupError
	{
		// Token: 0x0601FF67 RID: 130919 RVA: 0x00B13F03 File Offset: 0x00B12103
		internal AssociationGroupMoreThanOneAssociatorOrDisassociatorError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
		}

		// Token: 0x0601FF68 RID: 130920 RVA: 0x00B13F0C File Offset: 0x00B1210C
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupMoreThanOneAssociatorOrDisassociator"), new object[]
			{
				base.ContainingAssociationGroupName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}
	}
}
