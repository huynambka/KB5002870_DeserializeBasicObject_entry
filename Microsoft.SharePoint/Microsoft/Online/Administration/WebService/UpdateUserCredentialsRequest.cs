using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003BD RID: 957
	[DataContract(Name = "UpdateUserCredentialsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UpdateUserCredentialsRequest : Request
	{
		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x001F4636 File Offset: 0x001F2836
		// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x001F463E File Offset: 0x001F283E
		[DataMember]
		public string NetId
		{
			get
			{
				return this.NetIdField;
			}
			set
			{
				this.NetIdField = value;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x001F4647 File Offset: 0x001F2847
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x001F464F File Offset: 0x001F284F
		[DataMember]
		public string[] OrgIdAppPasswordData
		{
			get
			{
				return this.OrgIdAppPasswordDataField;
			}
			set
			{
				this.OrgIdAppPasswordDataField = value;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x001F4658 File Offset: 0x001F2858
		// (set) Token: 0x06002DA6 RID: 11686 RVA: 0x001F4660 File Offset: 0x001F2860
		[DataMember]
		public string[] OrgIdAppPasswordHistoryData
		{
			get
			{
				return this.OrgIdAppPasswordHistoryDataField;
			}
			set
			{
				this.OrgIdAppPasswordHistoryDataField = value;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002DA7 RID: 11687 RVA: 0x001F4669 File Offset: 0x001F2869
		// (set) Token: 0x06002DA8 RID: 11688 RVA: 0x001F4671 File Offset: 0x001F2871
		[DataMember]
		public bool OrgIdForceChangePassword
		{
			get
			{
				return this.OrgIdForceChangePasswordField;
			}
			set
			{
				this.OrgIdForceChangePasswordField = value;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x001F467A File Offset: 0x001F287A
		// (set) Token: 0x06002DAA RID: 11690 RVA: 0x001F4682 File Offset: 0x001F2882
		[DataMember]
		public DateTime OrgIdLastPasswordChangedTimestamp
		{
			get
			{
				return this.OrgIdLastPasswordChangedTimestampField;
			}
			set
			{
				this.OrgIdLastPasswordChangedTimestampField = value;
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002DAB RID: 11691 RVA: 0x001F468B File Offset: 0x001F288B
		// (set) Token: 0x06002DAC RID: 11692 RVA: 0x001F4693 File Offset: 0x001F2893
		[DataMember]
		public string OrgIdPasswordData
		{
			get
			{
				return this.OrgIdPasswordDataField;
			}
			set
			{
				this.OrgIdPasswordDataField = value;
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002DAD RID: 11693 RVA: 0x001F469C File Offset: 0x001F289C
		// (set) Token: 0x06002DAE RID: 11694 RVA: 0x001F46A4 File Offset: 0x001F28A4
		[DataMember]
		public bool? OrgIdPasswordExpiryEnabled
		{
			get
			{
				return this.OrgIdPasswordExpiryEnabledField;
			}
			set
			{
				this.OrgIdPasswordExpiryEnabledField = value;
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002DAF RID: 11695 RVA: 0x001F46AD File Offset: 0x001F28AD
		// (set) Token: 0x06002DB0 RID: 11696 RVA: 0x001F46B5 File Offset: 0x001F28B5
		[DataMember]
		public string[] OrgIdPasswordHistoryData
		{
			get
			{
				return this.OrgIdPasswordHistoryDataField;
			}
			set
			{
				this.OrgIdPasswordHistoryDataField = value;
			}
		}

		// Token: 0x040020EA RID: 8426
		private string NetIdField;

		// Token: 0x040020EB RID: 8427
		private string[] OrgIdAppPasswordDataField;

		// Token: 0x040020EC RID: 8428
		private string[] OrgIdAppPasswordHistoryDataField;

		// Token: 0x040020ED RID: 8429
		private bool OrgIdForceChangePasswordField;

		// Token: 0x040020EE RID: 8430
		private DateTime OrgIdLastPasswordChangedTimestampField;

		// Token: 0x040020EF RID: 8431
		private string OrgIdPasswordDataField;

		// Token: 0x040020F0 RID: 8432
		private bool? OrgIdPasswordExpiryEnabledField;

		// Token: 0x040020F1 RID: 8433
		private string[] OrgIdPasswordHistoryDataField;
	}
}
