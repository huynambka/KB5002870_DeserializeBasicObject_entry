using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A7A RID: 6778
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IEmailHelperService
	{
		// Token: 0x06010F4D RID: 69453
		RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags);

		// Token: 0x06010F4E RID: 69454
		RequestStatus DeleteContact(string Alias);

		// Token: 0x06010F4F RID: 69455
		RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags);

		// Token: 0x06010F50 RID: 69456
		RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags);

		// Token: 0x06010F51 RID: 69457
		RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info);

		// Token: 0x06010F52 RID: 69458
		RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info);

		// Token: 0x06010F53 RID: 69459
		RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags);

		// Token: 0x06010F54 RID: 69460
		RequestResponse GetJobStatus(int JobId);

		// Token: 0x06010F55 RID: 69461
		RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers);

		// Token: 0x06010F56 RID: 69462
		RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers);
	}
}
