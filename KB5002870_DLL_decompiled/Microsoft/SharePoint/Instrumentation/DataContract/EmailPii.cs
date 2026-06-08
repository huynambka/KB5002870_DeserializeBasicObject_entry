using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "Email", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal sealed class EmailPii : GeneralPii
{
	[DataMember(Name = "<email:>")]
	public override string Value { get; set; }

	public EmailPii()
	{
	}

	public EmailPii(string emailPii)
	{
		Value = emailPii;
	}

	public static implicit operator EmailPii(string emailPii)
	{
		return new EmailPii(emailPii);
	}
}
