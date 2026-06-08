using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

[ClientCallableObjectFactory(ServerTypeId = "740c6a0b-85e2-48a0-a494-e0f1759d4aa7")]
internal class SPObjectFactory : ClientCallableObjectFactory
{
	internal const string GetCanonicalIdMethodName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId";

	internal const string Farm = "farm";

	internal const string Site = "site";

	internal const string Web = "web";

	internal const string List = "list";

	internal const string ListItem = "item";

	internal const string View = "view";

	internal const string File = "file";

	internal const string Form = "form";

	internal const string Folder = "folder";

	internal const string Field = "field";

	internal const string Feature = "feature";

	internal const string UserCustomAction = "usercustomaction";

	internal const string ContentType = "contenttype";

	internal const string EventReceiver = "eventreceiver";

	internal const string User = "u";

	internal const string Group = "g";

	internal const string RoleDefinition = "rd";

	internal const string RoleAssignment = "ra";

	internal const string WebPartDefinition = "wpd";

	internal const string WorkflowTemplate = "wft";

	internal const string WorkflowAssociation = "wfa";

	internal const string RecycleBinItem = "recyclebinitem";

	internal const string NavigationNode = "navnode";

	internal const string FieldLink = "fl";

	internal const string FileVersion = "fi";

	internal const string PushNotificationSubscriber = "pns";

	internal const string AppInstance = "appinstance";

	internal const string TenantAppInstance = "tenantappinstance";

	internal const string AppSourceInfo = "appsourceinfo";

	internal const string Attachment = "at";

	internal const string ExternalAppPrincipal = "extappp";

	internal const string InternalAppPrincipal = "intapp";

	internal const string Audit = "audit";

	internal const string TimeZone = "timezone";

	internal const string ListTemplate = "listtemp";

	internal const string CustomListTemplate = "clisttemp";

	internal const string ListItemVersion = "liv";

	internal const string Alert = "alert";

	internal const string CheckedOutFile = "cof";

	internal const string GuidFormat = "D";

	private const char WebPartDefinitionIdSeparator = ',';

	private static readonly Guid GetObjectByIdUseResourcePathForFileKillSwitchId = new Guid("D2B2E53E-B65C-41D3-8FAC-CDC22C32F60F");

	private Dictionary<Guid, SPWeb> m_webCache = new Dictionary<Guid, SPWeb>();

	private Dictionary<string, SPList> m_listCache = new Dictionary<string, SPList>();

	private static char[] s_separator = new char[1] { ':' };

	private static char[] s_listItemSubSeparator = new char[1] { ',' };

	private static Guid GetObjectByIdSPSiteInvalidate = new Guid("505b7fdc-eb68-4e39-8226-35e4e7c05d9b");

	public override void Init(string[] objectIdHints)
	{
	}

