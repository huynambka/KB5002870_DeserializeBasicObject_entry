using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/2009/06/securestoreservice")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISecureStoreServiceApplication
{
	[OperationContract]
	string GetChangeMasterSecretKeyToken();

	[OperationContract(IsOneWay = true)]
	void ChangeMasterSecretKey(string token, byte[] passPhraseHash);

	[OperationContract]
	bool IsMasterSecretKeyPopulated();

	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	void SetMasterSecretKey(byte[] passPhraseHash);

	[OperationContract]
	void SetChangeKeyPassphrase(byte[] passPhraseHash);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	void CreateApplication(Guid rawPartitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void UpdateApplication(Guid rawPartitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void DeleteApplication(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	TargetApplicationClaims GetApplicationClaims(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	IList<SecureStoreServiceClaim> GetApplicationGroupClaims(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	TargetApplication GetApplication(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	IList<TargetApplicationField> GetApplicationFields(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	IList<TargetApplication> GetApplications(Guid rawPartitionId);

	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	IList<TargetApplication> GetUserApplications(Guid rawPartitionId);

	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	IList<TargetApplication> GetSystemApplications(Guid rawPartitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void SetUserCredentials(Guid rawPartitionId, string applicationId, SecureStoreServiceClaim claim, SerializableSecureStoreCredentialCollection credentials);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void SetGroupCredentials(Guid rawPartitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceCredentialsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void DeleteUserCredentials(Guid rawPartitionId, string applicationId, SecureStoreServiceClaim claim);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	void DeleteAllUserCredentials(Guid rawPartitionId, SecureStoreServiceClaim claim);

	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	string IssueTicket(Guid rawPartitionId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceCredentialsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	SerializableSecureStoreCredentialCollection RedeemTicket(Guid rawPartitionId, string applicationId, string base64EncodedTicket);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceCredentialsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	SerializableSecureStoreCredentialCollection GetCredentials(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceCredentialsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	SerializableSecureStoreCredentialCollection GetRestrictedCredentials(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void SetCredentials(Guid rawPartitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceCredentialsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	void DeleteCredentials(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	TargetApplication GetUserApplication(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[FaultContract(typeof(SecureStoreServiceTargetApplicationNotFoundFault))]
	[OperationContract]
	IList<TargetApplicationField> GetUserApplicationFields(Guid rawPartitionId, string applicationId);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceConnectionSettingsAlreadyExistFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	void CreateConnectionSettings(Guid rawPartitionId, ConnectionSettings connectionSettings);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ConnectionSettingsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	ConnectionSettings GetConnectionSettings(Guid rawPartitionId, string name, bool includeCredentials, out SerializableSecureStoreCredentialCollection targetCredentials, out SerializableSecureStoreCredentialCollection proxyCredentials);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ConnectionSettingsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	ConnectionSettings GetChildConnectionSettings(Guid rawPartitionId, string parentName);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	IEnumerable<ConnectionSettings> GetAllConnectionSettings(Guid rawPartitionId, ConnectionSettingsType type);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ConnectionSettingsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	void UpdateConnectionSettings(Guid rawPartitionId, ConnectionSettings connectionSettings);

	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ConnectionSettingsNotFoundFault))]
	[FaultContract(typeof(SecureStoreServiceFault))]
	[OperationContract]
	void DeleteConnectionSettings(Guid rawPartitionId, string name);
}
