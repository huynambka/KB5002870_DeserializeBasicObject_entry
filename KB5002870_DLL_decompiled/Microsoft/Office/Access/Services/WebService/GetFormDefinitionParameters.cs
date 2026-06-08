using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetFormDefinitionParameters : ServiceParameters
{
	[DataMember]
	public string ProtocolVersion { get; set; }

	[DataMember]
	public string FormName { get; set; }

	public GetFormDefinitionParameters()
	{
	}

	public GetFormDefinitionParameters(string protocolVersion, string formName)
	{
		ProtocolVersion = protocolVersion;
		FormName = formName;
	}
}
