using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetAccidentalDeletionThresholdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetAccidentalDeletionThresholdRequest : Request
{
	private uint AccidentalDeletionThresholdField;

	[DataMember]
	public uint AccidentalDeletionThreshold
	{
		get
		{
			return AccidentalDeletionThresholdField;
		}
		set
		{
			AccidentalDeletionThresholdField = value;
		}
	}
}
