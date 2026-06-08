using System;
using System.Globalization;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPAggValueFieldRenderWorker : SPFieldRenderWorker
{
	internal enum MultiQueryType
	{
		None,
		Count,
		Other
	}

	internal MultiQueryType m_queryType;

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		object obj;
		if (m_queryType != MultiQueryType.None && navigator._rowIndex == 0)
		{
			obj = navigator.GetRowValue(fieldInfo, navigator._rowIndex + 1);
			if (m_queryType == MultiQueryType.Count)
			{
				int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
				num++;
				obj = Convert.ToString(num, CultureInfo.InvariantCulture);
			}
		}
		else
		{
			obj = navigator.GetRowValue(fieldInfo);
		}
		string text = null;
		if (obj != null && !(obj is DBNull))
		{
			text = Convert.ToString(obj, CultureInfo.InvariantCulture);
		}
		SPField field = GetField(fieldInfo, navigator);
		if (field is SPFieldNumber)
		{
			return HttpUtility.HtmlDecode(field.GetFieldValueAsHtml(text));
		}
		return text;
	}
}
