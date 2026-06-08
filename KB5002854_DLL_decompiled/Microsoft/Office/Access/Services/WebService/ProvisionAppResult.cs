using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ProvisionAppResult : ServiceResult
{
	[DataMember]
	public string ApplicationUrl { get; set; }
}
