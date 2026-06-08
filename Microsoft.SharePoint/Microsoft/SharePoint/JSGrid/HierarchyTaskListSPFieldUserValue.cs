using System;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C6C RID: 7276
	internal class HierarchyTaskListSPFieldUserValue : SPFieldUserValue
	{
		// Token: 0x06012024 RID: 73764 RVA: 0x006EEAD7 File Offset: 0x006ECCD7
		public HierarchyTaskListSPFieldUserValue(SPWeb web, string fieldValue)
			: base(web, fieldValue)
		{
		}

		// Token: 0x06012025 RID: 73765 RVA: 0x006EEAE1 File Offset: 0x006ECCE1
		public override string ToString()
		{
			return base.ToString() ?? string.Empty;
		}
	}
}
