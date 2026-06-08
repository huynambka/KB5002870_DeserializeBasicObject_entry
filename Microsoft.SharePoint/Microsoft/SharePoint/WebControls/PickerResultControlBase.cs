using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F87 RID: 3975
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PickerResultControlBase : UserControl, INamingContainer
	{
		// Token: 0x1700317B RID: 12667
		// (get) Token: 0x0600A217 RID: 41495 RVA: 0x0041973A File Offset: 0x0041793A
		// (set) Token: 0x0600A218 RID: 41496 RVA: 0x00419742 File Offset: 0x00417942
		public PickerDialog PickerDialog
		{
			get
			{
				return this.DialogControl;
			}
			set
			{
				this.DialogControl = value;
			}
		}

		// Token: 0x1700317C RID: 12668
		// (get) Token: 0x0600A219 RID: 41497 RVA: 0x0041974B File Offset: 0x0041794B
		// (set) Token: 0x0600A21A RID: 41498 RVA: 0x0041977A File Offset: 0x0041797A
		public int PageSize
		{
			get
			{
				if (this.ViewState["PAGESIZE"] == null)
				{
					return 200;
				}
				return (int)this.ViewState["PAGESIZE"];
			}
			set
			{
				this.ViewState["PAGESIZE"] = value;
			}
		}

		// Token: 0x1700317D RID: 12669
		// (get) Token: 0x0600A21B RID: 41499 RVA: 0x00419792 File Offset: 0x00417992
		// (set) Token: 0x0600A21C RID: 41500 RVA: 0x004197B3 File Offset: 0x004179B3
		public int CurrentPageIndex
		{
			get
			{
				return Convert.ToInt32((string)this.ViewState["CurrentPage"], CultureInfo.InvariantCulture);
			}
			set
			{
				this.ViewState["CurrentPage"] = value.ToString(CultureInfo.InvariantCulture);
				if (this.CurrentPageIndex < 1)
				{
					this.ViewState["CurrentPage"] = 1;
				}
			}
		}

		// Token: 0x0600A21E RID: 41502 RVA: 0x004197F8 File Offset: 0x004179F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CurrentPageIndex = 1;
		}

		// Token: 0x0600A21F RID: 41503 RVA: 0x00419808 File Offset: 0x00417A08
		protected virtual void RenderRowColumn(DataRow row, int iColumn, Control parent)
		{
		}

		// Token: 0x0600A220 RID: 41504 RVA: 0x0041980A File Offset: 0x00417A0A
		public virtual string GenerateResults()
		{
			return string.Empty;
		}

		// Token: 0x04005D22 RID: 23842
		private const string strPageSize = "PAGESIZE";

		// Token: 0x04005D23 RID: 23843
		private PickerDialog DialogControl;
	}
}
