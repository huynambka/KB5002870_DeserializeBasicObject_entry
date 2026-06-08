using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FEA RID: 12266
	internal struct CustomEnumType
	{
		// Token: 0x0601DB84 RID: 121732 RVA: 0x00A452A4 File Offset: 0x00A434A4
		public CustomEnumType(Type type, string[] strings)
		{
			this.enumType = type;
			this.resourceStrings = strings;
		}

		// Token: 0x04018E99 RID: 102041
		public Type enumType;

		// Token: 0x04018E9A RID: 102042
		public string[] resourceStrings;
	}
}
