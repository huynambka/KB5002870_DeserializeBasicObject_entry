using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003589 RID: 13705
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyTimeCardControl : WebControl
	{
		// Token: 0x1700A39A RID: 41882
		// (get) Token: 0x0601FDCB RID: 130507 RVA: 0x00B0B819 File Offset: 0x00B09A19
		// (set) Token: 0x0601FDCC RID: 130508 RVA: 0x00B0B84D File Offset: 0x00B09A4D
		internal TimeCardContext TCContext
		{
			get
			{
				if (this.m_context == null)
				{
					this.m_context = new TimeCardContext(SPAlternateUrl.ContextUri.AbsolutePath, HttpContext.Current.Request.QueryString);
				}
				return this.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x1700A39B RID: 41883
		// (get) Token: 0x0601FDCD RID: 130509 RVA: 0x00B0B856 File Offset: 0x00B09A56
		public bool IsDataSheetView
		{
			get
			{
				return this.TCContext.IsDataSheetView;
			}
		}

		// Token: 0x1700A39C RID: 41884
		// (get) Token: 0x0601FDCE RID: 130510 RVA: 0x00B0B863 File Offset: 0x00B09A63
		// (set) Token: 0x0601FDCF RID: 130511 RVA: 0x00B0B86B File Offset: 0x00B09A6B
		public string TemplateName
		{
			get
			{
				return this.m_templateName;
			}
			set
			{
				this.m_templateName = value;
			}
		}

		// Token: 0x1700A39D RID: 41885
		// (get) Token: 0x0601FDD0 RID: 130512 RVA: 0x00B0B874 File Offset: 0x00B09A74
		// (set) Token: 0x0601FDD1 RID: 130513 RVA: 0x00B0B895 File Offset: 0x00B09A95
		public ITemplate Template
		{
			get
			{
				if (this.m_Template == null)
				{
					this.m_Template = SPControlTemplateManager.GetTemplateByName(this.TemplateName);
				}
				return this.m_Template;
			}
			set
			{
				this.m_Template = value;
			}
		}

		// Token: 0x1700A39E RID: 41886
		// (get) Token: 0x0601FDD2 RID: 130514 RVA: 0x00B0B89E File Offset: 0x00B09A9E
		// (set) Token: 0x0601FDD3 RID: 130515 RVA: 0x00B0B8B9 File Offset: 0x00B09AB9
		public TemplateContainer TemplateContainer
		{
			get
			{
				if (this.m_templateContainer == null)
				{
					this.m_templateContainer = new TemplateContainer();
				}
				return this.m_templateContainer;
			}
			set
			{
				this.m_templateContainer = value;
			}
		}

		// Token: 0x0601FDD4 RID: 130516 RVA: 0x00B0B8C2 File Offset: 0x00B09AC2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x0601FDD5 RID: 130517 RVA: 0x00B0B8D1 File Offset: 0x00B09AD1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (!this.IsDataSheetView)
			{
				this.Template.InstantiateIn(this.TemplateContainer);
				this.Controls.Add(this.TemplateContainer);
			}
		}

		// Token: 0x0601FDD6 RID: 130518 RVA: 0x00B0B900 File Offset: 0x00B09B00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.IsDataSheetView)
			{
				return;
			}
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, "__GbwTimeCardControl__" + this.ClientID))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "__GbwTimeCardControl__" + this.ClientID, "_spBodyOnLoadFunctionNames.push(\"InitTimeCard\");");
			}
		}

		// Token: 0x04019FD1 RID: 106449
		private TimeCardContext m_context;

		// Token: 0x04019FD2 RID: 106450
		private string m_templateName = "GroupBoardMyTimeCardTemplate";

		// Token: 0x04019FD3 RID: 106451
		private ITemplate m_Template;

		// Token: 0x04019FD4 RID: 106452
		private TemplateContainer m_templateContainer;
	}
}
