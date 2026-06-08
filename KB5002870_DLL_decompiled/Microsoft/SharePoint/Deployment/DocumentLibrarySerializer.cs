using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class DocumentLibrarySerializer : ListSerializer
{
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
			string value = (string)dataRow.ItemArray[27];
			info.AddValue("DocumentTemplateUrl", value);
		}
		ulong num = Convert.ToUInt64(dataRow.ItemArray[17], CultureInfo.InvariantCulture);
		info.AddValue("IsCatalog", (num & 0x10) != 0);
		base.GetDataFromDataSet((object)exportObject, info, context);
	}

	protected override void UpdateListData(SPList list, Dictionary<string, object> listMetaData)
	{
		base.UpdateListData(list, listMetaData);
		SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)list;
		if (listMetaData.ContainsKey("ThumbnailSize"))
		{
			int num = (int)listMetaData["ThumbnailSize"];
			if (num >= 1)
			{
				sPDocumentLibrary.ThumbnailSize = num;
			}
		}
		if (listMetaData.ContainsKey("WebImageWidth"))
		{
			int num2 = (int)listMetaData["WebImageWidth"];
			if (num2 >= 1)
			{
				sPDocumentLibrary.WebImageWidth = num2;
			}
		}
		if (listMetaData.ContainsKey("WebImageHeight"))
		{
			int num3 = (int)listMetaData["WebImageHeight"];
			if (num3 >= 1)
			{
				sPDocumentLibrary.WebImageHeight = num3;
			}
		}
		if (listMetaData.ContainsKey("IsCatalog"))
		{
			sPDocumentLibrary.IsCatalog = (bool)listMetaData["IsCatalog"];
		}
		if (listMetaData.ContainsKey("DocumentTemplateUrl"))
		{
			string path = (string)listMetaData["DocumentTemplateUrl"];
			sPDocumentLibrary.DocumentTemplateUrl = list.RootFolderUrl + "/Forms/" + Path.GetFileName(path);
		}
	}
}
