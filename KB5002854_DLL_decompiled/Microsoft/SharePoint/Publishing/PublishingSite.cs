using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "8A896237-0D29-4A38-A399-C8FDE4B09D80", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingSite
{
	private const string PageLayoutViewFields = "<FieldRef Name='ID'/><FieldRef Name='Title'/><FieldRef Name='FileRef'/><FieldRef Name='FileDirRef'/><FieldRef Name='FileLeafRef'/><FieldRef Name='FSObjType'/><FieldRef Name='ContentTypeId'/><FieldRef Name='AnonymousCacheProfile'/><FieldRef Name='PublishingAssociatedContentType'/><FieldRef Name='PublishingAssociatedVariations'/><FieldRef Name='AuthenticatedCacheProfile'/><FieldRef Name='Author'/><FieldRef Name='Created'/><FieldRef Name='MasterPageDescription'/><FieldRef Name='PublishingPreviewImage'/><FieldRef Name='Title'/><FieldRef Name='ScopeId' />";

	private SPSite site;

	private SPContentTypeCollection contentTypes;

	private PageLayoutCollection pageLayoutCollection;

	private DeviceChannelCollection mobileChannelCollection;

	private SPDocumentLibrary layoutsDocumentLibrary;

	private SPDocumentLibrary siteCollectionImagesLibrary;

	private SPDocumentLibrary siteCollectionDocumentsLibrary;

	private SPList publishedLinksList;

	public SPSite Site => site;

	public SPWeb RootWeb => Site.RootWeb;

	public SPContentTypeCollection ContentTypes
	{
		get
		{
			if (contentTypes == null)
			{
				contentTypes = RootWeb.ContentTypes;
			}
			return contentTypes;
		}
	}

	public PageLayoutCollection PageLayouts
	{
		get
		{
			if (pageLayoutCollection == null)
			{
				pageLayoutCollection = GetPageLayouts(excludeObsolete: true);
			}
			return pageLayoutCollection;
		}
	}

	internal DeviceChannelCollection DeviceChannels
	{
		get
		{
			if (Site.CompatibilityLevel < 15)
			{
				ULS.SendTraceTag(1880261u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Invalid site compatibility level for publishing mobile feature. This feature can be used on sites with compatibility level at least 15. Site: '{0}', Compatibility Level: {1}.", Site.ServerRelativeUrl, Site.CompatibilityLevel);
			}
			else if (mobileChannelCollection == null)
			{
				mobileChannelCollection = new DeviceChannelCollection(Microsoft.SharePoint.Publishing.Mobile.Utilities.GetMobileChannelsList(RootWeb));
			}
			return mobileChannelCollection;
		}
	}

	public SPDocumentLibrary SiteCollectionImagesLibrary
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (siteCollectionImagesLibrary == null)
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(RootWeb);
				siteCollectionImagesLibrary = (SPDocumentLibrary)publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.SiteCollectionImages);
			}
			return siteCollectionImagesLibrary;
		}
	}

	public SPDocumentLibrary SiteCollectionDocumentsLibrary
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (siteCollectionDocumentsLibrary == null)
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(RootWeb);
				siteCollectionDocumentsLibrary = (SPDocumentLibrary)publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.SiteCollectionDocuments);
			}
			return siteCollectionDocumentsLibrary;
		}
	}

	public SPList PublishedLinksList
	{
		get
		{
			if (publishedLinksList == null)
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(RootWeb);
				publishedLinksList = publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.PublishedLinks);
			}
			return publishedLinksList;
		}
	}

	internal SPDocumentLibrary LayoutsDocumentLibrary
	{
		get
		{
			if (layoutsDocumentLibrary == null)
			{
				ref SPDocumentLibrary reference = ref layoutsDocumentLibrary;
				SPList catalog = Site.RootWeb.GetCatalog((SPListTemplateType)116);
				reference = (SPDocumentLibrary)(object)((catalog is SPDocumentLibrary) ? catalog : null);
				if (layoutsDocumentLibrary == null)
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
			}
			return layoutsDocumentLibrary;
		}
	}

	public PublishingSite(SPSite site)
	{
		this.site = site;
	}

	public PageLayoutCollection GetPageLayouts(bool excludeObsolete)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = CommonUtilities.FindContentTypeOnList(((SPList)LayoutsDocumentLibrary).ContentTypes, ContentTypeId.PageLayout);
		StringBuilder stringBuilder = new StringBuilder("<Where><And>");
		QueryBuilderHelper.AddToQuery(stringBuilder, excludeObsolete, ((object)val.Id/*cast due to .constrained prefix*/).ToString());
		QueryBuilderHelper.AddMatchFileExtensionToQuery(stringBuilder, "aspx");
		stringBuilder.Append("</And></Where>");
		QueryBuilderHelper.AddOrderByDirAndTitle(stringBuilder);
		return GetPageLayouts(stringBuilder.ToString());
	}

	public PageLayoutCollection GetPageLayouts(SPContentType associatedContentType, bool excludeObsolete)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(associatedContentType, "associatedContentType");
		SPContentType val = CommonUtilities.FindContentTypeOnList(((SPList)LayoutsDocumentLibrary).ContentTypes, ContentTypeId.PageLayout);
		StringBuilder stringBuilder = new StringBuilder("<Where><And>");
		QueryBuilderHelper.AddExcludeFolderToQuery(stringBuilder);
		stringBuilder.Append("<And>");
		QueryBuilderHelper.AddToQuery(stringBuilder, excludeObsolete, ((object)val.Id/*cast due to .constrained prefix*/).ToString());
		stringBuilder.Append("<And>");
		QueryBuilderHelper.AddMatchAssociatedContenTypeToQuery(stringBuilder, associatedContentType);
		QueryBuilderHelper.AddMatchFileExtensionToQuery(stringBuilder, "aspx");
		stringBuilder.Append("</And></And></And></Where>");
		QueryBuilderHelper.AddOrderByDirAndTitle(stringBuilder);
		return GetPageLayouts(stringBuilder.ToString());
	}

	public static bool IsPublishingSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(site.Features, "site.Features");
		SPFeature val = null;
		val = site.Features[FeatureIds.PublishingResources];
		return null != val;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void CreatePageLayout(PageLayoutCreationInformation parameters)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(parameters, "parameters");
		CommonUtilities.ConfirmNotNull(parameters.Web, "Web");
		CommonUtilities.ConfirmNotNull(parameters.MasterPageUrl, "MasterPageUrl");
		CommonUtilities.ConfirmNotNull(parameters.NewPageLayoutEditablePath, "NewPageLayoutEditablePath");
		CommonUtilities.ConfirmNotNull(parameters.NewPageLayoutNameWithoutExtension, "NewPageLayoutNameWithoutExtension");
		CommonUtilities.ConfirmNotNull(parameters.AssociatedContentTypeId, "AssociatedContentTypeId");
		SPContentTypeId associatedContentTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref associatedContentTypeId))._002Ector(parameters.AssociatedContentTypeId);
		SPListItem editableListItem = AssociatedFile.GetEditableListItem(parameters.Web, parameters.MasterPageUrl);
		DesignFile designFile = (DesignFile)DesignUtilities.GetFileWithStatus(parameters.Web, editableListItem);
		designFile.CreatePageLayout(parameters.NewPageLayoutEditablePath, parameters.NewPageLayoutNameWithoutExtension, associatedContentTypeId, parameters.AssociatedCatalog, parameters.IsCategoryLayout);
	}

	internal MasterPageCollection GetMasterPageLayouts(bool excludeObsolete)
	{
		return GetMasterPageLayouts(excludeObsolete, -1, includeOnlyPublishedItems: false);
	}

	internal MasterPageCollection GetMasterPageLayouts(bool excludeObsolete, int uiVersion, bool includeOnlyPublishedItems)
	{
		StringBuilder stringBuilder = new StringBuilder("<Where><And>");
		QueryBuilderHelper.AddExcludeFolderToQuery(stringBuilder);
		if (excludeObsolete)
		{
			stringBuilder.Append("<And>");
			QueryBuilderHelper.AddExcludeObsoleteToQuery(stringBuilder);
		}
		if (uiVersion >= 3)
		{
			stringBuilder.Append("<And>");
			QueryBuilderHelper.AddCompareUIVersionToQuery(stringBuilder, uiVersion);
		}
		if (includeOnlyPublishedItems)
		{
			stringBuilder.Append("<And>");
			QueryBuilderHelper.AddIncludeOnlyEverPublishedItemsToQuery(stringBuilder);
		}
		QueryBuilderHelper.AddMatchFileExtensionToQuery(stringBuilder, "master");
		if (includeOnlyPublishedItems)
		{
			stringBuilder.Append("</And>");
		}
		if (uiVersion >= 3)
		{
			stringBuilder.Append("</And>");
		}
		if (excludeObsolete)
		{
			stringBuilder.Append("</And>");
		}
		stringBuilder.Append("</And></Where>");
		QueryBuilderHelper.AddOrderByDirAndTitle(stringBuilder);
		return GetMasterPageLayouts(stringBuilder.ToString());
	}

	private PageLayoutCollection GetPageLayouts(string queryString)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewAttributes = "Scope=\"Recursive\"";
		val.RowLimit = 0u;
		val.Query = queryString;
		val.ViewFields = "<FieldRef Name='ID'/><FieldRef Name='Title'/><FieldRef Name='FileRef'/><FieldRef Name='FileDirRef'/><FieldRef Name='FileLeafRef'/><FieldRef Name='FSObjType'/><FieldRef Name='ContentTypeId'/><FieldRef Name='AnonymousCacheProfile'/><FieldRef Name='PublishingAssociatedContentType'/><FieldRef Name='PublishingAssociatedVariations'/><FieldRef Name='AuthenticatedCacheProfile'/><FieldRef Name='Author'/><FieldRef Name='Created'/><FieldRef Name='MasterPageDescription'/><FieldRef Name='PublishingPreviewImage'/><FieldRef Name='Title'/><FieldRef Name='ScopeId' />";
		return new PageLayoutCollection((SPList)(object)LayoutsDocumentLibrary, val);
	}

	private MasterPageCollection GetMasterPageLayouts(string queryString)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewAttributes = "Scope=\"Recursive\"";
		val.RowLimit = 0u;
		val.Query = queryString;
		return new MasterPageCollection((SPList)(object)LayoutsDocumentLibrary, val);
	}
}
