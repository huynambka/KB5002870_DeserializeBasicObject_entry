using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPMapFieldOverrideRenderWorker : SPFieldRenderWorker
{
	public DataFormDdwRuntime _runtime;

	public SPMapFieldOverrideRenderWorker(BaseXsltListWebPart xslLvwp)
	{
		if (xslLvwp != null)
		{
			_runtime = xslLvwp.RunTime;
		}
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (_runtime == null || fieldInfo.fieldIndex < 0)
		{
			return string.Empty;
		}
		object obj = null;
		obj = navigator.GetRowValue(fieldInfo);
		string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
		string[] array = text.Split('|');
		if (array.Length == 3)
		{
			if (fieldInfo.virtualField == VirtualFieldType.MapToOverlay)
			{
				return array[2];
			}
			return _runtime.MapToIcon(array[0], array[1]);
		}
		return string.Empty;
	}
}
