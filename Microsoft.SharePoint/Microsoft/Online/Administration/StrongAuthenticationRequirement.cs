using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000599 RID: 1433
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "StrongAuthenticationRequirement", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class StrongAuthenticationRequirement : IExtensibleDataObject
	{
		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x001F7E34 File Offset: 0x001F6034
		// (set) Token: 0x06003454 RID: 13396 RVA: 0x001F7E3C File Offset: 0x001F603C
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

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x001F7E45 File Offset: 0x001F6045
		// (set) Token: 0x06003456 RID: 13398 RVA: 0x001F7E4D File Offset: 0x001F604D
		[DataMember]
		public string RelyingParty
		{
			get
			{
				return this.RelyingPartyField;
			}
			set
			{
				this.RelyingPartyField = value;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x001F7E56 File Offset: 0x001F6056
		// (set) Token: 0x06003458 RID: 13400 RVA: 0x001F7E5E File Offset: 0x001F605E
		[DataMember]
		public DateTime RememberDevicesNotIssuedBefore
		{
			get
			{
				return this.RememberDevicesNotIssuedBeforeField;
			}
			set
			{
				this.RememberDevicesNotIssuedBeforeField = value;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x001F7E67 File Offset: 0x001F6067
		// (set) Token: 0x0600345A RID: 13402 RVA: 0x001F7E6F File Offset: 0x001F606F
		[DataMember]
		public string State
		{
			get
			{
				return this.StateField;
			}
			set
			{
				this.StateField = value;
			}
		}

		// Token: 0x0400238A RID: 9098
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400238B RID: 9099
		private string RelyingPartyField;

		// Token: 0x0400238C RID: 9100
		private DateTime RememberDevicesNotIssuedBeforeField;

		// Token: 0x0400238D RID: 9101
		private string StateField;
	}
}
