using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BAE RID: 7086
	[DataContract(Name = "General", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class GeneralPii
	{
		// Token: 0x060119AE RID: 72110 RVA: 0x006D30F4 File Offset: 0x006D12F4
		public GeneralPii()
		{
		}

		// Token: 0x060119AF RID: 72111 RVA: 0x006D30FC File Offset: 0x006D12FC
		public GeneralPii(string generalPii)
		{
			this.Value = generalPii;
		}

		// Token: 0x17005621 RID: 22049
		// (get) Token: 0x060119B0 RID: 72112 RVA: 0x006D310B File Offset: 0x006D130B
		// (set) Token: 0x060119B1 RID: 72113 RVA: 0x006D3113 File Offset: 0x006D1313
		[DataMember(Name = "<general:>")]
		public virtual string Value { get; set; }

		// Token: 0x060119B2 RID: 72114 RVA: 0x006D311C File Offset: 0x006D131C
		public static implicit operator GeneralPii(string generalPii)
		{
			return new GeneralPii(generalPii);
		}

		// Token: 0x060119B3 RID: 72115 RVA: 0x006D3124 File Offset: 0x006D1324
		public override string ToString()
		{
			return this.Value;
		}
	}
}
