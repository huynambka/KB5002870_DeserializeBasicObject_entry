using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000609 RID: 1545
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "EmailVerifiedDomainInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class EmailVerifiedDomainInformation : IExtensibleDataObject
	{
		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x060038DC RID: 14556 RVA: 0x001FA497 File Offset: 0x001F8697
		// (set) Token: 0x060038DD RID: 14557 RVA: 0x001FA49F File Offset: 0x001F869F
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

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x060038DE RID: 14558 RVA: 0x001FA4A8 File Offset: 0x001F86A8
		// (set) Token: 0x060038DF RID: 14559 RVA: 0x001FA4B0 File Offset: 0x001F86B0
		[DataMember]
		public bool MoreUsers
		{
			get
			{
				return this.MoreUsersField;
			}
			set
			{
				this.MoreUsersField = value;
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x060038E0 RID: 14560 RVA: 0x001FA4B9 File Offset: 0x001F86B9
		// (set) Token: 0x060038E1 RID: 14561 RVA: 0x001FA4C1 File Offset: 0x001F86C1
		[DataMember]
		public int UserCount
		{
			get
			{
				return this.UserCountField;
			}
			set
			{
				this.UserCountField = value;
			}
		}

		// Token: 0x040026AE RID: 9902
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026AF RID: 9903
		private bool MoreUsersField;

		// Token: 0x040026B0 RID: 9904
		private int UserCountField;
	}
}
