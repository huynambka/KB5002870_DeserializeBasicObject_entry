using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020015BB RID: 5563
	internal class SPWebPropertyValues : SPPropertyValues
	{
		// Token: 0x0600E2E8 RID: 58088 RVA: 0x00596423 File Offset: 0x00594623
		internal SPWebPropertyValues(SPWeb web)
		{
			this.m_web = web;
		}

		// Token: 0x1700452E RID: 17710
		// (get) Token: 0x0600E2E9 RID: 58089 RVA: 0x00596434 File Offset: 0x00594634
		internal override string[] FieldNames
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.m_web.AllProperties.Keys)
				{
					string text = obj as string;
					if (text != null)
					{
						list.Add(text);
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x0600E2EA RID: 58090 RVA: 0x005964AC File Offset: 0x005946AC
		internal override object GetFieldValue(string fieldName)
		{
			if (!this.m_web.AllProperties.ContainsKey(fieldName))
			{
				throw new ArgumentOutOfRangeException("fieldName");
			}
			return this.m_web.AllProperties[fieldName];
		}

		// Token: 0x0600E2EB RID: 58091 RVA: 0x005964DD File Offset: 0x005946DD
		internal override void SetFieldValue(string fieldName, object value)
		{
			this.m_web.AllProperties[fieldName] = value;
		}

		// Token: 0x04008ECE RID: 36558
		private SPWeb m_web;
	}
}
