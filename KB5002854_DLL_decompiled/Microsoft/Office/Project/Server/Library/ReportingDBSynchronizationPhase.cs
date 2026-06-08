using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public enum ReportingDBSynchronizationPhase
{
	LookupTables,
	CustomFields,
	Resources
}
