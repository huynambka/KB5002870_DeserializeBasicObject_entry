using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPGroupIndex2FieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return Convert.ToString(navigator._groupIndex2, CultureInfo.InvariantCulture) + '_';
	}
}
