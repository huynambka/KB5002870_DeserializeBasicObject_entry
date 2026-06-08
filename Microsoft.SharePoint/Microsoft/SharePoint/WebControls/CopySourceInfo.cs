using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D0 RID: 8912
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CopySourceInfo : FormComponent
	{
		// Token: 0x17006814 RID: 26644
		// (get) Token: 0x06015DCE RID: 89550 RVA: 0x008605F7 File Offset: 0x0085E7F7
		// (set) Token: 0x06015DCF RID: 89551 RVA: 0x00860629 File Offset: 0x0085E829
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.New && !base.ItemContext.InSavePostBack && CopySourceInfo.IsCopySourceValid(this.ListItem.CopySource) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006815 RID: 26645
		// (get) Token: 0x06015DD0 RID: 89552 RVA: 0x00860632 File Offset: 0x0085E832
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DD1 RID: 89553 RVA: 0x00860638 File Offset: 0x0085E838
		internal static bool IsCopySourceValid(string copySource)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(copySource))
			{
				flag = true;
			}
			else
			{
				try
				{
					new Uri(copySource);
				}
				catch (UriFormatException)
				{
					flag = true;
				}
				catch (ArgumentNullException)
				{
					flag = true;
				}
			}
			return !flag;
		}

		// Token: 0x17006816 RID: 26646
		// (get) Token: 0x06015DD2 RID: 89554 RVA: 0x00860688 File Offset: 0x0085E888
		protected override string DefaultTemplateName
		{
			get
			{
				return "CopySourceInfo";
			}
		}
	}
}
