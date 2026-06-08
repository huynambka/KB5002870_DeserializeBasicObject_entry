using System;
using System.Globalization;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D3E RID: 11582
	internal class SPAggValueFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C218 RID: 115224 RVA: 0x0099583C File Offset: 0x00993A3C
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			object obj;
			if (this.m_queryType != SPAggValueFieldRenderWorker.MultiQueryType.None && navigator._rowIndex == 0)
			{
				obj = navigator.GetRowValue(fieldInfo, navigator._rowIndex + 1);
				if (this.m_queryType == SPAggValueFieldRenderWorker.MultiQueryType.Count)
				{
					int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
					num++;
					obj = Convert.ToString(num, CultureInfo.InvariantCulture);
				}
			}
			else
			{
				obj = navigator.GetRowValue(fieldInfo);
			}
			string text = null;
			if (obj != null && !(obj is DBNull))
			{
				text = Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
			SPField field = base.GetField(fieldInfo, navigator);
			if (field is SPFieldNumber)
			{
				return HttpUtility.HtmlDecode(field.GetFieldValueAsHtml(text));
			}
			return text;
		}

		// Token: 0x0401776D RID: 96109
		internal SPAggValueFieldRenderWorker.MultiQueryType m_queryType;

		// Token: 0x02002D3F RID: 11583
		internal enum MultiQueryType
		{
			// Token: 0x0401776F RID: 96111
			None,
			// Token: 0x04017770 RID: 96112
			Count,
			// Token: 0x04017771 RID: 96113
			Other
		}
	}
}
