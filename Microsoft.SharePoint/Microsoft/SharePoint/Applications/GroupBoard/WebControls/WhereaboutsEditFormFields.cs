using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003597 RID: 13719
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WhereaboutsEditFormFields : FormComponent
	{
		// Token: 0x1700A3CC RID: 41932
		// (get) Token: 0x0601FE5C RID: 130652 RVA: 0x00B0E377 File Offset: 0x00B0C577
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardWhereaboutsEditFormFields";
			}
		}

		// Token: 0x1700A3CD RID: 41933
		// (get) Token: 0x0601FE5D RID: 130653 RVA: 0x00B0E37E File Offset: 0x00B0C57E
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700A3CE RID: 41934
		// (get) Token: 0x0601FE5E RID: 130654 RVA: 0x00B0E381 File Offset: 0x00B0C581
		// (set) Token: 0x0601FE5F RID: 130655 RVA: 0x00B0E3A8 File Offset: 0x00B0C5A8
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "PersonalSetting", "1", StringComparison.OrdinalIgnoreCase) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}
	}
}
