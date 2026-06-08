using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D8 RID: 1496
	[DataContract(Name = "PasswordPolicy", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class PasswordPolicy : IExtensibleDataObject
	{
		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x060036DD RID: 14045 RVA: 0x001F93B4 File Offset: 0x001F75B4
		// (set) Token: 0x060036DE RID: 14046 RVA: 0x001F93BC File Offset: 0x001F75BC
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

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x060036DF RID: 14047 RVA: 0x001F93C5 File Offset: 0x001F75C5
		// (set) Token: 0x060036E0 RID: 14048 RVA: 0x001F93CD File Offset: 0x001F75CD
		[DataMember]
		public uint? NotificationDays
		{
			get
			{
				return this.NotificationDaysField;
			}
			set
			{
				this.NotificationDaysField = value;
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x060036E1 RID: 14049 RVA: 0x001F93D6 File Offset: 0x001F75D6
		// (set) Token: 0x060036E2 RID: 14050 RVA: 0x001F93DE File Offset: 0x001F75DE
		[DataMember]
		public uint? ValidityPeriod
		{
			get
			{
				return this.ValidityPeriodField;
			}
			set
			{
				this.ValidityPeriodField = value;
			}
		}

		// Token: 0x0400259C RID: 9628
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400259D RID: 9629
		private uint? NotificationDaysField;

		// Token: 0x0400259E RID: 9630
		private uint? ValidityPeriodField;
	}
}
