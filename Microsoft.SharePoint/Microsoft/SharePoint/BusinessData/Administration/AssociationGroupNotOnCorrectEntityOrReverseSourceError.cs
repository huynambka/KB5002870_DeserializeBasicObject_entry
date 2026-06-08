using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B3 RID: 13747
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AssociationGroupNotOnCorrectEntityOrReverseSourceError : AssociationGroupError
	{
		// Token: 0x0601FF65 RID: 130917 RVA: 0x00B13EA3 File Offset: 0x00B120A3
		internal AssociationGroupNotOnCorrectEntityOrReverseSourceError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
		}

		// Token: 0x0601FF66 RID: 130918 RVA: 0x00B13EAC File Offset: 0x00B120AC
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupNotOnCorrectEntityOrReverseSourceViolation"), new object[]
			{
				base.ContainingAssociationGroupName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}
	}
}
