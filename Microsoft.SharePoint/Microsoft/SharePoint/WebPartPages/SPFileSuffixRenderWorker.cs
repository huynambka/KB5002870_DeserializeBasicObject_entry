using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D4D RID: 11597
	internal class SPFileSuffixRenderWorker : SPLookupFieldRenderWorker
	{
		// Token: 0x0601C237 RID: 115255 RVA: 0x00995EE0 File Offset: 0x009940E0
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = base.RenderField(fieldInfo, navigator);
			int num = text.LastIndexOf('.');
			if (num < 0)
			{
				return string.Empty;
			}
			return text.Substring(num + 1);
		}
	}
}
