using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[Serializable]
internal class PartitionNotAvailableException : MsolAdministrationException
{
	public PartitionNotAvailableException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
