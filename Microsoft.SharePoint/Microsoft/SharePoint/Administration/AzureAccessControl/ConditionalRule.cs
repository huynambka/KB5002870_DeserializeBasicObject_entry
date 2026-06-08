using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200039B RID: 923
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("ConditionalRules")]
	internal class ConditionalRule : INotifyPropertyChanged
	{
		// Token: 0x06002C62 RID: 11362 RVA: 0x001EFC84 File Offset: 0x001EDE84
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static ConditionalRule CreateConditionalRule(long ID, long ruleGroupId, long issuerId, long conditionIssuerId, bool systemReserved)
		{
			return new ConditionalRule
			{
				Id = ID,
				RuleGroupId = ruleGroupId,
				IssuerId = issuerId,
				ConditionIssuerId = conditionIssuerId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x001EFCBC File Offset: 0x001EDEBC
		// (set) Token: 0x06002C64 RID: 11364 RVA: 0x001EFCC4 File Offset: 0x001EDEC4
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

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x001EFCD8 File Offset: 0x001EDED8
		// (set) Token: 0x06002C66 RID: 11366 RVA: 0x001EFCE0 File Offset: 0x001EDEE0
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

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06002C67 RID: 11367 RVA: 0x001EFCF4 File Offset: 0x001EDEF4
		// (set) Token: 0x06002C68 RID: 11368 RVA: 0x001EFCFC File Offset: 0x001EDEFC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long IssuerId
		{
			get
			{
				return this._IssuerId;
			}
			set
			{
				this._IssuerId = value;
				this.OnPropertyChanged("IssuerId");
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x001EFD10 File Offset: 0x001EDF10
		// (set) Token: 0x06002C6A RID: 11370 RVA: 0x001EFD18 File Offset: 0x001EDF18
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Description
		{
			get
			{
				return this._Description;
			}
			set
			{
				this._Description = value;
				this.OnPropertyChanged("Description");
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06002C6B RID: 11371 RVA: 0x001EFD2C File Offset: 0x001EDF2C
		// (set) Token: 0x06002C6C RID: 11372 RVA: 0x001EFD34 File Offset: 0x001EDF34
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string InputClaimType
		{
			get
			{
				return this._InputClaimType;
			}
			set
			{
				this._InputClaimType = value;
				this.OnPropertyChanged("InputClaimType");
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06002C6D RID: 11373 RVA: 0x001EFD48 File Offset: 0x001EDF48
		// (set) Token: 0x06002C6E RID: 11374 RVA: 0x001EFD50 File Offset: 0x001EDF50
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string InputClaimValue
		{
			get
			{
				return this._InputClaimValue;
			}
			set
			{
				this._InputClaimValue = value;
				this.OnPropertyChanged("InputClaimValue");
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x001EFD64 File Offset: 0x001EDF64
		// (set) Token: 0x06002C70 RID: 11376 RVA: 0x001EFD6C File Offset: 0x001EDF6C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long ConditionIssuerId
		{
			get
			{
				return this._ConditionIssuerId;
			}
			set
			{
				this._ConditionIssuerId = value;
				this.OnPropertyChanged("ConditionIssuerId");
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x001EFD80 File Offset: 0x001EDF80
		// (set) Token: 0x06002C72 RID: 11378 RVA: 0x001EFD88 File Offset: 0x001EDF88
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string ConditionClaimType
		{
			get
			{
				return this._ConditionClaimType;
			}
			set
			{
				this._ConditionClaimType = value;
				this.OnPropertyChanged("ConditionClaimType");
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06002C73 RID: 11379 RVA: 0x001EFD9C File Offset: 0x001EDF9C
		// (set) Token: 0x06002C74 RID: 11380 RVA: 0x001EFDA4 File Offset: 0x001EDFA4
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string ConditionClaimValue
		{
			get
			{
				return this._ConditionClaimValue;
			}
			set
			{
				this._ConditionClaimValue = value;
				this.OnPropertyChanged("ConditionClaimValue");
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x001EFDB8 File Offset: 0x001EDFB8
		// (set) Token: 0x06002C76 RID: 11382 RVA: 0x001EFDC0 File Offset: 0x001EDFC0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string OutputClaimType
		{
			get
			{
				return this._OutputClaimType;
			}
			set
			{
				this._OutputClaimType = value;
				this.OnPropertyChanged("OutputClaimType");
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x001EFDD4 File Offset: 0x001EDFD4
		// (set) Token: 0x06002C78 RID: 11384 RVA: 0x001EFDDC File Offset: 0x001EDFDC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string OutputClaimValue
		{
			get
			{
				return this._OutputClaimValue;
			}
			set
			{
				this._OutputClaimValue = value;
				this.OnPropertyChanged("OutputClaimValue");
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06002C79 RID: 11385 RVA: 0x001EFDF0 File Offset: 0x001EDFF0
		// (set) Token: 0x06002C7A RID: 11386 RVA: 0x001EFDF8 File Offset: 0x001EDFF8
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

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x001EFE0C File Offset: 0x001EE00C
		// (set) Token: 0x06002C7C RID: 11388 RVA: 0x001EFE28 File Offset: 0x001EE028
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

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06002C7D RID: 11389 RVA: 0x001EFE3C File Offset: 0x001EE03C
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x001EFE44 File Offset: 0x001EE044
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public Issuer Issuer
		{
			get
			{
				return this._Issuer;
			}
			set
			{
				this._Issuer = value;
				this.OnPropertyChanged("Issuer");
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x001EFE58 File Offset: 0x001EE058
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x001EFE60 File Offset: 0x001EE060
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

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06002C81 RID: 11393 RVA: 0x001EFE74 File Offset: 0x001EE074
		// (remove) Token: 0x06002C82 RID: 11394 RVA: 0x001EFEAC File Offset: 0x001EE0AC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002C83 RID: 11395 RVA: 0x001EFEE1 File Offset: 0x001EE0E1
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002076 RID: 8310
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002077 RID: 8311
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _RuleGroupId;

		// Token: 0x04002078 RID: 8312
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IssuerId;

		// Token: 0x04002079 RID: 8313
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Description;

		// Token: 0x0400207A RID: 8314
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _InputClaimType;

		// Token: 0x0400207B RID: 8315
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _InputClaimValue;

		// Token: 0x0400207C RID: 8316
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _ConditionIssuerId;

		// Token: 0x0400207D RID: 8317
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _ConditionClaimType;

		// Token: 0x0400207E RID: 8318
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _ConditionClaimValue;

		// Token: 0x0400207F RID: 8319
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _OutputClaimType;

		// Token: 0x04002080 RID: 8320
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _OutputClaimValue;

		// Token: 0x04002081 RID: 8321
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002082 RID: 8322
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002083 RID: 8323
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Issuer _Issuer;

		// Token: 0x04002084 RID: 8324
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private RuleGroup _RuleGroup;
	}
}
