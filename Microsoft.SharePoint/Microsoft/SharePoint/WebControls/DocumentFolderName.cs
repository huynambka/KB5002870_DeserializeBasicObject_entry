using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002254 RID: 8788
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DocumentFolderName : FormComponent
	{
		// Token: 0x1700662F RID: 26159
		// (get) Token: 0x0601584D RID: 88141 RVA: 0x008437C8 File Offset: 0x008419C8
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006630 RID: 26160
		// (get) Token: 0x0601584E RID: 88142 RVA: 0x008437CC File Offset: 0x008419CC
		// (set) Token: 0x0601584F RID: 88143 RVA: 0x008437F5 File Offset: 0x008419F5
		public bool AppendSeparatorArrow
		{
			get
			{
				object obj = this.ViewState["AppendSeparatorArrow"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AppendSeparatorArrow"] = value;
			}
		}

		// Token: 0x06015850 RID: 88144 RVA: 0x0084380D File Offset: 0x00841A0D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.AppendSeparatorArrow)
			{
				this.m_separatorArrow = new ClusteredDirectionalSeparatorArrow();
				this.Controls.Add(this.m_separatorArrow);
			}
		}

		// Token: 0x06015851 RID: 88145 RVA: 0x00843840 File Offset: 0x00841A40
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("DocumentFolderName Control Render"))
			{
				this.EnsureChildControls();
				if (this.ListItem != null)
				{
					SPFile file = this.ListItem.File;
					output.Write("<a href='");
					SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(file.ParentFolder.ServerRelativePath), false), output);
					output.Write("'>");
					if (string.Compare(SPResourcePath.GetDecodedUrlOrDefault(file.ParentFolder.ServerRelativePath), this.ListItem.ParentList.RootFolderUrl, StringComparison.OrdinalIgnoreCase) == 0)
					{
						SPHttpUtility.HtmlEncode(this.ListItem.ParentList.Title, output);
					}
					else
					{
						SPHttpUtility.HtmlEncode(file.ParentFolder.Name, output);
					}
					output.Write("</a>");
					if (this.m_separatorArrow != null)
					{
						this.m_separatorArrow.RenderControl(output);
					}
				}
			}
		}

		// Token: 0x0400DEA1 RID: 56993
		private ClusteredDirectionalSeparatorArrow m_separatorArrow;
	}
}
