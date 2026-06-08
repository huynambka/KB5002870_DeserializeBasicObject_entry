using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class DdwRuntime : BaseDdwRuntime
{
	public override string URLLookup(string ListName, string FieldAttributeName, string FieldPosition)
	{
		if (wp.SPList == null)
		{
			return string.Empty;
		}
		DataViewWebPart dataViewWebPart = null;
		if (wp is DataViewWebPart)
		{
			dataViewWebPart = wp as DataViewWebPart;
			try
			{
				int num = Convert.ToInt32(FieldPosition);
				int num2 = -1;
				string urlToEncode = dataViewWebPart.FormUrl[ListName];
				if (dataViewWebPart.stsAdapterData != null)
				{
					num2 = Array.IndexOf(dataViewWebPart.stsAdapterData.schemaCollection, FieldAttributeName);
					if (dataViewWebPart.stsAdapterData.indexArray != null)
					{
						num = Convert.ToInt32(dataViewWebPart.stsAdapterData.indexArray[FieldPosition]);
					}
				}
				if (num2 != -1)
				{
					if (ListName == "UserInfo")
					{
						string text = (string)dataViewWebPart.stsAdapterData.listItems[num2, num];
						if (dataViewWebPart.stsAdapterData.isLookupArray[num2])
						{
							text = ListItemNavigator.RemoveSeparator(text);
						}
						return SPHttpUtility.UrlPathEncodeEx(SPUtility.GetWebLayoutsFolder(dataViewWebPart.Web) + "userdisp.aspx?ID=" + dataViewWebPart.UserIDs[text], allowHashParameter: true);
					}
					if (dataViewWebPart.stsAdapterData != null && dataViewWebPart.stsAdapterData.isLookupArray != null && dataViewWebPart.stsAdapterData.isLookupArray[num2] && dataViewWebPart.stsAdapterData.listItems[num2, num] != null && dataViewWebPart.stsAdapterData.listItems[num2, num] != DBNull.Value)
					{
						return SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true) + "?ID=" + BaseDdwRuntime.GetStringBeforeSeparator((string)dataViewWebPart.stsAdapterData.listItems[num2, num]);
					}
				}
				return SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true) + "?ID=1";
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}
}
