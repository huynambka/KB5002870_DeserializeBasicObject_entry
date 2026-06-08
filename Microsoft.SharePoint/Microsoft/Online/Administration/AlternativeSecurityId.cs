using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B6 RID: 1462
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "AlternativeSecurityId", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class AlternativeSecurityId : IExtensibleDataObject
	{
		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x060035BA RID: 13754 RVA: 0x001F8A16 File Offset: 0x001F6C16
		// (set) Token: 0x060035BB RID: 13755 RVA: 0x001F8A1E File Offset: 0x001F6C1E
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

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x001F8A27 File Offset: 0x001F6C27
		// (set) Token: 0x060035BD RID: 13757 RVA: 0x001F8A2F File Offset: 0x001F6C2F
		[DataMember]
		public string IdentityProvider
		{
			get
			{
				return this.IdentityProviderField;
			}
			set
			{
				this.IdentityProviderField = value;
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x001F8A38 File Offset: 0x001F6C38
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x001F8A40 File Offset: 0x001F6C40
		[DataMember]
		public byte[] Key
		{
			get
			{
				return this.KeyField;
			}
			set
			{
				this.KeyField = value;
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x060035C0 RID: 13760 RVA: 0x001F8A49 File Offset: 0x001F6C49
		// (set) Token: 0x060035C1 RID: 13761 RVA: 0x001F8A51 File Offset: 0x001F6C51
		[DataMember]
		public int Type
		{
			get
			{
				return this.TypeField;
			}
			set
			{
				this.TypeField = value;
			}
		}

		// Token: 0x040024DC RID: 9436
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024DD RID: 9437
		private string IdentityProviderField;

		// Token: 0x040024DE RID: 9438
		private byte[] KeyField;

		// Token: 0x040024DF RID: 9439
		private int TypeField;
	}
}
