using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034CD RID: 13517
	internal class SPFieldGbwLocation : SPFieldText
	{
		// Token: 0x0601F878 RID: 129144 RVA: 0x00AF4B3A File Offset: 0x00AF2D3A
		public SPFieldGbwLocation(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F879 RID: 129145 RVA: 0x00AF4B44 File Offset: 0x00AF2D44
		public SPFieldGbwLocation(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F87A RID: 129146 RVA: 0x00AF4B4F File Offset: 0x00AF2D4F
		internal SPFieldGbwLocation(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}
	}
}
