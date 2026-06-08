using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002143 RID: 8515
	[ClientCallableType(Name = "EmailProperties", ServerTypeId = "{fab1608d-fdfb-4c8c-bb0a-9b9cc3618a15}", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class EmailProperties
	{
		// Token: 0x17006407 RID: 25607
		// (get) Token: 0x06014D8C RID: 85388 RVA: 0x00809490 File Offset: 0x00807690
		// (set) Token: 0x06014D8D RID: 85389 RVA: 0x008094AB File Offset: 0x008076AB
		[ClientCallable]
		public Collection<string> To
		{
			get
			{
				if (this.m_to == null)
				{
					this.m_to = new Collection<string>();
				}
				return this.m_to;
			}
			internal set
			{
				this.m_to = value;
			}
		}

		// Token: 0x17006408 RID: 25608
		// (get) Token: 0x06014D8E RID: 85390 RVA: 0x008094B4 File Offset: 0x008076B4
		// (set) Token: 0x06014D8F RID: 85391 RVA: 0x008094CF File Offset: 0x008076CF
		[ClientCallable]
		public Collection<string> CC
		{
			get
			{
				if (this.m_cc == null)
				{
					this.m_cc = new Collection<string>();
				}
				return this.m_cc;
			}
			internal set
			{
				this.m_cc = value;
			}
		}

		// Token: 0x17006409 RID: 25609
		// (get) Token: 0x06014D90 RID: 85392 RVA: 0x008094D8 File Offset: 0x008076D8
		// (set) Token: 0x06014D91 RID: 85393 RVA: 0x008094F3 File Offset: 0x008076F3
		[ClientCallable]
		public Collection<string> BCC
		{
			get
			{
				if (this.m_bcc == null)
				{
					this.m_bcc = new Collection<string>();
				}
				return this.m_bcc;
			}
			internal set
			{
				this.m_bcc = value;
			}
		}

		// Token: 0x1700640A RID: 25610
		// (get) Token: 0x06014D92 RID: 85394 RVA: 0x008094FC File Offset: 0x008076FC
		// (set) Token: 0x06014D93 RID: 85395 RVA: 0x00809504 File Offset: 0x00807704
		[ClientCallable]
		public string Subject { get; set; }

		// Token: 0x1700640B RID: 25611
		// (get) Token: 0x06014D94 RID: 85396 RVA: 0x0080950D File Offset: 0x0080770D
		// (set) Token: 0x06014D95 RID: 85397 RVA: 0x00809515 File Offset: 0x00807715
		[ClientCallable]
		public string Body { get; set; }

		// Token: 0x1700640C RID: 25612
		// (get) Token: 0x06014D96 RID: 85398 RVA: 0x0080951E File Offset: 0x0080771E
		// (set) Token: 0x06014D97 RID: 85399 RVA: 0x00809539 File Offset: 0x00807739
		[ClientCallable]
		public Dictionary<string, string> AdditionalHeaders
		{
			get
			{
				if (this.m_additionalHeaders == null)
				{
					this.m_additionalHeaders = new Dictionary<string, string>();
				}
				return this.m_additionalHeaders;
			}
			internal set
			{
				this.m_additionalHeaders = value;
			}
		}

		// Token: 0x1700640D RID: 25613
		// (get) Token: 0x06014D98 RID: 85400 RVA: 0x00809542 File Offset: 0x00807742
		// (set) Token: 0x06014D99 RID: 85401 RVA: 0x0080954A File Offset: 0x0080774A
		[ClientCallable]
		public string From { get; set; }

		// Token: 0x0400D935 RID: 55605
		private Collection<string> m_to;

		// Token: 0x0400D936 RID: 55606
		private Collection<string> m_cc;

		// Token: 0x0400D937 RID: 55607
		private Collection<string> m_bcc;

		// Token: 0x0400D938 RID: 55608
		private Dictionary<string, string> m_additionalHeaders;
	}
}
