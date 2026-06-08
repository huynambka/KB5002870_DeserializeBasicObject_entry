using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F84 RID: 3972
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SimpleQueryControl : PickerQueryControlBase
	{
		// Token: 0x17003174 RID: 12660
		// (get) Token: 0x0600A1E9 RID: 41449 RVA: 0x00417D68 File Offset: 0x00415F68
		public ArrayList SearchColumnNames
		{
			get
			{
				if ((ArrayList)this.ViewState["SEARCHCOLUMNNAMES"] == null)
				{
					this.ViewState["SEARCHCOLUMNNAMES"] = new ArrayList();
				}
				return (ArrayList)this.ViewState["SEARCHCOLUMNNAMES"];
			}
		}

		// Token: 0x0600A1EA RID: 41450 RVA: 0x00417DB8 File Offset: 0x00415FB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.EnsureColumnList();
		}

		// Token: 0x0600A1EB RID: 41451 RVA: 0x00417DC8 File Offset: 0x00415FC8
		protected void EnsureColumnList()
		{
			base.ColumnList.Items.Clear();
			foreach (object obj in this.SearchColumnNames)
			{
				string text = (string)obj;
				base.ColumnList.Items.Add(new ListItem(text));
			}
		}

		// Token: 0x04005D17 RID: 23831
		private const string strSearchColumnNames = "SEARCHCOLUMNNAMES";
	}
}
