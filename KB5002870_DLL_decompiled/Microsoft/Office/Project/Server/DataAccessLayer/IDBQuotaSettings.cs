namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal interface IDBQuotaSettings
{
	bool IsEnabled { get; set; }

	int ReadOnlyMegaByteLimit { get; set; }

	int ReadOnlyWarningThreshold { get; set; }

	int MaxDbMegaByteSize { get; set; }
}
