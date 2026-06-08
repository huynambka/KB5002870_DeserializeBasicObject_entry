using System;
using System.Runtime.Serialization;
using System.Web;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB0 RID: 7088
	[DataContract(Name = "ExtendedRequestUsageEvent", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class ExtendedRequestUsageEvent : ServerEvent
	{
		// Token: 0x060119B9 RID: 72121 RVA: 0x006D315C File Offset: 0x006D135C
		public ExtendedRequestUsageEvent()
		{
			this.Name = "ExtendedRequestUsage";
			this.HttpContext = new HttpContext(global::System.Web.HttpContext.Current);
		}

		// Token: 0x060119BA RID: 72122 RVA: 0x006D317F File Offset: 0x006D137F
		public ExtendedRequestUsageEvent(HttpContext context)
		{
			this.Name = "ExtendedRequestUsage";
			this.HttpContext = new HttpContext(context);
		}

		// Token: 0x17005623 RID: 22051
		// (get) Token: 0x060119BB RID: 72123 RVA: 0x006D319E File Offset: 0x006D139E
		// (set) Token: 0x060119BC RID: 72124 RVA: 0x006D31A6 File Offset: 0x006D13A6
		[DataMember(Name = "RequestId")]
		public Guid RequestId { get; set; }

		// Token: 0x17005624 RID: 22052
		// (get) Token: 0x060119BD RID: 72125 RVA: 0x006D31AF File Offset: 0x006D13AF
		// (set) Token: 0x060119BE RID: 72126 RVA: 0x006D31B7 File Offset: 0x006D13B7
		[DataMember(Name = "HttpContext")]
		public HttpContext HttpContext { get; set; }
	}
}
