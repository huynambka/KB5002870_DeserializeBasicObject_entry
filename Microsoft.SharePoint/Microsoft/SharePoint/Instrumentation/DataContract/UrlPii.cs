using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB8 RID: 7096
	[DataContract(Name = "Url", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal sealed class UrlPii : GeneralPii
	{
		// Token: 0x060119E5 RID: 72165 RVA: 0x006D3C54 File Offset: 0x006D1E54
		public UrlPii()
		{
		}

		// Token: 0x060119E6 RID: 72166 RVA: 0x006D3C5C File Offset: 0x006D1E5C
		public UrlPii(string urlPii)
		{
			this.Value = urlPii;
		}

		// Token: 0x1700562D RID: 22061
		// (get) Token: 0x060119E7 RID: 72167 RVA: 0x006D3C6B File Offset: 0x006D1E6B
		// (set) Token: 0x060119E8 RID: 72168 RVA: 0x006D3C73 File Offset: 0x006D1E73
		[DataMember(Name = "<url:>")]
		public override string Value { get; set; }

		// Token: 0x060119E9 RID: 72169 RVA: 0x006D3C7C File Offset: 0x006D1E7C
		public new static implicit operator UrlPii(string urlPii)
		{
			return new UrlPii(urlPii);
		}
	}
}
