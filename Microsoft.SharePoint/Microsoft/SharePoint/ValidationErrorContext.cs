using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DB7 RID: 7607
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class ValidationErrorContext
	{
		// Token: 0x17005AE6 RID: 23270
		// (get) Token: 0x06012CED RID: 77037 RVA: 0x00736FDE File Offset: 0x007351DE
		public IEnumerable<string> ErrorMessages
		{
			get
			{
				return this.errors.ToArray();
			}
		}

		// Token: 0x17005AE7 RID: 23271
		// (get) Token: 0x06012CEE RID: 77038 RVA: 0x00736FEB File Offset: 0x007351EB
		public int ErrorMessageCount
		{
			get
			{
				return this.errors.Count;
			}
		}

		// Token: 0x06012CEF RID: 77039 RVA: 0x00736FF8 File Offset: 0x007351F8
		internal void AddErrorMessage(string errorMessage)
		{
			this.errors.Add(errorMessage);
		}

		// Token: 0x06012CF0 RID: 77040 RVA: 0x00737008 File Offset: 0x00735208
		internal void AddErrorMessages(IEnumerable<string> errorMessages)
		{
			foreach (string text in errorMessages)
			{
				this.errors.Add(text);
			}
		}

		// Token: 0x0400C591 RID: 50577
		private List<string> errors = new List<string>(4);
	}
}
