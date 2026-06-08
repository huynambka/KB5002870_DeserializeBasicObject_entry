using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(ConsoleDesigner))]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConsoleVisibilityContainer : WebControl
{
	internal const string CachedStatesId = "currentVisibilityStates";

	private bool visibleByDefault;

	private bool showOnError;

	private bool showOnUserPreference;

	private bool showOnNonPublished;

	public bool VisibleByDefault
	{
		get
		{
			return visibleByDefault;
		}
		set
		{
			visibleByDefault = value;
			if (visibleByDefault)
			{
				HttpContext current = HttpContext.Current;
				current.Items["DefaultConsoleVisibility"] = "true";
			}
		}
	}

	internal ConsoleVisibilityStates VisibilityStates => (ConsoleVisibilityStates)((showOnError ? 1 : 0) | (showOnNonPublished ? 4 : 0) | (showOnUserPreference ? 2 : 0));

	public bool ShowOnError
	{
		get
		{
			return showOnError;
		}
		set
		{
			showOnError = value;
		}
	}

	public bool ShowOnUserPreference
	{
		get
		{
			return showOnUserPreference;
		}
		set
		{
			showOnUserPreference = value;
		}
	}

	public bool ShowOnNonPublished
	{
		get
		{
			return showOnNonPublished;
		}
		set
		{
			showOnNonPublished = value;
		}
	}

	public ConsoleVisibilityContainer()
	{
		Visible = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			Visible = false;
			disableControlsRecursive(Controls, disable: true);
		}
		else
		{
			ConsoleVisibilityStates consoleVisibilityStates = CurrentState(useCachedState: true, Page);
			ConsoleVisibilityStates consoleVisibilityStates2 = (ConsoleVisibilityStates)6;
			if ((consoleVisibilityStates & consoleVisibilityStates2) == 0 && (VisibilityStates & ConsoleVisibilityStates.Error) != ConsoleVisibilityStates.Error)
			{
				Visible = false;
				disableControlsRecursive(Controls, disable: true);
			}
			else
			{
				Visible = true;
				disableControlsRecursive(Controls, disable: false);
			}
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		if ((CurrentState(useCachedState: false, Page) & (ConsoleVisibilityStates)6) != ConsoleVisibilityStates.Never && ConsoleUtilities.GetCurrentError() == null && ConsoleContext.AuthoringItemVersion != ConsoleContext.CurrentItemVersion)
		{
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new PreviewExistingPublishingPageAction();
			consoleNode2.Action.ID = "savePageErrorActionPreviewExisting";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			if ((int)ConsoleUtilities.FormContextMode == 2)
			{
				ConsoleNode consoleNode3 = new ConsoleNode(consoleNode);
				consoleNode3.Action = new ForceSavePublishingPageAction();
				consoleNode3.Action.ID = "savePageErrorActionForceSave";
				consoleNode.ChildConsoleNodes.Add(consoleNode3);
			}
			ConsoleNode consoleNode4 = new ConsoleNode(consoleNode);
			consoleNode4.Action = new ExitWithoutSavingAction();
			consoleNode4.Action.ID = "savePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode4);
			ConsoleUtilities.ShowError((Exception)new SPException(), new ConsoleError(Resources.GetString("ErrorFileVersionConflict"), consoleNode));
		}
		base.OnPreRender(e);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if ((VisibilityStates & CurrentState(useCachedState: false, Page)) != ConsoleVisibilityStates.Never)
		{
			base.Render(writer);
		}
	}

	internal static ConsoleVisibilityStates CurrentState(bool useCachedState, Page page)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		ConsoleVisibilityStates consoleVisibilityStates = ConsoleVisibilityStates.Never;
		HttpContext current = HttpContext.Current;
		bool flag = false;
		if (current.Items["currentVisibilityStates"] != null)
		{
			consoleVisibilityStates = (ConsoleVisibilityStates)current.Items["currentVisibilityStates"];
			flag = true;
		}
		else
		{
			if (ConsoleVisibleUtilities.GetConsoleVisibleCookieValue() || (int)ConsoleUtilities.FormContextMode == 2)
			{
				consoleVisibilityStates |= ConsoleVisibilityStates.UserPreference;
			}
			bool flag2;
			if (ConsoleVisibleUtilities.CurrentCachedPageIsPublishedVersion())
			{
				flag2 = true;
			}
			else
			{
				ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
				flag2 = contextualListItemCached != null && (!contextualListItemCached.HasFile || (int)contextualListItemCached.Level == 1);
			}
			if (!flag2)
			{
				consoleVisibilityStates |= ConsoleVisibilityStates.NonPublished;
			}
		}
		if ((useCachedState && flag) || (consoleVisibilityStates & ConsoleVisibilityStates.Error) == ConsoleVisibilityStates.Error)
		{
			return consoleVisibilityStates;
		}
		if ((int)ConsoleUtilities.GetContextualControlMode(page) == 2)
		{
			consoleVisibilityStates |= ConsoleVisibilityStates.UserPreference;
		}
		if (ConsoleUtilities.GetCurrentError() != null || ((ConsoleUtilities.GetCurrentReminder() != null || ConsoleUtilities.GetCurrentMessage() != null) && consoleVisibilityStates != ConsoleVisibilityStates.Never))
		{
			consoleVisibilityStates |= ConsoleVisibilityStates.Error;
		}
		current.Items["currentVisibilityStates"] = consoleVisibilityStates;
		return consoleVisibilityStates;
	}

	private static void disableControlsRecursive(ControlCollection controls, bool disable)
	{
		foreach (Control control in controls)
		{
			if (control != null)
			{
				control.Visible = !disable;
				if (control is ConsoleDataSource consoleDataSource)
				{
					consoleDataSource.Enabled = !disable;
				}
			}
			if (control.HasControls())
			{
				disableControlsRecursive(control.Controls, disable);
			}
		}
	}
}
