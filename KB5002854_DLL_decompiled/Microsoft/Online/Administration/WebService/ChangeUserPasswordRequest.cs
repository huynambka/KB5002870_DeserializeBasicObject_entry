using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ChangeUserPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ChangeUserPasswordRequest : Request
{
	private string CipherValueField;

	private string EncryptionCertSubjectKeyIdentifierField;

	private int EncryptionVersionField;

	[DataMember]
	public string CipherValue
	{
		get
		{
			return CipherValueField;
		}
		set
		{
			CipherValueField = value;
		}
	}

	[DataMember]
	public string EncryptionCertSubjectKeyIdentifier
	{
		get
		{
			return EncryptionCertSubjectKeyIdentifierField;
		}
		set
		{
			EncryptionCertSubjectKeyIdentifierField = value;
		}
	}

	[DataMember]
	public int EncryptionVersion
	{
		get
		{
			return EncryptionVersionField;
		}
		set
		{
			EncryptionVersionField = value;
		}
	}
}
