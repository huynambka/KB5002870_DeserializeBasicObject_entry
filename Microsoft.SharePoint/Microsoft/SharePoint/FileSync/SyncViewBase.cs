using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200338F RID: 13199
	internal abstract class SyncViewBase : ISyncView
	{
		// Token: 0x0601EEC8 RID: 126664 RVA: 0x00AA9140 File Offset: 0x00AA7340
		protected SyncViewBase(string name, params ViewFieldInfo[] fieldList)
		{
			this.Name = name;
			foreach (ViewFieldInfo viewFieldInfo in fieldList)
			{
				this.AddField(viewFieldInfo);
			}
			this.AddRequiredFields();
		}

		// Token: 0x0601EEC9 RID: 126665 RVA: 0x00AA9191 File Offset: 0x00AA7391
		private void AddRequiredFields()
		{
			this.AddField(ViewFieldInfo.ID);
		}

		// Token: 0x0601EECA RID: 126666 RVA: 0x00AA91A0 File Offset: 0x00AA73A0
		public void AddField(ViewFieldInfo fieldInfo)
		{
			if (!this.m_viewFields.Contains(fieldInfo.Field))
			{
				this.m_viewFields.Add(fieldInfo.Field);
			}
			foreach (string text in fieldInfo.FieldNames)
			{
				if (!this.m_fieldRefs.Contains(text))
				{
					this.m_fieldRefs.Add(text);
				}
			}
		}

		// Token: 0x0601EECB RID: 126667 RVA: 0x00AA9204 File Offset: 0x00AA7404
		public bool HasField(ViewFieldInfo fieldInfo)
		{
			return this.m_viewFields.Contains(fieldInfo.Field);
		}

		// Token: 0x17009FDD RID: 40925
		// (get) Token: 0x0601EECC RID: 126668 RVA: 0x00AA9217 File Offset: 0x00AA7417
		// (set) Token: 0x0601EECD RID: 126669 RVA: 0x00AA921F File Offset: 0x00AA741F
		public string Name { get; private set; }

		// Token: 0x17009FDE RID: 40926
		// (get) Token: 0x0601EECE RID: 126670 RVA: 0x00AA9228 File Offset: 0x00AA7428
		public virtual ISyncView SummaryView
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17009FDF RID: 40927
		// (get) Token: 0x0601EECF RID: 126671 RVA: 0x00AA922B File Offset: 0x00AA742B
		public IEnumerable<string> FieldRefs
		{
			get
			{
				return this.m_fieldRefs;
			}
		}

		// Token: 0x17009FE0 RID: 40928
		// (get) Token: 0x0601EED0 RID: 126672 RVA: 0x00AA9233 File Offset: 0x00AA7433
		public IEnumerable<SyncRecordField> ViewFields
		{
			get
			{
				return this.m_viewFields;
			}
		}

		// Token: 0x17009FE1 RID: 40929
		// (get) Token: 0x0601EED1 RID: 126673 RVA: 0x00AA923C File Offset: 0x00AA743C
		public string ViewFieldsXml
		{
			get
			{
				if (this.m_viewFieldsXml == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text in this.m_fieldRefs)
					{
						stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", text);
					}
					this.m_viewFieldsXml = stringBuilder.ToString();
				}
				return this.m_viewFieldsXml;
			}
		}

		// Token: 0x040196FE RID: 104190
		private List<string> m_fieldRefs = new List<string>();

		// Token: 0x040196FF RID: 104191
		private List<SyncRecordField> m_viewFields = new List<SyncRecordField>();

		// Token: 0x04019700 RID: 104192
		private string m_viewFieldsXml;
	}
}
