using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class TranslationConsoleAction : ConsoleAction
{
	protected static readonly ReadOnlyCollection<SPListTemplateType> AllowedListTemplateTypes = new ReadOnlyCollection<SPListTemplateType>((IList<SPListTemplateType>)(object)new SPListTemplateType[3]
	{
		(SPListTemplateType)100,
		(SPListTemplateType)101,
		(SPListTemplateType)104
	});

	private bool checkTranslationEnabled = true;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override AuthoringStates RequiredStates => AuthoringStates.CheckedOutVersionExistsFalse | AuthoringStates.InEditModeFalse | AuthoringStates.IsPublishingSiteTrue;

	internal static AuthoringStates RequiredStatesForListViews => AuthoringStates.InEditModeFalse | AuthoringStates.IsDocLibListItemFalse | AuthoringStates.IsPublishingSiteTrue;

	protected TranslationConsoleAction(bool checkTranslationEnabled)
	{
		this.checkTranslationEnabled = checkTranslationEnabled;
	}

	internal bool TranslationCurrentlyEnabled(AuthoringStates currentState, bool isMachineTranslation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!ConsoleUtilities.CheckPermissions(UserRights) && (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Site.ReadOnly || (SPPersistedObject)(object)SPContext.Current.Site.WebApplication == (SPPersistedObject)null || SPContext.Current.List == null || !((SPSecurableObject)SPContext.Current.List).DoesUserHavePermissions(UserRights)))
		{
			return false;
		}
		ICachedArea contextualAreaCached = ConsoleUtilities.ContextualAreaCached;
		if (contextualAreaCached == null || string.IsNullOrEmpty(contextualAreaCached.VariationGroupId) || contextualAreaCached.IsMarkedAsInVariationSourceHierarchy)
		{
			return false;
		}
		if (checkTranslationEnabled && !ValidTranslationState(isMachineTranslation))
		{
			return false;
		}
		AuthoringStates requiredState = ((!ConsoleNode.IsValidStateForNode(AuthoringStates.IsDocLibListItemFalse, currentState)) ? RequiredStates : RequiredStatesForListViews);
		return ConsoleNode.IsValidStateForNode(requiredState, currentState);
	}

	protected static bool ValidTranslationState(bool isMachineTranslation)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current.Web == null || SPContext.Current.Site == null || SPContext.Current.List == null || SPContext.Current.List.ItemCount == 0)
		{
			return false;
		}
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Web);
		if (publishingWeb.Label == null || publishingWeb.Label.TranslationSettings == null || (!PublishingPage.IsPagesLibrary(SPContext.Current.List) && !AllowedListTemplateTypes.Contains(SPContext.Current.List.BaseTemplate)) || (isMachineTranslation && !SPContext.Current.Site.WebApplication.UseClaimsAuthentication) || (isMachineTranslation && !publishingWeb.Label.TranslationSettings.IsMachineTranslationEnabled) || (!isMachineTranslation && !publishingWeb.Label.TranslationSettings.IsHumanTranslationEnabled))
		{
			return false;
		}
		return true;
	}
}
