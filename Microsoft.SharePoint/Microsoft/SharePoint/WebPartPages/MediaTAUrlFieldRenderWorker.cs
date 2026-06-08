using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MicroService.Internal;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D5F RID: 11615
	internal class MediaTAUrlFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C25F RID: 115295 RVA: 0x00996CA3 File Offset: 0x00994EA3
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
			this._spContext = spContext;
			this._spListItem = spListItem;
		}

		// Token: 0x0601C260 RID: 115296 RVA: 0x00996CD8 File Offset: 0x00994ED8
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = navigator.GetRowValue(fieldInfo.fieldIndex) as string;
			Guid guid;
			if (!Guid.TryParse(text, out guid) || guid == Guid.Empty)
			{
				ULS.SendTraceTag(18650006U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "MediaTA url generaiton skipped because uniqueId is empty or failed to parse as Guid");
				return null;
			}
			string text2 = navigator.GetRowValue(fieldInfo.fieldIndex2) as string;
			if (string.IsNullOrEmpty(text2) && !MediaTAUrlFieldRenderWorker.PropertiesValidForAllFiles.Contains(fieldInfo.fieldName))
			{
				ULS.SendTraceTag(18650007U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "MediaTA url generaiton skipped because fileType is null or empty");
				return null;
			}
			string text3 = navigator.GetRowValue(fieldInfo.fieldIndex3) as string;
			SPFileLevel spfileLevel;
			if (!Enum.TryParse<SPFileLevel>(text3, true, out spfileLevel))
			{
				spfileLevel = SPFileLevel.Published;
			}
			MediaTAUrlGenerator mediaTAUrlGenerator;
			if (this._cachedUrlGenerator != null && this._cachedUrlGenerator.UniqueId == guid)
			{
				mediaTAUrlGenerator = this._cachedUrlGenerator;
			}
			else
			{
				SPList parentList = this._spListItem.ParentList;
				if (parentList == null || parentList.ParentWeb == null)
				{
					ULS.SendTraceTag(19796424U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "The SPListItem [ID={0}] parent list, or parent web is NULL. Skip mediaTA field rendering ", new object[] { this._spListItem.ID });
					return null;
				}
				ULS.SendTraceTag(19796423U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "MediaTAUrlFieldRednerWorker:: rendering mediaTA service Urls for the list item");
				mediaTAUrlGenerator = new MediaTAUrlGenerator(parentList.ParentWeb, this._spListItem, guid, text2, spfileLevel);
				this._cachedUrlGenerator = mediaTAUrlGenerator;
			}
			string fieldName;
			switch (fieldName = fieldInfo.fieldName)
			{
			case ".mediaBaseUrl":
				return MediaTAUrlGenerator.MediaBaseUrl;
			case ".spResourceUrl":
				return mediaTAUrlGenerator.SpResourceUrl;
			case ".spItemUrl":
				return mediaTAUrlGenerator.SpItemUrl;
			case ".fileType":
				return text2;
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
				string text4 = string.Empty;
				int num2 = 0;
				try
				{
					string text5 = navigator.GetRowValue(fieldInfo.fieldIndex4) as string;
					num2 = int.Parse(text5);
					string text6 = SPFolder.BuildETag(guid, num2);
					text4 = string.Format("{0}{1}", "\"c:", text6.Substring(1));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19968408U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to build CTag for the item [UniqueId={0}, contentVersion={1}]: {2}", new object[] { guid, num2, ex });
				}
				return text4;
			}
			case ".callerStack":
				return mediaTAUrlGenerator.CallerStack;
			case ".correlationId":
				return mediaTAUrlGenerator.CorrelationId;
			case ".thumbnailUrl":
				return mediaTAUrlGenerator.GenerateThumbnailUrl(true, null, null);
			case ".videoManifestUrl":
				return mediaTAUrlGenerator.GenerateVideoManifestUrl(true, null, null);
			case ".pdfConversionUrl":
				return mediaTAUrlGenerator.GeneratePdfConversionUrl(true);
			case ".officeBundleGetFragment":
				return mediaTAUrlGenerator.GenerateOfficeBundleGetFragmentUrl(true);
			case ".officeBundleGenerate":
				return mediaTAUrlGenerator.GenerateOfficeBundleGenerateUrl(true);
			}
			ULS.SendTraceTag(18650008U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Invalid field name '{0}' passed to MediaTAUrlFieldRenderWorker", new object[] { fieldInfo.fieldName });
			return null;
		}

		// Token: 0x0401778D RID: 96141
		private static readonly HashSet<string> PropertiesValidForAllFiles = new HashSet<string>(new string[] { ".mediaBaseUrl", ".spResourceUrl", ".spItemUrl", ".fileType", ".callerStack", ".correlationId", ".ctag" });

		// Token: 0x0401778E RID: 96142
		private readonly SPContext _spContext;

		// Token: 0x0401778F RID: 96143
		private readonly SPListItem _spListItem;

		// Token: 0x04017790 RID: 96144
		private MediaTAUrlGenerator _cachedUrlGenerator;
	}
}
