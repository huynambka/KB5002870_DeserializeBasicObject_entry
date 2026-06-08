using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D53 RID: 11603
	internal class SPNewGroupFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C243 RID: 115267 RVA: 0x0099620C File Offset: 0x0099440C
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPField field = base.GetField(fieldInfo, navigator);
			if (navigator.IsNewGroup(field.InternalName, fieldInfo))
			{
				return BaseXsltListWebPart.XslOneString;
			}
			return string.Empty;
		}
	}
}