	private static bool IsValidSite(SPSite site)
	{
		if (site == null)
		{
			ULS.SendTraceTag(6129873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "site object is null");
			return false;
		}
		bool flag = site.ID == SPContext.Current.Site.ID || (site.SiteSubscription != null && SPContext.Current.Site.SiteSubscription != null && SPContext.Current.Site.SiteSubscription.Id.Equals(site.SiteSubscription.Id));
		if (!flag)
		{
			ULS.SendTraceTag(20027016u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidSite: ret = {0}, Site.Id = {1}, SPContext.Current.Site.Id = {2}, Site.SiteSubscription = {3}, SPContext.Current.Site.SiteSubscription = {4}", flag, site.ID, SPContext.Current.Site.ID, (site.SiteSubscription == null) ? "null" : site.SiteSubscription.Id.ToString(), (SPContext.Current.Site.SiteSubscription == null) ? "null" : SPContext.Current.Site.SiteSubscription.Id.ToString());
			flag = SPAppContextSite.IsAccessAllowed(SPContext.Current.Site, site, site.ID.ToString());
		}
		else
		{
			ULS.SendTraceTag(6129874u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site.Id = {0}, SPContext.Current.Site.Id = {1}, Site.SiteSubscription = {2}, SPContext.Current.Site.SiteSubscription = {3}", site.ID, SPContext.Current.Site.ID, site.SiteSubscription, SPContext.Current.Site.SiteSubscription);
		}
		return flag;
	}

	public override object GetObjectById(string id)
	{
		string[] array = id.Split(s_separator, StringSplitOptions.RemoveEmptyEntries);
		object obj = null;
		object obj2 = null;
		for (int i = 0; i < array.Length; i += 2)
		{
			if (i + 1 >= array.Length)
			{
				throw new ArgumentException(SPResource.GetString("InvalidObjectId", id));
			}
			ULS.SendTraceTag(6129875u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Constructing object of type '{0}'", array[i]);
			switch (array[i])
			{
			case "site":
			{
				Guid guid7 = new Guid(array[i + 1]);
				if (guid7 == SPContext.Current.Site.ID)
				{
					obj2 = SPContext.Current.Site;
					break;
				}
				SPSite sPSite6;
				try
				{
					sPSite6 = new SPSite(guid7);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6129876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Error occured when creating the site object [Id = {0}, Error Message = {1}, Details = {2}]", guid7, ex2.Message, ex2.ToString());
					throw CreateInvalidObjectIdException(id, ex2);
				}
				if (!IsValidSite(sPSite6))
				{
					if (SPKillSwitch.IsActivated(GetObjectByIdSPSiteInvalidate, "9/6/2016", "GetObjectByIdSPSiteInvalidate"))
					{
						ULS.SendTraceTag(6129877u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site with [Id = {0}] is not valid", guid7);
						throw CreateInvalidObjectIdException(id);
					}
					if (sPSite6 == null)
					{
						ULS.SendTraceTag(20027020u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site with [Id = {0}] is not valid; AND site was null so nothing to invalidate in the sitecache", guid7);
						throw CreateInvalidObjectIdException(id);
					}
					ULS.SendTraceTag(20027017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site with [Id = {0}] is not valid; invalidating the sitecache and retrying to obtain the site, using Site.Url: {1}, Site.ID: {2}", guid7, sPSite6.Url, sPSite6.ID);
					try
					{
						SPSite.InvalidateCacheEntry(new Uri(sPSite6.Url), guid7);
						sPSite6 = new SPSite(guid7);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(20027018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error occured when invalidating and re-creating the site object [Id = {0}, Error Message = {1}, Details = {2}]", guid7, ex3.Message, ex3.ToString());
						throw CreateInvalidObjectIdException(id, ex3);
					}
					if (!IsValidSite(sPSite6))
					{
						ULS.SendTraceTag(20027019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site with [Id = {0}] is not valid", guid7);
						throw CreateInvalidObjectIdException(id);
					}
				}
				obj2 = sPSite6;
				break;
			}
			case "web":
			{
				Guid guid8 = new Guid(array[i + 1]);
				if (SPContext.Current.Web.ID == guid8)
				{
					obj2 = SPContext.Current.Web;
					break;
				}
				SPWeb value = null;
				if (m_webCache.TryGetValue(guid8, out value) && !value.IsClosed)
				{
					obj2 = value;
					break;
				}
				SPSite sPSite7 = null;
				if (obj != null)
				{
					sPSite7 = obj as SPSite;
				}
				if (sPSite7 == null)
				{
					sPSite7 = SPContext.Current.Site;
				}
				value = sPSite7.OpenWeb(guid8);
				m_webCache[guid8] = value;
				obj2 = value;
				break;
			}
			case "list":
			{
				Guid guid11 = new Guid(array[i + 1]);
				SPWeb sPWeb16 = null;
				if (guid11 == SPContext.Current.Web.UserInfoListId)
				{
					obj2 = SPContext.Current.Web.SiteUserInfoList;
					break;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int j = 0; j <= i + 1; j++)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(s_separator[0]);
					}
					stringBuilder.Append(array[j]);
				}
				if (!m_listCache.TryGetValue(stringBuilder.ToString(), out var value2))
				{
					if (!(obj is SPWeb sPWeb17))
					{
						throw CreateInvalidObjectIdException(id);
					}
					value2 = ((!(guid11 == sPWeb17.UserInfoListId)) ? sPWeb17.Lists.GetById(guid11) : sPWeb17.SiteUserInfoList);
					m_listCache[stringBuilder.ToString()] = value2;
				}
				obj2 = value2;
				break;
			}
			case "appinstance":
			{
				Guid appInstanceId = new Guid(array[i + 1]);
				SPWeb web = obj as SPWeb;
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
				obj2 = appInstance;
				break;
			}
			case "tenantappinstance":
			{
				Guid appInstance2 = new Guid(array[i + 1]);
				SPWeb web3 = obj as SPWeb;
				SPTenantAppInstance tenantAppInstance = TenantAppUtility.GetTenantAppInstance(web3, appInstance2);
				obj2 = tenantAppInstance;
				break;
			}
			case "appsourceinfo":
			{
				Guid sourceInfoId = new Guid(array[i + 1]);
				SPWeb web4 = obj as SPWeb;
				SPApp appBySourceInfoId = SPAppCatalog.GetAppBySourceInfoId(web4, sourceInfoId);
				obj2 = appBySourceInfoId;
				break;
			}
			case "field":
			{
				Guid guid4 = new Guid(array[i + 1]);
				if (obj is SPList)
				{
					SPList sPList2 = (SPList)obj;
					obj2 = sPList2.Fields[guid4];
					break;
				}
				SPWeb sPWeb4 = (SPWeb)obj;
				SPField sPField = sPWeb4.Fields.GetFieldById(guid4, bThrowException: false);
				if (sPField == null)
				{
					sPField = sPWeb4.AvailableFields[guid4];
				}
				obj2 = sPField;
				break;
			}
			case "item":
			{
				SPList sPList7 = (SPList)obj;
				string[] array2 = array[i + 1].Split(s_listItemSubSeparator, StringSplitOptions.RemoveEmptyEntries);
				if ((sPList7.HasExternalDataSource && array2.Length == 0) || (!sPList7.HasExternalDataSource && array2.Length < 2))
				{
					ULS.SendTraceTag(6129878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "List with [Id = {0}] has an external data source and invalid data exists for the list '{1}'", sPList7.ID, array[i + 1]);
					throw CreateInvalidObjectIdException(id);
				}
				int num3 = -1;
				try
				{
					if (sPList7.HasExternalDataSource)
					{
						obj2 = sPList7.GetItemByStringId_Client(array2[0]);
						break;
					}
					num3 = int.Parse(array2[0], CultureInfo.InvariantCulture);
					bool bDatesInUtc = array2[1] == "1";
					obj2 = sPList7.GetItemById_Client(num3, bDatesInUtc);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(6129879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cannot get the listitem with [Id = {0}]", num3);
					throw new SPException(ex.Message, -2130575338);
				}
				break;
			}
			case "view":
			{
				SPList sPList6 = (SPList)obj;
				Guid viewGuid = new Guid(array[i + 1]);
				obj2 = sPList6.GetView(viewGuid);
				break;
			}
			case "form":
			{
				SPList sPList4 = (SPList)obj;
				Guid guid6 = new Guid(array[i + 1]);
				obj2 = null;
				foreach (SPForm form in sPList4.Forms)
				{
					if (form.ID == guid6)
					{
						obj2 = form;
						break;
					}
				}
				break;
			}
			case "feature":
			{
				Guid guid9 = new Guid(array[i + 1]);
				if (obj is SPSite)
				{
					SPSite sPSite9 = (SPSite)obj;
					obj2 = sPSite9.Features[guid9];
					break;
				}
				if (obj is SPWeb)
				{
					SPWeb sPWeb15 = (SPWeb)obj;
					obj2 = sPWeb15.Features[guid9];
					break;
				}
				ULS.SendTraceTag(6129880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for feature [Id = {0}] is not a site or web", guid9);
				throw CreateInvalidObjectIdException(id);
			}
			case "eventreceiver":
			{
				Guid guid5 = new Guid(array[i + 1]);
				if (obj is SPSite)
				{
					SPSite sPSite2 = (SPSite)obj;
					obj2 = sPSite2.EventReceivers[guid5];
					break;
				}
				if (obj is SPWeb)
				{
					SPWeb sPWeb6 = (SPWeb)obj;
					obj2 = sPWeb6.EventReceivers[guid5];
					break;
				}
				if (obj is SPList)
				{
					SPList sPList3 = (SPList)obj;
					obj2 = sPList3.EventReceivers[guid5];
					break;
				}
				ULS.SendTraceTag(6129881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for event [Id = {0}] is not a site, web or list", guid5);
				throw CreateInvalidObjectIdException(id);
			}
			case "folder":
			{
				Guid guid3 = new Guid(array[i + 1]);
				if (!(obj is SPWeb sPWeb3))
				{
					ULS.SendTraceTag(6129882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for folder [Id = {0}] is not a web", guid3);
					throw CreateInvalidObjectIdException(id);
				}
				obj2 = sPWeb3.GetFolder(guid3);
				break;
			}
			case "file":
			{
				string text8 = array[i + 1];
				if (!(obj is SPWeb sPWeb14))
				{
					ULS.SendTraceTag(6129883u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for file [Url = {0}] is not a web", text8);
					throw CreateInvalidObjectIdException(id);
				}
				if (!SPKillSwitch.IsActivated(GetObjectByIdUseResourcePathForFileKillSwitchId, "09/29/2017", "Use SPResourcePath to resolve SPFile reference in GetObjectById"))
				{
					SPResourcePath path = SPResourcePath.FromDecodedUrl(text8);
					obj2 = sPWeb14.GetFile(path);
				}
				else
				{
					obj2 = sPWeb14.GetFile(text8);
				}
				break;
			}
			case "contenttype":
			{
				string text5 = array[i + 1];
				if (obj is SPWeb)
				{
					SPWeb sPWeb11 = (SPWeb)obj;
					obj2 = sPWeb11.ContentTypes.GetById(text5);
					break;
				}
				if (obj is SPList)
				{
					SPList sPList5 = (SPList)obj;
					obj2 = sPList5.ContentTypes.GetById(text5);
					break;
				}
				ULS.SendTraceTag(6129884u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for contentType [Id = {0}] is not a web or list", text5);
				throw CreateInvalidObjectIdException(id);
			}
			case "u":
			{
				string s3 = array[i + 1];
				int num5 = int.Parse(s3, CultureInfo.InvariantCulture);
				if (!(obj is SPSite sPSite8))
				{
					ULS.SendTraceTag(6129885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent site object is null");
					throw CreateInvalidObjectIdException(id);
				}
				if (!IsValidSite(sPSite8))
				{
					ULS.SendTraceTag(6129886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site [Id = {0}] is not valid", sPSite8.ID);
					throw CreateInvalidObjectIdException(id);
				}
				obj2 = ((!(sPSite8.ID == SPContext.Current.Site.ID)) ? sPSite8.RootWeb.SiteUsers.GetByID(num5) : ((num5 != SPContext.Current.Web.CurrentUser.ID) ? SPContext.Current.Web.SiteUsers.GetByID(num5) : SPContext.Current.Web.CurrentUser));
				break;
			}
			case "g":
			{
				string s2 = array[i + 1];
				int id6 = int.Parse(s2, CultureInfo.InvariantCulture);
				if (!(obj is SPSite sPSite4))
				{
					ULS.SendTraceTag(6129887u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent site object is null");
					throw CreateInvalidObjectIdException(id);
				}
				if (!IsValidSite(sPSite4))
				{
					ULS.SendTraceTag(6129888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site [Id = {0}] is not valid", sPSite4.ID);
					throw CreateInvalidObjectIdException(id);
				}
				obj2 = ((!(sPSite4.ID == SPContext.Current.Site.ID)) ? sPSite4.RootWeb.SiteGroups.GetByID(id6) : SPContext.Current.Web.SiteGroups.GetByID(id6));
				break;
			}
			case "ra":
			{
				if (!(obj is SPSecurableObject sPSecurableObject))
				{
					ULS.SendTraceTag(6129889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object is not SPSecurableObject object");
					throw CreateInvalidObjectIdException(id);
				}
				string s = array[i + 1];
				int principalId = int.Parse(s, CultureInfo.InvariantCulture);
				obj2 = sPSecurableObject.RoleAssignments.GetByPrincipalId(principalId);
				break;
			}
			case "rd":
			{
				string text2 = array[i + 1];
				int id3 = int.Parse(text2, CultureInfo.InvariantCulture);
				if (!(obj is SPWeb sPWeb5))
				{
					ULS.SendTraceTag(6129890u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for RoleDefinition [Id = {0}] is not a web", text2);
					throw CreateInvalidObjectIdException(id);
				}
				obj2 = sPWeb5.RoleDefinitions.GetById(id3);
				break;
			}
			case "wpd":
			{
				string text = array[i + 1];
				ParseWebPartDefId(text, out var scope, out var webPartId);
				if (!(obj is SPFile sPFile))
				{
					ULS.SendTraceTag(6129891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for WebPartDefinition [Id = {0}] is not a SPFile object", text);
					throw CreateInvalidObjectIdException(id);
				}
				SPLimitedWebPartManager limitedWebPartManager = sPFile.GetLimitedWebPartManager(scope);
				System.Web.UI.WebControls.WebParts.WebPart webPart = limitedWebPartManager.WebParts[webPartId];
				obj2 = new SPWebPartDefinition(webPartId, webPart, limitedWebPartManager);
				break;
			}
			case "wfa":
			{
				string text7 = array[i + 1];
				Guid associationId = new Guid(text7);
				if (obj is SPWeb)
				{
					SPWeb sPWeb13 = (SPWeb)obj;
					obj2 = sPWeb13.WorkflowAssociations[associationId];
					break;
				}
				if (obj is SPList)
				{
					SPList sPList8 = (SPList)obj;
					obj2 = sPList8.WorkflowAssociations[associationId];
					break;
				}
				if (obj is SPContentType)
				{
					SPContentType sPContentType = (SPContentType)obj;
					obj2 = sPContentType.WorkflowAssociations[associationId];
					break;
				}
				ULS.SendTraceTag(6131712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for WorkflowAssociation [Id = {0}] is not a web, list or contentType", text7);
				throw CreateInvalidObjectIdException(id);
			}
			case "wft":
			{
				string text6 = array[i + 1];
				Guid templateId = new Guid(text6);
				if (!(obj is SPWeb sPWeb12))
				{
					ULS.SendTraceTag(6131713u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for WorkflowTemplate [Id = {0}] is not a web", text6);
					throw CreateInvalidObjectIdException(id);
				}
				obj2 = sPWeb12.WorkflowTemplates[templateId];
				break;
			}
			case "recyclebinitem":
			{
				string text4 = array[i + 1];
				Guid id5 = new Guid(text4);
				if (obj is SPSite)
				{
					SPSite sPSite3 = (SPSite)obj;
					obj2 = sPSite3.RecycleBin.GetItemById(id5);
					break;
				}
				if (obj is SPWeb)
				{
					SPWeb sPWeb10 = (SPWeb)obj;
					obj2 = sPWeb10.RecycleBin.GetItemById(id5);
					break;
				}
				ULS.SendTraceTag(6131714u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for RecycleBinItem [Id = {0}] is not a site or web", text4);
				throw CreateInvalidObjectIdException(id);
			}
			case "navnode":
			{
				string text3 = array[i + 1];
				if (!(obj is SPWeb sPWeb7))
				{
					ULS.SendTraceTag(6131715u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for NavigationNode [Id = {0}] is not a web", text3);
					throw CreateInvalidObjectIdException(id);
				}
				int id4 = int.Parse(text3, CultureInfo.InvariantCulture);
				obj2 = sPWeb7.Navigation.GetNodeById(id4);
				break;
			}
			case "usercustomaction":
			{
				Guid guid = new Guid(array[i + 1]);
				if (obj is SPSite)
				{
					SPSite sPSite = (SPSite)obj;
					obj2 = sPSite.UserCustomActions[guid];
					break;
				}
				if (obj is SPWeb)
				{
					SPWeb sPWeb = (SPWeb)obj;
					obj2 = sPWeb.UserCustomActions[guid];
					break;
				}
				if (obj is SPList)
				{
					SPList sPList = (SPList)obj;
					obj2 = sPList.UserCustomActions[guid];
					break;
				}
				ULS.SendTraceTag(6131716u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for UserCustomAction [Id = {0}] is not a site, web or list", guid);
				throw CreateInvalidObjectIdException(id);
			}
			case "fl":
			{
				Guid guid10 = new Guid(array[i + 1]);
				if (obj is SPContentType)
				{
					SPContentType sPContentType2 = (SPContentType)obj;
					obj2 = sPContentType2.FieldLinks[guid10];
					break;
				}
				ULS.SendTraceTag(6131717u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for FieldLink [Id = {0}] is not a contentType", guid10);
				throw CreateInvalidObjectIdException(id);
			}
			case "fi":
			{
				int num4 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
				if (obj is SPFile)
				{
					SPFile sPFile2 = (SPFile)obj;
					obj2 = sPFile2.Versions.GetVersionFromID(num4);
					break;
				}
				ULS.SendTraceTag(6131718u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for FileVersion [Id = {0}] is not a SPFile", num4);
				throw CreateInvalidObjectIdException(id);
			}
			case "pns":
				if (obj is SPWeb)
				{
					SPWeb web2 = (SPWeb)obj;
					SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(web2);
					if (int.TryParse(array[i + 1], out var result))
					{
						obj2 = sPPushNotificationSubscriberProvider.ReadSubscriber(result);
					}
					break;
				}
				ULS.SendTraceTag(6131719u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for PushNotificationSubscriber is not a web");
				throw CreateInvalidObjectIdException(id);
			case "at":
				if (obj is SPListItem sPListItem2)
				{
					obj2 = sPListItem2.Attachments_Client.GetByFileName(array[i + 1]);
					break;
				}
				ULS.SendTraceTag(6131720u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for Attachment is not a SPListItem");
				throw CreateInvalidObjectIdException(id);
			case "extappp":
			{
				SPAppPrincipalManager manager2 = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
				obj2 = manager2.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromNameIdentifier(array[i + 1]));
				break;
			}
			case "intapp":
			{
				SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
				obj2 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.Internal, SPAppPrincipalName.CreateFromNameIdentifier(array[i + 1]));
				break;
			}
			case "audit":
				if (obj is SPSite)
				{
					SPSite sPSite5 = obj as SPSite;
					obj2 = sPSite5.Audit;
					break;
				}
				ULS.SendTraceTag(6640995u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid audit identity '{0}'", id);
				throw CreateInvalidObjectIdException(id);
			case "timezone":
			{
				int num2 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
				foreach (SPTimeZone globalTimeZone in SPRegionalSettings.GlobalTimeZones)
				{
					if (globalTimeZone.Id == num2)
					{
						obj2 = globalTimeZone;
					}
				}
				if (obj2 == null)
				{
					ULS.SendTraceTag(7608090u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unable to find this timezone id in SPRegionalSettings.GlobalTimeZones. '{0}'", id);
					throw CreateInvalidObjectIdException(id);
				}
				break;
			}
			case "listtemp":
			{
				string keyOrValueToDecode2 = array[i + 1];
				keyOrValueToDecode2 = SPHttpUtility.UrlKeyValueDecode(keyOrValueToDecode2);
				if (obj is SPWeb)
				{
					SPWeb sPWeb9 = obj as SPWeb;
					obj2 = sPWeb9.ListTemplates[keyOrValueToDecode2];
					break;
				}
				ULS.SendTraceTag(18088670u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid list template identity '{0}'", id);
				throw CreateInvalidObjectIdException(id);
			}
			case "clisttemp":
			{
				string keyOrValueToDecode = array[i + 1];
				keyOrValueToDecode = SPHttpUtility.UrlKeyValueDecode(keyOrValueToDecode);
				if (obj is SPWeb)
				{
					SPWeb sPWeb8 = obj as SPWeb;
					SPListTemplateCollection customListTemplates = sPWeb8.Site.GetCustomListTemplates(sPWeb8);
					obj2 = customListTemplates[keyOrValueToDecode];
					break;
				}
				ULS.SendTraceTag(18088671u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid list template identity '{0}'", id);
				throw CreateInvalidObjectIdException(id);
			}
			case "liv":
			{
				int num = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
				if (obj is SPListItem)
				{
					SPListItem sPListItem = (SPListItem)obj;
					obj2 = sPListItem.Versions.GetVersionFromID(num);
					break;
				}
				ULS.SendTraceTag(23962845u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for ListItemVersion [Id = {0}] is not a SPListItem", num);
				throw CreateInvalidObjectIdException(id);
			}
			case "alert":
			{
				Guid guid2 = Guid.Parse(array[i + 1]);
				if (obj is SPUser)
				{
					SPUser sPUser = (SPUser)obj;
					obj2 = sPUser.Alerts[guid2];
					break;
				}
				if (obj is SPWeb)
				{
					SPWeb sPWeb2 = (SPWeb)obj;
					obj2 = sPWeb2.Alerts[guid2];
					break;
				}
				ULS.SendTraceTag(25298335u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for alert [Id = {0}] is not a user or web", guid2);
				throw CreateInvalidObjectIdException(id);
			}
			case "cof":
			{
				int id2 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
				if (obj is SPList)
				{
					SPDocumentLibrary sPDocumentLibrary = obj as SPDocumentLibrary;
					SPCheckedOutFileCollection sPCheckedOutFileCollection = new SPCheckedOutFileCollection(sPDocumentLibrary, sPDocumentLibrary.CheckedOutFiles);
					obj2 = sPCheckedOutFileCollection.GetById(id2);
					break;
				}
				ULS.SendTraceTag(36315542u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid checked out file identity '{0}'", id);
				throw CreateInvalidObjectIdException(id);
			}
			default:
				ULS.SendTraceTag(6131721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid object type '{0}'", array[i]);
				throw CreateInvalidObjectIdException(id);
			}
			obj = obj2;
		}
		return obj2;
	}

	private static ArgumentException CreateInvalidObjectIdException(string id, Exception innerException = null)
	{
		ULS.SendTraceTag(846083190u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "CreateInvalidObjectIdException: The object identity '{0}' is not valid. InnerException: {1}", id, (innerException == null) ? "(null)" : innerException.ToString());
		return new ArgumentException(SPResource.GetString("InvalidObjectId", id));
	}

	private static string CombineId(params string[] parts)
	{
		return AppendId(string.Empty, parts);
	}

	private static string AppendId(string id, params string[] parts)
	{
		StringBuilder stringBuilder = new StringBuilder(id);
		for (int i = 0; i < parts.Length; i++)
		{
			if (string.IsNullOrEmpty(parts[i]))
			{
				throw new ArgumentException();
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(s_separator[0]);
			}
			stringBuilder.Append(parts[i]);
		}
		if (stringBuilder.Length == 0)
		{
			throw new ArgumentException();
		}
		return stringBuilder.ToString();
	}

	internal static string GetSiteCanonicalId(SPSite site)
	{
		return CombineId("site", site.ID.ToString("D"));
	}

	internal static string GetAuditForSiteCanonicalId(SPSite site)
	{
		return CombineId("site", site.ID.ToString("D"), "audit", "0");
	}

	internal static string GetTimeZoneCanonicalId(SPTimeZone timeZone)
	{
		return CombineId("timezone", timeZone.Id.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetWebCanonicalId(SPWeb web)
	{
		return CombineId("site", web.Site.ID.ToString("D"), "web", web.ID.ToString("D"));
	}

	internal static string GetListCanonicalId(SPList list)
	{
		if (list.IsUserInformationList)
		{
			return GetListCanonicalId(list.ID, list.Lists.Web.ID, list.Lists.Web.Site.ID);
		}
		return GetListCanonicalId(list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
	}

	private static string GetListCanonicalId(Guid listId, Guid webId, Guid siteId)
	{
		return CombineId("site", siteId.ToString("D"), "web", webId.ToString("D"), "list", listId.ToString("D"));
	}

	internal static string GetAppInstanceCanonicalId(Guid appInstanceId, Guid inWebId, Guid inSiteId)
	{
		return CombineId("site", inSiteId.ToString("D"), "web", inWebId.ToString("D"), "appinstance", appInstanceId.ToString("D"));
	}

	internal static string GetTenantAppInstanceCanonicalId(Guid appInstanceId, Guid webId, Guid siteId)
	{
		return CombineId("site", siteId.ToString("D"), "web", webId.ToString("D"), "tenantappinstance", appInstanceId.ToString("D"));
	}

	internal static string GetAppCanonicalId(Guid appSourceInfoId, Guid inSiteId)
	{
		return CombineId("site", inSiteId.ToString("D"), "appsourceinfo", appSourceInfoId.ToString("D"));
	}

	internal static string GetViewCanonicalId(SPView view)
	{
		string listCanonicalId = GetListCanonicalId(view.ParentList);
		return AppendId(listCanonicalId, "view", view.ID.ToString("D"));
	}

	internal static string GetListItemCanonicalId(SPListItem item)
	{
		string listCanonicalId = GetListCanonicalId(item.ParentList);
		if (item.ParentList.HasExternalDataSource)
		{
			return AppendId(listCanonicalId, "item", (string)item["BdcIdentity"]);
		}
		return AppendId(listCanonicalId, "item", item.ID.ToString(CultureInfo.InvariantCulture) + "," + (item.ListItems.QueryInternal.DatesInUtc ? "1" : "0"));
	}

	internal static string GetFeatureCanonicalId(SPFeature feature, SPFeatureScope scope, object parent)
	{
		switch (scope)
		{
		case SPFeatureScope.Web:
		{
			SPWeb web = (SPWeb)parent;
			return AppendId(GetWebCanonicalId(web), "feature", feature.DefinitionId.ToString("D"));
		}
		case SPFeatureScope.Site:
		{
			SPSite sPSite = (SPSite)parent;
			if (!IsValidSite(sPSite))
			{
				throw new ArgumentException();
			}
			return CombineId("site", sPSite.ID.ToString("D"), "feature", feature.DefinitionId.ToString("D"));
		}
		default:
			throw new ArgumentException();
		}
	}

	internal static string GetEventReceiverCanonicalId(SPEventReceiverDefinition eventReceiver, SPEventHostType hostType, object host)
	{
		string text = null;
		return hostType switch
		{
			SPEventHostType.Site => AppendId(GetSiteCanonicalId((SPSite)host), "eventreceiver", eventReceiver.Id.ToString()), 
			SPEventHostType.Web => AppendId(GetWebCanonicalId((SPWeb)host), "eventreceiver", eventReceiver.Id.ToString()), 
			SPEventHostType.List => AppendId(GetListCanonicalId((SPList)host), "eventreceiver", eventReceiver.Id.ToString()), 
			_ => throw SPUtility.GetStandardArgumentException("hostType"), 
		};
	}

	internal static string GetFormCanonicalId(SPForm form)
	{
		return AppendId(GetListCanonicalId(form.ParentList), "form", form.ID.ToString("D"));
	}

	internal static string GetFolderCanonicalId(SPFolder folder)
	{
		return AppendId(GetWebCanonicalId(folder.ParentWeb), "folder", folder.UniqueId.ToString("D"));
	}

	internal static string GetFieldCanonicalId(SPField field)
	{
		SPFieldCollection fields = field.Fields;
		if (fields.List != null)
		{
			return AppendId(GetListCanonicalId(fields.List), "field", field.Id.ToString("D"));
		}
		return AppendId(GetWebCanonicalId(fields.Web), "field", field.Id.ToString("D"));
	}

	internal static string GetRelatedFieldCanonicalId(SPRelatedField relatedField)
	{
		return AppendId(GetListCanonicalId(relatedField.ListId, relatedField.WebId, relatedField.LookupList.ParentWeb.Site.ID), "field", relatedField.FieldId.ToString("D"));
	}

	internal static string GetRelatedFieldDataCanonicalId(SPRelatedFieldExtendedData relatedFieldExtendedData)
	{
		return AppendId(GetListCanonicalId(relatedFieldExtendedData.ListId, relatedFieldExtendedData.WebId, relatedFieldExtendedData.SiteId), "field", relatedFieldExtendedData.FieldId.ToString("D"));
	}

	internal static string GetContentTypeCanonicalId(SPContentType contentType)
	{
		if (contentType.List == null)
		{
			return AppendId(GetWebCanonicalId(contentType.Web), "contenttype", contentType.Id.ToString());
		}
		return AppendId(GetListCanonicalId(contentType.List), "contenttype", contentType.Id.ToString());
	}

	internal static string GetFileCanonicalId(SPFile file)
	{
		return AppendId(GetWebCanonicalId(file.Web), "file", SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath));
	}

	internal static string GetUserCanonicalId(SPUser user)
	{
		return CombineId("site", user.SiteId.ToString("D"), "u", user.ID.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetGroupCanonicalId(SPGroup group)
	{
		return CombineId("site", group.ParentWeb.Site.ID.ToString("D"), "g", group.ID.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetRoleDefinitionCanonicalId(SPRoleDefinition role)
	{
		return AppendId(GetWebCanonicalId(role.ParentWeb), "rd", role.Id.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetRoleAssignmentCanonicalId(SPRoleAssignment role)
	{
		SPSecurableObject parentSecurableObject = role.ParentSecurableObject;
		string id = null;
		if (parentSecurableObject is SPWeb)
		{
			id = GetWebCanonicalId((SPWeb)parentSecurableObject);
		}
		else if (parentSecurableObject is SPList)
		{
			id = GetListCanonicalId((SPList)parentSecurableObject);
		}
		else if (parentSecurableObject is SPListItem)
		{
			id = GetListItemCanonicalId((SPListItem)parentSecurableObject);
		}
		return AppendId(id, "ra", role.Member.ID.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetUserCustomActionCanonicalId(SPUserCustomAction userCustomAction, SPUserCustomActionScope scope, object parent)
	{
		switch (scope)
		{
		case SPUserCustomActionScope.Site:
		{
			SPSite sPSite = (SPSite)parent;
			return CombineId("site", sPSite.ID.ToString("D"), "usercustomaction", userCustomAction.Id.ToString("D"));
		}
		case SPUserCustomActionScope.Web:
		{
			SPWeb web = (SPWeb)parent;
			return AppendId(GetWebCanonicalId(web), "usercustomaction", userCustomAction.Id.ToString("D"));
		}
		case SPUserCustomActionScope.List:
		{
			SPList list = (SPList)parent;
			return AppendId(GetListCanonicalId(list), "usercustomaction", userCustomAction.Id.ToString("D"));
		}
		default:
			throw new ArgumentException();
		}
	}

	internal static string GetPushNotificationSubscriberCanonicalId(SPPushNotificationSubscriber subscriber)
	{
		string webCanonicalId = GetWebCanonicalId(subscriber.ParentWeb);
		return AppendId(webCanonicalId, "pns", subscriber.StoreItemId.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetWebPartDefinitionCanonicalId(SPWebPartDefinition webPart)
	{
		SPLimitedWebPartManager limitedWebPartManager = webPart.LimitedWebPartManager;
		string text = ((int)limitedWebPartManager.Scope).ToString(CultureInfo.InvariantCulture) + ',' + webPart.Id.ToString("D");
		return AppendId(GetWebCanonicalId(limitedWebPartManager.Web), "file", limitedWebPartManager.ServerRelativeUrl, "wpd", text);
	}

	private static void ParseWebPartDefId(string strId, out PersonalizationScope scope, out Guid webPartId)
	{
		int num = strId.IndexOf(',');
		if (num <= 0 || num >= strId.Length - 1)
		{
			throw CreateInvalidObjectIdException(strId);
		}
		string s = strId.Substring(0, num);
		string g = strId.Substring(num + 1);
		int num2 = int.Parse(s, CultureInfo.InvariantCulture);
		scope = (PersonalizationScope)num2;
		webPartId = new Guid(g);
	}

	internal static string GetWorkflowTemplateCanonicalId(SPWorkflowTemplate template)
	{
		SPWeb parentWeb = template.ParentCollection.ParentWeb;
		return AppendId(GetWebCanonicalId(parentWeb), "wft", template.Id.ToString("D"));
	}

	internal static string GetWorkflowAssociationCanonicalId(SPWorkflowAssociation workflowAssociation)
	{
		string result = null;
		switch (workflowAssociation.ParentCollection.CollectionType)
		{
		case SPWorkflowAssociationCollectionType.ContentType:
		{
			SPContentType parentContentType = ((SPContentTypeWorkflowAssociationCollection)workflowAssociation.ParentCollection).ParentContentType;
			result = AppendId(GetContentTypeCanonicalId(parentContentType), "wfa", workflowAssociation.Id.ToString("D"));
			break;
		}
		case SPWorkflowAssociationCollectionType.List:
		{
			SPList parentList = workflowAssociation.ParentCollection.ParentList;
			result = AppendId(GetListCanonicalId(parentList), "wfa", workflowAssociation.Id.ToString("D"));
			break;
		}
		case SPWorkflowAssociationCollectionType.Web:
		{
			SPWeb parentWeb = workflowAssociation.ParentCollection.ParentWeb;
			result = AppendId(GetWebCanonicalId(parentWeb), "wfa", workflowAssociation.Id.ToString("D"));
			break;
		}
		}
		return result;
	}

	internal static string GetRecycleBinItemCanonicalId(SPRecycleBinItemCollection collection, SPRecycleBinItem item)
	{
		string text = null;
		if (collection.Web == null)
		{
			return CombineId("site", collection.Site.ID.ToString("D"), "recyclebinitem", item.ID.ToString("D"));
		}
		return AppendId(GetWebCanonicalId(collection.Web), "recyclebinitem", item.ID.ToString("D"));
	}

	internal static string GetNavigationNodeCanonicalId(SPNavigationNode node)
	{
		return AppendId(GetWebCanonicalId(node.Navigation.Web), "navnode", node.Id.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetFieldLinkCanonicalId(SPFieldLink fieldLink)
	{
		return AppendId(GetContentTypeCanonicalId(fieldLink.Parent.Parent), "fl", fieldLink.Id.ToString("D"));
	}

	internal static string GetFileVersionCanonicalId(SPFileVersion fileVersion)
	{
		return AppendId(GetFileCanonicalId(fileVersion.File), "fi", fileVersion.ID.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetListItemVersionCanonicalId(SPListItemVersion listItemVersion)
	{
		return AppendId(GetListItemCanonicalId(listItemVersion.ListItem), "liv", listItemVersion.VersionId.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetAlertCanonicalId(SPAlert alert)
	{
		string text = "";
		text = ((alert.User == null) ? GetWebCanonicalId(alert.Alerts.Web) : GetUserCanonicalId(alert.User));
		return AppendId(text, "alert", alert.ID.ToString("D"));
	}

	internal static string GetCanonicalId(SPAttachment_Client attachment)
	{
		return AppendId(GetListItemCanonicalId(attachment.Item), "at", attachment.FileName);
	}

	internal static string GetCanonicalId(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal.IdentityProvider.IdentityProviderType == SPAppPrincipalIdentityProviderType.External)
		{
			return CombineId("extappp", appPrincipal.NameIdentifier);
		}
		return CombineId("intapp", appPrincipal.NameIdentifier);
	}

	internal static string GetCanonicalId(SPListTemplate listTemplate)
	{
		if (string.IsNullOrEmpty(listTemplate.Name))
		{
			return null;
		}
		string text = SPHttpUtility.UrlKeyValueEncode(listTemplate.Name);
		if (listTemplate.IsCustomTemplate)
		{
			return AppendId(GetWebCanonicalId(listTemplate.Web), "clisttemp", text);
		}
		return AppendId(GetWebCanonicalId(listTemplate.Web), "listtemp", text);
	}

	internal static string GetCheckedOutFileCanonicalId(SPCheckedOutFile checkedOutFile)
	{
		int listItemId = checkedOutFile.ListItemId;
		return AppendId(GetListCanonicalId(checkedOutFile.DocumentLibrary), "cof", listItemId.ToString("D"));
	}
}
