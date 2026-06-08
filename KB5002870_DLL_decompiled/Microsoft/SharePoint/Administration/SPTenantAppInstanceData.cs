using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPTenantAppInstanceData
{
	[DataContract]
	internal class SiteCollection
	{
		[DataMember]
		internal string Url { get; set; }

		[DataMember]
		internal Guid Id { get; set; }

		internal SiteCollection(string url, Guid id)
		{
			Url = url;
			Id = id;
		}
	}

	internal DateTime? TenantAppInstanceDataUpdateTime { get; private set; }

	[DataMember]
	internal List<string> ManagedPaths { get; set; }

	[DataMember]
	internal List<string> SiteTemplates { get; set; }

	[DataMember]
	internal List<SiteCollection> SiteCollections { get; set; }

	[DataMember]
	internal int SitePermission { get; set; }

	[DataMember]
	internal int WebPermission { get; set; }

	internal SPTenantAppInstanceData(SPSite site, Guid appInstanceId)
	{
		SprocWrappers.GetTenantAppDataForInstance(site.SqlSession, site.ID, appInstanceId, out var tenantAppDataUpdateTime, out var tenantAppData);
		TenantAppInstanceDataUpdateTime = tenantAppDataUpdateTime;
		ManagedPaths = null;
		SiteTemplates = null;
		SiteCollections = null;
		if (!string.IsNullOrEmpty(tenantAppData))
		{
			SPTenantAppInstanceData sPTenantAppInstanceData = null;
			try
			{
				sPTenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(tenantAppData);
			}
			catch (SerializationException)
			{
				ULS.SendTraceTag(1364574u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to deserialize tenant app data: {0}", tenantAppData);
			}
			if (sPTenantAppInstanceData != null)
			{
				ManagedPaths = sPTenantAppInstanceData.ManagedPaths;
				SiteTemplates = sPTenantAppInstanceData.SiteTemplates;
				SiteCollections = sPTenantAppInstanceData.SiteCollections;
			}
		}
	}

	internal SPTenantAppInstanceData(List<string> managedPaths, List<string> siteTemplates, ListItemCollection siteCollections)
	{
		TenantAppInstanceDataUpdateTime = null;
		ManagedPaths = managedPaths;
		SiteTemplates = siteTemplates;
		SiteCollections = null;
		if (siteCollections == null)
		{
			return;
		}
		SiteCollections = new List<SiteCollection>();
		foreach (ListItem siteCollection in siteCollections)
		{
			SiteCollection item = new SiteCollection(id: new Guid(siteCollection.Value), url: siteCollection.Text);
			SiteCollections.Add(item);
		}
	}

	internal static string CombineWebTemplateName(int webTemplateId, int webTemplateConfigurationId)
	{
		return webTemplateId.ToString(CultureInfo.InvariantCulture) + "#" + webTemplateConfigurationId.ToString(CultureInfo.InvariantCulture);
	}

	internal bool ShouldApplyTo(string siteServerRelativeUrl, string siteFullUrl, Guid siteId, string templateName)
	{
		if (siteServerRelativeUrl != null && ManagedPaths != null)
		{
			if (!siteServerRelativeUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw SPUtility.GetStandardArgumentException("siteServerRelativeUrl");
			}
			string text = siteServerRelativeUrl.Substring(1);
			foreach (string managedPath in ManagedPaths)
			{
				if (text.StartsWith(managedPath, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		if (templateName != null && SiteTemplates != null)
		{
			foreach (string siteTemplate in SiteTemplates)
			{
				if (siteTemplate.Equals(templateName, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		if (SiteCollections != null)
		{
			foreach (SiteCollection siteCollection in SiteCollections)
			{
				if ((siteFullUrl != null && siteCollection.Url != null && siteCollection.Url.Equals(siteFullUrl, StringComparison.Ordinal)) || (siteCollection.Id != Guid.Empty && siteCollection.Id == siteId))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void SetWebPermission(SPWeb web, SPAppInstance appInstance)
	{
		SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
		SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = sPAppPrincipalPermissionsManager.GetAppPrincipalAndPermissions(appInstance.AppPrincipalId);
		if (appPrincipalAndPermissions != null)
		{
			SPAppPrincipalScopedPermission sPAppPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission perm) => perm.WebId == Guid.Empty);
			if (sPAppPrincipalScopedPermission != null)
			{
				SitePermission = (int)sPAppPrincipalScopedPermission.Permission.PermissionKind;
			}
			sPAppPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault((SPAppPrincipalScopedPermission perm) => perm.WebId == web.ID && perm.ListId == Guid.Empty);
			if (sPAppPrincipalScopedPermission != null)
			{
				WebPermission = (int)sPAppPrincipalScopedPermission.Permission.PermissionKind;
			}
		}
	}
}
