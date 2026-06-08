using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D44 RID: 11588
	internal class SPHtmlFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C222 RID: 115234 RVA: 0x00995BA8 File Offset: 0x00993DA8
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPField field = base.GetField(fieldInfo, navigator);
			if (fieldInfo.fieldName.StartsWith("bdilid", StringComparison.OrdinalIgnoreCase) && field.Fields.List.HasExternalDataSource)
			{
				return null;
			}
			object rowValue = navigator.GetRowValue(fieldInfo);
			string text = null;
			if (rowValue != null && !(rowValue is DBNull))
			{
				text = Convert.ToString(rowValue, CultureInfo.InvariantCulture);
			}
			return field.GetFieldValueAsHtml(text);
		}
	}
}
