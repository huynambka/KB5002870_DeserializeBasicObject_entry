using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class NameValuePair
{
	[DataMember(IsRequired = true)]
	public string Name { get; set; }

	[DataMember(IsRequired = true)]
	public string Value { get; set; }
}
