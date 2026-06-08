using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012EC RID: 4844
	[ClientCallableType(ServerTypeId = "5806d374-4904-49e9-a73f-3265ee2e06c6", Name = "RequestVariable", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal sealed class SPClientRequestVariable
	{
		// Token: 0x0600BF74 RID: 49012 RVA: 0x004D5299 File Offset: 0x004D3499
		[ClientCallable]
		public SPClientRequestVariable()
		{
			this.m_value = string.Empty;
		}

		// Token: 0x17003984 RID: 14724
		// (get) Token: 0x0600BF75 RID: 49013 RVA: 0x004D52AC File Offset: 0x004D34AC
		[ClientCallable]
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0600BF76 RID: 49014 RVA: 0x004D52B4 File Offset: 0x004D34B4
		[ClientCallable]
		public void Append(string value)
		{
			this.m_value += value;
		}

		// Token: 0x0600BF77 RID: 49015 RVA: 0x004D52C8 File Offset: 0x004D34C8
		[ClientCallable]
		public void Set(string value)
		{
			this.m_value = value;
		}

		// Token: 0x040070C7 RID: 28871
		private string m_value;
	}
}
