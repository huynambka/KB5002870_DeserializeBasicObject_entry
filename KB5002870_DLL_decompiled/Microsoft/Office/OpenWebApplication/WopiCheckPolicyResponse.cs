using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckPolicyResponse
{
	[DataMember]
	public bool Warn { get; set; }

	[DataMember]
	public bool Block { get; set; }

	[DataMember]
	public string[] BlockedWords { get; set; }

	public WopiCheckPolicyResponse()
	{
		Warn = false;
		Block = false;
		BlockedWords = null;
	}
}
