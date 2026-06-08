using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036C3 RID: 14019
	[DataContract(Name = "PackageContents", Namespace = "Microsoft.SharePoint.BusinessData")]
	[Flags]
	public enum PackageContents
	{
		// Token: 0x0401A8C2 RID: 108738
		[EnumMember]
		None = 0,
		// Token: 0x0401A8C3 RID: 108739
		[EnumMember]
		Model = 1,
		// Token: 0x0401A8C4 RID: 108740
		[EnumMember]
		LocalizedNames = 2,
		// Token: 0x0401A8C5 RID: 108741
		[EnumMember]
		Permissions = 4,
		// Token: 0x0401A8C6 RID: 108742
		[EnumMember]
		Properties = 8,
		// Token: 0x0401A8C7 RID: 108743
		[EnumMember]
		InlineProxies = 16,
		// Token: 0x0401A8C8 RID: 108744
		[EnumMember]
		All = 31
	}
}
