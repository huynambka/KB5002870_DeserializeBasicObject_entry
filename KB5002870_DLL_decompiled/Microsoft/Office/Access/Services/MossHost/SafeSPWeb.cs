using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SafeSPWeb : IDisposable
{
	internal delegate SafeSPWeb CreateFromWeb(SPWeb web);

	private static SPBasePermissions s_AppInstallPermissionMask = (SPBasePermissions)1149437952;

	private SPWeb m_webDontUse;

	private SPWeb Web => m_webDontUse;

	internal Guid ID => Web.ID;

	internal Guid SiteId => Web.Site.ID;

	internal string Name => Web.Name;

	internal Guid AppInstanceId => Web.AppInstanceId;

	internal string Title => Web.Title;

	internal bool Exists => Web.Exists;

	internal SafeSPWeb ParentWeb => new SafeSPWeb(Web.ParentWeb);

	internal string AppDatabaseName => Web.AppDatabaseName;

	internal Guid AppDatabaseServerReferenceId => Web.AppDatabaseServerReferenceId;

	internal string AppDatabaseTargetApplicationId => Web.AppDatabaseTargetApplicationId;

	internal DateTime? AppDatabaseLastAccessedDate => Web.AppDatabaseLastAccessedDate;

	internal SPAppDatabaseStorageState AppDatabaseStorageState => Web.AppDatabaseStorageState;

	internal string Url => Web.Url;

	internal string NonHostHeaderUrl => Web.NonHostHeaderUrl;

	internal string ServerRelativeUrl => Web.ServerRelativeUrl;

	internal CultureInfo UICulture => Web.UICulture;

	internal IEnumerable<CultureInfo> SupportedUICultures => Web.SupportedUICultures;

	internal int UIVersion => Web.UIVersion;

	internal SPRegionalSettings RegionalSettings => Web.RegionalSettings;

	internal SPPropertyBag Properties => Web.Properties;

	internal Hashtable AllProperties => Web.AllProperties;

	internal SPListCollection Lists => Web.Lists;

	internal SPUser CurrentUser => Web.CurrentUser;

	internal SPList SiteUserInfoList => Web.SiteUserInfoList;

	internal SPFeatureCollection Features => Web.Features;

	internal SPBasePermissions EffectiveBasePermissions => ((SPSecurableObject)Web).EffectiveBasePermissions;

	internal SPFolder RootFolder => Web.RootFolder;

	internal SPFolderCollection Folders => Web.Folders;

	internal bool AllowUnsafeUpdates
	{
		get
		{
			return Web.AllowUnsafeUpdates;
		}
		set
		{
			Web.AllowUnsafeUpdates = value;
		}
	}

	internal SafeSPContext Context => new SafeSPContext(SPContext.GetContext(Web));

	internal SPWebCollection Webs => Web.Webs;

	internal string LayoutsFolder => SPUtility.GetLayoutsFolder(Web.Site);

	internal SafeSPSite Site => SafeSPSite.GetSiteFromWeb(this);

	internal SPEventReceiverDefinitionCollection EventReceivers => Web.EventReceivers;

	internal string Template => Web.WebTemplate;

	internal uint Language => Web.Language;

	internal SPUserCollection SiteUsers => Web.SiteUsers;

	internal bool IsAppWeb => Web.IsAppWeb;

	internal bool IsAccessWeb => Web.WebTemplate == "ACCSVC";

	internal int ClientTag => Web.ParentWeb.ClientTag;

	internal int LocaleId => Web.Locale.LCID;

	internal Guid SubscriptionId
	{
		get
		{
			if (Site.SiteSubscription == null)
			{
				return Guid.Empty;
			}
			return Site.SiteSubscription.Id.Id;
		}
	}

	internal SPGroupCollection SiteGroups => Web.SiteGroups;

	internal SPRoleAssignmentCollection RoleAssignments => ((SPSecurableObject)Web).RoleAssignments;

	internal bool HasUniqueRoleAssignments => ((SPSecurableObject)Web).HasUniqueRoleAssignments;

	internal bool HasUniqueRoleDefinitions => Web.HasUniqueRoleDefinitions;

	internal SPRoleDefinitionCollection RoleDefinitions => Web.RoleDefinitions;

	private SafeSPWeb(SPWeb spweb)
	{
		m_webDontUse = spweb;
	}

	private static SafeSPWeb CreateFromSiteRootWeb(SPWeb web)
	{
		return new SafeSPWeb(web);
	}

	internal static SafeSPWeb GetSiteRootWeb(SafeSPSite safeSite)
	{
		return safeSite.GetRootWeb(CreateFromSiteRootWeb);
	}

	internal static SafeSPWeb GetSiteOpenWeb(SafeSPSite safeSite)
	{
		return safeSite.OpenSafeWeb(CreateFromSiteRootWeb);
	}

	internal static SafeSPWeb GetSiteOpenWeb(SafeSPSite safeSite, Guid guid)
	{
		return safeSite.OpenSafeWeb(CreateFromSiteRootWeb, guid);
	}

	internal static SafeSPWeb GetSiteOpenWeb(SafeSPSite safeSite, string url)
	{
		return safeSite.OpenSafeWeb(CreateFromSiteRootWeb, url);
	}

	internal SafeSPWeb(SafeSPWeb safeweb)
	{
		m_webDontUse = safeweb.Web;
	}

	internal SafeSPWeb(SPContext context)
	{
		m_webDontUse = context.Web;
	}

	internal SafeSPWeb(SPItemEventProperties properties)
	{
		m_webDontUse = properties.OpenWeb();
	}

	internal SafeSPWeb(SPWebProvisioningProperties properties)
	{
		m_webDontUse = properties.Web;
	}

	internal SafeSPWeb(SPWebEventProperties properties)
	{
		m_webDontUse = properties.Web;
	}

	internal SafeSPWeb(SafeSPSite site, string appName)
	{
		m_webDontUse = site.AllWebs[appName];
	}

	internal SafeSPWeb(SafeSPSite site, Guid id)
	{
		m_webDontUse = site.AllWebs[id];
	}

	internal SafeSPWeb(SPFile file)
	{
		m_webDontUse = file.Web;
	}

	internal SafeSPWeb(HttpContext httpContext)
	{
		m_webDontUse = SPControl.GetContextWeb(httpContext);
	}

	internal bool TrySetAppDatabaseStorageState(SPAppDatabaseStorageState expectedState, SPAppDatabaseStorageState newState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		bool success = false;
		SecurityUtilities.RunWithAllowUnsafeUpdates(Web, delegate
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			success = Web.TrySetAppDatabaseStorageState(expectedState, newState);
		});
		ULS.SendTraceTag(4494593u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SafeSPWeb.TrySetAppDatabaseStorageState: WebId='{0}'; ExpectedState='{1}'; NewState='{2}'; Success='{3}'", Web.ID, expectedState, newState, success);
		return success;
	}

	internal bool TrySetAppDatabaseAsAccessed()
	{
		bool success = false;
		SecurityUtilities.RunWithAllowUnsafeUpdates(Web, delegate
		{
			success = Web.TrySetAppDatabaseAsAccessed();
		});
		ULS.SendTraceTag(4494594u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SafeSPWeb.TrySetAppDatabaseAsAccessed: WebId='{0}'; Success='{1}'", Web.ID, success);
		return success;
	}

	internal bool DoesUserHavePermissions(SPBasePermissions perms)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((SPSecurableObject)Web).DoesUserHavePermissions(perms);
	}

	internal SafeSPSite GetSite(SafeSPSite.CreateFromWeb funcCreateSiteFromWeb)
	{
		return funcCreateSiteFromWeb(Web.Site);
	}

	internal void Update()
	{
		Web.Update();
	}

	internal void Delete()
	{
		Web.Delete();
	}

	internal SafeSPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
	{
		return new SafeSPWeb(Web.Webs.Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere));
	}

	internal string GetFileAsString(string url)
	{
		return Web.GetFileAsString(url);
	}

	internal SPFolder GetFolder(string url)
	{
		return Web.GetFolder(url);
	}

	internal string ProcessBatchData(string batchData)
	{
		return Web.ProcessBatchData(batchData);
	}

	internal SPList GetCatalog(SPListTemplateType typeCatalog)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Web.GetCatalog(typeCatalog);
	}

	internal SPFile GetFile(string url)
	{
		return Web.GetFile(url);
	}

	internal void ApplyWebTemplate(string webTemplate)
	{
		Web.ApplyWebTemplate(webTemplate);
	}

	internal void ApplyWebTemplate(SPWebTemplate webTemplate)
	{
		Web.ApplyWebTemplate(webTemplate);
	}

	internal void BypassUseRemoteApis()
	{
		Web.BypassUseRemoteApis();
	}

	public void Dispose()
	{
		Web.Dispose();
	}

	internal SPWebTemplateCollection GetAvailableWebTemplates(uint lcid)
	{
		return Web.GetAvailableWebTemplates(lcid);
	}

	internal void ApplyTheme(SPTheme theme, bool shareGenerated)
	{
		theme.ApplyTo(Web, shareGenerated);
	}

	internal SPAppInstance LoadAndInstallAppInSpecifiedLocale(Stream stream, int installationLocaleLCID)
	{
		return Web.LoadAndInstallAppInSpecifiedLocale(stream, installationLocaleLCID);
	}

	internal void SetContextWeb(HttpContext context)
	{
		SPControl.SetContextWeb(context, Web);
	}

	internal SafeSPContext GetContext()
	{
		return new SafeSPContext(SPContext.GetContext(Web));
	}

	internal SPSecurableObject GetSecurableObject()
	{
		return (SPSecurableObject)(object)Web;
	}

	internal SPAppInstance GetAppInstance(Guid appInstanceId)
	{
		return SPAppCatalog.GetAppInstance(Web, appInstanceId);
	}

	internal SPAppInstance GetAppInstanceForAppWeb()
	{
		return SPAppCatalog.GetAppInstanceForAppWeb(Web);
	}

	internal bool CheckInstallRights()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Enum)EffectiveBasePermissions).HasFlag((Enum)(object)s_AppInstallPermissionMask);
	}

	internal void BreakRoleInheritance(bool copyRoleAssignments)
	{
		((SPSecurableObject)Web).BreakRoleInheritance(copyRoleAssignments);
	}
}
