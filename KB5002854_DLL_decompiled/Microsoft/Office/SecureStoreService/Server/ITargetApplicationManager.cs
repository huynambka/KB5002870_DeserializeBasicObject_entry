using System;
using System.Collections.Generic;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface ITargetApplicationManager
{
	void CreateApplication(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, bool verifyAdminClaims);

	void DeleteApplication(Guid partitionId, string applicationId, bool verifyAdminClaims);

	TargetApplication GetApplication(Guid partitionId, string applicationId, bool userApplication, bool verifyMembership);

	IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(Guid partitionId, string applicationId, bool verifyAdminClaims);

	TargetApplicationClaims GetApplicationClaims(Guid partitionId, string applicationId, bool verifyAdminClaims);

	IList<TargetApplicationField> GetApplicationFields(Guid partitionId, string applicationId, bool userApplication, bool verifyMembership);

	IList<SecureStoreServiceClaim> GetApplicationGroupClaims(Guid partitionId, string applicationId, bool verifyAdminClaims);

	IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(Guid partitionId, string applicationId, bool verifyAdminClaims);

	IList<TargetApplication> GetApplications(Guid partitionId, bool verifyAdminClaims);

	void GetAuditInfo(out int purgeAuditDays, out bool enable);

	IList<TargetApplication> GetUserApplications(Guid partitionId);

	IList<TargetApplication> GetSystemApplications(Guid partitionId);

	void SetAuditInfo(int purgeAuditDays, bool enable);

	void UpdateApplication(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, bool verifyAdminClaims);
}
