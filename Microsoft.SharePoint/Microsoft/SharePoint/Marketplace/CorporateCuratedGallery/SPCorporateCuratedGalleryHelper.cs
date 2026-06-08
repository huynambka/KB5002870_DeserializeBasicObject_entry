using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA8 RID: 7336
	internal class SPCorporateCuratedGalleryHelper
	{
		// Token: 0x060122AC RID: 74412 RVA: 0x006FC8FC File Offset: 0x006FAAFC
		internal static SPList GetOfficeExtensionCatalog(SPWeb web)
		{
			return SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(web, "61E874CD-3AC3-4531-8628-28C3ACB78279");
		}

		// Token: 0x060122AD RID: 74413 RVA: 0x006FC90C File Offset: 0x006FAB0C
		internal static SPList GetCorporateCatalogList(SPWeb web, bool siteCollectionCatalog = false)
		{
			string text = "0AC11793-9C2F-4CAC-8F22-33F93FAC18F2";
			if (siteCollectionCatalog)
			{
				text = "{88DC6E04-3256-401B-9851-8E07674BB0D6}";
			}
			return SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureIdAndContentTypeId(web, text, "0x01010C");
		}

		// Token: 0x060122AE RID: 74414 RVA: 0x006FC934 File Offset: 0x006FAB34
		internal static SPList GetListByTemplateFeatureId(SPWeb web, string templateFeatureId)
		{
			return SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureIdAndContentTypeId(web, templateFeatureId, null);
		}

		// Token: 0x060122AF RID: 74415 RVA: 0x006FC940 File Offset: 0x006FAB40
		private static SPList GetListByTemplateFeatureIdAndContentTypeId(SPWeb web, string templateFeatureId, string contentTypeId)
		{
			Guid guid;
			if (Guid.TryParse(templateFeatureId, out guid))
			{
				foreach (object obj in web.Lists)
				{
					SPList splist = (SPList)obj;
					if (splist.TemplateFeatureId == guid && (string.IsNullOrEmpty(contentTypeId) || SPCorporateCuratedGalleryHelper.ListHasContentTypeId(splist, contentTypeId)))
					{
						return splist;
					}
				}
			}
			return null;
		}

		// Token: 0x060122B0 RID: 74416 RVA: 0x006FC9C8 File Offset: 0x006FABC8
		private static bool ListHasContentTypeId(SPList list, string contentTypeId)
		{
			SPContentTypeId spcontentTypeId = new SPContentTypeId(contentTypeId);
			foreach (object obj in list.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				if (spcontentType != null)
				{
					SPContentTypeId id = spcontentType.Id;
					if (spcontentType.Id.IsChildOf(spcontentTypeId))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060122B1 RID: 74417 RVA: 0x006FCA48 File Offset: 0x006FAC48
		internal static string GenerateHostSiteUrl(SPWebApplication webApplication)
		{
			string text = SPResource.GetString(SPGlobal.ServerCulture, "DefaultInclusionName", new object[0]);
			SPPrefixCollection prefixes = webApplication.Prefixes;
			if (!prefixes.Contains(text))
			{
				text = null;
				foreach (object obj in prefixes)
				{
					SPPrefix spprefix = (SPPrefix)obj;
					if (spprefix.PrefixType == SPPrefixType.WildcardInclusion)
					{
						text = spprefix.Name;
						break;
					}
				}
				if (text == null)
				{
					ULS.SendTraceTag(525336U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Cannot create a Corporate Gallery site since there is no inclusion defined for Web application {0}.", new object[] { webApplication.GetResponseUri(SPUrlZone.Default) });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoInclusionDefinedForCreateSite", new object[0]));
				}
			}
			return string.Format(CultureInfo.InvariantCulture, "/{0}/{1}", new object[]
			{
				text,
				Guid.NewGuid().ToString()
			});
		}

		// Token: 0x060122B2 RID: 74418 RVA: 0x006FCB5C File Offset: 0x006FAD5C
		internal static bool CheckContentType(SPListItem listItem, string contentTypeIdString)
		{
			SPContentTypeId spcontentTypeId = new SPContentTypeId(contentTypeIdString);
			object obj = listItem[GuidConstants.ContentTypeIDFieldID];
			return obj != null && ((SPContentTypeId)obj).IsChildOf(spcontentTypeId);
		}

		// Token: 0x060122B3 RID: 74419 RVA: 0x006FCB94 File Offset: 0x006FAD94
		internal static string CalculateHash(Stream stream)
		{
			SHA512Managed sha512Managed = new SHA512Managed();
			byte[] array = sha512Managed.ComputeHash(stream);
			return Convert.ToBase64String(array);
		}

		// Token: 0x060122B4 RID: 74420 RVA: 0x006FCBB8 File Offset: 0x006FADB8
		internal static string GetUrlStringFromUrlField(SPListItem listItem, Guid fieldId)
		{
			string text = null;
			if (listItem.ParentList.Fields.Contains(fieldId))
			{
				SPField spfield = listItem.ParentList.Fields[fieldId];
				string text2 = listItem[fieldId] as string;
				if (text2 != null)
				{
					SPFieldUrlValue spfieldUrlValue = spfield.GetFieldValue(text2) as SPFieldUrlValue;
					text = ((spfieldUrlValue == null) ? null : SPEncode.UrlDecodeAsUrl(spfieldUrlValue.Url));
				}
			}
			return text;
		}

		// Token: 0x060122B5 RID: 74421 RVA: 0x006FCC1C File Offset: 0x006FAE1C
		internal static DateTime ReadDateTimeFromDateTimeField(SPListItem listItem, Guid fieldId)
		{
			object obj = listItem[fieldId];
			return (DateTime)SPFieldDateTime.GetDateTimeFromObject(listItem.ParentList.ParentWeb, SPDateFormat.DateTime, obj, false);
		}

		// Token: 0x060122B6 RID: 74422 RVA: 0x006FCC4C File Offset: 0x006FAE4C
		internal static bool TryReadGuidFromField(SPListItem listItem, Guid fieldId, out Guid guid)
		{
			guid = Guid.Empty;
			string text = listItem[fieldId] as string;
			return !string.IsNullOrWhiteSpace(text) && Guid.TryParse(text, out guid);
		}

		// Token: 0x060122B7 RID: 74423 RVA: 0x006FCC84 File Offset: 0x006FAE84
		internal static SPFeature EnsureSettingsFeature(SPWebApplication webApplication)
		{
			if (webApplication == null)
			{
				return null;
			}
			SPFeature spfeature = webApplication.Features[GuidConstants.CorporateCuratedGallerySettingsFeatureID];
			if (spfeature != null)
			{
				ULS.SendTraceTag(2213505U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery Settings feature has already been activated on web application {0}.", new object[] { webApplication.GetResponseUri(SPUrlZone.Default) });
				return spfeature;
			}
			ULS.SendTraceTag(2213504U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Activating Corporate Curated Gallery Settings feature on web application {0}.", new object[] { webApplication.GetResponseUri(SPUrlZone.Default) });
			webApplication.Features.Add(GuidConstants.CorporateCuratedGallerySettingsFeatureID);
			spfeature = webApplication.Features[GuidConstants.CorporateCuratedGallerySettingsFeatureID];
			ULS.SendTraceTag(2213506U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Activating Corporate Curated Gallery Settings feature {0} on web application {1}.", new object[]
			{
				(spfeature == null) ? "failed" : "succeeded",
				webApplication.GetResponseUri(SPUrlZone.Default)
			});
			if (spfeature == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ActivatingSettingsFeatureFailed", new object[0]));
			}
			return spfeature;
		}

		// Token: 0x060122B8 RID: 74424 RVA: 0x006FCD80 File Offset: 0x006FAF80
		internal static void UpdateViewFields(SPList list, int baseViewID, IList<string> viewFieldsToBeRemoved, IList<string> viewFieldsToBeAdded, SPLog log)
		{
			log.InfoTag(2474074U, "Update views with base view ID {0} for {1} on site {2}", new object[] { baseViewID, list.Title, list.ParentWebUrl });
			string text = baseViewID.ToString(CultureInfo.InvariantCulture);
			int count = list.Views.Count;
			for (int i = 0; i < count; i++)
			{
				string text2 = string.Empty;
				try
				{
					SPView spview = list.Views[i];
					text2 = spview.Title;
					log.InfoTag(2474075U, "Updating view {0}", new object[] { text2 });
					if (string.Equals(spview.BaseViewID, text, StringComparison.Ordinal))
					{
						foreach (string text3 in viewFieldsToBeRemoved)
						{
							if (spview.ViewFields.Exists(text3))
							{
								spview.ViewFields.Delete(text3);
							}
						}
						foreach (string text4 in viewFieldsToBeAdded)
						{
							if (!spview.ViewFields.Exists(text4))
							{
								spview.ViewFields.Add(text4);
							}
						}
						spview.Update();
						log.InfoTag(2474076U, "Successfully update view {0}.", new object[] { text2 });
					}
				}
				catch (SPException ex)
				{
					log.WarningTag(2474077U, "Not able to update view {0}. Skip it.", ex, new object[] { text2 });
				}
				catch (Exception ex2)
				{
					log.ErrorTag(2474078U, "Failed to update view {0}.", ex2, new object[] { text2 });
					throw;
				}
			}
			log.InfoTag(2474079U, "Successfully updated all views with base view ID {0} for {1} on site {2}", new object[] { baseViewID, list.Title, list.ParentWebUrl });
		}

		// Token: 0x060122B9 RID: 74425 RVA: 0x006FCFE4 File Offset: 0x006FB1E4
		internal static void EnsureCorporateCatalogOnQuickLaunch(SPWeb web)
		{
			SPCorporateCuratedGalleryHelper.EnsureListOnQuickLaunch(web, "0AC11793-9C2F-4CAC-8F22-33F93FAC18F2", "0x01010C");
		}

		// Token: 0x060122BA RID: 74426 RVA: 0x006FCFF6 File Offset: 0x006FB1F6
		internal static void EnsureListOnQuickLaunch(SPWeb web, string featureId)
		{
			if (featureId.Equals("0AC11793-9C2F-4CAC-8F22-33F93FAC18F2"))
			{
				SPCorporateCuratedGalleryHelper.EnsureListOnQuickLaunch(web, "0AC11793-9C2F-4CAC-8F22-33F93FAC18F2", "0x01010C");
				return;
			}
			SPCorporateCuratedGalleryHelper.EnsureListOnQuickLaunch(web, featureId, null);
		}

		// Token: 0x060122BB RID: 74427 RVA: 0x006FD020 File Offset: 0x006FB220
		internal static void EnsureListOnQuickLaunch(SPWeb web, string featureId, string contentTypeId)
		{
			if (web == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			SPList listByTemplateFeatureIdAndContentTypeId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureIdAndContentTypeId(web, featureId, contentTypeId);
			if (listByTemplateFeatureIdAndContentTypeId == null)
			{
				ULS.SendTraceTag(18614168U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find list with template feature Id = '{0}' on web {1}. Skip adding it to quick launch.", new object[] { featureId, web.Url });
				return;
			}
			listByTemplateFeatureIdAndContentTypeId.OnQuickLaunch = true;
			listByTemplateFeatureIdAndContentTypeId.Update();
		}

		// Token: 0x060122BC RID: 74428 RVA: 0x006FD090 File Offset: 0x006FB290
		internal static string GetImageUrl(SPListItem listItem, SPWeb clientWeb, Guid fieldID, string corporateCatalogWebUriAuthority)
		{
			string text = SPCorporateCuratedGalleryHelper.GetUrlStringFromUrlField(listItem, fieldID);
			if (!string.IsNullOrWhiteSpace(text) && clientWeb != null)
			{
				Uri uri = new Uri(text, UriKind.Absolute);
				string leftPart = uri.GetLeftPart(UriPartial.Authority);
				if (string.Equals(leftPart, corporateCatalogWebUriAuthority, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = Microsoft.SharePoint.Utilities.SPUtility.MakeLayoutsUrlCore(clientWeb, "AppCatalogImage.ashx", null, false, false, 0, 0);
					text = text2 + "?" + SPHttpUtility.UrlKeyValueEncode("ImageUrl", text);
				}
			}
			return text;
		}

		// Token: 0x060122BD RID: 74429 RVA: 0x006FD0F3 File Offset: 0x006FB2F3
		internal static void SetClientSideAssetLibraryPermissions(SPWeb web)
		{
			if (!SPKillSwitch.IsActivated(SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissionsKillSwitch, "09/05/2017", "Provision client side assets library in the app catalog."))
			{
				SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryAccess(web);
				if (SPKillSwitch.IsActivated(SPCorporateCuratedGalleryHelper.DisableAddingClientSideAssetsLibraryToPublicCDNOriginsKillSwitch, "10/2/2017", "Disable addition of ClientSideAssets library to the Public CDN origins."))
				{
					SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryAsCDNAccessible(web);
				}
			}
		}

		// Token: 0x060122BE RID: 74430 RVA: 0x006FD130 File Offset: 0x006FB330
		private static void SetClientSideAssetLibraryAccess(SPWeb web)
		{
			SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(web.ServerRelativePath, SPCorporateCuratedGalleryHelper.ClientSideAssetLibraryRelativePath);
			SPList list = web.GetList(spresourcePath);
			if (list != null)
			{
				list.BreakRoleInheritance(true);
				list.AllowEveryoneViewItems = true;
				list.Update();
				return;
			}
			ULS.SendTraceTag(25040915U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientSideAssets library does not exist in the app catalog.");
		}

		// Token: 0x060122BF RID: 74431 RVA: 0x006FD184 File Offset: 0x006FB384
		private static void SetClientSideAssetLibraryAsCDNAccessible(SPWeb web)
		{
		}

		// Token: 0x0400BD0F RID: 48399
		private static SPResourcePath ClientSideAssetLibraryRelativePath = SPResourcePath.FromDecodedUrl("ClientSideAssets");

		// Token: 0x0400BD10 RID: 48400
		private static string ClientSideAssetCdnOriginEntry = "*/" + "ClientSideAssets".ToUpperInvariant();

		// Token: 0x0400BD11 RID: 48401
		private static readonly Guid SetClientSideAssetLibraryPermissionsKillSwitch = new Guid("443ab4f9-3433-49fb-854a-7aa6b18eb098");

		// Token: 0x0400BD12 RID: 48402
		private static readonly Guid DisableAddingClientSideAssetsLibraryToPublicCDNOriginsKillSwitch = new Guid("EEB32C9D-3B57-46d2-85F4-17CA9A28C408");
	}
}
