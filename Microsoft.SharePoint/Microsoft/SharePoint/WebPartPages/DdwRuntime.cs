using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DCD RID: 11725
	internal class DdwRuntime : BaseDdwRuntime
	{
		// Token: 0x0601C6B5 RID: 116405 RVA: 0x009B2BE8 File Offset: 0x009B0DE8
		public override string URLLookup(string ListName, string FieldAttributeName, string FieldPosition)
		{
			if (this.wp.SPList == null)
			{
				return string.Empty;
			}
			if (this.wp is DataViewWebPart)
			{
				DataViewWebPart dataViewWebPart = this.wp as DataViewWebPart;
				string text3;
				try
				{
					int num = Convert.ToInt32(FieldPosition);
					int num2 = -1;
					string text = dataViewWebPart.FormUrl[ListName];
					if (dataViewWebPart.stsAdapterData != null)
					{
						num2 = Array.IndexOf<string>(dataViewWebPart.stsAdapterData.schemaCollection, FieldAttributeName);
						if (dataViewWebPart.stsAdapterData.indexArray != null)
						{
							num = Convert.ToInt32(dataViewWebPart.stsAdapterData.indexArray[FieldPosition]);
						}
					}
					if (num2 != -1)
					{
						if (ListName == "UserInfo")
						{
							string text2 = (string)dataViewWebPart.stsAdapterData.listItems[num2, num];
							if (dataViewWebPart.stsAdapterData.isLookupArray[num2])
							{
								text2 = ListItemNavigator.RemoveSeparator(text2);
							}
							return SPHttpUtility.UrlPathEncodeEx(SPUtility.GetWebLayoutsFolder(dataViewWebPart.Web) + "userdisp.aspx?ID=" + dataViewWebPart.UserIDs[text2], true);
						}
						if (dataViewWebPart.stsAdapterData != null && dataViewWebPart.stsAdapterData.isLookupArray != null && dataViewWebPart.stsAdapterData.isLookupArray[num2] && dataViewWebPart.stsAdapterData.listItems[num2, num] != null && dataViewWebPart.stsAdapterData.listItems[num2, num] != DBNull.Value)
						{
							return SPHttpUtility.UrlPathEncodeEx(text, true) + "?ID=" + BaseDdwRuntime.GetStringBeforeSeparator((string)dataViewWebPart.stsAdapterData.listItems[num2, num]);
						}
					}
					text3 = SPHttpUtility.UrlPathEncodeEx(text, true) + "?ID=1";
				}
				catch (Exception)
				{
					text3 = string.Empty;
				}
				return text3;
			}
			return string.Empty;
		}
	}
}
