using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200179F RID: 6047
	internal class ListItemFieldCollection : IEnumerable, ISerializationSurrogate
	{
		// Token: 0x0600FB1B RID: 64283 RVA: 0x0062B04F File Offset: 0x0062924F
		public ListItemFieldCollection()
		{
		}

		// Token: 0x0600FB1C RID: 64284 RVA: 0x0062B057 File Offset: 0x00629257
		public ListItemFieldCollection(Guid listId)
		{
			this.m_ListId = listId;
			this.m_List = new List<ListItemField>();
		}

		// Token: 0x17004D44 RID: 19780
		// (get) Token: 0x0600FB1D RID: 64285 RVA: 0x0062B071 File Offset: 0x00629271
		public Guid ListId
		{
			get
			{
				return this.m_ListId;
			}
		}

		// Token: 0x17004D45 RID: 19781
		// (get) Token: 0x0600FB1E RID: 64286 RVA: 0x0062B079 File Offset: 0x00629279
		public int TotalRows
		{
			get
			{
				return this.m_Rows;
			}
		}

		// Token: 0x17004D46 RID: 19782
		// (get) Token: 0x0600FB1F RID: 64287 RVA: 0x0062B081 File Offset: 0x00629281
		public List<ListItemField> Fields
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x0600FB20 RID: 64288 RVA: 0x0062B08C File Offset: 0x0062928C
		public void Add(ListItemField field)
		{
			this.m_List.Add(field);
			int num = field.Row + 1;
			if (num > this.m_Rows)
			{
				this.m_Rows = num;
			}
		}

		// Token: 0x0600FB21 RID: 64289 RVA: 0x0062B0BE File Offset: 0x006292BE
		public IEnumerator GetEnumerator()
		{
			return this.m_List.GetEnumerator();
		}

		// Token: 0x0600FB22 RID: 64290 RVA: 0x0062B0D0 File Offset: 0x006292D0
		public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FB23 RID: 64291 RVA: 0x0062B0D8 File Offset: 0x006292D8
		public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			ListItemFieldValue listItemFieldValue = obj as ListItemFieldValue;
			if (listItemFieldValue == null)
			{
				throw new InvalidOperationException();
			}
			info.AddValue("Name", listItemFieldValue.Name);
			if (!string.IsNullOrEmpty(listItemFieldValue.Value))
			{
				info.AddValue("Value", listItemFieldValue.Value);
			}
			if (listItemFieldValue.HasSqlColumnName2)
			{
				info.AddValue("Value2", listItemFieldValue.Value2);
			}
			if (listItemFieldValue.Id != Guid.Empty)
			{
				info.AddValue("FieldId", listItemFieldValue.Id);
			}
		}

		// Token: 0x04009B24 RID: 39716
		private Guid m_ListId;

		// Token: 0x04009B25 RID: 39717
		private List<ListItemField> m_List;

		// Token: 0x04009B26 RID: 39718
		private int m_Rows;
	}
}
