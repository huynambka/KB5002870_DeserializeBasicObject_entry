using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D50 RID: 11600
	internal class SPMapFieldOverrideRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C23D RID: 115261 RVA: 0x009960D4 File Offset: 0x009942D4
		public SPMapFieldOverrideRenderWorker(BaseXsltListWebPart xslLvwp)
		{
			if (xslLvwp != null)
			{
				this._runtime = xslLvwp.RunTime;
			}
		}

		// Token: 0x0601C23E RID: 115262 RVA: 0x009960EC File Offset: 0x009942EC
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this._runtime == null || fieldInfo.fieldIndex < 0)
			{
				return string.Empty;
			}
			object rowValue = navigator.GetRowValue(fieldInfo);
			string text = Convert.ToString(rowValue, CultureInfo.InvariantCulture);
			string[] array = text.Split(new char[] { '|' });
			if (array.Length != 3)
			{
				return string.Empty;
			}
			if (fieldInfo.virtualField == VirtualFieldType.MapToOverlay)
			{
				return array[2];
			}
			return this._runtime.MapToIcon(array[0], array[1]);
		}

		// Token: 0x0401777A RID: 96122
		public DataFormDdwRuntime _runtime;
	}
}
