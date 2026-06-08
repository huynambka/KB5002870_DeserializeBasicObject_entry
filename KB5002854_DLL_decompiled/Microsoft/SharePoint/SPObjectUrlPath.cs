using System;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

internal static class SPObjectUrlPath
{
	internal const string WebAlias = "Web";

	internal const string SiteAlias = "Site";

	internal const string MethodName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath";

	private static Uri s_webAliasUri = new Uri("Web", UriKind.Relative);

	private static readonly Guid EnableSPResourcePathKillSwitch = new Guid("A7F4CA64-6194-429B-8B99-CA8540501429");

	internal static Uri GetUrlPath(SPWeb web)
	{
		SPContext current = SPContext.Current;
		if (current == null || current.Web.ID == web.ID)
		{
			return new Uri("Web", UriKind.Relative);
		}
		string uriString = web.Url + "/_api/Web";
		return new Uri(uriString, UriKind.Absolute);
	}

	internal static Uri GetUrlPath(SPSite site)
	{
		SPContext current = SPContext.Current;
		if (current == null || current.Site.ID == site.ID)
		{
			return new Uri("Site", UriKind.Relative);
		}
		string uriString = site.Url + "/_api/Site";
		return new Uri(uriString, UriKind.Absolute);
	}

	internal static Uri GetUrlPath(SPList list)
	{
		if (list.IsUserInformationList)
		{
			return AppendUrl(s_webAliasUri, "SiteUserInfoList");
		}
		return AppendUrl(s_webAliasUri, "Lists(" + EncodeODataLiteral(list.ID) + ")");
	}

	internal static Uri GetUrlPath(SPView view)
	{
		return AppendUrl(GetUrlPath(view.ParentList), "Views(" + EncodeODataLiteral(view.ID) + ")");
	}

	internal static Uri GetUrlPath(SPForm form)
	{
		return AppendUrl(GetUrlPath(form.ParentList), "Forms(" + EncodeODataLiteral(form.ID) + ")");
	}

