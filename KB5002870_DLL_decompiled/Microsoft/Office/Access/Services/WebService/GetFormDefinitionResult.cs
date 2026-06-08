using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetFormDefinitionResult : ServiceResult
{
	[DataMember]
	public string FormDefinition { get; set; }

	public GetFormDefinitionResult()
	{
	}

	internal GetFormDefinitionResult(string formDefinition)
	{
		FormDefinition = formDefinition;
	}
}
