using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BAF RID: 7087
	[DataContract(Name = "Email", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal sealed class EmailPii : GeneralPii
	{
		// Token: 0x060119B4 RID: 72116 RVA: 0x006D312C File Offset: 0x006D132C
		public EmailPii()
		{
		}

		// Token: 0x060119B5 RID: 72117 RVA: 0x006D3134 File Offset: 0x006D1334
		public EmailPii(string emailPii)
		{
			this.Value = emailPii;
		}

		// Token: 0x17005622 RID: 22050
		// (get) Token: 0x060119B6 RID: 72118 RVA: 0x006D3143 File Offset: 0x006D1343
		// (set) Token: 0x060119B7 RID: 72119 RVA: 0x006D314B File Offset: 0x006D134B
		[DataMember(Name = "<email:>")]
		public override string Value { get; set; }

		// Token: 0x060119B8 RID: 72120 RVA: 0x006D3154 File Offset: 0x006D1354
		public new static implicit operator EmailPii(string emailPii)
		{
			return new EmailPii(emailPii);
		}
	}
}
