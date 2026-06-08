using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckPolicyRequest
{
	[DataMember]
	public string[] Fragments { get; set; }

	[DataMember]
	public string LoggingString { get; set; }

	public WopiCheckPolicyRequest()
	{
		Fragments = null;
		LoggingString = string.Empty;
	}
}
