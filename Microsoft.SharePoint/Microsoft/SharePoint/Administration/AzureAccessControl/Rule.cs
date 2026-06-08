using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000399 RID: 921
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("Rules")]
	internal class Rule : INotifyPropertyChanged
	{
		// Token: 0x06002C22 RID: 11298 RVA: 0x001EF7D8 File Offset: 0x001ED9D8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static Rule CreateRule(long ID, long ruleGroupId, long issuerId, bool systemReserved)
		{
			return new Rule
			{
				Id = ID,
				RuleGroupId = ruleGroupId,
				IssuerId = issuerId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06002C23 RID: 11299 RVA: 0x001EF808 File Offset: 0x001EDA08
		// (set) Token: 0x06002C24 RID: 11300 RVA: 0x001EF810 File Offset: 0x001EDA10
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

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06002C25 RID: 11301 RVA: 0x001EF824 File Offset: 0x001EDA24
		// (set) Token: 0x06002C26 RID: 11302 RVA: 0x001EF82C File Offset: 0x001EDA2C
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

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06002C27 RID: 11303 RVA: 0x001EF840 File Offset: 0x001EDA40
		// (set) Token: 0x06002C28 RID: 11304 RVA: 0x001EF848 File Offset: 0x001EDA48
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

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x001EF85C File Offset: 0x001EDA5C
		// (set) Token: 0x06002C2A RID: 11306 RVA: 0x001EF864 File Offset: 0x001EDA64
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

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x001EF878 File Offset: 0x001EDA78
		// (set) Token: 0x06002C2C RID: 11308 RVA: 0x001EF880 File Offset: 0x001EDA80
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

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x001EF894 File Offset: 0x001EDA94
		// (set) Token: 0x06002C2E RID: 11310 RVA: 0x001EF89C File Offset: 0x001EDA9C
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

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x001EF8B0 File Offset: 0x001EDAB0
		// (set) Token: 0x06002C30 RID: 11312 RVA: 0x001EF8B8 File Offset: 0x001EDAB8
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

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06002C31 RID: 11313 RVA: 0x001EF8CC File Offset: 0x001EDACC
		// (set) Token: 0x06002C32 RID: 11314 RVA: 0x001EF8D4 File Offset: 0x001EDAD4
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

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x001EF8E8 File Offset: 0x001EDAE8
		// (set) Token: 0x06002C34 RID: 11316 RVA: 0x001EF8F0 File Offset: 0x001EDAF0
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

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x001EF904 File Offset: 0x001EDB04
		// (set) Token: 0x06002C36 RID: 11318 RVA: 0x001EF920 File Offset: 0x001EDB20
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

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06002C37 RID: 11319 RVA: 0x001EF934 File Offset: 0x001EDB34
		// (set) Token: 0x06002C38 RID: 11320 RVA: 0x001EF93C File Offset: 0x001EDB3C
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

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x001EF950 File Offset: 0x001EDB50
		// (set) Token: 0x06002C3A RID: 11322 RVA: 0x001EF958 File Offset: 0x001EDB58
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

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06002C3B RID: 11323 RVA: 0x001EF96C File Offset: 0x001EDB6C
		// (remove) Token: 0x06002C3C RID: 11324 RVA: 0x001EF9A4 File Offset: 0x001EDBA4
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002C3D RID: 11325 RVA: 0x001EF9D9 File Offset: 0x001EDBD9
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002059 RID: 8281
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x0400205A RID: 8282
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _RuleGroupId;

		// Token: 0x0400205B RID: 8283
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IssuerId;

		// Token: 0x0400205C RID: 8284
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Description;

		// Token: 0x0400205D RID: 8285
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _InputClaimType;

		// Token: 0x0400205E RID: 8286
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _InputClaimValue;

		// Token: 0x0400205F RID: 8287
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _OutputClaimType;

		// Token: 0x04002060 RID: 8288
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _OutputClaimValue;

		// Token: 0x04002061 RID: 8289
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002062 RID: 8290
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002063 RID: 8291
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Issuer _Issuer;

		// Token: 0x04002064 RID: 8292
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private RuleGroup _RuleGroup;
	}
}
