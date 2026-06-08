using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RightsManagementVersionOutOfDateException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RightsManagementVersionOutOfDateException : InvalidParameterException
{
	private int CurrentVersionField;

	private int NewVersionField;

	[DataMember]
	public int CurrentVersion
	{
		get
		{
			return CurrentVersionField;
		}
		set
		{
			CurrentVersionField = value;
		}
	}

	[DataMember]
	public int NewVersion
	{
		get
		{
			return NewVersionField;
		}
		set
		{
			NewVersionField = value;
		}
	}
}
