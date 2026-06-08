using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037BD RID: 14269
	[DataContract(Name = "HttpAuthenticationMode", Namespace = "Microsoft.SharePoint.BusinessData")]
	public enum HttpAuthenticationMode
	{
		// Token: 0x0401AC72 RID: 109682
		[EnumMember]
		PassThrough,
		// Token: 0x0401AC73 RID: 109683
		[EnumMember]
		RevertToSelf = 2,
		// Token: 0x0401AC74 RID: 109684
		[EnumMember]
		Credentials,
		// Token: 0x0401AC75 RID: 109685
		[EnumMember]
		WindowsCredentials
	}
}
