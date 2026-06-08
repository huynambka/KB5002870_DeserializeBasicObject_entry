using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB9 RID: 7097
	[DataContract(Name = "UserLogin", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal sealed class UserLoginPii : GeneralPii
	{
		// Token: 0x060119EA RID: 72170 RVA: 0x006D3C84 File Offset: 0x006D1E84
		public UserLoginPii()
		{
		}

		// Token: 0x060119EB RID: 72171 RVA: 0x006D3C8C File Offset: 0x006D1E8C
		public UserLoginPii(string userLoginPii)
		{
			this.Value = userLoginPii;
		}

		// Token: 0x1700562E RID: 22062
		// (get) Token: 0x060119EC RID: 72172 RVA: 0x006D3C9B File Offset: 0x006D1E9B
		// (set) Token: 0x060119ED RID: 72173 RVA: 0x006D3CA3 File Offset: 0x006D1EA3
		[DataMember(Name = "<userlogin:>")]
		public override string Value { get; set; }

		// Token: 0x060119EE RID: 72174 RVA: 0x006D3CAC File Offset: 0x006D1EAC
		public new static implicit operator UserLoginPii(string userLoginPii)
		{
			return new UserLoginPii(userLoginPii);
		}
	}
}
