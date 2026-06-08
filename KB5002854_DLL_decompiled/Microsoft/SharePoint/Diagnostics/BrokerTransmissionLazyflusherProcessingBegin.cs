namespace Microsoft.SharePoint.Diagnostics;

internal sealed class BrokerTransmissionLazyflusherProcessingBegin : SqlExtendedEvent
{
	public override string EventName => "sqlserver.broker_transmission_lazyflusher_processing_begin";

	public override void SetData(int id, string value)
	{
	}
}
