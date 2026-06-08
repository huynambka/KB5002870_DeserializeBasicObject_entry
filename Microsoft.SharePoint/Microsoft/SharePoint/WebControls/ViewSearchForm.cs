using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002237 RID: 8759
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ViewSearchForm : SPControl, IAttributeAccessor
	{
		// Token: 0x060157BB RID: 87995 RVA: 0x00841748 File Offset: 0x0083F948
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ViewSearchForm Control Render"))
			{
				if (this.Context != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					SPRequest request = contextWeb.Request;
					if (this.FShowSearchForm(this.Context, contextWeb, this.View))
					{
						bool flag = false;
						if (this.Action != null)
						{
							Control control = this.Parent;
							while (control != null && !(control is HtmlForm))
							{
								control = control.Parent;
							}
							flag = control == null;
						}
						string text = request.RenderSearchForm(base.PageUri.ToString(), this.Prompt, this.Go, this.Action, this.View, flag);
						output.Write(text);
					}
				}
			}
		}

		// Token: 0x1700660E RID: 26126
		// (get) Token: 0x060157BC RID: 87996 RVA: 0x00841818 File Offset: 0x0083FA18
		// (set) Token: 0x060157BD RID: 87997 RVA: 0x00841820 File Offset: 0x0083FA20
		public string Prompt
		{
			get
			{
				return this.m_strPrompt;
			}
			set
			{
				this.m_strPrompt = value;
			}
		}

		// Token: 0x1700660F RID: 26127
		// (get) Token: 0x060157BE RID: 87998 RVA: 0x00841829 File Offset: 0x0083FA29
		// (set) Token: 0x060157BF RID: 87999 RVA: 0x00841831 File Offset: 0x0083FA31
		public string Go
		{
			get
			{
				return this.m_strGo;
			}
			set
			{
				this.m_strGo = value;
			}
		}

		// Token: 0x17006610 RID: 26128
		// (get) Token: 0x060157C0 RID: 88000 RVA: 0x0084183A File Offset: 0x0083FA3A
		// (set) Token: 0x060157C1 RID: 88001 RVA: 0x00841842 File Offset: 0x0083FA42
		public string View
		{
			get
			{
				return this.m_strView;
			}
			set
			{
				this.m_strView = value;
			}
		}

		// Token: 0x17006611 RID: 26129
		// (get) Token: 0x060157C2 RID: 88002 RVA: 0x0084184B File Offset: 0x0083FA4B
		// (set) Token: 0x060157C3 RID: 88003 RVA: 0x00841853 File Offset: 0x0083FA53
		public string Action
		{
			get
			{
				return this.m_strAction;
			}
			set
			{
				this.m_strAction = value;
			}
		}

		// Token: 0x060157C4 RID: 88004 RVA: 0x0084185C File Offset: 0x0083FA5C
		public bool FShowSearchForm(HttpContext context, SPWeb web, string viewGuid)
		{
			return true;
		}

		// Token: 0x060157C5 RID: 88005 RVA: 0x0084185F File Offset: 0x0083FA5F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetAttribute(string key)
		{
			return null;
		}

		// Token: 0x060157C6 RID: 88006 RVA: 0x00841862 File Offset: 0x0083FA62
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void SetAttribute(string key, string value)
		{
		}

		// Token: 0x0400DE6B RID: 56939
		private string m_strPrompt;

		// Token: 0x0400DE6C RID: 56940
		private string m_strGo;

		// Token: 0x0400DE6D RID: 56941
		private string m_strView;

		// Token: 0x0400DE6E RID: 56942
		private string m_strAction;
	}
}
