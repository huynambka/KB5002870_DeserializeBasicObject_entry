namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IDBQuotaState
{
	bool IsServiceDatabaseOverQuota { get; set; }
}
