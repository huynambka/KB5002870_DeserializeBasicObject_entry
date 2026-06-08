using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RestoreUserNotAllowedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RestoreUserNotAllowedException : DataOperationException
{
	private bool SoftDeletedUserIsTooOldField;

	[DataMember]
	public bool SoftDeletedUserIsTooOld
	{
		get
		{
			return SoftDeletedUserIsTooOldField;
		}
		set
		{
			SoftDeletedUserIsTooOldField = value;
		}
	}
}
