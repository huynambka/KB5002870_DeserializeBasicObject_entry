using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x02003760 RID: 14176
	[DataContract(Name = "DbAuthenticationMode", Namespace = "Microsoft.SharePoint.BusinessData")]
	public enum DbAuthenticationMode
	{
		// Token: 0x0401AAF6 RID: 109302
		[EnumMember]
		PassThrough,
		// Token: 0x0401AAF7 RID: 109303
		[EnumMember]
		RevertToSelf = 2,
		// Token: 0x0401AAF8 RID: 109304
		[EnumMember]
		RdbCredentials,
		// Token: 0x0401AAF9 RID: 109305
		[EnumMember]
		WindowsCredentials
	}
}
