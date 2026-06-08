using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F9 RID: 1017
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "CheckAccessRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class CheckAccessRequest : Request
	{
		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x001F4EA9 File Offset: 0x001F30A9
		// (set) Token: 0x06002EA4 RID: 11940 RVA: 0x001F4EB1 File Offset: 0x001F30B1
		[DataMember]
		public Guid TargetObject
		{
			get
			{
				return this.TargetObjectField;
			}
			set
			{
				this.TargetObjectField = value;
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x001F4EBA File Offset: 0x001F30BA
		// (set) Token: 0x06002EA6 RID: 11942 RVA: 0x001F4EC2 File Offset: 0x001F30C2
		[DataMember]
		public MsolTask Task
		{
			get
			{
				return this.TaskField;
			}
			set
			{
				this.TaskField = value;
			}
		}

		// Token: 0x0400214D RID: 8525
		private Guid TargetObjectField;

		// Token: 0x0400214E RID: 8526
		private MsolTask TaskField;
	}
}
