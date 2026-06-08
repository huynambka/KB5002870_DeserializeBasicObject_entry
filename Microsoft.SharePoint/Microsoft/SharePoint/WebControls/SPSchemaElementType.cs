using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F79 RID: 3961
	[DataContract]
	public enum SPSchemaElementType
	{
		// Token: 0x04005CD1 RID: 23761
		[EnumMember]
		None,
		// Token: 0x04005CD2 RID: 23762
		[EnumMember]
		TableViewOnly,
		// Token: 0x04005CD3 RID: 23763
		[EnumMember]
		DetailViewOnly,
		// Token: 0x04005CD4 RID: 23764
		[EnumMember]
		Both
	}
}
