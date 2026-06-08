using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.Online.DirectoryServices;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000607 RID: 1543
	[DataContract(Name = "AccidentalDeletionInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AccidentalDeletionInformation : IExtensibleDataObject
	{
		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x060038CE RID: 14542 RVA: 0x001FA421 File Offset: 0x001F8621
		// (set) Token: 0x060038CF RID: 14543 RVA: 0x001FA429 File Offset: 0x001F8629
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x060038D0 RID: 14544 RVA: 0x001FA432 File Offset: 0x001F8632
		// (set) Token: 0x060038D1 RID: 14545 RVA: 0x001FA43A File Offset: 0x001F863A
		[DataMember]
		public uint? AccidentalDeletionThreshold
		{
			get
			{
				return this.AccidentalDeletionThresholdField;
			}
			set
			{
				this.AccidentalDeletionThresholdField = value;
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x060038D2 RID: 14546 RVA: 0x001FA443 File Offset: 0x001F8643
		// (set) Token: 0x060038D3 RID: 14547 RVA: 0x001FA44B File Offset: 0x001F864B
		[DataMember]
		public DirSyncDeletionPreventionType? DeletionPreventionType
		{
			get
			{
				return this.DeletionPreventionTypeField;
			}
			set
			{
				this.DeletionPreventionTypeField = value;
			}
		}

		// Token: 0x040026A8 RID: 9896
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026A9 RID: 9897
		private uint? AccidentalDeletionThresholdField;

		// Token: 0x040026AA RID: 9898
		private DirSyncDeletionPreventionType? DeletionPreventionTypeField;
	}
}
