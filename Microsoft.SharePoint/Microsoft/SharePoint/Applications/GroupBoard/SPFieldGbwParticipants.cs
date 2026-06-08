using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034CC RID: 13516
	internal class SPFieldGbwParticipants : SPFieldUser
	{
		// Token: 0x0601F875 RID: 129141 RVA: 0x00AF4B1B File Offset: 0x00AF2D1B
		public SPFieldGbwParticipants(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F876 RID: 129142 RVA: 0x00AF4B25 File Offset: 0x00AF2D25
		public SPFieldGbwParticipants(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F877 RID: 129143 RVA: 0x00AF4B30 File Offset: 0x00AF2D30
		internal SPFieldGbwParticipants(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}
	}
}
