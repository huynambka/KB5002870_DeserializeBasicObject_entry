using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x0200028F RID: 655
	public struct CsvFieldInfo
	{
		// Token: 0x06002097 RID: 8343 RVA: 0x001D6AA3 File Offset: 0x001D4CA3
		public CsvFieldInfo(int index, string name, Type type)
		{
			this.Index = index;
			this.Type = type;
			this.Name = name;
		}

		// Token: 0x04001604 RID: 5636
		public readonly string Name;

		// Token: 0x04001605 RID: 5637
		public readonly Type Type;

		// Token: 0x04001606 RID: 5638
		public readonly int Index;
	}
}
