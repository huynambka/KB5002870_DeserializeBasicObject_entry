using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal sealed class PictureLibrarySerializer : DocumentLibrarySerializer
{
	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
		if (!SecurityCheck.OnListExport((ExportStreamingContext)context.Context, dataRow.ItemArray[29]))
		{
			exportObject.IgnoreForExport = true;
		}
		else
		{
			base.GetDataFromDataSet((object)exportObject, info, context);
		}
	}

	protected override void UpdateListData(SPList list, Dictionary<string, object> listMetaData)
	{
		base.UpdateListData(list, listMetaData);
	}
}
