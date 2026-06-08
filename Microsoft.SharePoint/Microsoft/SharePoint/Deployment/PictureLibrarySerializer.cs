using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017BF RID: 6079
	internal sealed class PictureLibrarySerializer : DocumentLibrarySerializer
	{
		// Token: 0x0600FCB5 RID: 64693 RVA: 0x00637958 File Offset: 0x00635B58
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			if (!SecurityCheck.OnListExport((ExportStreamingContext)context.Context, dataRow.ItemArray[29]))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			base.GetDataFromDataSet(exportObject, info, context);
		}

		// Token: 0x0600FCB6 RID: 64694 RVA: 0x006379BB File Offset: 0x00635BBB
		protected override void UpdateListData(SPList list, Dictionary<string, object> listMetaData)
		{
			base.UpdateListData(list, listMetaData);
		}
	}
}
