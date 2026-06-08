using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000397 RID: 919
	[global::System.Data.Services.Common.EntitySet("PrincipalRuleGroups")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class PrincipalRuleGroup : INotifyPropertyChanged
	{
		// Token: 0x06002BFA RID: 11258 RVA: 0x001EF45C File Offset: 0x001ED65C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static PrincipalRuleGroup CreatePrincipalRuleGroup(long ID, long principalId, long ruleGroupId, bool systemReserved)
		{
			return new PrincipalRuleGroup
			{
				Id = ID,
				PrincipalId = principalId,
				RuleGroupId = ruleGroupId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x001EF48C File Offset: 0x001ED68C
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x001EF494 File Offset: 0x001ED694
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long Id
		{
			get
			{
				return this._Id;
			}
			set
			{
				this._Id = value;
				this.OnPropertyChanged("Id");
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x001EF4A8 File Offset: 0x001ED6A8
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x001EF4B0 File Offset: 0x001ED6B0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long PrincipalId
		{
			get
			{
				return this._PrincipalId;
			}
			set
			{
				this._PrincipalId = value;
				this.OnPropertyChanged("PrincipalId");
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x001EF4C4 File Offset: 0x001ED6C4
		// (set) Token: 0x06002C00 RID: 11264 RVA: 0x001EF4CC File Offset: 0x001ED6CC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long RuleGroupId
		{
			get
			{
				return this._RuleGroupId;
			}
			set
			{
				this._RuleGroupId = value;
				this.OnPropertyChanged("RuleGroupId");
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x001EF4E0 File Offset: 0x001ED6E0
		// (set) Token: 0x06002C02 RID: 11266 RVA: 0x001EF4E8 File Offset: 0x001ED6E8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public bool SystemReserved
		{
			get
			{
				return this._SystemReserved;
			}
			set
			{
				this._SystemReserved = value;
				this.OnPropertyChanged("SystemReserved");
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x001EF4FC File Offset: 0x001ED6FC
		// (set) Token: 0x06002C04 RID: 11268 RVA: 0x001EF518 File Offset: 0x001ED718
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public byte[] Version
		{
			get
			{
				if (this._Version != null)
				{
					return (byte[])this._Version.Clone();
				}
				return null;
			}
			set
			{
				this._Version = value;
				this.OnPropertyChanged("Version");
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x001EF52C File Offset: 0x001ED72C
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x001EF534 File Offset: 0x001ED734
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public Principal Principal
		{
			get
			{
				return this._Principal;
			}
			set
			{
				this._Principal = value;
				this.OnPropertyChanged("Principal");
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x001EF548 File Offset: 0x001ED748
		// (set) Token: 0x06002C08 RID: 11272 RVA: 0x001EF550 File Offset: 0x001ED750
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public RuleGroup RuleGroup
		{
			get
			{
				return this._RuleGroup;
			}
			set
			{
				this._RuleGroup = value;
				this.OnPropertyChanged("RuleGroup");
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06002C09 RID: 11273 RVA: 0x001EF564 File Offset: 0x001ED764
		// (remove) Token: 0x06002C0A RID: 11274 RVA: 0x001EF59C File Offset: 0x001ED79C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002C0B RID: 11275 RVA: 0x001EF5D1 File Offset: 0x001ED7D1
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002048 RID: 8264
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002049 RID: 8265
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _PrincipalId;

		// Token: 0x0400204A RID: 8266
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _RuleGroupId;

		// Token: 0x0400204B RID: 8267
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x0400204C RID: 8268
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x0400204D RID: 8269
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Principal _Principal;

		// Token: 0x0400204E RID: 8270
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private RuleGroup _RuleGroup;
	}
}
