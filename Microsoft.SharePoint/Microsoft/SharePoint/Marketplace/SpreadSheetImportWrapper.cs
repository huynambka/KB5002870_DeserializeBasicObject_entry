using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CF5 RID: 7413
	internal class SpreadSheetImportWrapper
	{
		// Token: 0x06012518 RID: 75032 RVA: 0x007076E4 File Offset: 0x007058E4
		internal static SPAppMetadataDetail CreateAppMetadataDetail(CultureInfo cultureInfo, SPWeb web)
		{
			SPAppMetadataDetail spappMetadataDetail = new SPAppMetadataDetail(new Dictionary<string, object>());
			SPAppMetadata spappMetadata = SpreadSheetImportWrapper.CreateAppMetadata(cultureInfo, web);
			spappMetadataDetail.Description = spappMetadata.ShortDescription;
			spappMetadataDetail.BasicDetails = spappMetadata;
			return spappMetadataDetail;
		}

		// Token: 0x06012519 RID: 75033 RVA: 0x00707718 File Offset: 0x00705918
		internal static SPAppMetadata CreateAppMetadata(CultureInfo cultureInfo, SPWeb web)
		{
			return new SPAppMetadata(new Dictionary<string, object>())
			{
				Title = SpreadSheetImportWrapper.GetLocalizedString("viewlsts_import_ss_title", cultureInfo),
				ShortDescription = SpreadSheetImportWrapper.GetLocalizedString("viewlsts_import_ss_desc", cultureInfo),
				ID = SPOutOfBoxAppId.GetOOBAppId(SpreadSheetImportWrapper.featureId, SPListTemplateType.NoListTemplate, "SpreadsheetImport"),
				Language = CultureInfo.InstalledUICulture.DisplayName,
				ThumbnailUrl = SPUrlUtility.CombineUrl(SPUtility.GetImagesRoot(web.Site), "ltiss.png"),
				Catalog = SPAppMetadataCatalogType.SharePoint,
				LinkUrl = SpreadSheetImportWrapper.GetNewPageUrlForImportSpreadSheet(web)
			};
		}

		// Token: 0x0601251A RID: 75034 RVA: 0x007077A7 File Offset: 0x007059A7
		internal static bool IsSpreadSheetImport(Guid featureId, SPListTemplateType listTemplateType)
		{
			return featureId == SpreadSheetImportWrapper.featureId && listTemplateType == SPListTemplateType.NoListTemplate;
		}

		// Token: 0x0601251B RID: 75035 RVA: 0x007077BC File Offset: 0x007059BC
		internal static string GetQueryStringForImportSpreadSheet()
		{
			return "ListTemplate=SpreadsheetImport&ListBaseType=0&DisplayName=Spreadsheet+Import";
		}

		// Token: 0x0601251C RID: 75036 RVA: 0x007077C3 File Offset: 0x007059C3
		internal static string GetNewPageUrlForImportSpreadSheet(SPWeb web)
		{
			return SPOutOfBoxAppInstaller.GetListCreationPageUrl(web, "ListTemplate=SpreadsheetImport&ListBaseType=0&DisplayName=Spreadsheet+Import");
		}

		// Token: 0x0601251D RID: 75037 RVA: 0x007077D0 File Offset: 0x007059D0
		private static string GetLocalizedString(string resourceToken, CultureInfo cultureInfo)
		{
			return HttpContext.GetGlobalResourceObject("wss", resourceToken, cultureInfo) as string;
		}

		// Token: 0x0400C15F RID: 49503
		private const SPListTemplateType listTemplateType = SPListTemplateType.NoListTemplate;

		// Token: 0x0400C160 RID: 49504
		private const string ImportSpreadSheetQueryStringFormat = "ListTemplate=SpreadsheetImport&ListBaseType=0&DisplayName=Spreadsheet+Import";

		// Token: 0x0400C161 RID: 49505
		private const string DefaultResourceFile = "wss";

		// Token: 0x0400C162 RID: 49506
		private const string ImportSpreadSheetTemplateName = "SpreadsheetImport";

		// Token: 0x0400C163 RID: 49507
		private static readonly Guid featureId = new Guid("DD54402F-5D38-4DD8-93D3-ECE974074169");
	}
}
