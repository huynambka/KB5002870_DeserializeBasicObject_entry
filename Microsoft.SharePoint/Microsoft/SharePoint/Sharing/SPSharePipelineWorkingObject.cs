using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EAC RID: 7852
	internal class SPSharePipelineWorkingObject
	{
		// Token: 0x0400CACC RID: 51916
		public SPSharingManager SharingManager;

		// Token: 0x0400CACD RID: 51917
		public SPShare Share;

		// Token: 0x0400CACE RID: 51918
		public SPWeb SystemWeb;

		// Token: 0x0400CACF RID: 51919
		public ISPShareableByLinkObject SharedObject;

		// Token: 0x0400CAD0 RID: 51920
		public SPShareSettings Settings;

		// Token: 0x0400CAD1 RID: 51921
		public List<Invitee> InviteesRemoved;

		// Token: 0x0400CAD2 RID: 51922
		public List<SPUser> UsersRemovedFromGroup;
	}
}
