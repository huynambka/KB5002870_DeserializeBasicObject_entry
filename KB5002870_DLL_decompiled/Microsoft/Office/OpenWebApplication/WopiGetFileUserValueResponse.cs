using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetFileUserValueResponse
{
	[DataMember]
	public string Key { get; set; }

	[DataMember]
	public string Value { get; set; }

	public WopiGetFileUserValueResponse()
	{
		Key = string.Empty;
		Value = string.Empty;
	}
}
