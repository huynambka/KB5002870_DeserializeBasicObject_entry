using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPGroupIndexFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		return Convert.ToString(navigator._groupIndex, CultureInfo.InvariantCulture) + '_';
	}
}
