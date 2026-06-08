using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class SiteConfig
{
	[DataMember(IsRequired = false)]
	public int? NumberOfWorkers { get; set; }

	[DataMember(IsRequired = false)]
	public string[] DefaultDocuments { get; set; }

	[DataMember(IsRequired = false)]
	public string NetFrameworkVersion { get; set; }

	[DataMember(IsRequired = false)]
	public string PhpVersion { get; set; }

	[DataMember(IsRequired = false)]
	public bool? RequestTracingEnabled { get; set; }

	[DataMember(IsRequired = false)]
	public string PublishingPassword { get; set; }

	[DataMember(IsRequired = false)]
	public NameValuePropertyBag AppSettings { get; set; }

	[DataMember(IsRequired = false)]
	public NameValuePropertyBag SqlConnectionStrings { get; set; }

	[DataMember(IsRequired = false)]
	public NameValuePropertyBag MySqlConnectionStrings { get; set; }
}
