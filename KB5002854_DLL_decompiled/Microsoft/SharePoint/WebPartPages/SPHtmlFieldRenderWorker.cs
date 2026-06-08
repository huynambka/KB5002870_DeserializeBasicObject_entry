using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPHtmlFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		SPField field = GetField(fieldInfo, navigator);
		if (fieldInfo.fieldName.StartsWith("bdilid", StringComparison.OrdinalIgnoreCase) && field.Fields.List.HasExternalDataSource)
		{
			return null;
		}
		object rowValue = navigator.GetRowValue(fieldInfo);
		string value = null;
		if (rowValue != null && !(rowValue is DBNull))
		{
			value = Convert.ToString(rowValue, CultureInfo.InvariantCulture);
		}
		return field.GetFieldValueAsHtml(value);
	}
}
