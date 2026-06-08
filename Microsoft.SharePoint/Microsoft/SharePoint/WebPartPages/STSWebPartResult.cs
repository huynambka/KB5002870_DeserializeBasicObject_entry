using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ECA RID: 11978
	internal class STSWebPartResult : SearchResult
	{
		// Token: 0x170095E1 RID: 38369
		// (get) Token: 0x0601CF7B RID: 118651 RVA: 0x009E8506 File Offset: 0x009E6706
		// (set) Token: 0x0601CF7C RID: 118652 RVA: 0x009E850E File Offset: 0x009E670E
		public string FileRef
		{
			get
			{
				return this._fileRef;
			}
			set
			{
				this._fileRef = value;
			}
		}

		// Token: 0x0601CF7D RID: 118653 RVA: 0x009E8517 File Offset: 0x009E6717
		private void STSWebPartResultCore(string title, string description, string fileRef, string partIcon)
		{
			this._resultType = SearchResultType.StsPart;
			base.Title = title;
			base.Description = description;
			this.FileRef = fileRef;
			if (!string.IsNullOrEmpty(partIcon))
			{
				base.PartImageLink = partIcon;
			}
		}

		// Token: 0x0601CF7E RID: 118654 RVA: 0x009E8546 File Offset: 0x009E6746
		public STSWebPartResult(string title, string description, string fileRef, string partIcon)
		{
			this.STSWebPartResultCore(title, description, fileRef, partIcon);
		}

		// Token: 0x0601CF7F RID: 118655 RVA: 0x009E855C File Offset: 0x009E675C
		public STSWebPartResult(string str)
		{
			char[] array = new char[1];
			char[] array2 = array;
			string[] array3 = str.Split(array2);
			string text = array3[1];
			string text2 = null;
			string text3 = null;
			string text4 = null;
			if (array3.Length > 2)
			{
				text3 = array3[2];
			}
			if (array3.Length > 3)
			{
				text2 = array3[3];
			}
			if (array3.Length > 4)
			{
				text4 = array3[4];
			}
			this.STSWebPartResultCore(text3, text2, text, text4);
		}

		// Token: 0x0601CF80 RID: 118656 RVA: 0x009E85BC File Offset: 0x009E67BC
		public override string Serialize()
		{
			string[] array = new string[9];
			string[] array2 = array;
			int num = 0;
			int resultType = (int)this._resultType;
			array2[num] = resultType.ToString();
			array[1] = "\0";
			array[2] = this.FileRef;
			array[3] = "\0";
			array[4] = base.Title;
			array[5] = "\0";
			array[6] = base.Description;
			array[7] = "\0";
			array[8] = base.PartImageLink;
			return string.Concat(array);
		}

		// Token: 0x040181BE RID: 98750
		private string _fileRef;
	}
}
