using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreatePageVariationAction : ConsoleAction
{
	[DataContract]
	internal class JsonCreatePageVariation
	{
		[DataMember]
		internal string url;
	}

	private static string createVariationPageQueryString = "?VariationsPageBase={0}&RootFolder={1}&Source={2}";

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.IsPublishingSiteTrue | AuthoringStates.CheckedInVersionExistsTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public override string NavigateUrl
	{
		get
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached == null || !ConsoleUtilities.IsDocLibListItem())
			{
				return ConsoleUtilities.DeadLink;
			}
			ObjectSerializer objectSerializer = null;
			try
			{
				objectSerializer = ObjectSerializer.GetObjectSerializer(contextualListItemCached);
			}
			catch (NullReferenceException)
			{
				return ConsoleUtilities.DeadLink;
			}
			string serverRelativeFolderUrlFromServerRelativePageUrl = PublishingPage.getServerRelativeFolderUrlFromServerRelativePageUrl(contextualListItemCached.FileServerRelativePath.DecodedUrl);
			string pathAndQuery = CommonUtilities.CurrentUri.PathAndQuery;
			string empty = string.Empty;
			empty = ((SPContext.Current.Site.CompatibilityLevel < 15) ? SiteAdminUrls.GetUrl(SiteAdminPages.CreatePage) : SiteAdminUrls.GetUrl(SiteAdminPages.CreateVariation));
			return empty + string.Format(CultureInfo.InvariantCulture, createVariationPageQueryString, new object[3]
			{
				SPHttpUtility.UrlKeyValueEncode(objectSerializer.Id),
				SPHttpUtility.UrlKeyValueEncode(serverRelativeFolderUrlFromServerRelativePageUrl),
				SPHttpUtility.UrlKeyValueEncode(pathAndQuery)
			});
		}
	}

	public CreatePageVariationAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CreatePageVariation"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (!ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			return false;
		}
		if (!(ConsoleUtilities.ContextualListItemCached is ICachedPage cachedPage))
		{
			return false;
		}
		try
		{
			if (!cachedPage.IsMarkedAsInVariationSourceHierarchy)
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

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonCreatePageVariation jsonCreatePageVariation = new JsonCreatePageVariation();
		jsonCreatePageVariation.url = NavigateUrl;
		jsonCreatePageVariation.OutputJson(Page, "createPageVariation");
	}
}
