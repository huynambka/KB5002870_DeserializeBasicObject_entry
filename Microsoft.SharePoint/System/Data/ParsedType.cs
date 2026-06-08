using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Data
{
	// Token: 0x0200001A RID: 26
	public class ParsedType
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000369B File Offset: 0x0000189B
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000036A3 File Offset: 0x000018A3
		public string TypeName { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000036AC File Offset: 0x000018AC
		// (set) Token: 0x06000054 RID: 84 RVA: 0x000036B4 File Offset: 0x000018B4
		public string BaseName { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000036BD File Offset: 0x000018BD
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000036C5 File Offset: 0x000018C5
		public bool HasArray { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000036CE File Offset: 0x000018CE
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000036D6 File Offset: 0x000018D6
		public bool HasPointer { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000036DF File Offset: 0x000018DF
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000036E7 File Offset: 0x000018E7
		public bool HasReference { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000036F0 File Offset: 0x000018F0
		// (set) Token: 0x0600005C RID: 92 RVA: 0x000036F8 File Offset: 0x000018F8
		public bool HasGenericArgs { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003701 File Offset: 0x00001901
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003709 File Offset: 0x00001909
		public AssemblyName AssemblyName { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003712 File Offset: 0x00001912
		public IList<ParsedType> InnerTypes
		{
			get
			{
				return this._innerTypes;
			}
		}

		// Token: 0x04000022 RID: 34
		private readonly IList<ParsedType> _innerTypes = new List<ParsedType>();
	}
}
