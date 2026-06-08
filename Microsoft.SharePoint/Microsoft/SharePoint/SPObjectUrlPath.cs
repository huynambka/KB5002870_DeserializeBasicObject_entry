using System;
using System.Globalization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x0200154E RID: 5454
	internal static class SPObjectUrlPath
	{
		// Token: 0x0600DF96 RID: 57238 RVA: 0x005854AC File Offset: 0x005836AC
		internal static Uri GetUrlPath(SPWeb web)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null || spcontext.Web.ID == web.ID)
			{
				return new Uri("Web", UriKind.Relative);
			}
			string text = web.Url + "/_api/Web";
			return new Uri(text, UriKind.Absolute);
		}

		// Token: 0x0600DF97 RID: 57239 RVA: 0x00585500 File Offset: 0x00583700
		internal static Uri GetUrlPath(SPSite site)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null || spcontext.Site.ID == site.ID)
			{
				return new Uri("Site", UriKind.Relative);
			}
			string text = site.Url + "/_api/Site";
			return new Uri(text, UriKind.Absolute);
		}

		// Token: 0x0600DF98 RID: 57240 RVA: 0x00585552 File Offset: 0x00583752
		internal static Uri GetUrlPath(SPList list)
		{
			if (list.IsUserInformationList)
			{
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.s_webAliasUri, "SiteUserInfoList");
			}
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.s_webAliasUri, "Lists(" + SPObjectUrlPath.EncodeODataLiteral(list.ID) + ")");
		}

		// Token: 0x0600DF99 RID: 57241 RVA: 0x00585590 File Offset: 0x00583790
		internal static Uri GetUrlPath(SPView view)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(view.ParentList), "Views(" + SPObjectUrlPath.EncodeODataLiteral(view.ID) + ")");
		}

		// Token: 0x0600DF9A RID: 57242 RVA: 0x005855BC File Offset: 0x005837BC
		internal static Uri GetUrlPath(SPForm form)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(form.ParentList), "Forms(" + SPObjectUrlPath.EncodeODataLiteral(form.ID) + ")");
		}

		// Token: 0x0600DF9B RID: 57243 RVA: 0x005855E8 File Offset: 0x005837E8
		internal static Uri GetUrlPath(SPFolder folder)
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPObjectUrlPath.EnableSPResourcePathKillSwitch, "11/7/2016", "EnableSPResourcePathKillSwitch"))
			{
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(folder.ParentWeb), "GetFolderByServerRelativePath(decodedurl=" + SPObjectUrlPath.EncodeODataLiteral(SPHttpUtility.UrlPathEncode(SPResourcePath.GetDecodedUrlOrDefault(folder.ServerRelativePath), false)) + ")");
			}
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(folder.ParentWeb), "GetFolderByServerRelativeUrl(" + SPObjectUrlPath.EncodeODataLiteral(folder.ServerRelativeUrl) + ")");
		}

		// Token: 0x0600DF9C RID: 57244 RVA: 0x0058566C File Offset: 0x0058386C
		internal static Uri GetUrlPath(SPFile file)
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPObjectUrlPath.EnableSPResourcePathKillSwitch, "11/7/2016", "EnableSPResourcePathKillSwitch"))
			{
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(file.Web), "GetFileByServerRelativePath(decodedurl=" + SPObjectUrlPath.EncodeODataLiteral(SPHttpUtility.UrlPathEncode(SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath), false)) + ")");
			}
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(file.Web), "GetFileByServerRelativeUrl(" + SPObjectUrlPath.EncodeODataLiteral(file.ServerRelativeUrl) + ")");
		}

		// Token: 0x0600DF9D RID: 57245 RVA: 0x005856F0 File Offset: 0x005838F0
		internal static Uri GetUrlPath(SPListItem item)
		{
			SPList parentList = item.ParentList;
			string text;
			if (parentList.HasExternalDataSource)
			{
				text = (string)item["BdcIdentity"];
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(parentList), "GetItemByStringId(" + SPObjectUrlPath.EncodeODataLiteral(text) + ")");
			}
			text = item.ID.ToString(CultureInfo.InvariantCulture);
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(parentList), "Items(" + text + ")");
		}

		// Token: 0x0600DF9E RID: 57246 RVA: 0x00585770 File Offset: 0x00583970
		internal static Uri GetUrlPath(SPRoleAssignment roleAssignment)
		{
			string text = "RoleAssignments/GetByPrincipalId(" + SPObjectUrlPath.EncodeODataLiteral(roleAssignment.Member.ID) + ")";
			SPSecurableObject parentSecurableObject = roleAssignment.ParentSecurableObject;
			SPWeb spweb = parentSecurableObject as SPWeb;
			if (spweb != null)
			{
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(spweb), text);
			}
			SPList splist = parentSecurableObject as SPList;
			if (splist != null)
			{
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(splist), text);
			}
			SPListItem splistItem = (SPListItem)parentSecurableObject;
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(splistItem), text);
		}

		// Token: 0x0600DF9F RID: 57247 RVA: 0x005857E7 File Offset: 0x005839E7
		internal static Uri GetUrlPath(SPUser user)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.s_webAliasUri, "GetUserById(" + SPObjectUrlPath.EncodeODataLiteral(user.ID) + ")");
		}

		// Token: 0x0600DFA0 RID: 57248 RVA: 0x0058580D File Offset: 0x00583A0D
		internal static Uri GetUrlPath(SPGroup group)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.s_webAliasUri, "SiteGroups/GetById(" + SPObjectUrlPath.EncodeODataLiteral(group.ID) + ")");
		}

		// Token: 0x0600DFA1 RID: 57249 RVA: 0x00585834 File Offset: 0x00583A34
		internal static Uri GetUrlPath(SPFeature feature, SPFeatureScope scope, object parent)
		{
			string text = "Features/GetById(" + SPObjectUrlPath.EncodeODataLiteral(feature.DefinitionId) + ")";
			switch (scope)
			{
			case SPFeatureScope.Site:
			{
				SPSite spsite = (SPSite)parent;
				if (spsite.ID != SPContext.Current.Site.ID)
				{
					throw SPUtility.GetStandardArgumentException("feature");
				}
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(spsite), text);
			}
			case SPFeatureScope.Web:
			{
				SPWeb spweb = (SPWeb)parent;
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(spweb), text);
			}
			default:
				throw SPUtility.GetStandardArgumentException("feature");
			}
		}

		// Token: 0x0600DFA2 RID: 57250 RVA: 0x005858CC File Offset: 0x00583ACC
		internal static Uri GetUrlPath(SPEventReceiverDefinition eventReceiver, SPEventHostType hostType, object host)
		{
			string text = "EventReceiver/GetById(" + SPObjectUrlPath.EncodeODataLiteral(eventReceiver.Id) + ")";
			Uri uri;
			switch (hostType)
			{
			case SPEventHostType.Site:
				uri = SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath((SPSite)host), text);
				break;
			case SPEventHostType.Web:
				uri = SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath((SPWeb)host), text);
				break;
			case SPEventHostType.List:
				uri = SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath((SPList)host), text);
				break;
			default:
				throw SPUtility.GetStandardArgumentException("hostType");
			}
			return uri;
		}

		// Token: 0x0600DFA3 RID: 57251 RVA: 0x00585954 File Offset: 0x00583B54
		internal static Uri GetUrlPath(SPRoleDefinition role)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(role.ParentWeb), "RoleDefinitions(" + SPObjectUrlPath.EncodeODataLiteral(role.Id) + ")");
		}

		// Token: 0x0600DFA4 RID: 57252 RVA: 0x00585980 File Offset: 0x00583B80
		internal static Uri GetUrlPath(SPField field)
		{
			SPFieldCollection fields = field.Fields;
			if (fields.List != null)
			{
				return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(fields.List), "Fields(" + SPObjectUrlPath.EncodeODataLiteral(field.Id) + ")");
			}
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(fields.Web), "AvailableFields(" + SPObjectUrlPath.EncodeODataLiteral(field.Id) + ")");
		}

		// Token: 0x0600DFA5 RID: 57253 RVA: 0x005859F4 File Offset: 0x00583BF4
		internal static Uri GetUrlPath(SPContentType contentType)
		{
			Uri uri;
			if (contentType.List == null)
			{
				uri = SPObjectUrlPath.GetUrlPath(contentType.Web);
			}
			else
			{
				uri = SPObjectUrlPath.GetUrlPath(contentType.List);
			}
			return SPObjectUrlPath.AppendUrl(uri, "ContentTypes(" + SPObjectUrlPath.EncodeODataLiteral(contentType.Id.ToString()) + ")");
		}

		// Token: 0x0600DFA6 RID: 57254 RVA: 0x00585A54 File Offset: 0x00583C54
		internal static Uri GetUrlPath(SPUserCustomAction userCustomAction, SPUserCustomActionScope scope, object parent)
		{
			Uri uri;
			switch (scope)
			{
			case SPUserCustomActionScope.Site:
			{
				SPSite spsite = (SPSite)parent;
				uri = SPObjectUrlPath.GetUrlPath(spsite);
				break;
			}
			case SPUserCustomActionScope.Web:
			{
				SPWeb spweb = (SPWeb)parent;
				uri = SPObjectUrlPath.GetUrlPath(spweb);
				break;
			}
			case SPUserCustomActionScope.List:
			{
				SPList splist = (SPList)parent;
				uri = SPObjectUrlPath.GetUrlPath(splist);
				break;
			}
			default:
				throw SPUtility.GetStandardArgumentException("scope");
			}
			return SPObjectUrlPath.AppendUrl(uri, "UserCustomActions(" + SPObjectUrlPath.EncodeODataLiteral(userCustomAction.Id) + ")");
		}

		// Token: 0x0600DFA7 RID: 57255 RVA: 0x00585AD8 File Offset: 0x00583CD8
		internal static Uri GetWebPartDefinitionCanonicalId(SPWebPartDefinition webPart)
		{
			SPLimitedWebPartManager limitedWebPartManager = webPart.LimitedWebPartManager;
			int scope = (int)limitedWebPartManager.Scope;
			string text = string.Concat(new string[]
			{
				"GetFileByServerRelativeUrl(",
				SPObjectUrlPath.EncodeODataLiteral(limitedWebPartManager.ServerRelativeUrl),
				")/GetLimitedWebPartManager(",
				SPObjectUrlPath.EncodeODataLiteral(scope),
				")/WebParts/GetById(",
				SPObjectUrlPath.EncodeODataLiteral(webPart.Id),
				")"
			});
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(limitedWebPartManager.Web), text);
		}

		// Token: 0x0600DFA8 RID: 57256 RVA: 0x00585B58 File Offset: 0x00583D58
		internal static Uri GetUrlPath(SPWorkflowTemplate template)
		{
			SPWeb parentWeb = template.ParentCollection.ParentWeb;
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(parentWeb), "WorkflowTemplates(" + SPObjectUrlPath.EncodeODataLiteral(template.Id) + ")");
		}

		// Token: 0x0600DFA9 RID: 57257 RVA: 0x00585B98 File Offset: 0x00583D98
		internal static Uri GetUrlPath(SPWorkflowAssociation workflowAssociation)
		{
			Uri uri;
			switch (workflowAssociation.ParentCollection.CollectionType)
			{
			case SPWorkflowAssociationCollectionType.List:
			{
				SPList parentList = workflowAssociation.ParentCollection.ParentList;
				uri = SPObjectUrlPath.GetUrlPath(parentList);
				break;
			}
			case SPWorkflowAssociationCollectionType.ContentType:
			{
				SPContentType parentContentType = ((SPContentTypeWorkflowAssociationCollection)workflowAssociation.ParentCollection).ParentContentType;
				uri = SPObjectUrlPath.GetUrlPath(parentContentType);
				break;
			}
			case SPWorkflowAssociationCollectionType.Web:
			{
				SPWeb parentWeb = workflowAssociation.ParentCollection.ParentWeb;
				uri = SPObjectUrlPath.GetUrlPath(parentWeb);
				break;
			}
			default:
				throw SPUtility.GetStandardArgumentException("workflowAssociation");
			}
			return SPObjectUrlPath.AppendUrl(uri, "WorkflowAssociations(" + SPObjectUrlPath.EncodeODataLiteral(workflowAssociation.Id) + ")");
		}

		// Token: 0x0600DFAA RID: 57258 RVA: 0x00585C38 File Offset: 0x00583E38
		internal static Uri GetUrlPath(SPRecycleBinItemCollection collection, SPRecycleBinItem item)
		{
			Uri uri;
			if (collection.Web == null)
			{
				uri = SPObjectUrlPath.GetUrlPath(collection.Site);
			}
			else
			{
				uri = SPObjectUrlPath.GetUrlPath(collection.Web);
			}
			return SPObjectUrlPath.AppendUrl(uri, "RecycleBin(" + SPObjectUrlPath.EncodeODataLiteral(item.ID) + ")");
		}

		// Token: 0x0600DFAB RID: 57259 RVA: 0x00585C87 File Offset: 0x00583E87
		internal static Uri GetUrlPath(SPNavigationNode node)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(node.Navigation.Web), "Navigation/GetNodeById(" + SPObjectUrlPath.EncodeODataLiteral(node.Id) + ")");
		}

		// Token: 0x0600DFAC RID: 57260 RVA: 0x00585CB8 File Offset: 0x00583EB8
		internal static Uri GetUrlPath(SPFieldLink fieldLink)
		{
			SPContentType parent = fieldLink.Parent.Parent;
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(parent), "FieldLinks(" + SPObjectUrlPath.EncodeODataLiteral(fieldLink.Id) + ")");
		}

		// Token: 0x0600DFAD RID: 57261 RVA: 0x00585CF6 File Offset: 0x00583EF6
		internal static Uri GetUrlPath(SPFileVersion fileVersion)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(fileVersion.File), "Versions(" + SPObjectUrlPath.EncodeODataLiteral(fileVersion.ID) + ")");
		}

		// Token: 0x0600DFAE RID: 57262 RVA: 0x00585D22 File Offset: 0x00583F22
		internal static Uri GetUrlPath(SPListTemplate template)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.s_webAliasUri, "ListTemplates(" + SPObjectUrlPath.EncodeODataLiteral(template.Name) + ")");
		}

		// Token: 0x0600DFAF RID: 57263 RVA: 0x00585D48 File Offset: 0x00583F48
		internal static Uri GetUrlPath(SPAttachment_Client attachment)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(attachment.Item), "AttachmentFiles(" + SPObjectUrlPath.EncodeODataLiteral(attachment.FileName) + ")");
		}

		// Token: 0x0600DFB0 RID: 57264 RVA: 0x00585D74 File Offset: 0x00583F74
		internal static Uri GetUrlPath(SPPushNotificationSubscriber subscriber)
		{
			return SPObjectUrlPath.AppendUrl(SPObjectUrlPath.GetUrlPath(subscriber.ParentWeb), "PushNotificationSubscribers(" + SPObjectUrlPath.EncodeODataLiteral(subscriber.StoreItemId.ToString(CultureInfo.InvariantCulture)) + ")");
		}

		// Token: 0x0600DFB1 RID: 57265 RVA: 0x00585DB8 File Offset: 0x00583FB8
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

		// Token: 0x0600DFB2 RID: 57266 RVA: 0x00585E11 File Offset: 0x00584011
		private static string EncodeODataLiteral(Guid value)
		{
			return ODataUtility.EncodeLiteral(value);
		}

		// Token: 0x0600DFB3 RID: 57267 RVA: 0x00585E19 File Offset: 0x00584019
		private static string EncodeODataLiteral(int value)
		{
			return ODataUtility.EncodeLiteral(value);
		}

		// Token: 0x0600DFB4 RID: 57268 RVA: 0x00585E21 File Offset: 0x00584021
		private static string EncodeODataLiteral(string value)
		{
			return ODataUtility.EncodeLiteral(value);
		}

		// Token: 0x04008C9C RID: 35996
		internal const string WebAlias = "Web";

		// Token: 0x04008C9D RID: 35997
		internal const string SiteAlias = "Site";

		// Token: 0x04008C9E RID: 35998
		internal const string MethodName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath";

		// Token: 0x04008C9F RID: 35999
		private static Uri s_webAliasUri = new Uri("Web", UriKind.Relative);

		// Token: 0x04008CA0 RID: 36000
		private static readonly Guid EnableSPResourcePathKillSwitch = new Guid("A7F4CA64-6194-429B-8B99-CA8540501429");
	}
}
