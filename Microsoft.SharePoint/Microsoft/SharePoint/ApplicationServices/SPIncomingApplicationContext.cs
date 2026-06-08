using System;
using System.Runtime.Remoting.Contexts;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001004 RID: 4100
	internal class SPIncomingApplicationContext : IContextProperty
	{
		// Token: 0x0600A669 RID: 42601 RVA: 0x004398CC File Offset: 0x00437ACC
		public SPIncomingApplicationContext(string context)
		{
			this.Context = context;
		}

		// Token: 0x0600A66A RID: 42602 RVA: 0x004398DB File Offset: 0x00437ADB
		public SPIncomingApplicationContext(string context, string appId)
		{
			this.Context = context;
			this.AppId = appId;
		}

		// Token: 0x17003290 RID: 12944
		// (get) Token: 0x0600A66B RID: 42603 RVA: 0x004398F1 File Offset: 0x00437AF1
		public string Name
		{
			get
			{
				return "SPIncomingApplicationContext";
			}
		}

		// Token: 0x17003291 RID: 12945
		// (get) Token: 0x0600A66C RID: 42604 RVA: 0x004398F8 File Offset: 0x00437AF8
		// (set) Token: 0x0600A66D RID: 42605 RVA: 0x00439900 File Offset: 0x00437B00
		public string Context
		{
			get
			{
				return this._context;
			}
			private set
			{
				this._context = value;
			}
		}

		// Token: 0x17003292 RID: 12946
		// (get) Token: 0x0600A66E RID: 42606 RVA: 0x00439909 File Offset: 0x00437B09
		// (set) Token: 0x0600A66F RID: 42607 RVA: 0x00439911 File Offset: 0x00437B11
		public string AppId
		{
			get
			{
				return this._appId;
			}
			private set
			{
				this._appId = value;
			}
		}

		// Token: 0x0600A670 RID: 42608 RVA: 0x0043991A File Offset: 0x00437B1A
		public void Freeze(Context newContext)
		{
		}

		// Token: 0x0600A671 RID: 42609 RVA: 0x0043991C File Offset: 0x00437B1C
		public bool IsNewContextOK(Context newCtx)
		{
			return false;
		}

		// Token: 0x04005FF7 RID: 24567
		public const string SPIncomingApplicationContextPropertyName = "SPIncomingApplicationContext";

		// Token: 0x04005FF8 RID: 24568
		private string _context;

		// Token: 0x04005FF9 RID: 24569
		private string _appId;
	}
}
