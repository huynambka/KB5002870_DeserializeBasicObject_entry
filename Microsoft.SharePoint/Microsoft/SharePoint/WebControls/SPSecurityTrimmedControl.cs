using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200227C RID: 8828
	[Designer(typeof(SPControlDesigner))]
	[ParseChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPSecurityTrimmedControl : WebControl, IDesignerEventAccessor
	{
		// Token: 0x06015AA9 RID: 88745 RVA: 0x0084F058 File Offset: 0x0084D258
		public SPSecurityTrimmedControl()
		{
		}

		// Token: 0x06015AAA RID: 88746 RVA: 0x0084F060 File Offset: 0x0084D260
		internal SPSecurityTrimmedControl(HtmlTextWriterTag tag)
			: base(tag)
		{
		}

		// Token: 0x170066F8 RID: 26360
		// (get) Token: 0x06015AAB RID: 88747 RVA: 0x0084F069 File Offset: 0x0084D269
		// (set) Token: 0x06015AAC RID: 88748 RVA: 0x0084F071 File Offset: 0x0084D271
		public override string AccessKey
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.AccessKey;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				if (value != null && value.Length > 1 && value.StartsWith("<%$Resources:"))
				{
					this.ViewState["AccessKey"] = value;
					return;
				}
				base.AccessKey = value;
			}
		}

		// Token: 0x170066F9 RID: 26361
		// (get) Token: 0x06015AAD RID: 88749 RVA: 0x0084F0A5 File Offset: 0x0084D2A5
		// (set) Token: 0x06015AAE RID: 88750 RVA: 0x0084F0B4 File Offset: 0x0084D2B4
		[DefaultValue("SPBasePermissions.EmptyMask")]
		[Category("Important")]
		public SPBasePermissions Permissions
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissions(this.ViewState, SPBasePermissions.EmptyMask);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissions(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x170066FA RID: 26362
		// (get) Token: 0x06015AAF RID: 88751 RVA: 0x0084F0C9 File Offset: 0x0084D2C9
		// (set) Token: 0x06015AB0 RID: 88752 RVA: 0x0084F0D7 File Offset: 0x0084D2D7
		[DefaultValue("PermissionMode.All")]
		[Category("Behavior")]
		public PermissionMode PermissionMode
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissionMode(this.ViewState, PermissionMode.All);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissionMode(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x06015AB1 RID: 88753 RVA: 0x0084F0EC File Offset: 0x0084D2EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x06015AB2 RID: 88754 RVA: 0x0084F0F5 File Offset: 0x0084D2F5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.EnsureChildControls();
			this.OnPreRender(e);
		}

		// Token: 0x170066FB RID: 26363
		// (get) Token: 0x06015AB3 RID: 88755 RVA: 0x0084F104 File Offset: 0x0084D304
		// (set) Token: 0x06015AB4 RID: 88756 RVA: 0x0084F116 File Offset: 0x0084D316
		[DefaultValue("")]
		[Category("Behavior")]
		public string PermissionsString
		{
			get
			{
				return this.Permissions.ToString();
			}
			set
			{
				this.Permissions = SPUtility.ParsePermissions(value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x170066FC RID: 26364
		// (get) Token: 0x06015AB5 RID: 88757 RVA: 0x0084F12B File Offset: 0x0084D32B
		// (set) Token: 0x06015AB6 RID: 88758 RVA: 0x0084F139 File Offset: 0x0084D339
		[Category("Behavior")]
		[DefaultValue("PermissionContext.CurrentSite")]
		public PermissionContext PermissionContext
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissionContext(this.ViewState, PermissionContext.CurrentSite);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissionContext(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x170066FD RID: 26365
		// (get) Token: 0x06015AB7 RID: 88759 RVA: 0x0084F14E File Offset: 0x0084D34E
		// (set) Token: 0x06015AB8 RID: 88760 RVA: 0x0084F160 File Offset: 0x0084D360
		[Category("Behavior")]
		[DefaultValue("PageModes.All")]
		public PageModes PageModes
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPageModes(this.ViewState, PageModes.All);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPageModes(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x170066FE RID: 26366
		// (get) Token: 0x06015AB9 RID: 88761 RVA: 0x0084F175 File Offset: 0x0084D375
		// (set) Token: 0x06015ABA RID: 88762 RVA: 0x0084F187 File Offset: 0x0084D387
		[DefaultValue("AuthenticationRestrictions.AllUsers")]
		[Category("Important")]
		public AuthenticationRestrictions AuthenticationRestrictions
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetAuthenticationRestrictions(this.ViewState, AuthenticationRestrictions.AllUsers);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetAuthenticationRestrictions(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x170066FF RID: 26367
		// (get) Token: 0x06015ABB RID: 88763 RVA: 0x0084F19C File Offset: 0x0084D39C
		// (set) Token: 0x06015ABC RID: 88764 RVA: 0x0084F1AA File Offset: 0x0084D3AA
		[Category("Behavior")]
		[DefaultValue(null)]
		public string RequiredFeatures
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetRequiredFeatures(this.ViewState, null);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetRequiredFeatures(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x17006700 RID: 26368
		// (get) Token: 0x06015ABD RID: 88765 RVA: 0x0084F1BF File Offset: 0x0084D3BF
		// (set) Token: 0x06015ABE RID: 88766 RVA: 0x0084F1D1 File Offset: 0x0084D3D1
		[DefaultValue(null)]
		[Category("Behavior")]
		public string QueryStringParametersToInclude
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetQueryStringParametersToInclude(this.ViewState, string.Empty);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetQueryStringParametersToInclude(this.ViewState, value);
				this.m_shouldRenderInitialized = false;
			}
		}

		// Token: 0x17006701 RID: 26369
		// (get) Token: 0x06015ABF RID: 88767 RVA: 0x0084F1E6 File Offset: 0x0084D3E6
		// (set) Token: 0x06015AC0 RID: 88768 RVA: 0x0084F1EE File Offset: 0x0084D3EE
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool EmitDiv { get; set; }

		// Token: 0x17006702 RID: 26370
		// (get) Token: 0x06015AC1 RID: 88769 RVA: 0x0084F1F7 File Offset: 0x0084D3F7
		// (set) Token: 0x06015AC2 RID: 88770 RVA: 0x0084F1FF File Offset: 0x0084D3FF
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool HideFromSearchCrawler { get; set; }

		// Token: 0x17006703 RID: 26371
		// (get) Token: 0x06015AC3 RID: 88771 RVA: 0x0084F208 File Offset: 0x0084D408
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (this.EmitDiv)
				{
					return HtmlTextWriterTag.Div;
				}
				return base.TagKey;
			}
		}

		// Token: 0x17006704 RID: 26372
		// (get) Token: 0x06015AC4 RID: 88772 RVA: 0x0084F21B File Offset: 0x0084D41B
		// (set) Token: 0x06015AC5 RID: 88773 RVA: 0x0084F223 File Offset: 0x0084D423
		[DefaultValue(null)]
		[Category("Behavior")]
		public virtual SPContext RenderContext
		{
			get
			{
				return this.m_renderContext;
			}
			set
			{
				this.m_renderContext = value;
			}
		}

		// Token: 0x17006705 RID: 26373
		// (get) Token: 0x06015AC6 RID: 88774 RVA: 0x0084F22C File Offset: 0x0084D42C
		internal bool ShouldRender
		{
			get
			{
				if (!this.m_shouldRenderInitialized)
				{
					this.m_shouldRenderInitialized = true;
					this.m_shouldRender = base.DesignMode || RightsSensitiveVisibilityHelper.ShouldBeVisible(this.PermissionContext, this.Permissions, this.PermissionMode, this.PageModes, this.AuthenticationRestrictions, this.RenderContext, null);
					if (this.HideFromSearchCrawler)
					{
						this.m_shouldRender = this.m_shouldRender && !SPUtility.IsSearchCrawlerRequest(this.Page.Request);
					}
				}
				return this.m_shouldRender;
			}
		}

		// Token: 0x17006706 RID: 26374
		// (get) Token: 0x06015AC7 RID: 88775 RVA: 0x0084F2B5 File Offset: 0x0084D4B5
		// (set) Token: 0x06015AC8 RID: 88776 RVA: 0x0084F2CA File Offset: 0x0084D4CA
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Visible && this.ShouldRender;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015AC9 RID: 88777 RVA: 0x0084F2D3 File Offset: 0x0084D4D3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.ShouldRender)
			{
				base.Render(output);
			}
		}

		// Token: 0x0400DFA8 RID: 57256
		private SPContext m_renderContext;

		// Token: 0x0400DFA9 RID: 57257
		private bool m_shouldRenderInitialized;

		// Token: 0x0400DFAA RID: 57258
		private bool m_shouldRender;
	}
}
