using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISecureStore
{
	void CreateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims);

	void DeleteAllUserCredentials(SecureStoreServiceClaim claim);

	void DeleteApplication(string applicationId);

	void DeleteCredentials(string applicationId);

	void DeleteUserCredentials(string applicationId, SecureStoreServiceClaim claim);

	TargetApplication GetApplication(string applicationId);

	IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(string applicationId);

	TargetApplicationClaims GetApplicationClaims(string applicationId);

	IList<TargetApplicationField> GetApplicationFields(string applicationId);

	IList<SecureStoreServiceClaim> GetApplicationGroupClaims(string applicationId);

	IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(string applicationId);

	IList<TargetApplication> GetApplications();

	SecureStoreCredentialCollection GetCredentials(string applicationId);

	SecureStoreCredentialCollection GetRestrictedCredentials(string applicationId);

	TargetApplication GetUserApplication(string applicationId);

	IList<TargetApplicationField> GetUserApplicationFields(string applicationId);

	IList<TargetApplication> GetUserApplications();

	string IssueTicket();

	SecureStoreCredentialCollection RedeemTicket(string applicationId, string base64EncodedTicket);

	void SetCredentials(string applicationId, SecureStoreCredentialCollection credentials);

	void SetGroupCredentials(string applicationId, SecureStoreCredentialCollection credentials);

	void SetUserCredentials(string applicationId, SecureStoreServiceClaim claim, SecureStoreCredentialCollection credentials);

	void UpdateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims);
}
