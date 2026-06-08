using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPCorporateCatalogAppMetadataDetail : SPAppMetadataDetail
{
	internal static readonly Guid[] FieldIds = new Guid[29]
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

	internal static readonly Guid[] FieldIdsLegacy = new Guid[28]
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
			base.Description = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_NoDescriptionAvailable");
		}
		DateTime date = (DateTime)SPFieldDateTime.GetDateTimeFromObject(listItem.ParentList.ParentWeb, SPDateFormat.DateTime, listItem[SPBuiltInFieldId.Last_x0020_Modified], bToUtc: false);
		base.ReleasedDate = SPUtility.FormatDate(clientWeb, date, SPDateFormat.MonthYearOnly);
		base.VideoUrl = GetUrlFieldValue(listItem, GuidConstants.VideoUrlFieldID);
		base.SupportUrl = GetUrlFieldValue(listItem, GuidConstants.SupportUrlFieldID);
		SetImageUrls(listItem, clientWeb);
		base.SubType = GetAppSubtype(listItem);
		base.SupportedLocaleNames = SPAppMetadataDetail.GetSupportedLocaleNames(base.BasicDetails.SupportedLocales);
	}

	private void SetImageUrls(SPListItem listItem, SPWeb clientWeb)
	{
		Uri uri = new Uri(listItem.Web.Url, UriKind.Absolute);
		string leftPart = uri.GetLeftPart(UriPartial.Authority);
		base.ImageUrls = new List<string>();
		Guid[] imageURLFieldIDs = GuidConstants.ImageURLFieldIDs;
		foreach (Guid fieldID in imageURLFieldIDs)
		{
			string imageUrl = SPCorporateCuratedGalleryHelper.GetImageUrl(listItem, clientWeb, fieldID, leftPart);
			if (!string.IsNullOrEmpty(imageUrl))
			{
				base.ImageUrls.Add(imageUrl);
			}
		}
	}

	private static string GetUrlFieldValue(SPListItem listItem, Guid imageFieldId)
	{
		SPList parentList = listItem.ParentList;
		SPField sPField = parentList.Fields[imageFieldId];
		if (sPField.GetFieldValue(listItem[imageFieldId] as string) is SPFieldUrlValue sPFieldUrlValue)
		{
			return SPEncode.UrlDecodeAsUrl(sPFieldUrlValue.Url);
		}
		return null;
	}

	private int GetAppSubtype(SPListItem listItem)
	{
		int num = (int)listItem[GuidConstants.AppSubtypeIDFieldID];
		int result = 0;
		List<int> list = SPAppSubtypeHelper.ConvertSubtypeFlagToIntegers((SPAppSubtype)num);
		if (list.Count == 1)
		{
			result = list[0];
		}
		else
		{
			ULS.SendTraceTag(2404563u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid app subtype ID: {0}", num);
		}
		return result;
	}
}
