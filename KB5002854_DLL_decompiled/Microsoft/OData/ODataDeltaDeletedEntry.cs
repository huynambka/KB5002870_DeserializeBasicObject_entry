namespace Microsoft.OData;

public sealed class ODataDeltaDeletedEntry : ODataItem
{
	private ODataDeltaSerializationInfo serializationInfo;

	public string Id { get; set; }

	public DeltaDeletedEntryReason? Reason { get; set; }

	internal ODataDeltaSerializationInfo SerializationInfo
	{
		get
		{
			return serializationInfo;
		}
		set
		{
			serializationInfo = ODataDeltaSerializationInfo.Validate(value);
		}
	}

	public ODataDeltaDeletedEntry(string id, DeltaDeletedEntryReason reason)
	{
		Id = id;
		Reason = reason;
	}
}
