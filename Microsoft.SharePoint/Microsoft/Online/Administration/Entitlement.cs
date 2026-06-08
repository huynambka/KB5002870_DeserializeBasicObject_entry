using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005CD RID: 1485
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "Entitlement", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class Entitlement : IExtensibleDataObject
	{
		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06003661 RID: 13921 RVA: 0x001F8F9A File Offset: 0x001F719A
		// (set) Token: 0x06003662 RID: 13922 RVA: 0x001F8FA2 File Offset: 0x001F71A2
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

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06003663 RID: 13923 RVA: 0x001F8FAB File Offset: 0x001F71AB
		// (set) Token: 0x06003664 RID: 13924 RVA: 0x001F8FB3 File Offset: 0x001F71B3
		[DataMember]
		public string ClaimValue
		{
			get
			{
				return this.ClaimValueField;
			}
			set
			{
				this.ClaimValueField = value;
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06003665 RID: 13925 RVA: 0x001F8FBC File Offset: 0x001F71BC
		// (set) Token: 0x06003666 RID: 13926 RVA: 0x001F8FC4 File Offset: 0x001F71C4
		[DataMember]
		public string Definition
		{
			get
			{
				return this.DefinitionField;
			}
			set
			{
				this.DefinitionField = value;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06003667 RID: 13927 RVA: 0x001F8FCD File Offset: 0x001F71CD
		// (set) Token: 0x06003668 RID: 13928 RVA: 0x001F8FD5 File Offset: 0x001F71D5
		[DataMember]
		public string Description
		{
			get
			{
				return this.DescriptionField;
			}
			set
			{
				this.DescriptionField = value;
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06003669 RID: 13929 RVA: 0x001F8FDE File Offset: 0x001F71DE
		// (set) Token: 0x0600366A RID: 13930 RVA: 0x001F8FE6 File Offset: 0x001F71E6
		[DataMember]
		public int EntitlementEncodingVersion
		{
			get
			{
				return this.EntitlementEncodingVersionField;
			}
			set
			{
				this.EntitlementEncodingVersionField = value;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x0600366B RID: 13931 RVA: 0x001F8FEF File Offset: 0x001F71EF
		// (set) Token: 0x0600366C RID: 13932 RVA: 0x001F8FF7 File Offset: 0x001F71F7
		[DataMember]
		public Guid EntitlementId
		{
			get
			{
				return this.EntitlementIdField;
			}
			set
			{
				this.EntitlementIdField = value;
			}
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x0600366D RID: 13933 RVA: 0x001F9000 File Offset: 0x001F7200
		// (set) Token: 0x0600366E RID: 13934 RVA: 0x001F9008 File Offset: 0x001F7208
		[DataMember]
		public bool IsDisabled
		{
			get
			{
				return this.IsDisabledField;
			}
			set
			{
				this.IsDisabledField = value;
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x0600366F RID: 13935 RVA: 0x001F9011 File Offset: 0x001F7211
		// (set) Token: 0x06003670 RID: 13936 RVA: 0x001F9019 File Offset: 0x001F7219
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

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06003671 RID: 13937 RVA: 0x001F9022 File Offset: 0x001F7222
		// (set) Token: 0x06003672 RID: 13938 RVA: 0x001F902A File Offset: 0x001F722A
		[DataMember]
		public string UserConsentDescription
		{
			get
			{
				return this.UserConsentDescriptionField;
			}
			set
			{
				this.UserConsentDescriptionField = value;
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06003673 RID: 13939 RVA: 0x001F9033 File Offset: 0x001F7233
		// (set) Token: 0x06003674 RID: 13940 RVA: 0x001F903B File Offset: 0x001F723B
		[DataMember]
		public string UserConsentDisplayName
		{
			get
			{
				return this.UserConsentDisplayNameField;
			}
			set
			{
				this.UserConsentDisplayNameField = value;
			}
		}

		// Token: 0x04002554 RID: 9556
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002555 RID: 9557
		private string ClaimValueField;

		// Token: 0x04002556 RID: 9558
		private string DefinitionField;

		// Token: 0x04002557 RID: 9559
		private string DescriptionField;

		// Token: 0x04002558 RID: 9560
		private int EntitlementEncodingVersionField;

		// Token: 0x04002559 RID: 9561
		private Guid EntitlementIdField;

		// Token: 0x0400255A RID: 9562
		private bool IsDisabledField;

		// Token: 0x0400255B RID: 9563
		private string NameField;

		// Token: 0x0400255C RID: 9564
		private string UserConsentDescriptionField;

		// Token: 0x0400255D RID: 9565
		private string UserConsentDisplayNameField;
	}
}
