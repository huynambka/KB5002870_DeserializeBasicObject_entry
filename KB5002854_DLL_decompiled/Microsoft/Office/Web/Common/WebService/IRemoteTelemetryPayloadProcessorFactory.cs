namespace Microsoft.Office.Web.Common.WebService;

public interface IRemoteTelemetryPayloadProcessorFactory
{
	ARemoteTelemetryPayloadProcessor CreateProcessor(string type);
}
