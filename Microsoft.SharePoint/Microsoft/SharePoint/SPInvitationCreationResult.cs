using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001250 RID: 4688
	[ClientCallableType(ServerTypeId = "{56593357-67A4-41F7-B6D8-CCE2D1013AFE}", ValueObject = true)]
	internal sealed class SPInvitationCreationResult
	{
		// Token: 0x0600B9F7 RID: 47607 RVA: 0x004B92BE File Offset: 0x004B74BE
		internal SPInvitationCreationResult(bool succeeded, string email)
		{
			this.succeeded = succeeded;
			this.email = email;
		}

		// Token: 0x17003795 RID: 14229
		// (get) Token: 0x0600B9F8 RID: 47608 RVA: 0x004B92D4 File Offset: 0x004B74D4
		// (set) Token: 0x0600B9F9 RID: 47609 RVA: 0x004B92DC File Offset: 0x004B74DC
		[ClientCallableProperty(SetProperty = false)]
		internal bool Succeeded
		{
			get
			{
				return this.succeeded;
			}
			set
			{
				this.succeeded = value;
			}
		}

		// Token: 0x17003796 RID: 14230
		// (get) Token: 0x0600B9FA RID: 47610 RVA: 0x004B92E5 File Offset: 0x004B74E5
		// (set) Token: 0x0600B9FB RID: 47611 RVA: 0x004B92ED File Offset: 0x004B74ED
		[ClientCallableProperty(SetProperty = false)]
		internal string Email
		{
			get
			{
				return this.email;
			}
			set
			{
				this.email = value;
			}
		}

		// Token: 0x17003797 RID: 14231
		// (get) Token: 0x0600B9FC RID: 47612 RVA: 0x004B92F6 File Offset: 0x004B74F6
		// (set) Token: 0x0600B9FD RID: 47613 RVA: 0x004B92FE File Offset: 0x004B74FE
		[ClientCallableProperty(SetProperty = false)]
		internal Uri InvitationLink
		{
			get
			{
				return this.invitationLink;
			}
			set
			{
				this.invitationLink = value;
			}
		}

		// Token: 0x04006DB6 RID: 28086
		private bool succeeded;

		// Token: 0x04006DB7 RID: 28087
		private Uri invitationLink;

		// Token: 0x04006DB8 RID: 28088
		private string email;
	}
}
