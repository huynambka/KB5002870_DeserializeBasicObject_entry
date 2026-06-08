using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200177A RID: 6010
	internal class DocumentLibrarySerializer : ListSerializer
	{
		// Token: 0x0600F932 RID: 63794 RVA: 0x00616E70 File Offset: 0x00615070
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			if (!SecurityCheck.OnListExport((ExportStreamingContext)context.Context, dataRow.ItemArray[29]))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			if (!(dataRow.ItemArray[18] is DBNull))
			{
				info.AddValue("ThumbnailSize", dataRow.ItemArray[18]);
			}
			if (!(dataRow.ItemArray[19] is DBNull))
			{
				info.AddValue("WebImageWidth", dataRow.ItemArray[19]);
			}
			if (!(dataRow.ItemArray[20] is DBNull))
			{
				info.AddValue("WebImageHeight", dataRow.ItemArray[20]);
			}
			if (!(dataRow.ItemArray[27] is DBNull))
			{
				string text = (string)dataRow.ItemArray[27];
				info.AddValue("DocumentTemplateUrl", text);
			}
			ulong num = Convert.ToUInt64(dataRow.ItemArray[17], CultureInfo.InvariantCulture);
			info.AddValue("IsCatalog", (num & 16UL) != 0UL);
			base.GetDataFromDataSet(exportObject, info, context);
		}

		// Token: 0x0600F933 RID: 63795 RVA: 0x00616F98 File Offset: 0x00615198
		protected override void UpdateListData(SPList list, Dictionary<string, object> listMetaData)
		{
			base.UpdateListData(list, listMetaData);
			SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)list;
			if (listMetaData.ContainsKey("ThumbnailSize"))
			{
				int num = (int)listMetaData["ThumbnailSize"];
				if (num >= 1)
				{
					spdocumentLibrary.ThumbnailSize = num;
				}
			}
			if (listMetaData.ContainsKey("WebImageWidth"))
			{
				int num2 = (int)listMetaData["WebImageWidth"];
				if (num2 >= 1)
				{
					spdocumentLibrary.WebImageWidth = num2;
				}
			}
			if (listMetaData.ContainsKey("WebImageHeight"))
			{
				int num3 = (int)listMetaData["WebImageHeight"];
				if (num3 >= 1)
				{
					spdocumentLibrary.WebImageHeight = num3;
				}
			}
			if (listMetaData.ContainsKey("IsCatalog"))
			{
				spdocumentLibrary.IsCatalog = (bool)listMetaData["IsCatalog"];
			}
			if (listMetaData.ContainsKey("DocumentTemplateUrl"))
			{
				string text = (string)listMetaData["DocumentTemplateUrl"];
				spdocumentLibrary.DocumentTemplateUrl = list.RootFolderUrl + "/Forms/" + Path.GetFileName(text);
			}
		}
	}
}
