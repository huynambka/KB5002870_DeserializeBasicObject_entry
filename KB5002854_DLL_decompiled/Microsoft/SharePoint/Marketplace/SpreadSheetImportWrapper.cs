using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SpreadSheetImportWrapper
{
	private const SPListTemplateType listTemplateType = SPListTemplateType.NoListTemplate;

	private const string ImportSpreadSheetQueryStringFormat = "ListTemplate=SpreadsheetImport&ListBaseType=0&DisplayName=Spreadsheet+Import";

	private const string DefaultResourceFile = "wss";

	private const string ImportSpreadSheetTemplateName = "SpreadsheetImport";

	private static readonly Guid featureId = new Guid("DD54402F-5D38-4DD8-93D3-ECE974074169");

	internal static SPAppMetadataDetail CreateAppMetadataDetail(CultureInfo cultureInfo, SPWeb web)
	{
		SPAppMetadataDetail sPAppMetadataDetail = new SPAppMetadataDetail(new Dictionary<string, object>());
		SPAppMetadata sPAppMetadata = CreateAppMetadata(cultureInfo, web);
		sPAppMetadataDetail.Description = sPAppMetadata.ShortDescription;
		sPAppMetadataDetail.BasicDetails = sPAppMetadata;
		return sPAppMetadataDetail;
	}

	internal static SPAppMetadata CreateAppMetadata(CultureInfo cultureInfo, SPWeb web)
	{
		SPAppMetadata sPAppMetadata = new SPAppMetadata(new Dictionary<string, object>());
		sPAppMetadata.Title = GetLocalizedString("viewlsts_import_ss_title", cultureInfo);
		sPAppMetadata.ShortDescription = GetLocalizedString("viewlsts_import_ss_desc", cultureInfo);
		sPAppMetadata.ID = SPOutOfBoxAppId.GetOOBAppId(featureId, SPListTemplateType.NoListTemplate, "SpreadsheetImport");
		sPAppMetadata.Language = CultureInfo.InstalledUICulture.DisplayName;
		sPAppMetadata.ThumbnailUrl = SPUrlUtility.CombineUrl(SPUtility.GetImagesRoot(web.Site), "ltiss.png");
		sPAppMetadata.Catalog = SPAppMetadataCatalogType.SharePoint;
		sPAppMetadata.LinkUrl = GetNewPageUrlForImportSpreadSheet(web);
		return sPAppMetadata;
	}

	internal static bool IsSpreadSheetImport(Guid featureId, SPListTemplateType listTemplateType)
	{
		if (featureId == SpreadSheetImportWrapper.featureId && listTemplateType == SPListTemplateType.NoListTemplate)
		{
			return true;
		}
		return false;
	}

	internal static string GetQueryStringForImportSpreadSheet()
	{
		return "ListTemplate=SpreadsheetImport&ListBaseType=0&DisplayName=Spreadsheet+Import";
	}

	internal static string GetNewPageUrlForImportSpreadSheet(SPWeb web)
	{
		return SPOutOfBoxAppInstaller.GetListCreationPageUrl(web, "ListTemplate=SpreadsheetImport&ListBaseType=0&DisplayName=Spreadsheet+Import");
	}

	private static string GetLocalizedString(string resourceToken, CultureInfo cultureInfo)
	{
		return HttpContext.GetGlobalResourceObject("wss", resourceToken, cultureInfo) as string;
	}
}
