using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006C5 RID: 1733
	[DataContract]
	internal sealed class SPTenantAppInstanceData
	{
		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x060043F0 RID: 17392 RVA: 0x0021A158 File Offset: 0x00218358
		// (set) Token: 0x060043F1 RID: 17393 RVA: 0x0021A160 File Offset: 0x00218360
		internal DateTime? TenantAppInstanceDataUpdateTime { get; private set; }

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x060043F2 RID: 17394 RVA: 0x0021A169 File Offset: 0x00218369
		// (set) Token: 0x060043F3 RID: 17395 RVA: 0x0021A171 File Offset: 0x00218371
		[DataMember]
		internal List<string> ManagedPaths { get; set; }

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x060043F4 RID: 17396 RVA: 0x0021A17A File Offset: 0x0021837A
		// (set) Token: 0x060043F5 RID: 17397 RVA: 0x0021A182 File Offset: 0x00218382
		[DataMember]
		internal List<string> SiteTemplates { get; set; }

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x0021A18B File Offset: 0x0021838B
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x0021A193 File Offset: 0x00218393
		[DataMember]
		internal List<SPTenantAppInstanceData.SiteCollection> SiteCollections { get; set; }

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x0021A19C File Offset: 0x0021839C
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x0021A1A4 File Offset: 0x002183A4
		[DataMember]
		internal int SitePermission { get; set; }

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x060043FA RID: 17402 RVA: 0x0021A1AD File Offset: 0x002183AD
		// (set) Token: 0x060043FB RID: 17403 RVA: 0x0021A1B5 File Offset: 0x002183B5
		[DataMember]
		internal int WebPermission { get; set; }

		// Token: 0x060043FC RID: 17404 RVA: 0x0021A1C0 File Offset: 0x002183C0
		internal SPTenantAppInstanceData(SPSite site, Guid appInstanceId)
		{
			DateTime? dateTime;
			string text;
			SprocWrappers.GetTenantAppDataForInstance(site.SqlSession, site.ID, appInstanceId, out dateTime, out text);
			this.TenantAppInstanceDataUpdateTime = dateTime;
			this.ManagedPaths = null;
			this.SiteTemplates = null;
			this.SiteCollections = null;
			if (!string.IsNullOrEmpty(text))
			{
				SPTenantAppInstanceData sptenantAppInstanceData = null;
				try
				{
					sptenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(text);
				}
				catch (SerializationException)
				{
					ULS.SendTraceTag(1364574U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to deserialize tenant app data: {0}", new object[] { text });
				}
				if (sptenantAppInstanceData != null)
				{
					this.ManagedPaths = sptenantAppInstanceData.ManagedPaths;
					this.SiteTemplates = sptenantAppInstanceData.SiteTemplates;
					this.SiteCollections = sptenantAppInstanceData.SiteCollections;
				}
			}
		}

		// Token: 0x060043FD RID: 17405 RVA: 0x0021A278 File Offset: 0x00218478
		internal SPTenantAppInstanceData(List<string> managedPaths, List<string> siteTemplates, ListItemCollection siteCollections)
		{
			this.TenantAppInstanceDataUpdateTime = null;
			this.ManagedPaths = managedPaths;
			this.SiteTemplates = siteTemplates;
			this.SiteCollections = null;
			if (siteCollections != null)
			{
				this.SiteCollections = new List<SPTenantAppInstanceData.SiteCollection>();
				foreach (object obj in siteCollections)
				{
					ListItem listItem = (ListItem)obj;
					Guid guid = new Guid(listItem.Value);
					SPTenantAppInstanceData.SiteCollection siteCollection = new SPTenantAppInstanceData.SiteCollection(listItem.Text, guid);
					this.SiteCollections.Add(siteCollection);
				}
			}
		}

		// Token: 0x060043FE RID: 17406 RVA: 0x0021A32C File Offset: 0x0021852C
		internal static string CombineWebTemplateName(int webTemplateId, int webTemplateConfigurationId)
		{
			return webTemplateId.ToString(CultureInfo.InvariantCulture) + "#" + webTemplateConfigurationId.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060043FF RID: 17407 RVA: 0x0021A350 File Offset: 0x00218550
		internal bool ShouldApplyTo(string siteServerRelativeUrl, string siteFullUrl, Guid siteId, string templateName)
		{
			if (siteServerRelativeUrl != null && this.ManagedPaths != null)
			{
				if (!siteServerRelativeUrl.StartsWith("/", StringComparison.Ordinal))
				{
					throw SPUtility.GetStandardArgumentException("siteServerRelativeUrl");
				}
				string text = siteServerRelativeUrl.Substring(1);
				foreach (string text2 in this.ManagedPaths)
				{
					if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			if (templateName != null && this.SiteTemplates != null)
			{
				foreach (string text3 in this.SiteTemplates)
				{
					if (text3.Equals(templateName, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			if (this.SiteCollections != null)
			{
				foreach (SPTenantAppInstanceData.SiteCollection siteCollection in this.SiteCollections)
				{
					if ((siteFullUrl != null && siteCollection.Url != null && siteCollection.Url.Equals(siteFullUrl, StringComparison.Ordinal)) || (siteCollection.Id != Guid.Empty && siteCollection.Id == siteId))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06004400 RID: 17408 RVA: 0x0021A508 File Offset: 0x00218708
		internal void SetWebPermission(SPWeb web, SPAppInstance appInstance)
		{
			SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
			SPAppPrincipalWithContentPermissions appPrincipalAndPermissions = spappPrincipalPermissionsManager.GetAppPrincipalAndPermissions(appInstance.AppPrincipalId);
			if (appPrincipalAndPermissions != null)
			{
				SPAppPrincipalScopedPermission spappPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission perm) => perm.WebId == Guid.Empty);
				if (spappPrincipalScopedPermission != null)
				{
					this.SitePermission = (int)spappPrincipalScopedPermission.Permission.PermissionKind;
				}
				spappPrincipalScopedPermission = appPrincipalAndPermissions.Permissions.FirstOrDefault<SPAppPrincipalScopedPermission>((SPAppPrincipalScopedPermission perm) => perm.WebId == web.ID && perm.ListId == Guid.Empty);
				if (spappPrincipalScopedPermission != null)
				{
					this.WebPermission = (int)spappPrincipalScopedPermission.Permission.PermissionKind;
				}
			}
		}

		// Token: 0x020006C6 RID: 1734
		[DataContract]
		internal class SiteCollection
		{
			// Token: 0x06004402 RID: 17410 RVA: 0x0021A5B2 File Offset: 0x002187B2
			internal SiteCollection(string url, Guid id)
			{
				this.Url = url;
				this.Id = id;
			}

			// Token: 0x170012B7 RID: 4791
			// (get) Token: 0x06004403 RID: 17411 RVA: 0x0021A5C8 File Offset: 0x002187C8
			// (set) Token: 0x06004404 RID: 17412 RVA: 0x0021A5D0 File Offset: 0x002187D0
			[DataMember]
			internal string Url { get; set; }

			// Token: 0x170012B8 RID: 4792
			// (get) Token: 0x06004405 RID: 17413 RVA: 0x0021A5D9 File Offset: 0x002187D9
			// (set) Token: 0x06004406 RID: 17414 RVA: 0x0021A5E1 File Offset: 0x002187E1
			[DataMember]
			internal Guid Id { get; set; }
		}
	}
}
