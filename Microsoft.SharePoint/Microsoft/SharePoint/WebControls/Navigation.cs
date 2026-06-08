using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002234 RID: 8756
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class Navigation : SPControl
	{
		// Token: 0x1700660B RID: 26123
		// (get) Token: 0x060157AE RID: 87982 RVA: 0x00840F24 File Offset: 0x0083F124
		// (set) Token: 0x060157AF RID: 87983 RVA: 0x00840F2C File Offset: 0x0083F12C
		public int LinkBarId
		{
			get
			{
				return this.m_iLinkBarId;
			}
			set
			{
				this.m_iLinkBarId = value;
			}
		}

		// Token: 0x060157B0 RID: 87984 RVA: 0x00840F38 File Offset: 0x0083F138
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("Navigation Control Render"))
			{
				if (this.Context != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					SPRequest request = contextWeb.Request;
					SPStringCallback spstringCallback = new SPStringCallback();
					request.RenderNavigationBar(contextWeb.Url, this.LinkBarId, spstringCallback);
					if (spstringCallback.StringResult.Length > 0)
					{
						output.Write(spstringCallback.StringResult);
					}
				}
			}
		}

		// Token: 0x0400DE68 RID: 56936
		private int m_iLinkBarId;
	}
}
