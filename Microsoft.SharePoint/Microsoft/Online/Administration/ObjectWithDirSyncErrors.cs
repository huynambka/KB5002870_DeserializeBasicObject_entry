using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F2 RID: 1522
	[DebuggerStepThrough]
	[DataContract(Name = "ObjectWithDirSyncErrors", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ObjectWithDirSyncErrors : IExtensibleDataObject
	{
		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06003785 RID: 14213 RVA: 0x001F993D File Offset: 0x001F7B3D
		// (set) Token: 0x06003786 RID: 14214 RVA: 0x001F9945 File Offset: 0x001F7B45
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

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06003787 RID: 14215 RVA: 0x001F994E File Offset: 0x001F7B4E
		// (set) Token: 0x06003788 RID: 14216 RVA: 0x001F9956 File Offset: 0x001F7B56
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06003789 RID: 14217 RVA: 0x001F995F File Offset: 0x001F7B5F
		// (set) Token: 0x0600378A RID: 14218 RVA: 0x001F9967 File Offset: 0x001F7B67
		[DataMember]
		public string ImmutableId
		{
			get
			{
				return this.ImmutableIdField;
			}
			set
			{
				this.ImmutableIdField = value;
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x0600378B RID: 14219 RVA: 0x001F9970 File Offset: 0x001F7B70
		// (set) Token: 0x0600378C RID: 14220 RVA: 0x001F9978 File Offset: 0x001F7B78
		[DataMember]
		public DateTime? LastDirSyncTime
		{
			get
			{
				return this.LastDirSyncTimeField;
			}
			set
			{
				this.LastDirSyncTimeField = value;
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x0600378D RID: 14221 RVA: 0x001F9981 File Offset: 0x001F7B81
		// (set) Token: 0x0600378E RID: 14222 RVA: 0x001F9989 File Offset: 0x001F7B89
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x0600378F RID: 14223 RVA: 0x001F9992 File Offset: 0x001F7B92
		// (set) Token: 0x06003790 RID: 14224 RVA: 0x001F999A File Offset: 0x001F7B9A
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

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06003791 RID: 14225 RVA: 0x001F99A3 File Offset: 0x001F7BA3
		// (set) Token: 0x06003792 RID: 14226 RVA: 0x001F99AB File Offset: 0x001F7BAB
		[DataMember]
		public DirSyncProvisioningError[] ProvisioningErrors
		{
			get
			{
				return this.ProvisioningErrorsField;
			}
			set
			{
				this.ProvisioningErrorsField = value;
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06003793 RID: 14227 RVA: 0x001F99B4 File Offset: 0x001F7BB4
		// (set) Token: 0x06003794 RID: 14228 RVA: 0x001F99BC File Offset: 0x001F7BBC
		[DataMember]
		public string[] ProxyAddresses
		{
			get
			{
				return this.ProxyAddressesField;
			}
			set
			{
				this.ProxyAddressesField = value;
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06003795 RID: 14229 RVA: 0x001F99C5 File Offset: 0x001F7BC5
		// (set) Token: 0x06003796 RID: 14230 RVA: 0x001F99CD File Offset: 0x001F7BCD
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040025F4 RID: 9716
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025F5 RID: 9717
		private string DisplayNameField;

		// Token: 0x040025F6 RID: 9718
		private string ImmutableIdField;

		// Token: 0x040025F7 RID: 9719
		private DateTime? LastDirSyncTimeField;

		// Token: 0x040025F8 RID: 9720
		private Guid? ObjectIdField;

		// Token: 0x040025F9 RID: 9721
		private string ObjectTypeField;

		// Token: 0x040025FA RID: 9722
		private DirSyncProvisioningError[] ProvisioningErrorsField;

		// Token: 0x040025FB RID: 9723
		private string[] ProxyAddressesField;

		// Token: 0x040025FC RID: 9724
		private string UserPrincipalNameField;
	}
}
