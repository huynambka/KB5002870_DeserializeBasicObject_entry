using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D3D RID: 11581
	internal class SPRawDateTimeFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C216 RID: 115222 RVA: 0x009957C4 File Offset: 0x009939C4
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = string.Empty;
			object rowValue = navigator.GetRowValue(fieldInfo);
			if (rowValue != null)
			{
				text = rowValue.ToString();
				int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
				if (num > 0)
				{
					text = text.Substring(num + 2);
				}
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				text = DateTime.Parse(text, currentCulture).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
			}
			return text;
		}
	}
}
