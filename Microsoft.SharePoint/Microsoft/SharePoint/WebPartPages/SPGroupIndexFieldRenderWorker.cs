using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D54 RID: 11604
	internal class SPGroupIndexFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C245 RID: 115269 RVA: 0x00996244 File Offset: 0x00994444
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			return Convert.ToString(navigator._groupIndex, CultureInfo.InvariantCulture) + '_';
		}
	}
}
