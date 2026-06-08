using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetO365ShellUserCustomizationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetO365ShellUserCustomizationRequest : Request
{
	private string LandingPageIdentifierField;

	private string ThemeIdentifierField;

	private string UserPrincipalNameField;

	[DataMember]
	public string LandingPageIdentifier
	{
		get
		{
			return LandingPageIdentifierField;
		}
		set
		{
			LandingPageIdentifierField = value;
		}
	}

	[DataMember]
	public string ThemeIdentifier
	{
		get
		{
			return ThemeIdentifierField;
		}
		set
		{
			ThemeIdentifierField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}
}
