using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F4 RID: 1524
	[DataContract(Name = "ConfigurationSettings", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class ConfigurationSettings : IExtensibleDataObject
	{
		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x060037C7 RID: 14279 RVA: 0x001F9B6D File Offset: 0x001F7D6D
		// (set) Token: 0x060037C8 RID: 14280 RVA: 0x001F9B75 File Offset: 0x001F7D75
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

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x060037C9 RID: 14281 RVA: 0x001F9B7E File Offset: 0x001F7D7E
		// (set) Token: 0x060037CA RID: 14282 RVA: 0x001F9B86 File Offset: 0x001F7D86
		[DataMember]
		public Guid DefaultUserViewId
		{
			get
			{
				return this.DefaultUserViewIdField;
			}
			set
			{
				this.DefaultUserViewIdField = value;
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x060037CB RID: 14283 RVA: 0x001F9B8F File Offset: 0x001F7D8F
		// (set) Token: 0x060037CC RID: 14284 RVA: 0x001F9B97 File Offset: 0x001F7D97
		[DataMember]
		public int MaxCustomUserViewCount
		{
			get
			{
				return this.MaxCustomUserViewCountField;
			}
			set
			{
				this.MaxCustomUserViewCountField = value;
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x060037CD RID: 14285 RVA: 0x001F9BA0 File Offset: 0x001F7DA0
		// (set) Token: 0x060037CE RID: 14286 RVA: 0x001F9BA8 File Offset: 0x001F7DA8
		[DataMember]
		public int MaxUnverifiedDomainCount
		{
			get
			{
				return this.MaxUnverifiedDomainCountField;
			}
			set
			{
				this.MaxUnverifiedDomainCountField = value;
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x060037CF RID: 14287 RVA: 0x001F9BB1 File Offset: 0x001F7DB1
		// (set) Token: 0x060037D0 RID: 14288 RVA: 0x001F9BB9 File Offset: 0x001F7DB9
		[DataMember]
		public int MaxVerifiedDomainCount
		{
			get
			{
				return this.MaxVerifiedDomainCountField;
			}
			set
			{
				this.MaxVerifiedDomainCountField = value;
			}
		}

		// Token: 0x04002614 RID: 9748
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002615 RID: 9749
		private Guid DefaultUserViewIdField;

		// Token: 0x04002616 RID: 9750
		private int MaxCustomUserViewCountField;

		// Token: 0x04002617 RID: 9751
		private int MaxUnverifiedDomainCountField;

		// Token: 0x04002618 RID: 9752
		private int MaxVerifiedDomainCountField;
	}
}
