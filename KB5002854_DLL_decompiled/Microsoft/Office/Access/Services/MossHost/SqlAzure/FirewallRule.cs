using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.MossHost.SqlAzure;

[DataContract(Namespace = "http://schemas.microsoft.com/sqlazure/2010/12/")]
internal class FirewallRule
{
	[DataMember(IsRequired = false, Order = 0, EmitDefaultValue = false)]
	public string Name { get; set; }

	[DataMember(IsRequired = false, Order = 1)]
	public string StartIpAddress { get; set; }

	[DataMember(IsRequired = false, Order = 2)]
	public string EndIpAddress { get; set; }
}
