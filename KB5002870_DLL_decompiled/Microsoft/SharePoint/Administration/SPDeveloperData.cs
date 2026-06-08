using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPDeveloperData
{
	private const string ProductIdFieldName = "ProductId";

	private const string AppVersionFieldName = "AppVersion";

	private const string AppParentWebIdFieldName = "AppParentWebId";

	private const string AppInstanceIdFieldName = "AppInstanceId";

	private const string ViewFieldRefString = "<FieldRef Name='{0}' />";

	private const string FolderNameFormatStr = "{0}_{1}_{2}";

	private const string DraftAppsListUrlResourceToken = "$Resources:AppDevelopmentCore,DraftAppsListUrl;";

	private const string DeveloperResourceFile = "AppDevelopmentCore";

	private const string AppDocLibUrlResourceToken = "$Resources:AppDevelopmentCore,DocLibUrl;";

	private const string ListFolderResourceToken = "$Resources:core,lists_Folder;";

	private const string CoreResourceFile = "core";

	private const string DeveloperSitePropertyName = "b_DeveloperSite";

	private const string AppProductIdPropertyName = "ProductId";

	private const string AppVersionPropertyName = "Version";

	private const int DraftAppsRowLimit = 100;

	private const string GetDraftAppQueryFormat = "<Where><Eq><FieldRef Name='AppInstanceId' /><Value Type='Guid'>{0}</Value></Eq></Where>";

	private Guid ProductIdFieldId = new Guid("d08e789c-0b0a-4779-ab1c-32ab4ca6b2c3");

	private Guid AppNameFieldId = new Guid("91a39fdb-3417-41e1-81aa-bf989bff000e");

	private Guid AppVersionFieldId = new Guid("9834a3a3-9752-47e7-b186-9273e8f92624");

	private Guid AppInstanceIdFieldId = new Guid("16691B5C-6607-11E0-8D88-268CDFD72085");

	private Guid AppParentWebIdFieldId = new Guid("27ED35A2-6607-11E0-825D-2E8CDFD72085");

	private Guid AppCreatedDateFieldId = new Guid("8c06beca-0777-48f7-91c7-6da68bc07b69");

	private Guid AppModifiedDateFieldId = new Guid("28cf69c5-fa48-462a-b5cd-27b6f9d2bd5f");

	private Guid AppModifiedByFieldId = new Guid("d31655d1-1d5b-4511-95a1-7a09e9b75bf2");

	private Guid AppLaunchUrlFieldId = new Guid("E7BCB2BA-BC13-11E0-8882-62344924019B");

	private bool m_IsDirty;

	private Guid m_SiteId = Guid.Empty;

	private Guid m_WebId = Guid.Empty;

	private List<SPDraftApp> m_DraftApps;

	internal IEnumerable<SPDraftApp> DraftApps
	{
		get
		{
			if (m_IsDirty || m_DraftApps == null)
			{
				m_DraftApps = GetDraftApps();
				m_IsDirty = false;
			}
			return m_DraftApps;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "The specified argument is null")]
	[ClientCallable]
	internal static bool IsDeveloperSite([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		ULS.SendTraceTag(86283u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN IsDeveloperWeb");
		return site.Features[FeatureIds.Developer] != null;
	}

	internal static SPDeveloperData GetSPDeveloperData(SPSite site, SPWeb web)
	{
		ULS.SendTraceTag(86274u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN GetSPDeveloperData");
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(0u, ULSCat.msoulscat_WSS_AppDeployment, "site", typeof(ArgumentNullException));
		}
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(0u, ULSCat.msoulscat_WSS_AppDeployment, "web", typeof(ArgumentNullException));
		}
		if (IsDeveloperSite(site))
		{
			ULS.SendTraceTag(86275u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT GetSPDeveloperData");
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			return new SPDeveloperData(site.ID, web.ID);
		}
		ULS.SendTraceTag(86276u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT GetSPDeveloperData with SPDeveloperData object = null");
		return null;
	}

	internal void AddToDraftApps(Guid appInstanceId)
	{
		ULS.SendTraceTag(86277u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN AddorUpdateDraftApp");
		Guid guid = Guid.Empty;
		Version version = null;
		string text = string.Empty;
		string title = string.Empty;
		SPAppInstance byId = SPAppInstance.GetById(m_SiteId, m_WebId, appInstanceId);
		if (byId != null)
		{
			guid = byId.App.ProductId;
			version = byId.App.Version;
			text = ((byId.AppWebFullUrl != null) ? byId.AppWebFullUrl.AbsoluteUri : string.Empty);
			title = byId.Title;
			if (!byId.App.Source.Equals(SPAppSource.DeveloperSite) && !byId.App.Source.Equals(SPAppSource.ObjectModel) && !byId.App.Source.Equals(SPAppSource.RemoteObjectModel))
			{
				return;
			}
		}
		if (guid == Guid.Empty)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(0u, ULSCat.msoulscat_WSS_AppDeployment, "productId", typeof(SPException));
		}
		using (SPSite sPSite = new SPSite(m_SiteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(m_WebId);
			SPList listByUrlResourceToken = GetListByUrlResourceToken(sPSite.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
			SPListItem draftApp = GetDraftApp(listByUrlResourceToken, appInstanceId);
			if (draftApp != null)
			{
				draftApp[AppVersionFieldId] = version.ToString();
				draftApp[AppInstanceIdFieldId] = appInstanceId;
				draftApp[AppNameFieldId] = byId.Title.Trim();
				if (new Guid((string)draftApp[AppParentWebIdFieldId]) != sPWeb.ID)
				{
					draftApp[AppParentWebIdFieldId] = sPWeb.ID;
				}
				draftApp.Update();
				m_IsDirty = true;
			}
			else
			{
				AddNewApp(listByUrlResourceToken, guid, version, title, appInstanceId, byId);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			using SPSite sPSite2 = new SPSite(text);
			using SPWeb sPWeb2 = sPSite2.OpenWeb();
			if (!sPWeb2.AllProperties.ContainsKey("ProductId"))
			{
				sPWeb2.AllProperties.Add("ProductId", guid.ToString());
			}
			else
			{
				sPWeb2.AllProperties["ProductId"] = guid.ToString();
			}
			if (!sPWeb2.AllProperties.ContainsKey("Version"))
			{
				sPWeb2.AllProperties.Add("Version", version.ToString());
			}
			else
			{
				sPWeb2.AllProperties["Version"] = version.ToString();
			}
			sPWeb2.Update();
		}
		ULS.SendTraceTag(86280u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT AddToDraftApps");
	}

	internal void AddToDraftApps(Guid productId, Version appVersion, string appTitle, Guid instanceId)
	{
		ULS.SendTraceTag(1341067u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN AddorUpdateDraftApp from Manual Deploy");
		if (productId == Guid.Empty)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(0u, ULSCat.msoulscat_WSS_AppDeployment, "productId", typeof(SPException));
		}
		AddOrUpdateAppEntry(appVersion, appTitle, productId, instanceId);
		ULS.SendTraceTag(1341068u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT AddToDraftApps");
	}

	internal static void RemoveFromDraftApps(SPSite site, Guid appInstanceId)
	{
		using (new SPMonitoredScope("SPDeveloperData.RemoveFromDraftApps"))
		{
			if (IsDeveloperSite(site))
			{
				SPList listByUrlResourceToken = GetListByUrlResourceToken(site.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
				SPListItem draftApp = GetDraftApp(listByUrlResourceToken, appInstanceId);
				if (draftApp != null)
				{
					ULS.SendTraceTag(2123676u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Concat("Removing item with appInstanceId [", appInstanceId, "] from My Apps list."));
					draftApp.Delete();
				}
				else
				{
					ULS.SendTraceTag(2123677u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Concat("An item with appInstanceId [", appInstanceId, "] was not found. Exiting silently."));
				}
			}
			else
			{
				ULS.SendTraceTag(2242689u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Concat("Site [", site.ID, "] is not a developer site. Exiting silently."));
			}
		}
	}

	private void AddOrUpdateAppEntry(Version versionToWrite, string appTitle, Guid productId, Guid instanceId)
	{
		ULS.SendTraceTag(1401154u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN AddOrUpdateAppEntry");
		using (SPSite sPSite = new SPSite(m_SiteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(m_WebId);
			SPList listByUrlResourceToken = GetListByUrlResourceToken(sPSite.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
			SPListItem draftApp = GetDraftApp(listByUrlResourceToken, instanceId);
			if (draftApp != null)
			{
				ULS.SendTraceTag(1702030u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Updating existing entry.");
				draftApp[AppVersionFieldId] = versionToWrite.ToString();
				draftApp[AppParentWebIdFieldId] = sPWeb.ID;
				draftApp[AppNameFieldId] = appTitle;
				draftApp[AppInstanceIdFieldId] = instanceId;
				draftApp.Update();
				m_IsDirty = true;
			}
			else
			{
				ULS.SendTraceTag(1702031u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Adding new entry.");
				AddNewApp(listByUrlResourceToken, productId, versionToWrite, appTitle, instanceId, null);
			}
		}
		ULS.SendTraceTag(1401155u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT AddOrUpdateAppEntry");
	}

	private SPDeveloperData(Guid siteId, Guid webId)
	{
		ULS.SendTraceTag(86281u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN SPDeveloperData constructor");
		m_SiteId = siteId;
		m_WebId = webId;
		ULS.SendTraceTag(86282u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT SPDeveloperData constructor");
	}

	private List<SPDraftApp> GetDraftApps()
	{
		ULS.SendTraceTag(86287u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN GetDraftApps");
		List<SPDraftApp> list = new List<SPDraftApp>();
		using (SPSite sPSite = new SPSite(m_SiteId))
		{
			using (sPSite.OpenWeb(m_WebId))
			{
				SPList listByUrlResourceToken = GetListByUrlResourceToken(sPSite.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
				SPQuery sPQuery = new SPQuery();
				sPQuery.Query = string.Empty;
				string text = string.Empty;
				SPViewFieldCollection viewFields = listByUrlResourceToken.Views[0].ViewFields;
				viewFields.Add(listByUrlResourceToken.Fields[ProductIdFieldId]);
				viewFields.Add(listByUrlResourceToken.Fields[AppInstanceIdFieldId]);
				viewFields.Add(listByUrlResourceToken.Fields[AppParentWebIdFieldId]);
				viewFields.Add(listByUrlResourceToken.Fields[AppCreatedDateFieldId]);
				viewFields.Add(listByUrlResourceToken.Fields[AppModifiedDateFieldId]);
				viewFields.Add(listByUrlResourceToken.Fields[AppModifiedByFieldId]);
				viewFields.Add(listByUrlResourceToken.Fields[AppLaunchUrlFieldId]);
				foreach (string item2 in viewFields)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' />", new object[1] { item2 });
					text += text3;
				}
				sPQuery.ViewFields = text;
				sPQuery.RowLimit = 100u;
				sPQuery.ViewFieldsOnly = true;
				foreach (SPListItem item3 in listByUrlResourceToken.GetItems(sPQuery))
				{
					SPDraftApp item = new SPDraftApp(new Guid((string)item3[ProductIdFieldId]), (string)item3[AppVersionFieldId], (string)item3[AppNameFieldId], new Guid((string)item3[AppInstanceIdFieldId]), new Guid((string)item3[AppParentWebIdFieldId]), (DateTime)item3[AppCreatedDateFieldId], (DateTime)item3[AppModifiedDateFieldId], (string)item3[AppModifiedByFieldId], (string)item3[AppLaunchUrlFieldId]);
					list.Add(item);
				}
			}
		}
		ULS.SendTraceTag(86288u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT GetDraftApps");
		return list;
	}

	private static SPListItem GetDraftApp(SPList draftAppSPList, Guid instanceId)
	{
		ULS.SendTraceTag(86289u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN GetDraftApp");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name='AppInstanceId' /><Value Type='Guid'>{0}</Value></Eq></Where>", new object[1] { instanceId });
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = draftAppSPList.GetItems(sPQuery);
		if (items.Count == 0)
		{
			return null;
		}
		return items[0];
	}

	private void AddNewApp(SPList draftAppSPList, Guid productId, Version appVersion, string title, Guid instanceId, SPAppInstance appInstance)
	{
		SPListItem sPListItem = draftAppSPList.AddItem();
		sPListItem["ProductId"] = productId;
		sPListItem[AppVersionFieldId] = appVersion.ToString();
		sPListItem[AppParentWebIdFieldId] = m_WebId;
		sPListItem[AppNameFieldId] = title;
		sPListItem[AppInstanceIdFieldId] = instanceId;
		if (appInstance != null)
		{
			sPListItem[AppNameFieldId] = appInstance.Title;
			sPListItem[AppLaunchUrlFieldId] = appInstance.LaunchUrl.ToString();
		}
		sPListItem.Update();
		m_IsDirty = true;
	}

	private static SPList GetListByUrlResourceToken(SPWeb web, string listUrlResourceToken, string resourceFileName)
	{
		string baseUrlPath = SPUrlUtility.CombineUrl(web.Url, SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", web.Language));
		string localizedString = SPUtility.GetLocalizedString(listUrlResourceToken, resourceFileName, web.Language);
		return web.GetList(web.GetServerRelativeUrlFromUrl(SPUrlUtility.CombineUrl(baseUrlPath, localizedString)));
	}
}
