using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(UserControlContainerDesigner))]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:AuthoringContainer runat=server></{0}:AuthoringContainer>")]
public sealed class AuthoringContainer : WebControl
{
	internal const string ConsoleHeaderName = "__SPSCEditMenu";

	internal const string ConsoleHeaderValue = "true";

	private bool requireListItem;

	private AuthoringContainerDisplays displayAudience;

	private bool userHasAuthoringRights;

	public AuthoringContainerDisplays DisplayAudience
	{
		get
		{
			return displayAudience;
		}
		set
		{
			displayAudience = value;
		}
	}

	public bool RequireListItem
	{
		get
		{
			return requireListItem;
		}
		set
		{
			requireListItem = value;
		}
	}

	public AuthoringContainer()
	{
		userHasAuthoringRights = ConsoleVisibleUtilities.CanConsoleCurrentlyBeVisible();
		requireListItem = true;
		displayAudience = AuthoringContainerDisplays.AuthorsOnly;
	}

	private void disableConsoleDataSourcesRecursive(ControlCollection controls)
	{
		foreach (Control control in controls)
		{
			if (control != null)
			{
				control.Visible = false;
				if (control is ConsoleDataSource consoleDataSource)
				{
					consoleDataSource.Enabled = false;
				}
			}
			if (control.HasControls())
			{
				disableConsoleDataSourcesRecursive(control.Controls);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SPPageContentManager.RegisterHiddenField(Page, "__SPSCEditMenu", "true");
		Enabled = ((displayAudience == AuthoringContainerDisplays.AuthorsOnly) ? userHasAuthoringRights : (!userHasAuthoringRights));
		if (Enabled)
		{
			base.OnInit(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!Enabled)
		{
			if (HasControls())
			{
				disableConsoleDataSourcesRecursive(Controls);
			}
		}
		else
		{
			base.OnLoad(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		if (Enabled && (ConsoleUtilities.IsFormPage(Page) || ConsoleUtilities.IsMasterPageGalleryUrlForSite()))
		{
			Enabled = false;
			if (HasControls())
			{
				disableConsoleDataSourcesRecursive(Controls);
			}
		}
		if (Enabled && requireListItem && ConsoleUtilities.ContextualListItemCached == null)
		{
			Enabled = false;
			if (HasControls())
			{
				disableConsoleDataSourcesRecursive(Controls);
			}
		}
		if (Enabled)
		{
			base.OnPreRender(e);
			Control control = RecursiveFindControl(Page, "DesignModeContainer");
			DesignModeConsoleContainer val = (DesignModeConsoleContainer)(object)((control is DesignModeConsoleContainer) ? control : null);
			if (val != null && ConsoleUtilities.ContextualListItem != null)
			{
				((WebControl)(object)val).Enabled = false;
			}
			SPControlMode formContextMode = ConsoleUtilities.FormContextMode;
			if ((int)formContextMode == 2 || (base.Site != null && base.Site.DesignMode))
			{
				SPContext.Current.FormContext.EnableInputFieldLabels = true;
			}
			if (DisplayAudience == AuthoringContainerDisplays.AuthorsOnly)
			{
				ScriptLink.Register(Page, "EditingMenu.js", SPUtility.ContextCompatibilityLevel < 15);
			}
		}
		if (ConsoleVisibleUtilities.InPreviewMode)
		{
			Control control2 = RecursiveFindControl(Page, "SiteActionsMenuMain");
			if (control2 != null)
			{
				control2.Visible = false;
			}
			Visible = false;
		}
	}

	internal Control RecursiveFindControl(Control control, string id)
	{
		if (control.ID == id)
		{
			return control;
		}
		if (control.HasControls())
		{
			Control control2 = null;
			control2 = control.FindControl(id);
			if (control2 != null)
			{
				return control2;
			}
			{
				foreach (Control control3 in control.Controls)
				{
					control2 = RecursiveFindControl(control3, id);
					if (control2 != null)
					{
						return control2;
					}
				}
				return control2;
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBinding(EventArgs e)
	{
		if (Enabled)
		{
			base.OnDataBinding(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Enabled)
		{
			base.CreateChildControls();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		if (Enabled)
		{
			base.LoadViewState(savedState);
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Enabled)
		{
			base.Render(writer);
		}
	}
}
