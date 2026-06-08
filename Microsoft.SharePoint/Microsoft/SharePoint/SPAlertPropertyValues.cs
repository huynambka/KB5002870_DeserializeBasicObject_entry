using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A6 RID: 5798
	internal class SPAlertPropertyValues : SPPropertyValues
	{
		// Token: 0x0600EBD3 RID: 60371 RVA: 0x005C598D File Offset: 0x005C3B8D
		internal SPAlertPropertyValues(SPAlert alert)
		{
			this.m_alert = alert;
		}

		// Token: 0x17004813 RID: 18451
		// (get) Token: 0x0600EBD4 RID: 60372 RVA: 0x005C599C File Offset: 0x005C3B9C
		internal override string[] FieldNames
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.m_alert.Properties.Keys)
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

		// Token: 0x0600EBD5 RID: 60373 RVA: 0x005C5A14 File Offset: 0x005C3C14
		internal override object GetFieldValue(string fieldName)
		{
			if (!this.m_alert.Properties.ContainsKey(fieldName))
			{
				throw new ArgumentOutOfRangeException("fieldName");
			}
			return this.m_alert.Properties[fieldName];
		}

		// Token: 0x0600EBD6 RID: 60374 RVA: 0x005C5A45 File Offset: 0x005C3C45
		internal override void SetFieldValue(string fieldName, object value)
		{
			this.m_alert.Properties[fieldName] = value.ToString();
		}

		// Token: 0x04009422 RID: 37922
		private SPAlert m_alert;
	}
}
