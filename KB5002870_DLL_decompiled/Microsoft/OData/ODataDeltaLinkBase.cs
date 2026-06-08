using System;

namespace Microsoft.OData;

public abstract class ODataDeltaLinkBase : ODataItem
{
	private ODataDeltaSerializationInfo serializationInfo;

	public Uri Source { get; set; }

	public Uri Target { get; set; }

	public string Relationship { get; set; }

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

	protected ODataDeltaLinkBase(Uri source, Uri target, string relationship)
	{
		Source = source;
		Target = target;
		Relationship = relationship;
	}
}
