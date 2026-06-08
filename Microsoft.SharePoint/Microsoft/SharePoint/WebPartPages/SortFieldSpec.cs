using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DCE RID: 11726
	internal class SortFieldSpec
	{
		// Token: 0x170093C4 RID: 37828
		// (get) Token: 0x0601C6B7 RID: 116407 RVA: 0x009B2DBC File Offset: 0x009B0FBC
		// (set) Token: 0x0601C6B8 RID: 116408 RVA: 0x009B2DC4 File Offset: 0x009B0FC4
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
			set
			{
				this.fieldName = value;
			}
		}

		// Token: 0x170093C5 RID: 37829
		// (get) Token: 0x0601C6B9 RID: 116409 RVA: 0x009B2DCD File Offset: 0x009B0FCD
		// (set) Token: 0x0601C6BA RID: 116410 RVA: 0x009B2DD5 File Offset: 0x009B0FD5
		public bool Ascending
		{
			get
			{
				return this.ascending;
			}
			set
			{
				this.ascending = value;
			}
		}

		// Token: 0x04017A6C RID: 96876
		private string fieldName;

		// Token: 0x04017A6D RID: 96877
		private bool ascending;
	}
}
