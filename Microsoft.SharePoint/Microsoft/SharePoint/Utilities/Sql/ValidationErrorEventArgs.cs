using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02000189 RID: 393
	internal class ValidationErrorEventArgs : EventArgs
	{
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x0019887E File Offset: 0x00196A7E
		// (set) Token: 0x06001766 RID: 5990 RVA: 0x00198886 File Offset: 0x00196A86
		public ValidationError Error { get; private set; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x0019888F File Offset: 0x00196A8F
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x00198897 File Offset: 0x00196A97
		public bool Ignore { get; set; }

		// Token: 0x06001769 RID: 5993 RVA: 0x001988A0 File Offset: 0x00196AA0
		public ValidationErrorEventArgs(ValidationError error)
		{
			this.Error = error;
		}
	}
}
