using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003598 RID: 13720
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WhereaboutsPersonalSettingsFields : FormComponent
	{
		// Token: 0x1700A3CF RID: 41935
		// (get) Token: 0x0601FE61 RID: 130657 RVA: 0x00B0E3B9 File Offset: 0x00B0C5B9
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardWhereaboutsPersonalSettingsFields";
			}
		}

		// Token: 0x1700A3D0 RID: 41936
		// (get) Token: 0x0601FE62 RID: 130658 RVA: 0x00B0E3C0 File Offset: 0x00B0C5C0
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700A3D1 RID: 41937
		// (get) Token: 0x0601FE63 RID: 130659 RVA: 0x00B0E3C3 File Offset: 0x00B0C5C3
		// (set) Token: 0x0601FE64 RID: 130660 RVA: 0x00B0E3EA File Offset: 0x00B0C5EA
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
