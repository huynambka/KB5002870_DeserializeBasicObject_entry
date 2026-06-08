using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F9 RID: 1529
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "IdLookupResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class IdLookupResult : IExtensibleDataObject
	{
		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x060037F1 RID: 14321 RVA: 0x001F9CD0 File Offset: 0x001F7ED0
		// (set) Token: 0x060037F2 RID: 14322 RVA: 0x001F9CD8 File Offset: 0x001F7ED8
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

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x060037F3 RID: 14323 RVA: 0x001F9CE1 File Offset: 0x001F7EE1
		// (set) Token: 0x060037F4 RID: 14324 RVA: 0x001F9CE9 File Offset: 0x001F7EE9
		[DataMember]
		public Guid[] Identifiers
		{
			get
			{
				return this.IdentifiersField;
			}
			set
			{
				this.IdentifiersField = value;
			}
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x060037F5 RID: 14325 RVA: 0x001F9CF2 File Offset: 0x001F7EF2
		// (set) Token: 0x060037F6 RID: 14326 RVA: 0x001F9CFA File Offset: 0x001F7EFA
		[DataMember]
		public bool IsPartialResults
		{
			get
			{
				return this.IsPartialResultsField;
			}
			set
			{
				this.IsPartialResultsField = value;
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x060037F7 RID: 14327 RVA: 0x001F9D03 File Offset: 0x001F7F03
		// (set) Token: 0x060037F8 RID: 14328 RVA: 0x001F9D0B File Offset: 0x001F7F0B
		[DataMember]
		public bool IsProcessed
		{
			get
			{
				return this.IsProcessedField;
			}
			set
			{
				this.IsProcessedField = value;
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x060037F9 RID: 14329 RVA: 0x001F9D14 File Offset: 0x001F7F14
		// (set) Token: 0x060037FA RID: 14330 RVA: 0x001F9D1C File Offset: 0x001F7F1C
		[DataMember]
		public string Name
		{
			get
			{
				return this.NameField;
			}
			set
			{
				this.NameField = value;
			}
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x060037FB RID: 14331 RVA: 0x001F9D25 File Offset: 0x001F7F25
		// (set) Token: 0x060037FC RID: 14332 RVA: 0x001F9D2D File Offset: 0x001F7F2D
		[DataMember]
		public string ObjectType
		{
			get
			{
				return this.ObjectTypeField;
			}
			set
			{
				this.ObjectTypeField = value;
			}
		}

		// Token: 0x0400262E RID: 9774
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400262F RID: 9775
		private Guid[] IdentifiersField;

		// Token: 0x04002630 RID: 9776
		private bool IsPartialResultsField;

		// Token: 0x04002631 RID: 9777
		private bool IsProcessedField;

		// Token: 0x04002632 RID: 9778
		private string NameField;

		// Token: 0x04002633 RID: 9779
		private string ObjectTypeField;
	}
}
