using System;

namespace Microsoft.Office.Project.Server.Interfaces;

[Flags]
internal enum CalcServiceFaultType
{
	NoFault = 0,
	Communication = 1,
	InvalidSession = 2,
	NoAvailableWorkers = 3,
	Timeout = 4,
	SqlException = 5,
	ProjectTooLarge = 6,
	UnsupportedDataFormatVersion = 7,
	WorkerLoadFailed = 8,
	ProjectEngineUpdateFailed = 9,
	SessionAlreadyExists = 0xA,
	DeniedByEventHandler = 0xB
}
