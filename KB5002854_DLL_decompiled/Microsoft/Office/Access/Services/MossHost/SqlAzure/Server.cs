using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.MossHost.SqlAzure;

[DataContract(Namespace = "http://schemas.microsoft.com/sqlazure/2010/12/")]
internal class Server
{
	[DataMember(IsRequired = false, EmitDefaultValue = false, Order = 0)]
	public string Name { get; set; }

	[DataMember(IsRequired = false, Order = 1)]
	public string AdministratorLogin { get; set; }

	[DataMember(IsRequired = false, Order = 2)]
	public string AdministratorLoginPassword { get; set; }

	[DataMember(IsRequired = false, Order = 3)]
	public string Location { get; set; }

	[DataMember(IsRequired = false, EmitDefaultValue = false, Order = 4)]
	public string FullyQualifiedDomainName { get; set; }
}
