using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001502 RID: 5378
	internal class SPListItemPropertyValues : SPPropertyValues
	{
		// Token: 0x0600DB81 RID: 56193 RVA: 0x00565229 File Offset: 0x00563429
		internal SPListItemPropertyValues(SPListItem listItem)
		{
			this.m_listItem = listItem;
		}

		// Token: 0x170043B0 RID: 17328
		// (get) Token: 0x0600DB82 RID: 56194 RVA: 0x00565238 File Offset: 0x00563438
		internal override string[] FieldNames
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.m_listItem.Properties.Keys)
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

		// Token: 0x0600DB83 RID: 56195 RVA: 0x005652B0 File Offset: 0x005634B0
		internal override object GetFieldValue(string fieldName)
		{
			if (!this.m_listItem.Properties.ContainsKey(fieldName))
			{
				throw new ArgumentOutOfRangeException("fieldName");
			}
			return this.m_listItem.Properties[fieldName];
		}

		// Token: 0x0600DB84 RID: 56196 RVA: 0x005652E1 File Offset: 0x005634E1
		internal override void SetFieldValue(string fieldName, object value)
		{
			this.m_listItem.Properties[fieldName] = value;
		}

		// Token: 0x04008AA6 RID: 35494
		private SPListItem m_listItem;
	}
}
