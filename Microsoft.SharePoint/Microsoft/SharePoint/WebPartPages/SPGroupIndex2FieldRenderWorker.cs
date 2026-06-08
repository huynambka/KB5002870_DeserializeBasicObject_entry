using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D55 RID: 11605
	internal class SPGroupIndex2FieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C247 RID: 115271 RVA: 0x0099626A File Offset: 0x0099446A
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return Convert.ToString(navigator._groupIndex2, CultureInfo.InvariantCulture) + '_';
		}
	}
}
