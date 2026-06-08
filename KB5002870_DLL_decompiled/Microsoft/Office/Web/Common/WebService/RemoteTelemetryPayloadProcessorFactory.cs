namespace Microsoft.Office.Web.Common.WebService;

public class RemoteTelemetryPayloadProcessorFactory : IRemoteTelemetryPayloadProcessorFactory
{
	public ARemoteTelemetryPayloadProcessor CreateProcessor(string type)
	{
		ARemoteTelemetryPayloadProcessor result = null;
		if (type.ToUpperInvariant().Equals("QOS"))
		{
			result = new ApplicationQosSessionRemoteTelemetryProcessor();
		}
		return result;
	}
}
