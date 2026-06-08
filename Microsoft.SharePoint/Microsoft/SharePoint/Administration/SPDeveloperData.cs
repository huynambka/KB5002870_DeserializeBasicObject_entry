using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000858 RID: 2136
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPDeveloperData
	{
		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x0600579E RID: 22430 RVA: 0x002A34C0 File Offset: 0x002A16C0
		internal IEnumerable<SPDraftApp> DraftApps
		{
			get
			{
				if (this.m_IsDirty || this.m_DraftApps == null)
				{
					this.m_DraftApps = this.GetDraftApps();
					this.m_IsDirty = false;
				}
				return this.m_DraftApps;
			}
		}

		// Token: 0x0600579F RID: 22431 RVA: 0x002A34EB File Offset: 0x002A16EB
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "The specified argument is null")]
		[ClientCallable]
		internal static bool IsDeveloperSite([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			ULS.SendTraceTag(86283U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN IsDeveloperWeb");
			return site.Features[FeatureIds.Developer] != null;
		}

		// Token: 0x060057A0 RID: 22432 RVA: 0x002A3528 File Offset: 0x002A1728
		internal static SPDeveloperData GetSPDeveloperData(SPSite site, SPWeb web)
		{
			ULS.SendTraceTag(86274U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN GetSPDeveloperData");
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, "site", typeof(ArgumentNullException));
			}
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, "web", typeof(ArgumentNullException));
			}
			if (SPDeveloperData.IsDeveloperSite(site))
			{
				ULS.SendTraceTag(86275U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT GetSPDeveloperData");
				SPAppAdministrationSecurityContext.DemandInstallRights(web);
				return new SPDeveloperData(site.ID, web.ID);
			}
			ULS.SendTraceTag(86276U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT GetSPDeveloperData with SPDeveloperData object = null");
			return null;
		}

		// Token: 0x060057A1 RID: 22433 RVA: 0x002A35D4 File Offset: 0x002A17D4
		internal void AddToDraftApps(Guid appInstanceId)
		{
			ULS.SendTraceTag(86277U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN AddorUpdateDraftApp");
			Guid guid = Guid.Empty;
			Version version = null;
			string text = string.Empty;
			string text2 = string.Empty;
			SPAppInstance byId = SPAppInstance.GetById(this.m_SiteId, this.m_WebId, appInstanceId);
			if (byId != null)
			{
				guid = byId.App.ProductId;
				version = byId.App.Version;
				text = ((byId.AppWebFullUrl != null) ? byId.AppWebFullUrl.AbsoluteUri : string.Empty);
				text2 = byId.Title;
				if (!byId.App.Source.Equals(SPAppSource.DeveloperSite) && !byId.App.Source.Equals(SPAppSource.ObjectModel) && !byId.App.Source.Equals(SPAppSource.RemoteObjectModel))
				{
					return;
				}
			}
			if (guid == Guid.Empty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, "productId", new object[] { typeof(SPException) });
			}
			using (SPSite spsite = new SPSite(this.m_SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.m_WebId))
				{
					SPList listByUrlResourceToken = SPDeveloperData.GetListByUrlResourceToken(spsite.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
					SPListItem draftApp = SPDeveloperData.GetDraftApp(listByUrlResourceToken, appInstanceId);
					if (draftApp != null)
					{
						draftApp[this.AppVersionFieldId] = version.ToString();
						draftApp[this.AppInstanceIdFieldId] = appInstanceId;
						draftApp[this.AppNameFieldId] = byId.Title.Trim();
						if (new Guid((string)draftApp[this.AppParentWebIdFieldId]) != spweb.ID)
						{
							draftApp[this.AppParentWebIdFieldId] = spweb.ID;
						}
						draftApp.Update();
						this.m_IsDirty = true;
					}
					else
					{
						this.AddNewApp(listByUrlResourceToken, guid, version, text2, appInstanceId, byId);
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				using (SPSite spsite2 = new SPSite(text))
				{
					using (SPWeb spweb2 = spsite2.OpenWeb())
					{
						if (!spweb2.AllProperties.ContainsKey("ProductId"))
						{
							spweb2.AllProperties.Add("ProductId", guid.ToString());
						}
						else
						{
							spweb2.AllProperties["ProductId"] = guid.ToString();
						}
						if (!spweb2.AllProperties.ContainsKey("Version"))
						{
							spweb2.AllProperties.Add("Version", version.ToString());
						}
						else
						{
							spweb2.AllProperties["Version"] = version.ToString();
						}
						spweb2.Update();
					}
				}
			}
			ULS.SendTraceTag(86280U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT AddToDraftApps");
		}

		// Token: 0x060057A2 RID: 22434 RVA: 0x002A3914 File Offset: 0x002A1B14
		internal void AddToDraftApps(Guid productId, Version appVersion, string appTitle, Guid instanceId)
		{
			ULS.SendTraceTag(1341067U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN AddorUpdateDraftApp from Manual Deploy");
			if (productId == Guid.Empty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, "productId", new object[] { typeof(SPException) });
			}
			this.AddOrUpdateAppEntry(appVersion, appTitle, productId, instanceId);
			ULS.SendTraceTag(1341068U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT AddToDraftApps");
		}

		// Token: 0x060057A3 RID: 22435 RVA: 0x002A398C File Offset: 0x002A1B8C
		internal static void RemoveFromDraftApps(SPSite site, Guid appInstanceId)
		{
			using (new SPMonitoredScope("SPDeveloperData.RemoveFromDraftApps"))
			{
				if (SPDeveloperData.IsDeveloperSite(site))
				{
					SPList listByUrlResourceToken = SPDeveloperData.GetListByUrlResourceToken(site.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
					SPListItem draftApp = SPDeveloperData.GetDraftApp(listByUrlResourceToken, appInstanceId);
					if (draftApp != null)
					{
						ULS.SendTraceTag(2123676U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Removing item with appInstanceId [" + appInstanceId + "] from My Apps list.");
						draftApp.Delete();
					}
					else
					{
						ULS.SendTraceTag(2123677U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "An item with appInstanceId [" + appInstanceId + "] was not found. Exiting silently.");
					}
				}
				else
				{
					ULS.SendTraceTag(2242689U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Site [" + site.ID + "] is not a developer site. Exiting silently.");
				}
			}
		}

		// Token: 0x060057A4 RID: 22436 RVA: 0x002A3A6C File Offset: 0x002A1C6C
		private void AddOrUpdateAppEntry(Version versionToWrite, string appTitle, Guid productId, Guid instanceId)
		{
			ULS.SendTraceTag(1401154U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN AddOrUpdateAppEntry");
			using (SPSite spsite = new SPSite(this.m_SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.m_WebId))
				{
					SPList listByUrlResourceToken = SPDeveloperData.GetListByUrlResourceToken(spsite.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
					SPListItem draftApp = SPDeveloperData.GetDraftApp(listByUrlResourceToken, instanceId);
					if (draftApp != null)
					{
						ULS.SendTraceTag(1702030U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Updating existing entry.");
						draftApp[this.AppVersionFieldId] = versionToWrite.ToString();
						draftApp[this.AppParentWebIdFieldId] = spweb.ID;
						draftApp[this.AppNameFieldId] = appTitle;
						draftApp[this.AppInstanceIdFieldId] = instanceId;
						draftApp.Update();
						this.m_IsDirty = true;
					}
					else
					{
						ULS.SendTraceTag(1702031U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Adding new entry.");
						this.AddNewApp(listByUrlResourceToken, productId, versionToWrite, appTitle, instanceId, null);
					}
				}
			}
			ULS.SendTraceTag(1401155U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT AddOrUpdateAppEntry");
		}

		// Token: 0x060057A5 RID: 22437 RVA: 0x002A3BA8 File Offset: 0x002A1DA8
		private SPDeveloperData(Guid siteId, Guid webId)
		{
			ULS.SendTraceTag(86281U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN SPDeveloperData constructor");
			this.m_SiteId = siteId;
			this.m_WebId = webId;
			ULS.SendTraceTag(86282U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT SPDeveloperData constructor");
		}

		// Token: 0x060057A6 RID: 22438 RVA: 0x002A3C9C File Offset: 0x002A1E9C
		private List<SPDraftApp> GetDraftApps()
		{
			ULS.SendTraceTag(86287U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN GetDraftApps");
			List<SPDraftApp> list = new List<SPDraftApp>();
			using (SPSite spsite = new SPSite(this.m_SiteId))
			{
				using (spsite.OpenWeb(this.m_WebId))
				{
					SPList listByUrlResourceToken = SPDeveloperData.GetListByUrlResourceToken(spsite.RootWeb, "$Resources:AppDevelopmentCore,DraftAppsListUrl;", "AppDevelopmentCore");
					SPQuery spquery = new SPQuery();
					spquery.Query = string.Empty;
					string text = string.Empty;
					SPViewFieldCollection viewFields = listByUrlResourceToken.Views[0].ViewFields;
					viewFields.Add(listByUrlResourceToken.Fields[this.ProductIdFieldId]);
					viewFields.Add(listByUrlResourceToken.Fields[this.AppInstanceIdFieldId]);
					viewFields.Add(listByUrlResourceToken.Fields[this.AppParentWebIdFieldId]);
					viewFields.Add(listByUrlResourceToken.Fields[this.AppCreatedDateFieldId]);
					viewFields.Add(listByUrlResourceToken.Fields[this.AppModifiedDateFieldId]);
					viewFields.Add(listByUrlResourceToken.Fields[this.AppModifiedByFieldId]);
					viewFields.Add(listByUrlResourceToken.Fields[this.AppLaunchUrlFieldId]);
					foreach (object obj in viewFields)
					{
						string text2 = (string)obj;
						string text3 = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' />", new object[] { text2 });
						text += text3;
					}
					spquery.ViewFields = text;
					spquery.RowLimit = 100U;
					spquery.ViewFieldsOnly = true;
					foreach (object obj2 in listByUrlResourceToken.GetItems(spquery))
					{
						SPListItem splistItem = (SPListItem)obj2;
						SPDraftApp spdraftApp = new SPDraftApp(new Guid((string)splistItem[this.ProductIdFieldId]), (string)splistItem[this.AppVersionFieldId], (string)splistItem[this.AppNameFieldId], new Guid((string)splistItem[this.AppInstanceIdFieldId]), new Guid((string)splistItem[this.AppParentWebIdFieldId]), (DateTime)splistItem[this.AppCreatedDateFieldId], (DateTime)splistItem[this.AppModifiedDateFieldId], (string)splistItem[this.AppModifiedByFieldId], (string)splistItem[this.AppLaunchUrlFieldId]);
						list.Add(spdraftApp);
					}
				}
			}
			ULS.SendTraceTag(86288U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "OUT GetDraftApps");
			return list;
		}

		// Token: 0x060057A7 RID: 22439 RVA: 0x002A3FE0 File Offset: 0x002A21E0
		private static SPListItem GetDraftApp(SPList draftAppSPList, Guid instanceId)
		{
			ULS.SendTraceTag(86289U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "IN GetDraftApp");
			SPListItemCollection items = draftAppSPList.GetItems(new SPQuery
			{
				Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name='AppInstanceId' /><Value Type='Guid'>{0}</Value></Eq></Where>", new object[] { instanceId }),
				RowLimit = 1U
			});
			if (items.Count == 0)
			{
				return null;
			}
			return items[0];
		}

		// Token: 0x060057A8 RID: 22440 RVA: 0x002A4050 File Offset: 0x002A2250
		private void AddNewApp(SPList draftAppSPList, Guid productId, Version appVersion, string title, Guid instanceId, SPAppInstance appInstance)
		{
			SPListItem splistItem = draftAppSPList.AddItem();
			splistItem["ProductId"] = productId;
			splistItem[this.AppVersionFieldId] = appVersion.ToString();
			splistItem[this.AppParentWebIdFieldId] = this.m_WebId;
			splistItem[this.AppNameFieldId] = title;
			splistItem[this.AppInstanceIdFieldId] = instanceId;
			if (appInstance != null)
			{
				splistItem[this.AppNameFieldId] = appInstance.Title;
				splistItem[this.AppLaunchUrlFieldId] = appInstance.LaunchUrl.ToString();
			}
			splistItem.Update();
			this.m_IsDirty = true;
		}

		// Token: 0x060057A9 RID: 22441 RVA: 0x002A40FC File Offset: 0x002A22FC
		private static SPList GetListByUrlResourceToken(SPWeb web, string listUrlResourceToken, string resourceFileName)
		{
			string text = SPUrlUtility.CombineUrl(web.Url, SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", web.Language));
			string localizedString = SPUtility.GetLocalizedString(listUrlResourceToken, resourceFileName, web.Language);
			return web.GetList(web.GetServerRelativeUrlFromUrl(SPUrlUtility.CombineUrl(text, localizedString)));
		}

		// Token: 0x04003542 RID: 13634
		private const string ProductIdFieldName = "ProductId";

		// Token: 0x04003543 RID: 13635
		private const string AppVersionFieldName = "AppVersion";

		// Token: 0x04003544 RID: 13636
		private const string AppParentWebIdFieldName = "AppParentWebId";

		// Token: 0x04003545 RID: 13637
		private const string AppInstanceIdFieldName = "AppInstanceId";

		// Token: 0x04003546 RID: 13638
		private const string ViewFieldRefString = "<FieldRef Name='{0}' />";

		// Token: 0x04003547 RID: 13639
		private const string FolderNameFormatStr = "{0}_{1}_{2}";

		// Token: 0x04003548 RID: 13640
		private const string DraftAppsListUrlResourceToken = "$Resources:AppDevelopmentCore,DraftAppsListUrl;";

		// Token: 0x04003549 RID: 13641
		private const string DeveloperResourceFile = "AppDevelopmentCore";

		// Token: 0x0400354A RID: 13642
		private const string AppDocLibUrlResourceToken = "$Resources:AppDevelopmentCore,DocLibUrl;";

		// Token: 0x0400354B RID: 13643
		private const string ListFolderResourceToken = "$Resources:core,lists_Folder;";

		// Token: 0x0400354C RID: 13644
		private const string CoreResourceFile = "core";

		// Token: 0x0400354D RID: 13645
		private const string DeveloperSitePropertyName = "b_DeveloperSite";

		// Token: 0x0400354E RID: 13646
		private const string AppProductIdPropertyName = "ProductId";

		// Token: 0x0400354F RID: 13647
		private const string AppVersionPropertyName = "Version";

		// Token: 0x04003550 RID: 13648
		private const int DraftAppsRowLimit = 100;

		// Token: 0x04003551 RID: 13649
		private const string GetDraftAppQueryFormat = "<Where><Eq><FieldRef Name='AppInstanceId' /><Value Type='Guid'>{0}</Value></Eq></Where>";

		// Token: 0x04003552 RID: 13650
		private Guid ProductIdFieldId = new Guid("d08e789c-0b0a-4779-ab1c-32ab4ca6b2c3");

		// Token: 0x04003553 RID: 13651
		private Guid AppNameFieldId = new Guid("91a39fdb-3417-41e1-81aa-bf989bff000e");

		// Token: 0x04003554 RID: 13652
		private Guid AppVersionFieldId = new Guid("9834a3a3-9752-47e7-b186-9273e8f92624");

		// Token: 0x04003555 RID: 13653
		private Guid AppInstanceIdFieldId = new Guid("16691B5C-6607-11E0-8D88-268CDFD72085");

		// Token: 0x04003556 RID: 13654
		private Guid AppParentWebIdFieldId = new Guid("27ED35A2-6607-11E0-825D-2E8CDFD72085");

		// Token: 0x04003557 RID: 13655
		private Guid AppCreatedDateFieldId = new Guid("8c06beca-0777-48f7-91c7-6da68bc07b69");

		// Token: 0x04003558 RID: 13656
		private Guid AppModifiedDateFieldId = new Guid("28cf69c5-fa48-462a-b5cd-27b6f9d2bd5f");

		// Token: 0x04003559 RID: 13657
		private Guid AppModifiedByFieldId = new Guid("d31655d1-1d5b-4511-95a1-7a09e9b75bf2");

		// Token: 0x0400355A RID: 13658
		private Guid AppLaunchUrlFieldId = new Guid("E7BCB2BA-BC13-11E0-8882-62344924019B");

		// Token: 0x0400355B RID: 13659
		private bool m_IsDirty;

		// Token: 0x0400355C RID: 13660
		private Guid m_SiteId = Guid.Empty;

		// Token: 0x0400355D RID: 13661
		private Guid m_WebId = Guid.Empty;

		// Token: 0x0400355E RID: 13662
		private List<SPDraftApp> m_DraftApps;
	}
}
