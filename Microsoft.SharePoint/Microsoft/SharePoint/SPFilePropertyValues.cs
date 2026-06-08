using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001447 RID: 5191
	internal class SPFilePropertyValues : SPPropertyValues
	{
		// Token: 0x0600D164 RID: 53604 RVA: 0x00534FE9 File Offset: 0x005331E9
		internal SPFilePropertyValues(SPFile file)
		{
			this.m_file = file;
		}

		// Token: 0x17003FA8 RID: 16296
		// (get) Token: 0x0600D165 RID: 53605 RVA: 0x00534FF8 File Offset: 0x005331F8
		internal override string[] FieldNames
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.m_file.Properties.Keys)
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

		// Token: 0x0600D166 RID: 53606 RVA: 0x00535070 File Offset: 0x00533270
		internal override object GetFieldValue(string fieldName)
		{
			if (!this.m_file.Properties.ContainsKey(fieldName))
			{
				throw new ArgumentOutOfRangeException("fieldName");
			}
			return this.m_file.Properties[fieldName];
		}

		// Token: 0x0600D167 RID: 53607 RVA: 0x005350A1 File Offset: 0x005332A1
		internal override void SetFieldValue(string fieldName, object value)
		{
			this.m_file.Properties[fieldName] = value;
		}

		// Token: 0x04008571 RID: 34161
		private SPFile m_file;
	}
}
