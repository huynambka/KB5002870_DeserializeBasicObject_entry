using System;
using System.Text;
using System.Web;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003437 RID: 13367
	internal abstract class ChunkedWhereBeginsWithQueryBase : SingleChunkQueryBase
	{
		// Token: 0x0601F2E5 RID: 127717 RVA: 0x00AB92BC File Offset: 0x00AB74BC
		protected ChunkedWhereBeginsWithQueryBase(string fieldRef, string fieldType, string value)
		{
			this.m_fieldRef = fieldRef;
			this.m_fieldType = fieldType;
			this.m_value = value;
		}

		// Token: 0x1700A0B2 RID: 41138
		// (get) Token: 0x0601F2E6 RID: 127718
		protected abstract string OrderBy { get; }

		// Token: 0x1700A0B3 RID: 41139
		// (get) Token: 0x0601F2E7 RID: 127719 RVA: 0x00AB92D9 File Offset: 0x00AB74D9
		public override string Query
		{
			get
			{
				return this.BuildWhereInListQuery();
			}
		}

		// Token: 0x0601F2E8 RID: 127720 RVA: 0x00AB92E1 File Offset: 0x00AB74E1
		protected virtual string FormatValue(string value)
		{
			return HttpUtility.HtmlEncode(value);
		}

		// Token: 0x0601F2E9 RID: 127721 RVA: 0x00AB92EC File Offset: 0x00AB74EC
		private string BuildWhereInListQuery()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<BeginsWith>");
			stringBuilder.AppendFormat("<FieldRef Name='{0}' />", this.m_fieldRef);
			stringBuilder.AppendFormat("<Value Type='{1}'>{0}</Value>", this.FormatValue(this.m_value), this.m_fieldType);
			stringBuilder.Append("</BeginsWith>");
			stringBuilder.Append("</Where>");
			stringBuilder.Append(this.OrderBy);
			return stringBuilder.ToString();
		}

		// Token: 0x04019A84 RID: 105092
		private string m_fieldRef;

		// Token: 0x04019A85 RID: 105093
		private string m_fieldType;

		// Token: 0x04019A86 RID: 105094
		private string m_value;
	}
}
