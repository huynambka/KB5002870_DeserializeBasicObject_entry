using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ReconcileChangesVariationsAction : ConsoleAction
{
	[DataContract]
	internal class JsonReconcileChanges
	{
		[DataMember]
		internal string url;
	}

	private const string ReconcileChangesPostBackEventArgument = "reconcileChangesWithSource";

	public override AuthoringStates RequiredStates => AuthoringStates.CheckedOutVersionExistsFalse | AuthoringStates.InEditModeFalse | AuthoringStates.IsPublishingSiteTrue | AuthoringStates.CheckedInVersionExistsTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:" + ReconcileChangesPostBack();

	public ReconcileChangesVariationsAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ReconcileChanges"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "reconcileChangesWithSource")
		{
			ReconcileChangesForPage();
		}
	}

	private void ReconcileChangesForPage()
	{
		_ = ConsoleUtilities.ContextualListItemCached;
		PublishingPage publishingPage = PublishingPage.GetPublishingPage(ConsoleUtilities.ContextualListItem);
		if (publishingPage != null && string.Compare(publishingPage.ReconciledSourcePageVersion, publishingPage.CurrentSourcePageVersion, StringComparison.OrdinalIgnoreCase) != 0)
		{
			publishingPage.ReconciledSourcePageVersion = publishingPage.CurrentSourcePageVersion;
			publishingPage.ListItem.SystemUpdate();
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (!ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			return false;
		}
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached == null)
		{
			return false;
		}
		try
		{
			if (contextualListItemCached is ICachedPage cachedPage && (cachedPage.IsMarkedAsInVariationSourceHierarchy || cachedPage.CurrentSourcePageVersion == cachedPage.ReconciledSourcePageVersion))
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

	internal string ReconcileChangesPostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, "reconcileChangesWithSource");
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		JsonReconcileChanges jsonReconcileChanges = new JsonReconcileChanges();
		jsonReconcileChanges.url = ReconcileChangesPostBack();
		jsonReconcileChanges.OutputJson(Page, "reconcileChangesVariation");
	}
}
