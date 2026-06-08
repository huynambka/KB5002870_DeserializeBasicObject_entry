using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "General", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class GeneralPii
{
	[DataMember(Name = "<general:>")]
	public virtual string Value { get; set; }

	public GeneralPii()
	{
	}

	public GeneralPii(string generalPii)
	{
		Value = generalPii;
	}

	public static implicit operator GeneralPii(string generalPii)
	{
		return new GeneralPii(generalPii);
	}

	public override string ToString()
	{
		return Value;
	}
}
