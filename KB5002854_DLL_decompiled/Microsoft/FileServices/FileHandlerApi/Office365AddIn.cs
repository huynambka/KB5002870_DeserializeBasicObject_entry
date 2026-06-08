using System.Runtime.Serialization;
using Newtonsoft.Json.Linq;

namespace Microsoft.FileServices.FileHandlerApi;

[DataContract]
public class Office365AddIn
{
	[DataMember]
	public string AppId { get; set; }

	[DataMember]
	public string DisplayName { get; set; }

	[DataMember]
	public string AddInId { get; set; }

	[DataMember]
	public string Type { get; set; }

	[DataMember]
	public JObject Properties { get; set; }
}
