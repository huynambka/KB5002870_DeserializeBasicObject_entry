using System;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SecureStoreAuditProvider : ISecureStoreAuditProvider
{
	public bool InsertAudit(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string info1, string info2, string info3, string info4, string info5, SqlSessionWrapper sqlSessionWrapper, string serviceApplicationName)
	{
		if (sqlSessionWrapper == null)
		{
			throw new ArgumentNullException("sqlSessionWrapper");
		}
		try
		{
			using SPSqlCommand sPSqlCommand = sqlSessionWrapper.DatabaseProvider.GetInsertAuditItemCommad(claim, actionType, actionResult, applicationId, partitionId, subscriptionId, info1, info2, info3, info4, info5);
			sqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, applicationId);
		}
		catch (SqlException ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "AuditInfo:[ActionType:{0}][ActionResult:{1}][ApplicationId:{2}][PartitionId:{3}][SubscriptionId:{4}][ExceptionMessage:{5}]", actionType, actionResult, applicationId ?? string.Empty, partitionId.HasValue ? partitionId.ToString() : string.Empty, subscriptionId.HasValue ? subscriptionId.ToString() : string.Empty, ex.Message);
			ULS.SendTraceTag(1444050u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, output);
			ULSEvent.eventSECURESTORE_AUDIT_FAILED.Send(serviceApplicationName, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, Guid.Empty, "");
		}
		catch (Exception ex2)
		{
			ULSEvent.eventSECURESTORE_AUDIT_FAILED.Send(serviceApplicationName, ex2.Message);
			throw;
		}
		return true;
	}

	public bool InsertAudit(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string message, SecureStoreServiceClaim userClaim, SqlSessionWrapper sqlSessionWrapper, string serviceApplicationName)
	{
		string info = null;
		string info2 = null;
		string info3 = null;
		if (userClaim != null)
		{
			info = userClaim.ClaimType;
			info2 = userClaim.ClaimValue;
			info3 = userClaim.ClaimIssuer;
		}
		return InsertAudit(claim, actionType, actionResult, applicationId, partitionId, subscriptionId, message, info, info2, info3, null, sqlSessionWrapper, serviceApplicationName);
	}
}
