using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000393 RID: 915
	[global::System.Data.Services.Common.EntitySet("PrincipalIdentityProviders")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class PrincipalIdentityProvider : INotifyPropertyChanged
	{
		// Token: 0x06002B90 RID: 11152 RVA: 0x001EEB9C File Offset: 0x001ECD9C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static PrincipalIdentityProvider CreatePrincipalIdentityProvider(long ID, long identityProviderId, long principalId, bool systemReserved)
		{
			return new PrincipalIdentityProvider
			{
				Id = ID,
				IdentityProviderId = identityProviderId,
				PrincipalId = principalId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x001EEBCC File Offset: 0x001ECDCC
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x001EEBD4 File Offset: 0x001ECDD4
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

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x001EEBE8 File Offset: 0x001ECDE8
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x001EEBF0 File Offset: 0x001ECDF0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long IdentityProviderId
		{
			get
			{
				return this._IdentityProviderId;
			}
			set
			{
				this._IdentityProviderId = value;
				this.OnPropertyChanged("IdentityProviderId");
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x001EEC04 File Offset: 0x001ECE04
		// (set) Token: 0x06002B96 RID: 11158 RVA: 0x001EEC0C File Offset: 0x001ECE0C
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

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x001EEC20 File Offset: 0x001ECE20
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x001EEC28 File Offset: 0x001ECE28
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

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06002B99 RID: 11161 RVA: 0x001EEC3C File Offset: 0x001ECE3C
		// (set) Token: 0x06002B9A RID: 11162 RVA: 0x001EEC58 File Offset: 0x001ECE58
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

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x001EEC6C File Offset: 0x001ECE6C
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x001EEC74 File Offset: 0x001ECE74
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public IdentityProvider IdentityProvider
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

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x001EEC88 File Offset: 0x001ECE88
		// (set) Token: 0x06002B9E RID: 11166 RVA: 0x001EEC90 File Offset: 0x001ECE90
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

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06002B9F RID: 11167 RVA: 0x001EECA4 File Offset: 0x001ECEA4
		// (remove) Token: 0x06002BA0 RID: 11168 RVA: 0x001EECDC File Offset: 0x001ECEDC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002BA1 RID: 11169 RVA: 0x001EED11 File Offset: 0x001ECF11
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002019 RID: 8217
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x0400201A RID: 8218
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IdentityProviderId;

		// Token: 0x0400201B RID: 8219
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _PrincipalId;

		// Token: 0x0400201C RID: 8220
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x0400201D RID: 8221
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x0400201E RID: 8222
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private IdentityProvider _IdentityProvider;

		// Token: 0x0400201F RID: 8223
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Principal _Principal;
	}
}