	internal static Uri GetUrlPath(SPFolder folder)
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(EnableSPResourcePathKillSwitch, "11/7/2016", "EnableSPResourcePathKillSwitch"))
		{
			return AppendUrl(GetUrlPath(folder.ParentWeb), "GetFolderByServerRelativePath(decodedurl=" + EncodeODataLiteral(SPHttpUtility.UrlPathEncode(SPResourcePath.GetDecodedUrlOrDefault(folder.ServerRelativePath), allowHashParameter: false)) + ")");
		}
		return AppendUrl(GetUrlPath(folder.ParentWeb), "GetFolderByServerRelativeUrl(" + EncodeODataLiteral(folder.ServerRelativeUrl) + ")");
	}

	internal static Uri GetUrlPath(SPFile file)
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(EnableSPResourcePathKillSwitch, "11/7/2016", "EnableSPResourcePathKillSwitch"))
		{
			return AppendUrl(GetUrlPath(file.Web), "GetFileByServerRelativePath(decodedurl=" + EncodeODataLiteral(SPHttpUtility.UrlPathEncode(SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath), allowHashParameter: false)) + ")");
		}
		return AppendUrl(GetUrlPath(file.Web), "GetFileByServerRelativeUrl(" + EncodeODataLiteral(file.ServerRelativeUrl) + ")");
	}

	internal static Uri GetUrlPath(SPListItem item)
	{
		SPList parentList = item.ParentList;
		string value;
		if (parentList.HasExternalDataSource)
		{
			value = (string)item["BdcIdentity"];
			return AppendUrl(GetUrlPath(parentList), "GetItemByStringId(" + EncodeODataLiteral(value) + ")");
		}
		value = item.ID.ToString(CultureInfo.InvariantCulture);
		return AppendUrl(GetUrlPath(parentList), "Items(" + value + ")");
	}

	internal static Uri GetUrlPath(SPRoleAssignment roleAssignment)
	{
		string relativeUrl = "RoleAssignments/GetByPrincipalId(" + EncodeODataLiteral(roleAssignment.Member.ID) + ")";
		SPSecurableObject parentSecurableObject = roleAssignment.ParentSecurableObject;
		if (parentSecurableObject is SPWeb web)
		{
			return AppendUrl(GetUrlPath(web), relativeUrl);
		}
		if (parentSecurableObject is SPList list)
		{
			return AppendUrl(GetUrlPath(list), relativeUrl);
		}
		SPListItem item = (SPListItem)parentSecurableObject;
		return AppendUrl(GetUrlPath(item), relativeUrl);
	}

	internal static Uri GetUrlPath(SPUser user)
	{
		return AppendUrl(s_webAliasUri, "GetUserById(" + EncodeODataLiteral(user.ID) + ")");
	}

	internal static Uri GetUrlPath(SPGroup group)
	{
		return AppendUrl(s_webAliasUri, "SiteGroups/GetById(" + EncodeODataLiteral(group.ID) + ")");
	}

	internal static Uri GetUrlPath(SPFeature feature, SPFeatureScope scope, object parent)
	{
		string relativeUrl = "Features/GetById(" + EncodeODataLiteral(feature.DefinitionId) + ")";
		switch (scope)
		{
		case SPFeatureScope.Web:
		{
			SPWeb web = (SPWeb)parent;
			return AppendUrl(GetUrlPath(web), relativeUrl);
		}
		case SPFeatureScope.Site:
		{
			SPSite sPSite = (SPSite)parent;
			if (sPSite.ID != SPContext.Current.Site.ID)
			{
				throw SPUtility.GetStandardArgumentException("feature");
			}
			return AppendUrl(GetUrlPath(sPSite), relativeUrl);
		}
		default:
			throw SPUtility.GetStandardArgumentException("feature");
		}
	}

	internal static Uri GetUrlPath(SPEventReceiverDefinition eventReceiver, SPEventHostType hostType, object host)
	{
		Uri uri = null;
		string relativeUrl = "EventReceiver/GetById(" + EncodeODataLiteral(eventReceiver.Id) + ")";
		return hostType switch
		{
			SPEventHostType.Site => AppendUrl(GetUrlPath((SPSite)host), relativeUrl), 
			SPEventHostType.Web => AppendUrl(GetUrlPath((SPWeb)host), relativeUrl), 
			SPEventHostType.List => AppendUrl(GetUrlPath((SPList)host), relativeUrl), 
			_ => throw SPUtility.GetStandardArgumentException("hostType"), 
		};
	}

	internal static Uri GetUrlPath(SPRoleDefinition role)
	{
		return AppendUrl(GetUrlPath(role.ParentWeb), "RoleDefinitions(" + EncodeODataLiteral(role.Id) + ")");
	}

	internal static Uri GetUrlPath(SPField field)
	{
		SPFieldCollection fields = field.Fields;
		if (fields.List != null)
		{
			return AppendUrl(GetUrlPath(fields.List), "Fields(" + EncodeODataLiteral(field.Id) + ")");
		}
		return AppendUrl(GetUrlPath(fields.Web), "AvailableFields(" + EncodeODataLiteral(field.Id) + ")");
	}

	internal static Uri GetUrlPath(SPContentType contentType)
	{
		Uri path = ((contentType.List != null) ? GetUrlPath(contentType.List) : GetUrlPath(contentType.Web));
		return AppendUrl(path, "ContentTypes(" + EncodeODataLiteral(contentType.Id.ToString()) + ")");
	}

	internal static Uri GetUrlPath(SPUserCustomAction userCustomAction, SPUserCustomActionScope scope, object parent)
	{
		Uri urlPath;
		switch (scope)
		{
		case SPUserCustomActionScope.Site:
		{
			SPSite site = (SPSite)parent;
			urlPath = GetUrlPath(site);
			break;
		}
		case SPUserCustomActionScope.Web:
		{
			SPWeb web = (SPWeb)parent;
			urlPath = GetUrlPath(web);
			break;
		}
		case SPUserCustomActionScope.List:
		{
			SPList list = (SPList)parent;
			urlPath = GetUrlPath(list);
			break;
		}
		default:
			throw SPUtility.GetStandardArgumentException("scope");
		}
		return AppendUrl(urlPath, "UserCustomActions(" + EncodeODataLiteral(userCustomAction.Id) + ")");
	}

	internal static Uri GetWebPartDefinitionCanonicalId(SPWebPartDefinition webPart)
	{
		SPLimitedWebPartManager limitedWebPartManager = webPart.LimitedWebPartManager;
		int scope = (int)limitedWebPartManager.Scope;
		string relativeUrl = "GetFileByServerRelativeUrl(" + EncodeODataLiteral(limitedWebPartManager.ServerRelativeUrl) + ")/GetLimitedWebPartManager(" + EncodeODataLiteral(scope) + ")/WebParts/GetById(" + EncodeODataLiteral(webPart.Id) + ")";
		return AppendUrl(GetUrlPath(limitedWebPartManager.Web), relativeUrl);
	}

	internal static Uri GetUrlPath(SPWorkflowTemplate template)
	{
		SPWeb parentWeb = template.ParentCollection.ParentWeb;
		return AppendUrl(GetUrlPath(parentWeb), "WorkflowTemplates(" + EncodeODataLiteral(template.Id) + ")");
	}

	internal static Uri GetUrlPath(SPWorkflowAssociation workflowAssociation)
	{
		Uri urlPath;
		switch (workflowAssociation.ParentCollection.CollectionType)
		{
		case SPWorkflowAssociationCollectionType.ContentType:
		{
			SPContentType parentContentType = ((SPContentTypeWorkflowAssociationCollection)workflowAssociation.ParentCollection).ParentContentType;
			urlPath = GetUrlPath(parentContentType);
			break;
		}
		case SPWorkflowAssociationCollectionType.List:
		{
			SPList parentList = workflowAssociation.ParentCollection.ParentList;
			urlPath = GetUrlPath(parentList);
			break;
		}
		case SPWorkflowAssociationCollectionType.Web:
		{
			SPWeb parentWeb = workflowAssociation.ParentCollection.ParentWeb;
			urlPath = GetUrlPath(parentWeb);
			break;
		}
		default:
			throw SPUtility.GetStandardArgumentException("workflowAssociation");
		}
		return AppendUrl(urlPath, "WorkflowAssociations(" + EncodeODataLiteral(workflowAssociation.Id) + ")");
	}

	internal static Uri GetUrlPath(SPRecycleBinItemCollection collection, SPRecycleBinItem item)
	{
		Uri path = ((collection.Web != null) ? GetUrlPath(collection.Web) : GetUrlPath(collection.Site));
		return AppendUrl(path, "RecycleBin(" + EncodeODataLiteral(item.ID) + ")");
	}

	internal static Uri GetUrlPath(SPNavigationNode node)
	{
		return AppendUrl(GetUrlPath(node.Navigation.Web), "Navigation/GetNodeById(" + EncodeODataLiteral(node.Id) + ")");
	}

	internal static Uri GetUrlPath(SPFieldLink fieldLink)
	{
		SPContentType parent = fieldLink.Parent.Parent;
		return AppendUrl(GetUrlPath(parent), "FieldLinks(" + EncodeODataLiteral(fieldLink.Id) + ")");
	}

	internal static Uri GetUrlPath(SPFileVersion fileVersion)
	{
		return AppendUrl(GetUrlPath(fileVersion.File), "Versions(" + EncodeODataLiteral(fileVersion.ID) + ")");
	}

	internal static Uri GetUrlPath(SPListTemplate template)
	{
		return AppendUrl(s_webAliasUri, "ListTemplates(" + EncodeODataLiteral(template.Name) + ")");
	}

	internal static Uri GetUrlPath(SPAttachment_Client attachment)
	{
		return AppendUrl(GetUrlPath(attachment.Item), "AttachmentFiles(" + EncodeODataLiteral(attachment.FileName) + ")");
	}

	internal static Uri GetUrlPath(SPPushNotificationSubscriber subscriber)
	{
		return AppendUrl(GetUrlPath(subscriber.ParentWeb), "PushNotificationSubscribers(" + EncodeODataLiteral(subscriber.StoreItemId.ToString(CultureInfo.InvariantCulture)) + ")");
	}

	private static Uri AppendUrl(Uri path, string relativeUrl)
	{
		if (path == null)
		{
			return new Uri(relativeUrl, UriKind.Relative);
		}
		string text = path.ToString();
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		text += relativeUrl;
		return new Uri(text, path.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative);
	}

	private static string EncodeODataLiteral(Guid value)
	{
		return ODataUtility.EncodeLiteral(value);
	}

	private static string EncodeODataLiteral(int value)
	{
		return ODataUtility.EncodeLiteral(value);
	}

	private static string EncodeODataLiteral(string value)
	{
		return ODataUtility.EncodeLiteral(value);
	}
}
