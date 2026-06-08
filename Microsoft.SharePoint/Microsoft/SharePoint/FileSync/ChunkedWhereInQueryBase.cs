using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003436 RID: 13366
	internal abstract class ChunkedWhereInQueryBase : IChunkableQuery
	{
		// Token: 0x1700A0AC RID: 41132
		// (get) Token: 0x0601F2DA RID: 127706 RVA: 0x00AB9004 File Offset: 0x00AB7204
		// (set) Token: 0x0601F2DB RID: 127707 RVA: 0x00AB900C File Offset: 0x00AB720C
		public int ChunkSize { get; set; }

		// Token: 0x0601F2DC RID: 127708 RVA: 0x00AB9015 File Offset: 0x00AB7215
		protected ChunkedWhereInQueryBase(string fieldRef, string fieldType, IEnumerable values)
		{
			this.m_fieldRef = fieldRef;
			this.m_fieldType = fieldType;
			this.m_values = new List<object>(values.Cast<object>());
			this.ChunkSize = 15;
		}

		// Token: 0x1700A0AD RID: 41133
		// (get) Token: 0x0601F2DD RID: 127709
		protected abstract string OrderBy { get; }

		// Token: 0x1700A0AE RID: 41134
		// (get) Token: 0x0601F2DE RID: 127710
		public abstract SPQuery.SPQueryOpt QueryOpt { get; }

		// Token: 0x1700A0AF RID: 41135
		// (get) Token: 0x0601F2DF RID: 127711 RVA: 0x00AB9044 File Offset: 0x00AB7244
		public IEnumerable<string> ChunkedQuery
		{
			get
			{
				return this.GetQueryChunks();
			}
		}

		// Token: 0x1700A0B0 RID: 41136
		// (get) Token: 0x0601F2E0 RID: 127712 RVA: 0x00AB904C File Offset: 0x00AB724C
		public string Query
		{
			get
			{
				return this.BuildWhereInListQuery(this.m_values);
			}
		}

		// Token: 0x1700A0B1 RID: 41137
		// (get) Token: 0x0601F2E1 RID: 127713 RVA: 0x00AB905A File Offset: 0x00AB725A
		public SPFolder Folder
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0601F2E2 RID: 127714 RVA: 0x00AB905D File Offset: 0x00AB725D
		protected virtual string FormatValue(object value)
		{
			return value.ToString();
		}

		// Token: 0x0601F2E3 RID: 127715 RVA: 0x00AB91B8 File Offset: 0x00AB73B8
		private IEnumerable<string> GetQueryChunks()
		{
			for (int cursor = 0; cursor < this.m_values.Count<object>(); cursor += this.ChunkSize)
			{
				IList<object> values = this.m_values.Skip<object>(cursor).Take<object>(this.ChunkSize).ToList<object>();
				string queryChunk = this.BuildWhereInListQuery(values);
				yield return queryChunk;
			}
			yield break;
		}

		// Token: 0x0601F2E4 RID: 127716 RVA: 0x00AB91D8 File Offset: 0x00AB73D8
		private string BuildWhereInListQuery(IList<object> values)
		{
			if (values.Count == 0)
			{
				throw new ClientSyncInternalServerErrorException("BuildWhereInListQuery must have at least one item.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<In>");
			stringBuilder.AppendFormat("<FieldRef Name='{0}' />", this.m_fieldRef);
			stringBuilder.Append("<Values>");
			foreach (object obj in values)
			{
				stringBuilder.AppendFormat("<Value Type='{1}'>{0}</Value>", this.FormatValue(obj), this.m_fieldType);
			}
			stringBuilder.Append("</Values>");
			stringBuilder.Append("</In>");
			stringBuilder.Append("</Where>");
			stringBuilder.Append(this.OrderBy);
			return stringBuilder.ToString();
		}

		// Token: 0x04019A80 RID: 105088
		private string m_fieldRef;

		// Token: 0x04019A81 RID: 105089
		private string m_fieldType;

		// Token: 0x04019A82 RID: 105090
		private List<object> m_values;
	}
}
