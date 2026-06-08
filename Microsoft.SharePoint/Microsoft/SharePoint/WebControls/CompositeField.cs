using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200229A RID: 8858
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CompositeField : FieldMetadata
	{
		// Token: 0x17006765 RID: 26469
		// (get) Token: 0x06015BFC RID: 89084 RVA: 0x008544B4 File Offset: 0x008526B4
		protected override string DefaultTemplateName
		{
			get
			{
				if (!SPKillSwitch.IsActivated(CompositeField.DipMinFieldKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
				{
					if (base.ControlMode == SPControlMode.Display)
					{
						return "DisplayCompositeField";
					}
					if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
					{
						return "MinimizeCompositeField";
					}
					return "CompositeField";
				}
				else
				{
					if (base.ControlMode == SPControlMode.Display)
					{
						return "DisplayCompositeField";
					}
					return "CompositeField";
				}
			}
		}

		// Token: 0x17006766 RID: 26470
		// (get) Token: 0x06015BFD RID: 89085 RVA: 0x0085451C File Offset: 0x0085271C
		// (set) Token: 0x06015BFE RID: 89086 RVA: 0x0085453B File Offset: 0x0085273B
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Field != null && !this.Field.Hidden && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0400E009 RID: 57353
		private static readonly Guid DipMinFieldKillSwitchId = new Guid("a43ca3db-4557-4a55-8f1b-8e0586892561");
	}
}
