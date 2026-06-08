using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000391 RID: 913
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("Delegations")]
	internal class Delegation : INotifyPropertyChanged
	{
		// Token: 0x06002B64 RID: 11108 RVA: 0x001EE814 File Offset: 0x001ECA14
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static Delegation CreateDelegation(long ID, long actorId, long scopeId, bool systemReserved)
		{
			return new Delegation
			{
				Id = ID,
				ActorId = actorId,
				ScopeId = scopeId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x001EE844 File Offset: 0x001ECA44
		// (set) Token: 0x06002B66 RID: 11110 RVA: 0x001EE84C File Offset: 0x001ECA4C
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

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x001EE860 File Offset: 0x001ECA60
		// (set) Token: 0x06002B68 RID: 11112 RVA: 0x001EE868 File Offset: 0x001ECA68
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long ActorId
		{
			get
			{
				return this._ActorId;
			}
			set
			{
				this._ActorId = value;
				this.OnPropertyChanged("ActorId");
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06002B69 RID: 11113 RVA: 0x001EE87C File Offset: 0x001ECA7C
		// (set) Token: 0x06002B6A RID: 11114 RVA: 0x001EE884 File Offset: 0x001ECA84
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long ScopeId
		{
			get
			{
				return this._ScopeId;
			}
			set
			{
				this._ScopeId = value;
				this.OnPropertyChanged("ScopeId");
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002B6B RID: 11115 RVA: 0x001EE898 File Offset: 0x001ECA98
		// (set) Token: 0x06002B6C RID: 11116 RVA: 0x001EE8A0 File Offset: 0x001ECAA0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string IdentityProvider
		{
			get
			{
				return this._IdentityProvider;
			}
			set
			{
				this._IdentityProvider = value;
				this.OnPropertyChanged("IdentityProvider");
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x001EE8B4 File Offset: 0x001ECAB4
		// (set) Token: 0x06002B6E RID: 11118 RVA: 0x001EE8BC File Offset: 0x001ECABC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string NameIdentifier
		{
			get
			{
				return this._NameIdentifier;
			}
			set
			{
				this._NameIdentifier = value;
				this.OnPropertyChanged("NameIdentifier");
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x001EE8D0 File Offset: 0x001ECAD0
		// (set) Token: 0x06002B70 RID: 11120 RVA: 0x001EE8D8 File Offset: 0x001ECAD8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Permissions
		{
			get
			{
				return this._Permissions;
			}
			set
			{
				this._Permissions = value;
				this.OnPropertyChanged("Permissions");
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x001EE8EC File Offset: 0x001ECAEC
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x001EE8F4 File Offset: 0x001ECAF4
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string AuthorizationCode
		{
			get
			{
				return this._AuthorizationCode;
			}
			set
			{
				this._AuthorizationCode = value;
				this.OnPropertyChanged("AuthorizationCode");
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x001EE908 File Offset: 0x001ECB08
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x001EE910 File Offset: 0x001ECB10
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

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x001EE924 File Offset: 0x001ECB24
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x001EE940 File Offset: 0x001ECB40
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

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x001EE954 File Offset: 0x001ECB54
		// (set) Token: 0x06002B78 RID: 11128 RVA: 0x001EE95C File Offset: 0x001ECB5C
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

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06002B79 RID: 11129 RVA: 0x001EE970 File Offset: 0x001ECB70
		// (remove) Token: 0x06002B7A RID: 11130 RVA: 0x001EE9A8 File Offset: 0x001ECBA8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B7B RID: 11131 RVA: 0x001EE9DD File Offset: 0x001ECBDD
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002006 RID: 8198
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002007 RID: 8199
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _ActorId;

		// Token: 0x04002008 RID: 8200
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _ScopeId;

		// Token: 0x04002009 RID: 8201
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _IdentityProvider;

		// Token: 0x0400200A RID: 8202
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _NameIdentifier;

		// Token: 0x0400200B RID: 8203
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Permissions;

		// Token: 0x0400200C RID: 8204
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _AuthorizationCode;

		// Token: 0x0400200D RID: 8205
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x0400200E RID: 8206
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x0400200F RID: 8207
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Principal _Principal;
	}
}
