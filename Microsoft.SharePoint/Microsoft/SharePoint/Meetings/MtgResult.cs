using System;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E98 RID: 11928
	internal class MtgResult : SearchResult
	{
		// Token: 0x0601CDAF RID: 118191 RVA: 0x009DB044 File Offset: 0x009D9244
		public MtgResult(SPListTemplate template)
		{
			this.IsUnique = template.Unique;
			this.TemplateType = template.Type;
			this.MtgResultCore(SearchResultType.List, template.Name, template.ImageUrl);
		}

		// Token: 0x0601CDB0 RID: 118192 RVA: 0x009DB07E File Offset: 0x009D927E
		public MtgResult(SPList list)
		{
			this.IsUnique = !list.AllowDeletion;
			this.TemplateType = list.BaseTemplate;
			this.MtgResultCore(SearchResultType.List, list.Title, list.ImageUrl);
		}

		// Token: 0x0601CDB1 RID: 118193 RVA: 0x009DB0BB File Offset: 0x009D92BB
		private void MtgResultCore(SearchResultType type, string name, string imageUrl)
		{
			this._resultType = type;
			base.Title = name;
			base.PartImageLink = imageUrl;
		}

		// Token: 0x17009599 RID: 38297
		// (get) Token: 0x0601CDB2 RID: 118194 RVA: 0x009DB0D2 File Offset: 0x009D92D2
		// (set) Token: 0x0601CDB3 RID: 118195 RVA: 0x009DB0DA File Offset: 0x009D92DA
		public SPListTemplateType TemplateType
		{
			get
			{
				return this.m_templateType;
			}
			set
			{
				this.m_templateType = value;
			}
		}

		// Token: 0x1700959A RID: 38298
		// (get) Token: 0x0601CDB4 RID: 118196 RVA: 0x009DB0E3 File Offset: 0x009D92E3
		// (set) Token: 0x0601CDB5 RID: 118197 RVA: 0x009DB0EB File Offset: 0x009D92EB
		public bool IsUnique
		{
			get
			{
				return this.m_fIsUnique;
			}
			set
			{
				this.m_fIsUnique = value;
			}
		}

		// Token: 0x0601CDB6 RID: 118198 RVA: 0x009DB0F4 File Offset: 0x009D92F4
		public MtgResult(string str)
		{
			char[] array = new char[1];
			char[] array2 = array;
			string[] array3 = str.Split(array2);
			SearchResultType searchResultType = (SearchResultType)Enum.Parse(typeof(SearchResultType), array3[0]);
			this.TemplateType = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), array3[4]);
			this.IsUnique = bool.Parse(array3[3]);
			this.MtgResultCore(searchResultType, array3[1], array3[2]);
		}

		// Token: 0x0601CDB7 RID: 118199 RVA: 0x009DB170 File Offset: 0x009D9370
		public override string Serialize()
		{
			object[] array = new object[9];
			object[] array2 = array;
			int num = 0;
			int resultType = (int)this._resultType;
			array2[num] = resultType.ToString();
			array[1] = "\0";
			array[2] = base.Title;
			array[3] = "\0";
			array[4] = base.PartImageLink;
			array[5] = "\0";
			array[6] = this.IsUnique.ToString();
			array[7] = "\0";
			array[8] = this.TemplateType;
			return string.Concat(array);
		}

		// Token: 0x04018070 RID: 98416
		private SPListTemplateType m_templateType = SPListTemplateType.InvalidType;

		// Token: 0x04018071 RID: 98417
		private bool m_fIsUnique;
	}
}
