using System;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface ISecureStoreAuditProvider
{
	bool InsertAudit(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string info1, string info2, string info3, string info4, string info5, SqlSessionWrapper sqlSessionWrapper, string serviceApplicationName);

	bool InsertAudit(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string message, SecureStoreServiceClaim userClaim, SqlSessionWrapper sqlSessionWrapper, string serviceApplicationName);
}
