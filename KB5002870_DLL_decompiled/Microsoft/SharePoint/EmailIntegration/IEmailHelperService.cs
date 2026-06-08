using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IEmailHelperService
{
	RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags);

	RequestStatus DeleteContact(string Alias);

	RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags);

	RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags);

	RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info);

	RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info);

	RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags);

	RequestResponse GetJobStatus(int JobId);

	RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers);

	RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers);
}
