using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiSetFileUserValueRequest
{
	[DataMember]
	public string Key { get; set; }

	[DataMember]
	public string Value { get; set; }

	public WopiSetFileUserValueRequest()
	{
		Key = string.Empty;
		Value = string.Empty;
	}
}
