using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreateSiteVariationAction : ConsoleAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.IsPublishingSiteTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)1073741824;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.NewVariationSite);

	public CreateSiteVariationAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CreateSiteVariation"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		SPWeb contextualWeb = ConsoleUtilities.ContextualWeb;
		if (!PublishingWeb.IsPublishingWeb(contextualWeb))
		{
			return false;
		}
		PublishingWeb currentArea = PublishingWeb.GetPublishingWeb(contextualWeb);
		try
		{
			if (!currentArea.IsMarkedAsInVariationSourceHierarchy)
			{
				return false;
			}
		}
		catch (SPException)
		{
			return false;
		}
		bool multipleLabelsExisting = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(currentArea.Url, elevatedSite: true);
			multipleLabelsExisting = variationSettings.Labels.Count >= 2;
		});
		if (!multipleLabelsExisting)
		{
			return false;
		}
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		return ConsoleNode.IsValidStateForNode(RequiredStates, currentState2);
	}
}
