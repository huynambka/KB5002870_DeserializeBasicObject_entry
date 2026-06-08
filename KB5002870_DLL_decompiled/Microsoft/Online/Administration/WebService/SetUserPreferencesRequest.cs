using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetUserPreferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetUserPreferencesRequest : Request
{
	private UserPreference UserPreferenceField;

	[DataMember]
	public UserPreference UserPreference
	{
		get
		{
			return UserPreferenceField;
		}
		set
		{
			UserPreferenceField = value;
		}
	}
}
