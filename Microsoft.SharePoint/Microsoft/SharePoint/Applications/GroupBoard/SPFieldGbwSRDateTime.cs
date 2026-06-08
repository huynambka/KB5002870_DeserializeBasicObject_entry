using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034CE RID: 13518
	internal class SPFieldGbwSRDateTime : SPFieldDateTime
	{
		// Token: 0x0601F87B RID: 129147 RVA: 0x00AF4B59 File Offset: 0x00AF2D59
		public SPFieldGbwSRDateTime(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F87C RID: 129148 RVA: 0x00AF4B63 File Offset: 0x00AF2D63
		public SPFieldGbwSRDateTime(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F87D RID: 129149 RVA: 0x00AF4B6E File Offset: 0x00AF2D6E
		internal SPFieldGbwSRDateTime(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}
	}
}
