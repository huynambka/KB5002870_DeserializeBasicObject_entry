using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD7 RID: 11735
	internal class STSAdapterData
	{
		// Token: 0x0601C766 RID: 116582 RVA: 0x009B9D50 File Offset: 0x009B7F50
		public STSAdapterData()
		{
			this.resultRoot = (this.resultRow = string.Empty);
		}

		// Token: 0x04017ABA RID: 96954
		internal object[,] listItems;

		// Token: 0x04017ABB RID: 96955
		internal string[] schemaCollection;

		// Token: 0x04017ABC RID: 96956
		internal bool[] isLookupArray;

		// Token: 0x04017ABD RID: 96957
		internal NameValueCollection indexArray;

		// Token: 0x04017ABE RID: 96958
		internal uint rowCount;

		// Token: 0x04017ABF RID: 96959
		internal string resultRoot;

		// Token: 0x04017AC0 RID: 96960
		internal string resultRow;
	}
}
