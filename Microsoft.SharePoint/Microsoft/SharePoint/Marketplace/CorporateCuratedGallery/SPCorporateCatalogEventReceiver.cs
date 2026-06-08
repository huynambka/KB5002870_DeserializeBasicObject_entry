using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA1 RID: 7329
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPCorporateCatalogEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06012268 RID: 74344 RVA: 0x006F9147 File Offset: 0x006F7347
		public override void ItemAdded(SPItemEventProperties properties)
		{
			base.ItemAdded(properties);
			this.HandleItemAddedOrUpdated(properties.ListItem, true, true, false, false, false);
		}

		// Token: 0x06012269 RID: 74345 RVA: 0x006F9161 File Offset: 0x006F7361
		private void CancelEventReceiver(SPItemEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = string.Empty;
			ULS.SendTraceTag(35689094U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Killing the app event receiver for security issue ICM:59114656");
		}

		// Token: 0x0601226A RID: 74346 RVA: 0x006F918C File Offset: 0x006F738C
		public override void ItemAdding(SPItemEventProperties properties)
		{
			if (SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.killAppParsingForSecurity, "02/04/2018", "Kill package parsing because of security issue"))
			{
				this.CancelEventReceiver(properties);
				return;
			}
			base.ItemAdding(properties);
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && SPCorporateCatalogEventReceiver.IsSiteCollectionAppCatalog(properties.Web))
			{
				SPCorporateCatalogEventReceiver.EnsureSiteCollectionCatalogEnabledForSite(properties);
				SPCorporateCatalogEventReceiver.EnsureUserHasManagePermissionsRights(properties);
			}
		}

		// Token: 0x0601226B RID: 74347 RVA: 0x006F91F0 File Offset: 0x006F73F0
		private static void EnsureSiteCollectionCatalogEnabledForSite(SPItemEventProperties properties)
		{
			SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(properties.Web);
			if (!sptenantCorporateCatalogAccessor.IsSiteCollectionAppCatalogApproved(false, properties.Site.ID))
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotApprovedError", new object[0]);
				ULS.SendTraceTag(25207510U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Action failed because the site collection app catalog is not enabled for this site");
			}
		}

		// Token: 0x0601226C RID: 74348 RVA: 0x006F9250 File Offset: 0x006F7450
		private static void EnsureUserHasManagePermissionsRights(SPItemEventProperties properties)
		{
			if (!properties.Web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogWebManagePermissionRequired", new object[0]);
				ULS.SendTraceTag(25207511U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Action failed because the user requires manage web permissions to upload to the site collection app catalog");
			}
		}

		// Token: 0x0601226D RID: 74349 RVA: 0x006F92A4 File Offset: 0x006F74A4
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			if (SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.killAppParsingForSecurity, "02/04/2018", "Kill package parsing because of security issue"))
			{
				this.CancelEventReceiver(properties);
				return;
			}
			base.ItemUpdating(properties);
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && SPCorporateCatalogEventReceiver.IsSiteCollectionAppCatalog(properties.Web))
			{
				SPCorporateCatalogEventReceiver.EnsureSiteCollectionCatalogEnabledForSite(properties);
				SPCorporateCatalogEventReceiver.EnsureUserHasManagePermissionsRights(properties);
				if (properties.Status == SPEventReceiverStatus.CancelWithError)
				{
					return;
				}
			}
			if (string.Compare(properties.AfterProperties["IsAutoHostedApp"].ToString(), properties.BeforeProperties["IsAutoHostedApp"].ToString(), StringComparison.CurrentCulture) != 0)
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentCulture, "CorpCuratedGalleryException_InvalidOperationToUpdateIsAutohostedApp", new object[0]);
				return;
			}
			string text = properties.BeforeProperties["AppVersion"] as string;
			string text2 = properties.AfterProperties["AppVersion"] as string;
			if (!string.Equals(text, text2, StringComparison.Ordinal) && !SPCorporateCatalogEventReceiver.IsValidVersionFormat(text2))
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidVersion", new object[] { text2 });
				return;
			}
			string text3 = properties.BeforeProperties["vti_title"] as string;
			string text4 = properties.AfterProperties["vti_title"] as string;
			if (!string.IsNullOrWhiteSpace(text3) && string.IsNullOrWhiteSpace(text4))
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidTitle", new object[] { text4 });
				return;
			}
			string text5 = properties.BeforeProperties["AppMetadataLocale"] as string;
			string text6 = properties.AfterProperties["AppMetadataLocale"] as string;
			if (!string.IsNullOrEmpty(text5) && string.IsNullOrEmpty(text6))
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidAppMetadataLocale", new object[] { text6 });
			}
		}

		// Token: 0x0601226E RID: 74350 RVA: 0x006F94A4 File Offset: 0x006F76A4
		public override void ItemUpdated(SPItemEventProperties properties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AppUpdateEvent", TaggingUtilities.ReserveTag(19199839U), TaggingUtilities.ReserveTag(19199840U), TaggingUtilities.ReserveTag(19199841U), SPLogType.Engagement, null))
			{
				try
				{
					base.ItemUpdated(properties);
					string text = properties.BeforeProperties["SharePointAppCategory"] as string;
					string text2 = properties.AfterProperties["SharePointAppCategory"] as string;
					SPListItem listItem = properties.ListItem;
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					if (!SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.revertDeployIfWritingComponentsFails, "1/19/2018", "When a failure occurs while deploying revert the deploy"))
					{
						if (!bool.TryParse(properties.BeforeProperties["IsClientSideSolutionDeployed"] as string, out flag2))
						{
							flag2 = false;
						}
						bool flag4;
						if (!bool.TryParse(properties.AfterProperties["IsClientSideSolutionDeployed"] as string, out flag4))
						{
							flag4 = false;
						}
						if (!bool.TryParse(properties.BeforeProperties["IsClientSideSolutionCurrentVersionDeployed"] as string, out flag3))
						{
							flag3 = false;
						}
						bool flag5;
						if (!bool.TryParse(properties.AfterProperties["IsClientSideSolutionCurrentVersionDeployed"] as string, out flag5))
						{
							flag5 = false;
						}
						flag = flag2 != flag4 || flag3 != flag5;
					}
					this.HandleItemAddedOrUpdated(listItem, !string.Equals(text, text2, StringComparison.OrdinalIgnoreCase), false, flag, flag2, flag3);
					bool flag6;
					bool flag7;
					bool flag8;
					if (SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(properties) && bool.TryParse(properties.AfterProperties["IsClientSideSolution"].ToString(), out flag6) && flag6 && properties.BeforeProperties["IsAppPackageEnabled"] != null && bool.TryParse(properties.BeforeProperties["IsAppPackageEnabled"].ToString(), out flag7) && properties.AfterProperties["IsAppPackageEnabled"] != null && bool.TryParse(properties.AfterProperties["IsAppPackageEnabled"].ToString(), out flag8) && flag7 != flag8)
					{
						Guid guid;
						if (!Guid.TryParse(properties.AfterProperties["AppProductID"].ToString(), out guid))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19199842U), "Solution ID not available", new Dictionary<string, object> { { "SolutionId", guid } });
							ULS.SendTraceTag(19199843U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Unable to parse valid GUID from list item solution ID {0}", new object[] { guid });
							return;
						}
						SPUserEngagement.WriteLog("EnableDisablePackage", new Dictionary<string, object>
						{
							{ "SolutionId", guid },
							{ "Enable", flag8 }
						});
						IClientSideThirdPartyComponentProvider appCatalog = SPCorporateCatalogEventReceiver.GetAppCatalog(properties.Web);
						if (flag8)
						{
							appCatalog.EnableSolutionComponents(guid);
						}
						else
						{
							appCatalog.DisableSolutionComponents(guid);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19199872U), ex, null);
					throw;
				}
			}
		}

		// Token: 0x0601226F RID: 74351 RVA: 0x006F97D0 File Offset: 0x006F79D0
		private bool DoesNewerDeployedSolutionExist(SPList list, SPListItem solutionItem, string solutionId)
		{
			SPQuery spquery = SPCorporateCatalogEventReceiver.BuildProductIdQuery(solutionId);
			SPListItemCollection items = list.GetItems(spquery);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if ((DateTime)splistItem[SPBuiltInFieldId.Created] > (DateTime)solutionItem[SPBuiltInFieldId.Created] && splistItem[GuidConstants.IsClientSideSolutionDeployedFieldID] != null && (bool)splistItem[GuidConstants.IsClientSideSolutionDeployedFieldID])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06012270 RID: 74352 RVA: 0x006F9880 File Offset: 0x006F7A80
		public override void ItemDeleting(SPItemEventProperties properties)
		{
			string text = properties.ListItem["AppProductID"] as string;
			SPUserEngagement.WriteLog("DeletePackage", new Dictionary<string, object> { { "ProductId", text } });
			if (SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(properties))
			{
				base.ItemDeleting(properties);
				bool flag = SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions") || (properties.ListItem[GuidConstants.IsClientSideSolutionFieldID] != null && (bool)properties.ListItem[GuidConstants.IsClientSideSolutionFieldID] && properties.ListItem[GuidConstants.IsClientSideSolutionDeployedFieldID] != null && (bool)properties.ListItem[GuidConstants.IsClientSideSolutionDeployedFieldID]);
				if (flag && !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions") && properties.ListItem[GuidConstants.UniqueSolutionIdFieldID] == null && this.DoesNewerDeployedSolutionExist(properties.List, properties.ListItem, text))
				{
					flag = false;
				}
				if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog."))
				{
					if (flag)
					{
						string text2 = Guid.Parse(text).ToString("D");
						IClientSideThirdPartyComponentProvider appCatalog = SPCorporateCatalogEventReceiver.GetAppCatalog(properties.Web);
						appCatalog.RemoveTenantClientComponents(text2);
						return;
					}
					ULS.SendTraceTag(23951063U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Not deleting components for solutionId {0}", new object[] { text });
					return;
				}
				else
				{
					IClientSideThirdPartyComponentProvider appCatalog2 = SPCorporateCatalogEventReceiver.GetAppCatalog(properties.Web);
					string text3 = Guid.Parse(text).ToString("D");
					if (flag)
					{
						appCatalog2.RemoveTenantClientComponents(text3);
					}
					else
					{
						ULS.SendTraceTag(24920085U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Not deleting components for solutionId {0}", new object[] { text });
					}
					appCatalog2.DeleteSolutionAssetFolder(properties.Web, text3);
				}
			}
		}

		// Token: 0x06012271 RID: 74353 RVA: 0x006F9A54 File Offset: 0x006F7C54
		internal static void PromoteProperties(SPListItem listItem, Stream packageStream, bool addingPackage)
		{
			ULS.SendTraceTag(2097411U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Promoting properties from App package.");
			SPAppPackageHelper spappPackageHelper = new SPAppPackageHelper(listItem.Web.Site.CompatibilityLevel);
			try
			{
				spappPackageHelper.LoadPackage(packageStream);
				if (!SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(listItem) && spappPackageHelper.IsClientSideSolution)
				{
					ULS.SendTraceTag(19732568U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Client side app packages not available");
					throw new AppPackageValidationException();
				}
				if (!SPClientSideFrameworkFlights.IsWebApiPermissionRequestsFlightEnabled(listItem.Web.Site) && spappPackageHelper.WebApiPermissionRequests.Count > 0)
				{
					ULS.SendTraceTag(25216649U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Web Api Permission Requests are disabled");
					throw new AppPackageValidationException();
				}
				if (!SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.flightExtensionsKillSwitch, "5/12/2017", "Flight SPFX extensions") && spappPackageHelper.IsClientSideSolution)
				{
					if (!SPClientSideFrameworkFlights.IsClientSideExtensionsEnabled(listItem.Web))
					{
						if (!SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.UseComponentMetadataRacerInterfaceKillSwitch, "06/07/2017", "Use IClientSideComponentMetadata interface."))
						{
							using (IEnumerator<IClientSideComponentMetadata> enumerator = spappPackageHelper.ClientSideComponents.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									IClientSideComponentMetadata clientSideComponentMetadata = enumerator.Current;
									if (clientSideComponentMetadata.Type == SPClientSideComponentType.Extension)
									{
										throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPExperimentalFeatureExceptionMessage", new object[0]));
									}
								}
								goto IL_018E;
							}
						}
						foreach (IClientSideComponentMetadata clientSideComponentMetadata2 in spappPackageHelper.ClientSideComponents)
						{
							SPClientSideComponentMetadata spclientSideComponentMetadata = (SPClientSideComponentMetadata)clientSideComponentMetadata2;
							if (spclientSideComponentMetadata.Type == SPClientSideComponentType.Extension)
							{
								throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPExperimentalFeatureExceptionMessage", new object[0]));
							}
						}
					}
					IL_018E:
					if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions"))
					{
						listItem[GuidConstants.UniqueSolutionIdFieldID] = spappPackageHelper.ProductID.ToString();
					}
				}
			}
			catch (AppPackageValidationException)
			{
				throw;
			}
			catch (Exception ex)
			{
				string text = string.Empty;
				text = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.Path);
				ULS.SendTraceTag(2421069U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid SharePoint App package {0}. Error: {1}", new object[] { text, ex.Message });
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageInvalidWithErrorMessage", new object[] { ex.Message }), ex);
			}
			listItem[GuidConstants.ProductIDFieldID] = spappPackageHelper.ProductID;
			listItem[GuidConstants.VersionFieldID] = spappPackageHelper.Version.ToString();
			listItem[GuidConstants.AppSubtypeIDFieldID] = (int)spappPackageHelper.AppSubtype;
			SPUserEngagement.WriteLog("AddOrUpdatePackage", new Dictionary<string, object>
			{
				{ "Added", addingPackage },
				{ "ProductId", spappPackageHelper.ProductID }
			});
			SPAppTitleInfo titleInfo = spappPackageHelper.TitleInfo;
			int language = (int)listItem.Web.Language;
			int num = 0;
			listItem[GuidConstants.TitleInfoFieldID] = titleInfo.ToJson();
			SPCorporateCatalogEventReceiver.UpdateSupportedLocales(listItem, spappPackageHelper.SupportedLocaleIds);
			if (!SPCorporateCatalogEventReceiver.TryGetAppMetadataLocale(listItem, out num))
			{
				IList<int> languageSupportedOnServer = SPCorporateCatalogEventReceiver.GetLanguageSupportedOnServer(listItem.Web.Site, titleInfo.Languages);
				if (languageSupportedOnServer.Contains(language) || languageSupportedOnServer.Count == 0)
				{
					num = language;
				}
				else
				{
					num = languageSupportedOnServer[0];
				}
				listItem[GuidConstants.MetadataLocaleFieldID] = num;
			}
			string title = titleInfo.GetTitle(num);
			if (!string.IsNullOrWhiteSpace(title))
			{
				listItem[GuidConstants.TitleFieldID] = title;
			}
			else
			{
				ULS.SendTraceTag(2376738U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot find title for in the current language {0}, also default title is absent. Skip updating app title.", new object[] { num });
			}
			if (SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(listItem))
			{
				SPUserEngagement.WriteLog("UploadPackage", new Dictionary<string, object>
				{
					{ "ProductId", spappPackageHelper.ProductID },
					{ "PackageType", spappPackageHelper.IsClientSideSolution }
				});
				listItem[GuidConstants.SupportUrlFieldID] = spappPackageHelper.SupportPageUrl;
				if (spappPackageHelper.IsClientSideSolution)
				{
					listItem[GuidConstants.IsClientSideSolutionFieldID] = true;
					listItem[GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID] = spappPackageHelper.PackageDefaultSkipFeatureDeployment;
					if (spappPackageHelper.ClientSideComponents != null)
					{
						HashSet<string> hashSet = new HashSet<string>();
						foreach (IClientSideComponentMetadata clientSideComponentMetadata3 in spappPackageHelper.ClientSideComponents)
						{
							try
							{
								SPClientSideManifestType spclientSideManifestType = clientSideComponentMetadata3.ManifestType;
								uint num2 = clientSideComponentMetadata3.ManifestVersion;
								if (num2 == 0U && spclientSideManifestType == SPClientSideManifestType.Unknown)
								{
									num2 = 2U;
									spclientSideManifestType = SPClientSideManifestType.Component;
								}
								IClientSideComponentManifestDeserializer clientSideComponentManifestDeserializer;
								if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
								{
									clientSideComponentManifestDeserializer = RacerUtility.Instantiate<IClientSideComponentManifestDeserializer>(SPCorporateCatalogEventReceiver.ClientSideComponentManifestDeserializerClassName, "SPCorporateCatalogEventReceiver.PromoteProperties");
								}
								else
								{
									clientSideComponentManifestDeserializer = new SPClientSideComponentManifestDeserializer();
								}
								SPClientSideComponentManifest spclientSideComponentManifest = clientSideComponentManifestDeserializer.Deserialize(clientSideComponentMetadata3.Manifest, clientSideComponentMetadata3.Type, spclientSideManifestType, num2);
								foreach (string text2 in spclientSideComponentManifest.ExternalUrlDomains)
								{
									hashSet.Add(text2);
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(22062220U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "[SPCorporateCatalogEventReceiver.PromoteProperties] Component with id '{0}' has an invalid manifest. Exception: {1}", new object[] { clientSideComponentMetadata3.Id, ex2 });
							}
						}
						StringBuilder stringBuilder = new StringBuilder();
						bool flag = true;
						foreach (string text3 in hashSet)
						{
							if (flag)
							{
								flag = false;
							}
							else
							{
								stringBuilder.Append(" ; ");
							}
							stringBuilder.Append(text3);
						}
						listItem[GuidConstants.ExternalContentDomainsFieldID] = stringBuilder.ToString();
						if (SPClientSideFrameworkFlights.IsWebApiPermissionRequestsFlightEnabled(listItem.Web.Site))
						{
							listItem[GuidConstants.WebApiPermissionRequestsFieldID] = spappPackageHelper.WebApiPermissionRequests.Count > 0;
						}
					}
					return;
				}
			}
			listItem[GuidConstants.PrerequisitesFieldID] = spappPackageHelper.Prerequisites;
			listItem[GuidConstants.AppPermissionXMLFieldID] = spappPackageHelper.AppPermissionRequests;
			listItem[GuidConstants.IsAutoHostedAppFieldID] = spappPackageHelper.IsAutohostedApp;
		}

		// Token: 0x06012272 RID: 74354 RVA: 0x006FA140 File Offset: 0x006F8340
		private static SPQuery BuildProductIdQuery(string productId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><Eq><FieldRef ID='");
			stringBuilder.Append("{031CD33C-6486-4B08-AF1B-8D2B05EB3854}");
			stringBuilder.Append("' Type='Guid' />");
			stringBuilder.Append("<Value Type='Guid'>");
			stringBuilder.Append(productId.ToString());
			stringBuilder.Append("</Value>");
			stringBuilder.Append("</Eq></Where>");
			return new SPQuery
			{
				Query = stringBuilder.ToString()
			};
		}

		// Token: 0x06012273 RID: 74355 RVA: 0x006FA1BC File Offset: 0x006F83BC
		private static void UpdateSupportedLocales(SPListItem listItem, ReadOnlyCollection<int> supportedLocaleIds)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue();
			if (supportedLocaleIds != null)
			{
				foreach (int num in supportedLocaleIds)
				{
					spfieldMultiChoiceValue.Add(num.ToString(CultureInfo.InvariantCulture));
				}
			}
			listItem[GuidConstants.AppSupportedLocalesFieldID] = spfieldMultiChoiceValue;
			ULS.SendTraceTag(2480130U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "Supported locales: {0}", new object[] { spfieldMultiChoiceValue.ToString() });
		}

		// Token: 0x06012274 RID: 74356 RVA: 0x006FA25C File Offset: 0x006F845C
		private static IList<int> GetLanguageSupportedOnServer(SPSite site, IList<int> languageIds)
		{
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(site.CompatibilityLevel);
			IList<int> list = new List<int>();
			foreach (object obj in globalInstalledLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				if (languageIds.Contains(splanguage.LCID))
				{
					list.Add(splanguage.LCID);
				}
			}
			return list;
		}

		// Token: 0x06012275 RID: 74357 RVA: 0x006FA2DC File Offset: 0x006F84DC
		private static bool TryGetAppMetadataLocale(SPListItem listItem, out int locale)
		{
			locale = 0;
			string text = listItem[GuidConstants.MetadataLocaleFieldID] as string;
			return !string.IsNullOrWhiteSpace(text) && int.TryParse(text, out locale) && locale >= 0;
		}

		// Token: 0x06012276 RID: 74358 RVA: 0x006FA318 File Offset: 0x006F8518
		internal void HandleItemAddedOrUpdated(SPListItem listItem, bool categoryChanged, bool addingPackage, bool isDeploying, bool beforeIsDeployed, bool beforeIsCurrentVersionDeployed)
		{
			if (SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.killAppParsingForSecurity, "02/04/2018", "Kill package parsing because of security issue"))
			{
				ULS.SendTraceTag(35689095U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Killing the app event receiver for security issue ICM:59114656");
				return;
			}
			if (categoryChanged)
			{
				SPCorporateCatalogEventReceiver.UpdateCategory(listItem);
			}
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			bool eventFiringEnabled = base.EventFiringEnabled;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AppPackageUpload", TaggingUtilities.ReserveTag(18903951U), TaggingUtilities.ReserveTag(18903952U), TaggingUtilities.ReserveTag(18903953U), SPLogType.Diagnostic, null))
			{
				string text = string.Empty;
				try
				{
					text = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.Path);
					using (Stream stream = listItem.File.OpenBinaryStream())
					{
						string text2 = SPCorporateCuratedGalleryHelper.CalculateHash(stream);
						string text3 = listItem[GuidConstants.AppPackageHashFieldID] as string;
						if (!string.Equals(text2, text3, StringComparison.Ordinal))
						{
							ULS.SendTraceTag(2097412U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "App package '{0}' has been changed.", new object[] { text });
							flag2 = true;
							listItem[GuidConstants.AppPackageHashFieldID] = text2;
							listItem[GuidConstants.IsValidAppPackageFieldID] = true;
							if (SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(listItem))
							{
								listItem[GuidConstants.AppPackageErrorMessageFieldID] = AppPackageErrorMessageBuilder.BuildNoErrorsMessage();
								if (!SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.ShowTrustDialogOnVersionUpgradeKillSwitch, "5/3/2017", "Show trust dialog on version upgrade kill switch") && listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] != null)
								{
									listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = false;
								}
							}
							if (stream.CanSeek)
							{
								stream.Seek(0L, SeekOrigin.Begin);
								SPCorporateCatalogEventReceiver.PromoteProperties(listItem, stream, addingPackage);
							}
							else
							{
								flag3 = true;
							}
						}
						else
						{
							flag = false;
							ULS.SendTraceTag(2097413U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "App package '{0}' has not been changed. Skip property promotion.", new object[] { text });
							string text4 = listItem[GuidConstants.TitleInfoFieldID] as string;
							if (string.IsNullOrWhiteSpace(text4))
							{
								ULS.SendTraceTag(2421070U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "There is no title info for App package '{0}'.", new object[] { text });
							}
							else
							{
								SPAppTitleInfo spappTitleInfo = SPAppTitleInfo.CreateFromJson(text4);
								int num = 0;
								if (SPCorporateCatalogEventReceiver.TryGetAppMetadataLocale(listItem, out num))
								{
									string title = spappTitleInfo.GetTitle(num);
									string text5 = listItem[GuidConstants.TitleFieldID] as string;
									if (!string.IsNullOrWhiteSpace(title) && !string.Equals(title, text5, StringComparison.CurrentCulture))
									{
										listItem[GuidConstants.TitleFieldID] = title;
										flag2 = true;
									}
								}
								else
								{
									ULS.SendTraceTag(2376739U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The locale field value of App package '{0}' is invalid.", new object[] { text });
								}
							}
						}
						SPCorporateCatalogEventReceiver.HandleWriteComponent(listItem);
					}
					if (flag3)
					{
						using (Stream stream2 = listItem.File.OpenBinaryStream())
						{
							SPCorporateCatalogEventReceiver.PromoteProperties(listItem, stream2, addingPackage);
						}
					}
					if (flag2)
					{
						base.EventFiringEnabled = false;
						listItem.SystemUpdate();
						ULS.SendTraceTag(2097414U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully promoted properties from App package '{0}'.", new object[] { text });
					}
					spreliabilityMonitor.Success(null);
				}
				catch (SPDuplicateValuesFoundException ex)
				{
					ULS.SendTraceTag(23951064U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught a duplicate value exception while updating the properties of SharePoint App package {0}", new object[] { text });
					Guid empty = Guid.Empty;
					foreach (Guid guid in ex.UniqueFieldsWithDuplicateValues)
					{
						if (guid == GuidConstants.UniqueSolutionIdFieldID)
						{
							listItem[GuidConstants.UniqueSolutionIdFieldID] = null;
							listItem[GuidConstants.IsValidAppPackageFieldID] = false;
							listItem[GuidConstants.AppPackageErrorMessageFieldID] = SPResource.GetString(CultureInfo.CurrentUICulture, "SPDuplicateProductIdExceptionMessage", new object[0]);
							base.EventFiringEnabled = false;
							listItem.SystemUpdate();
							throw;
						}
					}
					ULS.SendTraceTag(23951065U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Duplicate value was not UniqueSolutionIdFieldID.  Was {0}");
					throw;
				}
				catch (AppPackageDuplicateComponentException ex2)
				{
					listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = false;
					listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = false;
					listItem[GuidConstants.AppPackageErrorMessageFieldID] = ex2.Message;
					SPUserEngagement.WriteDiagnosticEvent("InvalidAppPackageErrorMessage", new Dictionary<string, object> { { "ErrorMessage", ex2.Message } });
					base.EventFiringEnabled = false;
					listItem.SystemUpdate();
					throw;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(407684U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught an exception while updating the properties of SharePoint App package {0}. Error: {1}", new object[] { text, ex3 });
					bool flag4 = false;
					if (flag)
					{
						listItem[GuidConstants.IsValidAppPackageFieldID] = false;
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903954U), ex3, null);
						if (SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(listItem))
						{
							string text6 = AppPackageErrorMessageBuilder.BuildErrorMessage(ex3);
							listItem[GuidConstants.AppPackageErrorMessageFieldID] = text6;
							SPUserEngagement.WriteDiagnosticEvent("InvalidAppPackageErrorMessage", new Dictionary<string, object> { { "ErrorMessage", text6 } });
							flag4 = true;
						}
					}
					if (!SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.revertDeployIfWritingComponentsFails, "1/19/2018", "When a failure occurs while deploying revert the deploy") && isDeploying)
					{
						listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = beforeIsDeployed;
						listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = beforeIsCurrentVersionDeployed;
						if (!flag4)
						{
							listItem[GuidConstants.AppPackageErrorMessageFieldID] = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageDeploymentErrorMessage", new object[] { ULS.CorrelationGetVisibleID() });
						}
						ULS.SendTraceTag(34968910U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Deployment reverted due to exception");
					}
					base.EventFiringEnabled = false;
					listItem.SystemUpdate();
					throw;
				}
				finally
				{
					if (base.EventFiringEnabled != eventFiringEnabled)
					{
						base.EventFiringEnabled = eventFiringEnabled;
					}
				}
			}
		}

		// Token: 0x06012277 RID: 74359 RVA: 0x006FA960 File Offset: 0x006F8B60
		private static void HandleWriteComponent(SPListItem listItem)
		{
			if (SPCorporateCatalogEventReceiver.IsThirdPartyFlightEnabled(listItem))
			{
				bool flag = listItem[GuidConstants.IsClientSideSolutionFieldID] != null && (bool)listItem[GuidConstants.IsClientSideSolutionFieldID];
				if (flag)
				{
					bool flag2 = listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] != null && (bool)listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] && (SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.ShowTrustDialogOnVersionUpgradeKillSwitch, "5/3/2017", "Show trust dialog on version upgrade kill switch") || listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] == null || (bool)listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID]);
					if (!flag2)
					{
						return;
					}
					IClientSideThirdPartyComponentProvider appCatalog = SPCorporateCatalogEventReceiver.GetAppCatalog(listItem.Web);
					appCatalog.WriteComponents(listItem);
					if (!SPClientSideFrameworkFlights.IsWebApiPermissionRequestsFlightEnabled(listItem.Web.Site))
					{
						return;
					}
					using (Stream stream = listItem.File.OpenBinaryStream())
					{
						SPAppPackageHelper spappPackageHelper = new SPAppPackageHelper(listItem.Web.Site.CompatibilityLevel);
						spappPackageHelper.LoadPackage(stream);
						SPCorporateCatalogEventReceiver.AddWebApiPermissionRequestsToList(listItem.Web, spappPackageHelper.WebApiPermissionRequests, spappPackageHelper.Title, spappPackageHelper.Version.ToString());
						return;
					}
				}
				listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = true;
			}
		}

		// Token: 0x06012278 RID: 74360 RVA: 0x006FAAA0 File Offset: 0x006F8CA0
		private static bool IsValidVersionFormat(string versionString)
		{
			Version version;
			if (string.IsNullOrEmpty(versionString) || !Version.TryParse(versionString, out version))
			{
				version = null;
			}
			return !(version == null) && version.Build >= 0 && version.Revision >= 0;
		}

		// Token: 0x06012279 RID: 74361 RVA: 0x006FAAE0 File Offset: 0x006F8CE0
		private static void UpdateCategory(SPListItem listItem)
		{
			string text = listItem[GuidConstants.SPAppCategoryFieldID] as string;
			SPFieldChoice spfieldChoice = listItem.ParentList.Fields[GuidConstants.SPAppCategoryFieldID] as SPFieldChoice;
			StringCollection choices = spfieldChoice.Choices;
			if (!string.IsNullOrEmpty(text) && !choices.Contains(text))
			{
				choices.Add(text);
				spfieldChoice.Update();
				ULS.SendTraceTag(2097415U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully added new category {0} to the Corporate Catalog.", new object[] { text });
			}
		}

		// Token: 0x0601227A RID: 74362 RVA: 0x006FAB61 File Offset: 0x006F8D61
		private static bool IsThirdPartyFlightEnabled(SPListItem item)
		{
			return SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(item.Web.Site.SiteSubscription, item.Web);
		}

		// Token: 0x0601227B RID: 74363 RVA: 0x006FAB7E File Offset: 0x006F8D7E
		private static bool IsThirdPartyFlightEnabled(SPItemEventProperties properties)
		{
			return SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(properties.Site.SiteSubscription, properties.Web);
		}

		// Token: 0x0601227C RID: 74364 RVA: 0x006FAB98 File Offset: 0x006F8D98
		private static IClientSideThirdPartyComponentProvider GetAppCatalog(SPWeb web)
		{
			bool flag = false;
			if (SPCorporateCatalogEventReceiver.IsSiteCollectionAppCatalog(web))
			{
				flag = true;
			}
			IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider;
			if (flag)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPCorporateCatalogEventReceiver.SPSiteCollectionAppCatalogProviderClassName, "SPCorporateCatalogEventReceiver.GetAppCatalog");
					clientSideThirdPartyComponentProvider.Initialize(web);
				}
				else
				{
					clientSideThirdPartyComponentProvider = new SPSiteCollectionAppCatalogProvider(web);
				}
			}
			else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPCorporateCatalogEventReceiver.SPTenantAppCatalogProviderClassName, "SPCorporateCatalogEventReceiver.GetAppCatalog");
				clientSideThirdPartyComponentProvider.Initialize(web);
			}
			else
			{
				clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(web);
			}
			return clientSideThirdPartyComponentProvider;
		}

		// Token: 0x0601227D RID: 74365 RVA: 0x006FAC0F File Offset: 0x006F8E0F
		private static bool IsSiteCollectionAppCatalog(SPWeb web)
		{
			return !SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.AcquireCorrectAppCatalogKillSwitch, "3/22/2017", "Get the correct app catalog") && web.Features[GuidConstants.CorporateCatalogFeatureID] == null;
		}

		// Token: 0x0601227E RID: 74366 RVA: 0x006FAC3C File Offset: 0x006F8E3C
		private static void AddWebApiPermissionRequestsToList(SPWeb web, List<SPWebApiPermissionRequest> permissionRequests, string packageName, string packageVersion)
		{
			bool flag = false;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open))
			{
				flag = !SPKillSwitch.IsActivated(SPCorporateCatalogEventReceiver.AcquireCorrectAppCatalogKillSwitch, "3/22/2017", "Get the correct app catalog") && web.Features[GuidConstants.CorporateCatalogFeatureID] == null;
			}
			if (flag)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddListItems | SPBasePermissions.Open))
				{
					SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
					using (SPSite spsite = new SPSite(settings.HostSiteId))
					{
						string text = SPUrlUtility.CombineUrl(spsite.ServerRelativeUrl, SPCorporateCatalogEventReceiver.WebApiPermissionRequestsListUrl);
						SPWeb spweb = spsite.OpenWeb(text, 512);
						SPList splist = spweb.TryGetListByUrl(text);
						SPCorporateCatalogEventReceiver.AddWebApiPermissionRequestsToTenantAdminList(splist, permissionRequests, packageName, packageVersion);
					}
					return;
				}
			}
			string text2 = SPUrlUtility.CombineUrl(web.Site.ServerRelativeUrl, SPCorporateCatalogEventReceiver.WebApiPermissionRequestsListUrl);
			SPCorporateCatalogEventReceiver.AddWebApiPermissionRequestsToTenantAdminList(web.TryGetListByUrl(text2), permissionRequests, packageName, packageVersion);
		}

		// Token: 0x0601227F RID: 74367 RVA: 0x006FAD54 File Offset: 0x006F8F54
		private static void AddWebApiPermissionRequestsToTenantAdminList(SPList webApiPermissionRequestsList, List<SPWebApiPermissionRequest> permissionRequests, string packageName, string packageVersion)
		{
			if (webApiPermissionRequestsList == null)
			{
				ULS.SendTraceTag(25003593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the App Catalog Web Api Permission Requests List");
			}
			foreach (SPWebApiPermissionRequest spwebApiPermissionRequest in permissionRequests)
			{
				SPListItem splistItem = webApiPermissionRequestsList.AddItem();
				splistItem[WebApiPermissionRequestConstants.ResourceIdFieldId] = spwebApiPermissionRequest.ResourceId;
				splistItem[WebApiPermissionRequestConstants.ScopeFieldId] = spwebApiPermissionRequest.Scope;
				splistItem[WebApiPermissionRequestConstants.PackageName] = packageName;
				splistItem[WebApiPermissionRequestConstants.PackageVersion] = packageVersion;
				splistItem.Update();
			}
		}

		// Token: 0x0400BCF8 RID: 48376
		private static readonly Guid AcquireCorrectAppCatalogKillSwitch = new Guid("{CC5107E3-2CA4-4941-B947-3A0F410135A8}");

		// Token: 0x0400BCF9 RID: 48377
		private static readonly Guid ShowTrustDialogOnVersionUpgradeKillSwitch = new Guid("{C251AF88-F025-4B85-A4AF-1A5371C7DB98}");

		// Token: 0x0400BCFA RID: 48378
		private static readonly Guid flightExtensionsKillSwitch = new Guid("{BC3F84E2-A761-4BED-9965-5AF9E7CBEC32}");

		// Token: 0x0400BCFB RID: 48379
		private static readonly Guid UseComponentMetadataRacerInterfaceKillSwitch = new Guid("66F8F1F4-1EFF-4596-9827-6370EAFC78F7");

		// Token: 0x0400BCFC RID: 48380
		private static readonly Guid revertDeployIfWritingComponentsFails = new Guid("{67A83D40-7649-4D71-A546-6319230FC414}");

		// Token: 0x0400BCFD RID: 48381
		private static readonly Guid killAppParsingForSecurity = new Guid("{7EB6F453-4EB0-453F-A98C-748E6A7E8FC4}");

		// Token: 0x0400BCFE RID: 48382
		private static readonly string ClientSideComponentManifestDeserializerClassName = "SPClientSideComponentManifestDeserializer";

		// Token: 0x0400BCFF RID: 48383
		private static readonly string SPSiteCollectionAppCatalogProviderClassName = "SPSiteCollectionAppCatalogProvider";

		// Token: 0x0400BD00 RID: 48384
		private static readonly string SPTenantAppCatalogProviderClassName = "SPTenantAppCatalogProvider";

		// Token: 0x0400BD01 RID: 48385
		internal static readonly string WebApiPermissionRequestsListUrl = "Lists/WebApiPermissionRequests";
	}
}
