namespace Microsoft.AnalysisServices.Streaming;

public enum BIServiceType
{
	None = 0,
	Xmla = 1,
	ReportServer = 2,
	ClusterManagement = 4,
	FileServer = 8,
	InfoNavApp = 0x10,
	InfoNavInterpretation = 0x20,
	InfoNavManagement = 0x40,
	SPIntegration = 0x80,
	GlobalService = 0x100,
	BICenterPageServer = 0x200,
	BICenterAppEventsReceiver = 0x400,
	SPIntegrationGlobalService = 0x800,
	ClientTelemetry = 0x1000,
	InfoNavModeling = 0x2000,
	InfoNavUsage = 0x4000,
	SPIntegrationConsume = 0x8000
}
