using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D52 RID: 11602
	internal class SPHandleUrlFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C241 RID: 115265 RVA: 0x009961B8 File Offset: 0x009943B8
		public SPHandleUrlFieldRenderWorker(BaseXsltListWebPart xslLvwp)
		{
			if (xslLvwp != null)
			{
				this._runtime = xslLvwp.RunTime;
			}
		}

		// Token: 0x0601C242 RID: 115266 RVA: 0x009961D0 File Offset: 0x009943D0
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this._runtime != null)
			{
				string text = navigator.GetRowValue(fieldInfo) as string;
				if (!string.IsNullOrEmpty(text))
				{
					return this._runtime.HtmlTransHandleUrl(text);
				}
			}
			return string.Empty;
		}

		// Token: 0x0401777C RID: 96124
		public DataFormDdwRuntime _runtime;
	}
}
