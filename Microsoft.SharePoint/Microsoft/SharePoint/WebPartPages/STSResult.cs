using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ECB RID: 11979
	internal class STSResult : SearchResult
	{
		// Token: 0x0601CF81 RID: 118657 RVA: 0x009E862E File Offset: 0x009E682E
		private void STSResultCore(SearchResultType resultType, string ID)
		{
			this._resultType = resultType;
			this._ID = ID;
		}

		// Token: 0x0601CF82 RID: 118658 RVA: 0x009E863E File Offset: 0x009E683E
		public STSResult(SearchResultType resultType, string ID)
		{
			this.STSResultCore(resultType, ID);
		}

		// Token: 0x0601CF83 RID: 118659 RVA: 0x009E864E File Offset: 0x009E684E
		public STSResult(SPList list, bool showDescription)
		{
			this.STSResultCore(SearchResultType.List, list.Title);
			base.Title = list.Title;
			if (showDescription)
			{
				base.Description = list.Description;
			}
			base.PartImageLink = list.ImageUrl;
		}

		// Token: 0x0601CF84 RID: 118660 RVA: 0x009E868C File Offset: 0x009E688C
		public STSResult(string str)
		{
			char[] array = new char[1];
			char[] array2 = array;
			string[] array3 = str.Split(array2);
			SearchResultType searchResultType = (SearchResultType)Enum.Parse(typeof(SearchResultType), array3[0]);
			SearchResultType searchResultType2 = searchResultType;
			if (searchResultType2 != SearchResultType.List)
			{
				return;
			}
			this.STSResultCore(searchResultType, array3[1]);
			base.Title = array3[1];
			if (array3.Length > 2)
			{
				base.Description = array3[2];
			}
			if (array3.Length > 3)
			{
				base.PartImageLink = array3[3];
			}
		}

		// Token: 0x0601CF85 RID: 118661 RVA: 0x009E8704 File Offset: 0x009E6904
		public override string Serialize()
		{
			string[] array = new string[7];
			string[] array2 = array;
			int num = 0;
			int resultType = (int)this._resultType;
			array2[num] = resultType.ToString();
			array[1] = "\0";
			array[2] = this._ID;
			array[3] = "\0";
			array[4] = base.Description;
			array[5] = "\0";
			array[6] = base.PartImageLink;
			return string.Concat(array);
		}

		// Token: 0x040181BF RID: 98751
		private string _ID;
	}
}
