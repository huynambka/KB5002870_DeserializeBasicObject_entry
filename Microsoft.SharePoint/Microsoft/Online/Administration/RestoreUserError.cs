using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000616 RID: 1558
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RestoreUserError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class RestoreUserError : IExtensibleDataObject
	{
		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06003920 RID: 14624 RVA: 0x001FA6D4 File Offset: 0x001F88D4
		// (set) Token: 0x06003921 RID: 14625 RVA: 0x001FA6DC File Offset: 0x001F88DC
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

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x001FA6E5 File Offset: 0x001F88E5
		// (set) Token: 0x06003923 RID: 14627 RVA: 0x001FA6ED File Offset: 0x001F88ED
		[DataMember]
		public Guid? ConflictingObjectId
		{
			get
			{
				return this.ConflictingObjectIdField;
			}
			set
			{
				this.ConflictingObjectIdField = value;
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06003924 RID: 14628 RVA: 0x001FA6F6 File Offset: 0x001F88F6
		// (set) Token: 0x06003925 RID: 14629 RVA: 0x001FA6FE File Offset: 0x001F88FE
		[DataMember]
		public string CurrentValue
		{
			get
			{
				return this.CurrentValueField;
			}
			set
			{
				this.CurrentValueField = value;
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06003926 RID: 14630 RVA: 0x001FA707 File Offset: 0x001F8907
		// (set) Token: 0x06003927 RID: 14631 RVA: 0x001FA70F File Offset: 0x001F890F
		[DataMember]
		public string ErrorId
		{
			get
			{
				return this.ErrorIdField;
			}
			set
			{
				this.ErrorIdField = value;
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06003928 RID: 14632 RVA: 0x001FA718 File Offset: 0x001F8918
		// (set) Token: 0x06003929 RID: 14633 RVA: 0x001FA720 File Offset: 0x001F8920
		[DataMember]
		public string ErrorType
		{
			get
			{
				return this.ErrorTypeField;
			}
			set
			{
				this.ErrorTypeField = value;
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x0600392A RID: 14634 RVA: 0x001FA729 File Offset: 0x001F8929
		// (set) Token: 0x0600392B RID: 14635 RVA: 0x001FA731 File Offset: 0x001F8931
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

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x0600392C RID: 14636 RVA: 0x001FA73A File Offset: 0x001F893A
		// (set) Token: 0x0600392D RID: 14637 RVA: 0x001FA742 File Offset: 0x001F8942
		[DataMember]
		public string SuggestedValue
		{
			get
			{
				return this.SuggestedValueField;
			}
			set
			{
				this.SuggestedValueField = value;
			}
		}

		// Token: 0x040026D9 RID: 9945
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026DA RID: 9946
		private Guid? ConflictingObjectIdField;

		// Token: 0x040026DB RID: 9947
		private string CurrentValueField;

		// Token: 0x040026DC RID: 9948
		private string ErrorIdField;

		// Token: 0x040026DD RID: 9949
		private string ErrorTypeField;

		// Token: 0x040026DE RID: 9950
		private string ObjectTypeField;

		// Token: 0x040026DF RID: 9951
		private string SuggestedValueField;
	}
}
