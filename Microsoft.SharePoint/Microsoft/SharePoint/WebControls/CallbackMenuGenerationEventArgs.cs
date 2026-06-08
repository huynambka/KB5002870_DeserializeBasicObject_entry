using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022EA RID: 8938
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class CallbackMenuGenerationEventArgs : EventArgs
	{
		// Token: 0x06015E5C RID: 89692 RVA: 0x008620E3 File Offset: 0x008602E3
		public CallbackMenuGenerationEventArgs(MenuTemplate callbackTemplate, string callbackArgument)
		{
			this.callbackTemplate = callbackTemplate;
			this.callbackArgument = callbackArgument;
		}

		// Token: 0x17006856 RID: 26710
		// (get) Token: 0x06015E5D RID: 89693 RVA: 0x008620F9 File Offset: 0x008602F9
		public MenuTemplate CallbackTemplate
		{
			get
			{
				return this.callbackTemplate;
			}
		}

		// Token: 0x17006857 RID: 26711
		// (get) Token: 0x06015E5E RID: 89694 RVA: 0x00862101 File Offset: 0x00860301
		public string CallbackArgument
		{
			get
			{
				return this.callbackArgument;
			}
		}

		// Token: 0x0400E0CB RID: 57547
		private MenuTemplate callbackTemplate;

		// Token: 0x0400E0CC RID: 57548
		private string callbackArgument;
	}
}
