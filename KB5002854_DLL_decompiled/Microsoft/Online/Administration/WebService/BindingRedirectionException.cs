using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "BindingRedirectionException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class BindingRedirectionException : MsolAdministrationException
{
	private string[] LocationsField;

	[DataMember]
	public string[] Locations
	{
		get
		{
			return LocationsField;
		}
		set
		{
			LocationsField = value;
		}
	}
}
