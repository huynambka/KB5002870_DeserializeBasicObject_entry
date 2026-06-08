using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "Url", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal sealed class UrlPii : GeneralPii
{
	[DataMember(Name = "<url:>")]
	public override string Value { get; set; }

	public UrlPii()
	{
	}

	public UrlPii(string urlPii)
	{
		Value = urlPii;
	}

	public static implicit operator UrlPii(string urlPii)
	{
		return new UrlPii(urlPii);
	}
}
