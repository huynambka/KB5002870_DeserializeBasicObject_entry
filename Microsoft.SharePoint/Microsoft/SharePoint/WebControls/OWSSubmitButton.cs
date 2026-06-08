using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200223C RID: 8764
	[Obsolete("This class has been deprecated.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class OWSSubmitButton : OWSControl
	{
		// Token: 0x17006619 RID: 26137
		// (get) Token: 0x060157E4 RID: 88036 RVA: 0x00842254 File Offset: 0x00840454
		// (set) Token: 0x060157E5 RID: 88037 RVA: 0x0084225C File Offset: 0x0084045C
		public string DisplayName
		{
			get
			{
				return this.m_strDisplayName;
			}
			set
			{
				this.m_strDisplayName = value;
			}
		}

		// Token: 0x1700661A RID: 26138
		// (get) Token: 0x060157E6 RID: 88038 RVA: 0x00842265 File Offset: 0x00840465
		// (set) Token: 0x060157E7 RID: 88039 RVA: 0x0084226D File Offset: 0x0084046D
		public int TabIndex
		{
			get
			{
				return this.m_iTabIndex;
			}
			set
			{
				this.m_iTabIndex = value;
			}
		}

		// Token: 0x060157E8 RID: 88040 RVA: 0x00842278 File Offset: 0x00840478
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("OWSSubmitButton Control Render"))
			{
				output.WriteLine(string.Concat(new string[]
				{
					"<input type=\"Submit\" value=\"",
					SPHttpUtility.HtmlEncode(this.DisplayName),
					"\" id=\"",
					this.UniqueID,
					"\" tabindex=\"",
					this.TabIndex.ToString(),
					"\" onclick=\"",
					SPHttpUtility.NoEncode(base.ParentOWSForm.Name),
					".ValidateAndSubmit(true);\">"
				}));
			}
		}

		// Token: 0x0400DE7A RID: 56954
		private string m_strDisplayName = "";

		// Token: 0x0400DE7B RID: 56955
		private int m_iTabIndex;
	}
}
