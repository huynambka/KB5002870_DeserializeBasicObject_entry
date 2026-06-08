using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSecurityTrimmedControl : WebControl, IDesignerEventAccessor
{
	private SPContext m_renderContext;

	private bool m_shouldRenderInitialized;

	private bool m_shouldRender;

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
				ViewState["AccessKey"] = value;
			}
			else
			{
				base.AccessKey = value;
			}
		}
	}

	[Category("Important")]
	[DefaultValue("SPBasePermissions.EmptyMask")]
	public SPBasePermissions Permissions
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPermissions(ViewState, SPBasePermissions.EmptyMask);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPermissions(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue("PermissionMode.All")]
	public PermissionMode PermissionMode
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPermissionMode(ViewState, PermissionMode.All);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPermissionMode(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public string PermissionsString
	{
		get
		{
			return Permissions.ToString();
		}
		set
		{
			Permissions = SPUtility.ParsePermissions(value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue("PermissionContext.CurrentSite")]
	public PermissionContext PermissionContext
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPermissionContext(ViewState, PermissionContext.CurrentSite);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPermissionContext(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue("PageModes.All")]
	public PageModes PageModes
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPageModes(ViewState, PageModes.All);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPageModes(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Important")]
	[DefaultValue("AuthenticationRestrictions.AllUsers")]
	public AuthenticationRestrictions AuthenticationRestrictions
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetAuthenticationRestrictions(ViewState, AuthenticationRestrictions.AllUsers);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetAuthenticationRestrictions(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public string RequiredFeatures
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetRequiredFeatures(ViewState, null);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetRequiredFeatures(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public string QueryStringParametersToInclude
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetQueryStringParametersToInclude(ViewState, string.Empty);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetQueryStringParametersToInclude(ViewState, value);
			m_shouldRenderInitialized = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool EmitDiv { get; set; }

	[Category("Behavior")]
	[DefaultValue(false)]
	public bool HideFromSearchCrawler { get; set; }

	protected override HtmlTextWriterTag TagKey
	{
		get
		{
			if (EmitDiv)
			{
				return HtmlTextWriterTag.Div;
			}
			return base.TagKey;
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public virtual SPContext RenderContext
	{
		get
		{
			return m_renderContext;
		}
		set
		{
			m_renderContext = value;
		}
	}

	internal bool ShouldRender
	{
		get
		{
			if (!m_shouldRenderInitialized)
			{
				m_shouldRenderInitialized = true;
				m_shouldRender = base.DesignMode || RightsSensitiveVisibilityHelper.ShouldBeVisible(PermissionContext, Permissions, PermissionMode, PageModes, AuthenticationRestrictions, RenderContext, null);
				if (HideFromSearchCrawler)
				{
					m_shouldRender = m_shouldRender && !SPUtility.IsSearchCrawlerRequest(Page.Request);
				}
			}
			return m_shouldRender;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!base.Visible || !ShouldRender)
			{
				return false;
			}
			return true;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public SPSecurityTrimmedControl()
	{
	}

	internal SPSecurityTrimmedControl(HtmlTextWriterTag tag)
		: base(tag)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		EnsureChildControls();
		OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (ShouldRender)
		{
			base.Render(output);
		}
	}
}
