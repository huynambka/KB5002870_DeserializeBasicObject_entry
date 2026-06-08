using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ViewChangesPageVariationAction : ConsoleAction, ICallbackEventHandler
{
	[DataContract]
	internal class JsonViewChangesPageVariationAction
	{
		[DataMember]
		internal string url;
	}

	private string url;

	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingPageTrue | AuthoringStates.IsPublishingSiteTrue;

	public override string NavigateUrl => "RequestViewChangesPageVariationUrl();";

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public ViewChangesPageVariationAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ViewChangesPageVariation"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (!ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			return false;
		}
		if (!(ConsoleUtilities.ContextualListItemCached is ICachedPage cp))
		{
			return false;
		}
		try
		{
			if (!ConsoleUtilities.IsNewVariationSourceAvailable(cp))
			{
				return false;
			}
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (SPException)
		{
			return false;
		}
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		return ConsoleNode.IsValidStateForNode(RequiredStates, currentState2);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PagePreRenderComplete(object sender, EventArgs e)
	{
		if (AreTabsShowing())
		{
			AuthoringStates currentState = ConsoleNode.CurrentState(Page);
			if (IsCurrentlyEnabled(currentState))
			{
				string callbackActionScriptToRegister = ViewChangesPageVariationHelper.GetCallbackActionScriptToRegister();
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "ReceiveViewChangesPageVariationUrl", callbackActionScriptToRegister);
				string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "''", "ReceiveViewChangesPageVariationUrl", null, useAsync: false);
				string text = "function RequestViewChangesPageVariationUrl() {\n" + callbackEventReference + "\n}\n";
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "RequestViewChangesPageVariationUrl", text);
			}
		}
		base.PagePreRenderComplete(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
		PublishingPage publishingPage = PublishingPage.GetPublishingPage(contextualListItem);
		url = ViewChangesPageVariationHelper.GetViewChangesUrl(publishingPage);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return url;
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonViewChangesPageVariationAction jsonViewChangesPageVariationAction = new JsonViewChangesPageVariationAction();
		jsonViewChangesPageVariationAction.url = NavigateUrl;
		jsonViewChangesPageVariationAction.OutputJson(Page, "viewChangesPageVariation");
	}
}
