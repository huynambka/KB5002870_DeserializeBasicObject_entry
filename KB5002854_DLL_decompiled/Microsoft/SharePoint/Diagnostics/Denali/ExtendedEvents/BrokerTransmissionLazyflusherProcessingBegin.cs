namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerTransmissionLazyflusherProcessingBegin : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.broker_transmission_lazyflusher_processing_begin";

	public override void SetData(int id, string value)
	{
	}
}
