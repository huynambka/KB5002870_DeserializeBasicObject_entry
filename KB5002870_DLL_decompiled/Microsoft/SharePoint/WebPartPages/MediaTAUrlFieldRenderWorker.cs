using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MicroService.Internal;

namespace Microsoft.SharePoint.WebPartPages;

internal class MediaTAUrlFieldRenderWorker : SPFieldRenderWorker
{
	private static readonly HashSet<string> PropertiesValidForAllFiles = new HashSet<string>(new string[7] { ".mediaBaseUrl", ".spResourceUrl", ".spItemUrl", ".fileType", ".callerStack", ".correlationId", ".ctag" });

	private readonly SPContext _spContext;

	private readonly SPListItem _spListItem;

	private MediaTAUrlGenerator _cachedUrlGenerator;

	public MediaTAUrlFieldRenderWorker(SPContext spContext, SPListItem spListItem)
	{
		if (spContext == null)
		{
			throw new ArgumentNullException("spContext");
		}
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		_spContext = spContext;
		_spListItem = spListItem;
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string input = navigator.GetRowValue(fieldInfo.fieldIndex) as string;
		if (!Guid.TryParse(input, out var result) || result == Guid.Empty)
		{
			ULS.SendTraceTag(18650006u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "MediaTA url generaiton skipped because uniqueId is empty or failed to parse as Guid");
			return null;
		}
		string text = navigator.GetRowValue(fieldInfo.fieldIndex2) as string;
		if (string.IsNullOrEmpty(text) && !PropertiesValidForAllFiles.Contains(fieldInfo.fieldName))
		{
			ULS.SendTraceTag(18650007u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "MediaTA url generaiton skipped because fileType is null or empty");
			return null;
		}
		string value = navigator.GetRowValue(fieldInfo.fieldIndex3) as string;
		if (!Enum.TryParse<SPFileLevel>(value, ignoreCase: true, out var result2))
		{
			result2 = SPFileLevel.Published;
		}
		MediaTAUrlGenerator mediaTAUrlGenerator;
		if (_cachedUrlGenerator != null && _cachedUrlGenerator.UniqueId == result)
		{
			mediaTAUrlGenerator = _cachedUrlGenerator;
		}
		else
		{
			SPList parentList = _spListItem.ParentList;
			if (parentList == null || parentList.ParentWeb == null)
			{
				ULS.SendTraceTag(19796424u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "The SPListItem [ID={0}] parent list, or parent web is NULL. Skip mediaTA field rendering ", _spListItem.ID);
				return null;
			}
			ULS.SendTraceTag(19796423u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "MediaTAUrlFieldRednerWorker:: rendering mediaTA service Urls for the list item");
			mediaTAUrlGenerator = (_cachedUrlGenerator = new MediaTAUrlGenerator(parentList.ParentWeb, _spListItem, result, text, result2));
		}
		switch (fieldInfo.fieldName)
		{
		case ".mediaBaseUrl":
			return MediaTAUrlGenerator.MediaBaseUrl;
		case ".spResourceUrl":
			return mediaTAUrlGenerator.SpResourceUrl;
		case ".spItemUrl":
			return mediaTAUrlGenerator.SpItemUrl;
		case ".fileType":
			return text;
		case ".hasOfficePreview":
			return mediaTAUrlGenerator.HasMediaOperationUrl("OfficeBundle").ToString();
		case ".hasPdf":
			return mediaTAUrlGenerator.HasMediaOperationUrl("pdf").ToString();
		case ".hasThumbnail":
			return mediaTAUrlGenerator.HasMediaOperationUrl("thumbnail").ToString();
		case ".hasVideoManifest":
			return mediaTAUrlGenerator.HasMediaOperationUrl("videomanifest").ToString();
		case ".hasBxf":
			return mediaTAUrlGenerator.HasMediaOperationUrl("bxf").ToString();
		case ".hasGlb":
			return mediaTAUrlGenerator.HasMediaOperationUrl("glb").ToString();
		case ".hasHtml":
			return mediaTAUrlGenerator.HasMediaOperationUrl("html").ToString();
		case ".ctag":
		{
			string result3 = string.Empty;
			int num = 0;
			try
			{
				string s = navigator.GetRowValue(fieldInfo.fieldIndex4) as string;
				num = int.Parse(s);
				string text2 = SPFolder.BuildETag(result, num);
				result3 = string.Format("{0}{1}", "\"c:", text2.Substring(1));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19968408u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to build CTag for the item [UniqueId={0}, contentVersion={1}]: {2}", result, num, ex);
			}
			return result3;
		}
		case ".callerStack":
			return mediaTAUrlGenerator.CallerStack;
		case ".correlationId":
			return mediaTAUrlGenerator.CorrelationId;
		case ".thumbnailUrl":
			return mediaTAUrlGenerator.GenerateThumbnailUrl(generateUrlTemplate: true);
		case ".videoManifestUrl":
			return mediaTAUrlGenerator.GenerateVideoManifestUrl(generateUrlTemplate: true);
		case ".pdfConversionUrl":
			return mediaTAUrlGenerator.GeneratePdfConversionUrl(generateUrlTemplate: true);
		case ".officeBundleGetFragment":
			return mediaTAUrlGenerator.GenerateOfficeBundleGetFragmentUrl(generateUrlTemplate: true);
		case ".officeBundleGenerate":
			return mediaTAUrlGenerator.GenerateOfficeBundleGenerateUrl(generateUrlTemplate: true);
		default:
			ULS.SendTraceTag(18650008u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Invalid field name '{0}' passed to MediaTAUrlFieldRenderWorker", fieldInfo.fieldName);
			return null;
		}
	}
}
