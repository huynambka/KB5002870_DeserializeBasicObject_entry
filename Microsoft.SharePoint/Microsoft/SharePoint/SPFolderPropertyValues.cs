using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001495 RID: 5269
	internal class SPFolderPropertyValues : SPPropertyValues
	{
		// Token: 0x0600D5A7 RID: 54695 RVA: 0x005490B5 File Offset: 0x005472B5
		internal SPFolderPropertyValues(SPFolder folder)
		{
			this.m_folder = folder;
		}

		// Token: 0x17004148 RID: 16712
		// (get) Token: 0x0600D5A8 RID: 54696 RVA: 0x005490C4 File Offset: 0x005472C4
		internal override string[] FieldNames
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.m_folder.Properties.Keys)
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

		// Token: 0x0600D5A9 RID: 54697 RVA: 0x0054913C File Offset: 0x0054733C
		internal override object GetFieldValue(string fieldName)
		{
			if (!this.m_folder.Properties.ContainsKey(fieldName))
			{
				throw new ArgumentOutOfRangeException("fieldName");
			}
			return this.m_folder.Properties[fieldName];
		}

		// Token: 0x0600D5AA RID: 54698 RVA: 0x0054916D File Offset: 0x0054736D
		internal override void SetFieldValue(string fieldName, object value)
		{
			this.m_folder.Properties[fieldName] = value;
		}

		// Token: 0x040086EF RID: 34543
		private SPFolder m_folder;
	}
}
