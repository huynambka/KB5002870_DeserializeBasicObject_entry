using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D4C RID: 11596
	internal class SPFileNameRenderWorker : SPLookupFieldRenderWorker
	{
		// Token: 0x0601C235 RID: 115253 RVA: 0x00995EA8 File Offset: 0x009940A8
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = base.RenderField(fieldInfo, navigator);
			int num = text.LastIndexOf('.');
			if (num < 0)
			{
				return text;
			}
			return text.Substring(0, num);
		}
	}
}
