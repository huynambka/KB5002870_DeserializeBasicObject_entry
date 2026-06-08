using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003735 RID: 14133
	[DataContract(Name = "AccessControlEntryStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AccessControlEntryStruct
	{
		// Token: 0x06020AD4 RID: 133844 RVA: 0x00B593E7 File Offset: 0x00B575E7
		public AccessControlEntryStruct(string principalName, string principalDisplayName, byte[] principalBinaryForm, ulong rights)
		{
			if (principalName == null)
			{
				throw new ArgumentNullException("principalName");
			}
			this.PrincipalName = principalName;
			this.PrincipalDisplayName = principalDisplayName;
			this.PrincipalBinaryForm = principalBinaryForm;
			this.Rights = rights;
		}

		// Token: 0x1700A66C RID: 42604
		// (get) Token: 0x06020AD5 RID: 133845 RVA: 0x00B5941A File Offset: 0x00B5761A
		// (set) Token: 0x06020AD6 RID: 133846 RVA: 0x00B59422 File Offset: 0x00B57622
		public string PrincipalName
		{
			get
			{
				return this.principalName;
			}
			set
			{
				this.principalName = value;
			}
		}

		// Token: 0x1700A66D RID: 42605
		// (get) Token: 0x06020AD7 RID: 133847 RVA: 0x00B5942B File Offset: 0x00B5762B
		// (set) Token: 0x06020AD8 RID: 133848 RVA: 0x00B59433 File Offset: 0x00B57633
		public string PrincipalDisplayName
		{
			get
			{
				return this.principalDisplayName;
			}
			set
			{
				this.principalDisplayName = value;
			}
		}

		// Token: 0x1700A66E RID: 42606
		// (get) Token: 0x06020AD9 RID: 133849 RVA: 0x00B5943C File Offset: 0x00B5763C
		// (set) Token: 0x06020ADA RID: 133850 RVA: 0x00B59444 File Offset: 0x00B57644
		public byte[] PrincipalBinaryForm
		{
			get
			{
				return this.principalBinaryForm;
			}
			set
			{
				this.principalBinaryForm = value;
			}
		}

		// Token: 0x1700A66F RID: 42607
		// (get) Token: 0x06020ADB RID: 133851 RVA: 0x00B5944D File Offset: 0x00B5764D
		// (set) Token: 0x06020ADC RID: 133852 RVA: 0x00B59455 File Offset: 0x00B57655
		public ulong Rights
		{
			get
			{
				return this.rights;
			}
			set
			{
				this.rights = value;
			}
		}

		// Token: 0x0401AA2E RID: 109102
		[DataMember]
		private string principalName;

		// Token: 0x0401AA2F RID: 109103
		[DataMember]
		private string principalDisplayName;

		// Token: 0x0401AA30 RID: 109104
		[DataMember]
		private byte[] principalBinaryForm;

		// Token: 0x0401AA31 RID: 109105
		[DataMember]
		private ulong rights;
	}
}
