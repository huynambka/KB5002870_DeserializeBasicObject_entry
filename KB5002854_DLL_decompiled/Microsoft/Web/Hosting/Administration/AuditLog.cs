using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class AuditLog
{
	[DataMember(IsRequired = false)]
	public int Id { get; set; }

	[DataMember(IsRequired = false)]
	public string User { get; set; }

	[DataMember(IsRequired = false)]
	public string UserAddress { get; set; }

	[DataMember(IsRequired = false)]
	public DateTime Logged { get; set; }

	[DataMember(IsRequired = false)]
	public string Protocol { get; set; }

	[DataMember(IsRequired = false)]
	public int Level { get; set; }

	[DataMember(IsRequired = false)]
	public string Source { get; set; }

	[DataMember(IsRequired = false)]
	public string MessageIdentifier { get; set; }

	[DataMember(IsRequired = false)]
	public string Message { get; set; }

	[DataMember(IsRequired = false)]
	public string Details { get; set; }
}
