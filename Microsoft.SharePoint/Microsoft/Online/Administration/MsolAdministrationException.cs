using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000617 RID: 1559
	[KnownType(typeof(PartitionNotAvailableException))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	internal class MsolAdministrationException : Exception
	{
		// Token: 0x0600392F RID: 14639 RVA: 0x001FA753 File Offset: 0x001F8953
		public MsolAdministrationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
