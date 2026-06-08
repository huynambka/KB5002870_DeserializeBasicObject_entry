using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200039A RID: 922
	[global::System.Data.Services.Common.EntitySet("Authorizations")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class Authorization : INotifyPropertyChanged
	{
		// Token: 0x06002C3F RID: 11327 RVA: 0x001EFA00 File Offset: 0x001EDC00
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static Authorization CreateAuthorization(long ID, long ruleGroupId, long issuerId, bool systemReserved, bool readOnly)
		{
			return new Authorization
			{
				Id = ID,
				RuleGroupId = ruleGroupId,
				IssuerId = issuerId,
				SystemReserved = systemReserved,
				ReadOnly = readOnly
			};
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06002C40 RID: 11328 RVA: 0x001EFA38 File Offset: 0x001EDC38
		// (set) Token: 0x06002C41 RID: 11329 RVA: 0x001EFA40 File Offset: 0x001EDC40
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

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x001EFA54 File Offset: 0x001EDC54
		// (set) Token: 0x06002C43 RID: 11331 RVA: 0x001EFA5C File Offset: 0x001EDC5C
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

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06002C44 RID: 11332 RVA: 0x001EFA70 File Offset: 0x001EDC70
		// (set) Token: 0x06002C45 RID: 11333 RVA: 0x001EFA78 File Offset: 0x001EDC78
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

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x001EFA8C File Offset: 0x001EDC8C
		// (set) Token: 0x06002C47 RID: 11335 RVA: 0x001EFA94 File Offset: 0x001EDC94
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

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x001EFAA8 File Offset: 0x001EDCA8
		// (set) Token: 0x06002C49 RID: 11337 RVA: 0x001EFAB0 File Offset: 0x001EDCB0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string PrincipalClaimType
		{
			get
			{
				return this._PrincipalClaimType;
			}
			set
			{
				this._PrincipalClaimType = value;
				this.OnPropertyChanged("PrincipalClaimType");
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x001EFAC4 File Offset: 0x001EDCC4
		// (set) Token: 0x06002C4B RID: 11339 RVA: 0x001EFACC File Offset: 0x001EDCCC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string PrincipalClaimValue
		{
			get
			{
				return this._PrincipalClaimValue;
			}
			set
			{
				this._PrincipalClaimValue = value;
				this.OnPropertyChanged("PrincipalClaimValue");
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x001EFAE0 File Offset: 0x001EDCE0
		// (set) Token: 0x06002C4D RID: 11341 RVA: 0x001EFAE8 File Offset: 0x001EDCE8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string ActionClaimType
		{
			get
			{
				return this._ActionClaimType;
			}
			set
			{
				this._ActionClaimType = value;
				this.OnPropertyChanged("ActionClaimType");
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06002C4E RID: 11342 RVA: 0x001EFAFC File Offset: 0x001EDCFC
		// (set) Token: 0x06002C4F RID: 11343 RVA: 0x001EFB04 File Offset: 0x001EDD04
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string ActionClaimValue
		{
			get
			{
				return this._ActionClaimValue;
			}
			set
			{
				this._ActionClaimValue = value;
				this.OnPropertyChanged("ActionClaimValue");
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06002C50 RID: 11344 RVA: 0x001EFB18 File Offset: 0x001EDD18
		// (set) Token: 0x06002C51 RID: 11345 RVA: 0x001EFB20 File Offset: 0x001EDD20
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string ResourceClaimType
		{
			get
			{
				return this._ResourceClaimType;
			}
			set
			{
				this._ResourceClaimType = value;
				this.OnPropertyChanged("ResourceClaimType");
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06002C52 RID: 11346 RVA: 0x001EFB34 File Offset: 0x001EDD34
		// (set) Token: 0x06002C53 RID: 11347 RVA: 0x001EFB3C File Offset: 0x001EDD3C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string ResourceClaimValue
		{
			get
			{
				return this._ResourceClaimValue;
			}
			set
			{
				this._ResourceClaimValue = value;
				this.OnPropertyChanged("ResourceClaimValue");
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06002C54 RID: 11348 RVA: 0x001EFB50 File Offset: 0x001EDD50
		// (set) Token: 0x06002C55 RID: 11349 RVA: 0x001EFB58 File Offset: 0x001EDD58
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

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06002C56 RID: 11350 RVA: 0x001EFB6C File Offset: 0x001EDD6C
		// (set) Token: 0x06002C57 RID: 11351 RVA: 0x001EFB74 File Offset: 0x001EDD74
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public bool ReadOnly
		{
			get
			{
				return this._ReadOnly;
			}
			set
			{
				this._ReadOnly = value;
				this.OnPropertyChanged("ReadOnly");
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06002C58 RID: 11352 RVA: 0x001EFB88 File Offset: 0x001EDD88
		// (set) Token: 0x06002C59 RID: 11353 RVA: 0x001EFBA4 File Offset: 0x001EDDA4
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

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06002C5A RID: 11354 RVA: 0x001EFBB8 File Offset: 0x001EDDB8
		// (set) Token: 0x06002C5B RID: 11355 RVA: 0x001EFBC0 File Offset: 0x001EDDC0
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

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06002C5C RID: 11356 RVA: 0x001EFBD4 File Offset: 0x001EDDD4
		// (set) Token: 0x06002C5D RID: 11357 RVA: 0x001EFBDC File Offset: 0x001EDDDC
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

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06002C5E RID: 11358 RVA: 0x001EFBF0 File Offset: 0x001EDDF0
		// (remove) Token: 0x06002C5F RID: 11359 RVA: 0x001EFC28 File Offset: 0x001EDE28
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002C60 RID: 11360 RVA: 0x001EFC5D File Offset: 0x001EDE5D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002066 RID: 8294
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002067 RID: 8295
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _RuleGroupId;

		// Token: 0x04002068 RID: 8296
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IssuerId;

		// Token: 0x04002069 RID: 8297
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Description;

		// Token: 0x0400206A RID: 8298
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _PrincipalClaimType;

		// Token: 0x0400206B RID: 8299
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _PrincipalClaimValue;

		// Token: 0x0400206C RID: 8300
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _ActionClaimType;

		// Token: 0x0400206D RID: 8301
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _ActionClaimValue;

		// Token: 0x0400206E RID: 8302
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _ResourceClaimType;

		// Token: 0x0400206F RID: 8303
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _ResourceClaimValue;

		// Token: 0x04002070 RID: 8304
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002071 RID: 8305
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _ReadOnly;

		// Token: 0x04002072 RID: 8306
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002073 RID: 8307
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Issuer _Issuer;

		// Token: 0x04002074 RID: 8308
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private RuleGroup _RuleGroup;
	}
}
