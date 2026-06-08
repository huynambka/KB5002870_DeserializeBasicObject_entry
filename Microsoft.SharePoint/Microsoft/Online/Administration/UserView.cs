using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000583 RID: 1411
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserView", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class UserView : IExtensibleDataObject
	{
		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x060033B8 RID: 13240 RVA: 0x001F7917 File Offset: 0x001F5B17
		// (set) Token: 0x060033B9 RID: 13241 RVA: 0x001F791F File Offset: 0x001F5B1F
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

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x060033BA RID: 13242 RVA: 0x001F7928 File Offset: 0x001F5B28
		// (set) Token: 0x060033BB RID: 13243 RVA: 0x001F7930 File Offset: 0x001F5B30
		[DataMember]
		public UserSearchDefinition Filter
		{
			get
			{
				return this.FilterField;
			}
			set
			{
				this.FilterField = value;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x001F7939 File Offset: 0x001F5B39
		// (set) Token: 0x060033BD RID: 13245 RVA: 0x001F7941 File Offset: 0x001F5B41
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

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x060033BE RID: 13246 RVA: 0x001F794A File Offset: 0x001F5B4A
		// (set) Token: 0x060033BF RID: 13247 RVA: 0x001F7952 File Offset: 0x001F5B52
		[DataMember]
		public string UserViewName
		{
			get
			{
				return this.UserViewNameField;
			}
			set
			{
				this.UserViewNameField = value;
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x001F795B File Offset: 0x001F5B5B
		// (set) Token: 0x060033C1 RID: 13249 RVA: 0x001F7963 File Offset: 0x001F5B63
		[DataMember]
		public UserViewType? ViewType
		{
			get
			{
				return this.ViewTypeField;
			}
			set
			{
				this.ViewTypeField = value;
			}
		}

		// Token: 0x04002330 RID: 9008
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002331 RID: 9009
		private UserSearchDefinition FilterField;

		// Token: 0x04002332 RID: 9010
		private Guid? ObjectIdField;

		// Token: 0x04002333 RID: 9011
		private string UserViewNameField;

		// Token: 0x04002334 RID: 9012
		private UserViewType? ViewTypeField;
	}
}
