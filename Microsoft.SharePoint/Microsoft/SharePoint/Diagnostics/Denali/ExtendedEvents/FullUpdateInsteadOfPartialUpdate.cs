using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200291A RID: 10522
	internal sealed class FullUpdateInsteadOfPartialUpdate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B22 RID: 31522
		// (get) Token: 0x06019131 RID: 102705 RVA: 0x009307DD File Offset: 0x0092E9DD
		// (set) Token: 0x06019132 RID: 102706 RVA: 0x009307E5 File Offset: 0x0092E9E5
		public bool CompileTime { get; set; }

		// Token: 0x17007B23 RID: 31523
		// (get) Token: 0x06019133 RID: 102707 RVA: 0x009307EE File Offset: 0x0092E9EE
		public override string EventName
		{
			get
			{
				return "sqlserver.full_update_instead_of_partial_update";
			}
		}

		// Token: 0x06019134 RID: 102708 RVA: 0x009307F8 File Offset: 0x0092E9F8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.CompileTime = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
