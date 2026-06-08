using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002216 RID: 8726
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RelatedTasks : SPControl
	{
		// Token: 0x170065D9 RID: 26073
		// (get) Token: 0x060156C0 RID: 87744 RVA: 0x0083D040 File Offset: 0x0083B240
		// (set) Token: 0x060156C1 RID: 87745 RVA: 0x0083D07C File Offset: 0x0083B27C
		public string List
		{
			get
			{
				if (!this.m_bListSet)
				{
					SPList list = SPContext.Current.List;
					if (list != null)
					{
						this.m_strList = list.InternalName;
					}
					this.m_bListSet = true;
				}
				return this.m_strList;
			}
			set
			{
				this.m_bListSet = true;
				this.m_strList = value;
			}
		}

		// Token: 0x060156C2 RID: 87746 RVA: 0x0083D08C File Offset: 0x0083B28C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("RelatedTasks Control Render"))
			{
				if (this.Context != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					string text = base.PageUri.ToString();
					string text2 = null;
					if (contextWeb.PortalMember)
					{
						for (Control control = this.Parent; control != null; control = control.Parent)
						{
							if (control is HtmlForm)
							{
								text2 = control.ClientID;
								break;
							}
						}
					}
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ShowWebPart");
					if (value != null)
					{
						contextWeb.Request.SetVar(SPAlternateUrl.ContextUri.ToString(), "ShowWebPart", value);
					}
					SPStringCallback spstringCallback = new SPStringCallback();
					contextWeb.Request.RenderListRelatedTasks(text, this.List, text2, spstringCallback);
					output.Write(SPHttpUtility.NoEncode(spstringCallback.StringResult));
				}
			}
		}

		// Token: 0x0400DE28 RID: 56872
		private string m_strList;

		// Token: 0x0400DE29 RID: 56873
		private bool m_bListSet;
	}
}
