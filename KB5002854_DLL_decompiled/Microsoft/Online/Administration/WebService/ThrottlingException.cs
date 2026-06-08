using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ThrottlingException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ThrottlingException : MsolAdministrationException
{
	private int RetryWaitPeriodField;

	[DataMember]
	public int RetryWaitPeriod
	{
		get
		{
			return RetryWaitPeriodField;
		}
		set
		{
			RetryWaitPeriodField = value;
		}
	}
}
