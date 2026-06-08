using System;
using System.Text;
using System.Web;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003439 RID: 13369
	internal class ChunkedFileAndOrDirRefQuery : SingleChunkQueryBase
	{
		// Token: 0x0601F2EE RID: 127726 RVA: 0x00AB93E4 File Offset: 0x00AB75E4
		public ChunkedFileAndOrDirRefQuery(string fileDirRef, string fileRef, bool foldersOnly)
		{
			this.m_fileDirRefEq = fileDirRef;
			this.m_fileRefEq = fileRef;
			this.m_foldersOnly = foldersOnly;
		}

		// Token: 0x1700A0B7 RID: 41143
		// (get) Token: 0x0601F2EF RID: 127727 RVA: 0x00AB9401 File Offset: 0x00AB7601
		// (set) Token: 0x0601F2F0 RID: 127728 RVA: 0x00AB9409 File Offset: 0x00AB7609
		public string FileDirRefEquals
		{
			get
			{
				return this.m_fileDirRefEq;
			}
			set
			{
				this.m_camlQuery = null;
				this.m_fileDirRefEq = value;
			}
		}

		// Token: 0x1700A0B8 RID: 41144
		// (get) Token: 0x0601F2F1 RID: 127729 RVA: 0x00AB9419 File Offset: 0x00AB7619
		// (set) Token: 0x0601F2F2 RID: 127730 RVA: 0x00AB9421 File Offset: 0x00AB7621
		public string FileRefEquals
		{
			get
			{
				return this.m_fileRefEq;
			}
			set
			{
				this.m_camlQuery = null;
				this.m_fileRefEq = value;
			}
		}

		// Token: 0x1700A0B9 RID: 41145
		// (get) Token: 0x0601F2F3 RID: 127731 RVA: 0x00AB9431 File Offset: 0x00AB7631
		public override string Query
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_camlQuery))
				{
					this.m_camlQuery = this.BuildQuery();
				}
				return this.m_camlQuery;
			}
		}

		// Token: 0x1700A0BA RID: 41146
		// (get) Token: 0x0601F2F4 RID: 127732 RVA: 0x00AB9452 File Offset: 0x00AB7652
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return SPQuery.SPQueryOpt.FileRef;
			}
		}

		// Token: 0x0601F2F5 RID: 127733 RVA: 0x00AB945C File Offset: 0x00AB765C
		protected string FormatValue(string value)
		{
			string text = value.TrimStart(new char[] { '/' });
			return HttpUtility.HtmlEncode(text);
		}

		// Token: 0x0601F2F6 RID: 127734 RVA: 0x00AB9484 File Offset: 0x00AB7684
		private string BuildQuery()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			bool flag = !string.IsNullOrEmpty(this.m_fileRefEq) && !string.IsNullOrEmpty(this.m_fileDirRefEq);
			if (this.m_foldersOnly)
			{
				stringBuilder.Append("<And>");
			}
			if (flag)
			{
				stringBuilder.Append("<Or>");
			}
			if (!string.IsNullOrEmpty(this.m_fileRefEq))
			{
				stringBuilder.AppendFormat("<{0}><FieldRef Name='{1}' /><Value Type='Text'>{2}</Value></{0}>", "Eq", "FileRef", "/" + this.FormatValue(this.m_fileRefEq));
			}
			if (!string.IsNullOrEmpty(this.m_fileDirRefEq))
			{
				stringBuilder.AppendFormat("<{0}><FieldRef Name='{1}' /><Value Type='Text'>{2}</Value></{0}>", "Eq", "FileDirRef", this.FormatValue(this.m_fileDirRefEq));
			}
			if (flag)
			{
				stringBuilder.Append("</Or>");
			}
			if (this.m_foldersOnly)
			{
				stringBuilder.Append("<Eq><FieldRef Name='FSObjType' /><Value Type='int'>1</Value></Eq>");
				stringBuilder.Append("</And>");
			}
			stringBuilder.Append("</Where>");
			stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>");
			return stringBuilder.ToString();
		}

		// Token: 0x04019A8A RID: 105098
		private string m_fileDirRefEq;

		// Token: 0x04019A8B RID: 105099
		private string m_fileRefEq;

		// Token: 0x04019A8C RID: 105100
		private string m_camlQuery;

		// Token: 0x04019A8D RID: 105101
		private bool m_foldersOnly;
	}
}
