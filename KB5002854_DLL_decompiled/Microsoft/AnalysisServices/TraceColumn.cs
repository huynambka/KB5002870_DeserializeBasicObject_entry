using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("46080753-2524-4faf-8BD1-EDFDA1085209")]
public enum TraceColumn
{
	EventClass = 0,
	EventSubclass = 1,
	CurrentTime = 2,
	StartTime = 3,
	EndTime = 4,
	Duration = 5,
	CpuTime = 6,
	JobID = 7,
	SessionType = 8,
	ProgressTotal = 9,
	IntegerData = 10,
	ObjectID = 11,
	ObjectType = 12,
	ObjectName = 13,
	ObjectPath = 14,
	ObjectReference = 15,
	Severity = 22,
	Success = 23,
	Error = 24,
	ConnectionID = 25,
	DatabaseName = 28,
	NTUserName = 32,
	NTDomainName = 33,
	ClientHostName = 35,
	ClientProcessID = 36,
	ApplicationName = 37,
	SessionID = 39,
	NTCanonicalUserName = 40,
	Spid = 41,
	TextData = 42,
	ServerName = 43,
	RequestParameters = 44,
	RequestProperties = 45,
	ActivityID = 46,
	RequestID = 47,
	CalculationExpression = 48,
	ErrorType = 49
}
