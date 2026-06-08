using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPRawDateTimeFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string result = string.Empty;
		object rowValue = navigator.GetRowValue(fieldInfo);
		if (rowValue != null)
		{
			result = rowValue.ToString();
			int num = SPUtility.StsBinaryCompareIndexOf(result, ";#");
			if (num > 0)
			{
				result = result.Substring(num + 2);
			}
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			result = DateTime.Parse(result, currentCulture).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
		}
		return result;
	}
}
