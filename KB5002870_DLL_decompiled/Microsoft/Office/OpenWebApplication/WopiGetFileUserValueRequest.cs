using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetFileUserValueRequest
{
	[DataMember]
	public string Key { get; set; }

	public WopiGetFileUserValueRequest()
	{
		Key = string.Empty;
	}
}
