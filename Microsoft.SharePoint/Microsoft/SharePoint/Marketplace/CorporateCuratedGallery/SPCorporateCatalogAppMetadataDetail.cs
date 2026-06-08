using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA0 RID: 7328
	internal class SPCorporateCatalogAppMetadataDetail : SPAppMetadataDetail
	{
		// Token: 0x06012263 RID: 74339 RVA: 0x006F8A74 File Offset: 0x006F6C74
		internal SPCorporateCatalogAppMetadataDetail(SPListItem listItem, SPWeb clientWeb, SPAppMetadataCatalogType catalogType = SPAppMetadataCatalogType.Corporate)
			: base(new Dictionary<string, object>())
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			if (clientWeb == null)
			{
				throw new ArgumentNullException("clientWeb");
			}
			base.BasicDetails = new SPCorporateCatalogAppMetadata(listItem, clientWeb);
			if (!SPKillSwitch.IsActivated(SPAppMetadataDetail.SiteCollectionAppCatalogKillSwithGuid, "12/19/2017", "Site Collection App upgrade"))
			{
				base.BasicDetails.Catalog = catalogType;
			}
			base.Description = listItem[GuidConstants.DescriptionFieldID] as string;
			if (string.IsNullOrWhiteSpace(base.Description))
			{
				base.Description = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_NoDescriptionAvailable", new object[0]);
			}
			DateTime dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(listItem.ParentList.ParentWeb, SPDateFormat.DateTime, listItem[SPBuiltInFieldId.Last_x0020_Modified], false);
			base.ReleasedDate = SPUtility.FormatDate(clientWeb, dateTime, SPDateFormat.MonthYearOnly);
			base.VideoUrl = SPCorporateCatalogAppMetadataDetail.GetUrlFieldValue(listItem, GuidConstants.VideoUrlFieldID);
			base.SupportUrl = SPCorporateCatalogAppMetadataDetail.GetUrlFieldValue(listItem, GuidConstants.SupportUrlFieldID);
			this.SetImageUrls(listItem, clientWeb);
			base.SubType = this.GetAppSubtype(listItem);
			base.SupportedLocaleNames = SPAppMetadataDetail.GetSupportedLocaleNames(base.BasicDetails.SupportedLocales);
		}

		// Token: 0x06012264 RID: 74340 RVA: 0x006F8B94 File Offset: 0x006F6D94
		private void SetImageUrls(SPListItem listItem, SPWeb clientWeb)
		{
			Uri uri = new Uri(listItem.Web.Url, UriKind.Absolute);
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			base.ImageUrls = new List<string>();
			foreach (Guid guid in GuidConstants.ImageURLFieldIDs)
			{
				string imageUrl = SPCorporateCuratedGalleryHelper.GetImageUrl(listItem, clientWeb, guid, leftPart);
				if (!string.IsNullOrEmpty(imageUrl))
				{
					base.ImageUrls.Add(imageUrl);
				}
			}
		}

		// Token: 0x06012265 RID: 74341 RVA: 0x006F8C10 File Offset: 0x006F6E10
		private static string GetUrlFieldValue(SPListItem listItem, Guid imageFieldId)
		{
			SPList parentList = listItem.ParentList;
			SPField spfield = parentList.Fields[imageFieldId];
			SPFieldUrlValue spfieldUrlValue = spfield.GetFieldValue(listItem[imageFieldId] as string) as SPFieldUrlValue;
			if (spfieldUrlValue != null)
			{
				return SPEncode.UrlDecodeAsUrl(spfieldUrlValue.Url);
			}
			return null;
		}

		// Token: 0x06012266 RID: 74342 RVA: 0x006F8C5C File Offset: 0x006F6E5C
		private int GetAppSubtype(SPListItem listItem)
		{
			int num = (int)listItem[GuidConstants.AppSubtypeIDFieldID];
			int num2 = 0;
			List<int> list = SPAppSubtypeHelper.ConvertSubtypeFlagToIntegers((SPAppSubtype)num);
			if (list.Count == 1)
			{
				num2 = list[0];
			}
			else
			{
				ULS.SendTraceTag(2404563U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid app subtype ID: {0}", new object[] { num });
			}
			return num2;
		}

		// Token: 0x0400BCF6 RID: 48374
		internal static readonly Guid[] FieldIds = new Guid[]
		{
			SPBuiltInFieldId.UniqueId,
			GuidConstants.ContentTypeIDFieldID,
			SPBuiltInFieldId.FileLeafRef,
			GuidConstants.IsDefaultMetadataLocaleFieldID,
			GuidConstants.SupportUrlFieldID,
			GuidConstants.AssetIDFieldID,
			GuidConstants.DescriptionFieldID,
			GuidConstants.MetadataLocaleFieldID,
			GuidConstants.ProductIDFieldID,
			GuidConstants.PublisherFieldID,
			GuidConstants.ShortDescriptionFieldID,
			GuidConstants.SPAppCategoryFieldID,
			GuidConstants.ThumbnailUrlFieldID,
			GuidConstants.TitleFieldID,
			GuidConstants.VersionFieldID,
			GuidConstants.VideoUrlFieldID,
			GuidConstants.AppPermissionXMLFieldID,
			GuidConstants.PrerequisitesFieldID,
			SPBuiltInFieldId.Created_x0020_Date,
			SPBuiltInFieldId.Last_x0020_Modified,
			GuidConstants.AppSubtypeIDFieldID,
			GuidConstants.ImageURLFieldIDs[0],
			GuidConstants.ImageURLFieldIDs[1],
			GuidConstants.ImageURLFieldIDs[2],
			GuidConstants.ImageURLFieldIDs[3],
			GuidConstants.ImageURLFieldIDs[4],
			GuidConstants.AppSupportedLocalesFieldID,
			GuidConstants.IsClientSideSolutionFieldID,
			GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID
		};

		// Token: 0x0400BCF7 RID: 48375
		internal static readonly Guid[] FieldIdsLegacy = new Guid[]
		{
			SPBuiltInFieldId.UniqueId,
			GuidConstants.ContentTypeIDFieldID,
			SPBuiltInFieldId.FileLeafRef,
			GuidConstants.IsDefaultMetadataLocaleFieldID,
			GuidConstants.SupportUrlFieldID,
			GuidConstants.AssetIDFieldID,
			GuidConstants.DescriptionFieldID,
			GuidConstants.MetadataLocaleFieldID,
			GuidConstants.ProductIDFieldID,
			GuidConstants.PublisherFieldID,
			GuidConstants.ShortDescriptionFieldID,
			GuidConstants.SPAppCategoryFieldID,
			GuidConstants.ThumbnailUrlFieldID,
			GuidConstants.TitleFieldID,
			GuidConstants.VersionFieldID,
			GuidConstants.VideoUrlFieldID,
			GuidConstants.AppPermissionXMLFieldID,
			GuidConstants.PrerequisitesFieldID,
			SPBuiltInFieldId.Created_x0020_Date,
			SPBuiltInFieldId.Last_x0020_Modified,
			GuidConstants.AppSubtypeIDFieldID,
			GuidConstants.ImageURLFieldIDs[0],
			GuidConstants.ImageURLFieldIDs[1],
			GuidConstants.ImageURLFieldIDs[2],
			GuidConstants.ImageURLFieldIDs[3],
			GuidConstants.ImageURLFieldIDs[4],
			GuidConstants.AppSupportedLocalesFieldID,
			GuidConstants.IsClientSideSolutionFieldID
		};
	}
}
