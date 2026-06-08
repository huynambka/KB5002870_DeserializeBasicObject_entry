using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D51 RID: 11601
	internal class SPProgIDFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C23F RID: 115263 RVA: 0x00996164 File Offset: 0x00994364
		public SPProgIDFieldRenderWorker(BaseXsltListWebPart xslLvwp)
		{
			if (xslLvwp != null)
			{
				this._runtime = xslLvwp.RunTime;
			}
		}

		// Token: 0x0601C240 RID: 115264 RVA: 0x0099617C File Offset: 0x0099437C
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this._runtime != null)
			{
				string text = navigator.GetRowValue(fieldInfo) as string;
				if (!string.IsNullOrEmpty(text))
				{
					return this._runtime.HtmlTransProgID(text);
				}
			}
			return "FALSE";
		}

		// Token: 0x0401777B RID: 96123
		public DataFormDdwRuntime _runtime;
	}
}
