using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000395 RID: 917
	[global::System.Data.Services.Common.EntitySet("Principals")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class Principal : INotifyPropertyChanged
	{
		// Token: 0x06002BC2 RID: 11202 RVA: 0x001EEFB4 File Offset: 0x001ED1B4
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static Principal CreatePrincipal(long ID, int principalType, bool asymmetricTokenEncryptionRequired, bool systemReserved)
		{
			return new Principal
			{
				Id = ID,
				PrincipalType = principalType,
				AsymmetricTokenEncryptionRequired = asymmetricTokenEncryptionRequired,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x001EEFE4 File Offset: 0x001ED1E4
		// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x001EEFEC File Offset: 0x001ED1EC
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

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x001EF000 File Offset: 0x001ED200
		// (set) Token: 0x06002BC6 RID: 11206 RVA: 0x001EF008 File Offset: 0x001ED208
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public int PrincipalType
		{
			get
			{
				return this._PrincipalType;
			}
			set
			{
				this._PrincipalType = value;
				this.OnPropertyChanged("PrincipalType");
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x001EF01C File Offset: 0x001ED21C
		// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x001EF024 File Offset: 0x001ED224
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Name
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
				this.OnPropertyChanged("Name");
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x001EF038 File Offset: 0x001ED238
		// (set) Token: 0x06002BCA RID: 11210 RVA: 0x001EF040 File Offset: 0x001ED240
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string DisplayName
		{
			get
			{
				return this._DisplayName;
			}
			set
			{
				this._DisplayName = value;
				this.OnPropertyChanged("DisplayName");
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x001EF054 File Offset: 0x001ED254
		// (set) Token: 0x06002BCC RID: 11212 RVA: 0x001EF05C File Offset: 0x001ED25C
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

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x001EF070 File Offset: 0x001ED270
		// (set) Token: 0x06002BCE RID: 11214 RVA: 0x001EF078 File Offset: 0x001ED278
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string TokenType
		{
			get
			{
				return this._TokenType;
			}
			set
			{
				this._TokenType = value;
				this.OnPropertyChanged("TokenType");
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x001EF08C File Offset: 0x001ED28C
		// (set) Token: 0x06002BD0 RID: 11216 RVA: 0x001EF094 File Offset: 0x001ED294
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public int? TokenLifetime
		{
			get
			{
				return this._TokenLifetime;
			}
			set
			{
				this._TokenLifetime = value;
				this.OnPropertyChanged("TokenLifetime");
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x001EF0A8 File Offset: 0x001ED2A8
		// (set) Token: 0x06002BD2 RID: 11218 RVA: 0x001EF0B0 File Offset: 0x001ED2B0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public bool AsymmetricTokenEncryptionRequired
		{
			get
			{
				return this._AsymmetricTokenEncryptionRequired;
			}
			set
			{
				this._AsymmetricTokenEncryptionRequired = value;
				this.OnPropertyChanged("AsymmetricTokenEncryptionRequired");
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x001EF0C4 File Offset: 0x001ED2C4
		// (set) Token: 0x06002BD4 RID: 11220 RVA: 0x001EF0CC File Offset: 0x001ED2CC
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

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x001EF0E0 File Offset: 0x001ED2E0
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x001EF0FC File Offset: 0x001ED2FC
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

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x001EF110 File Offset: 0x001ED310
		// (set) Token: 0x06002BD8 RID: 11224 RVA: 0x001EF118 File Offset: 0x001ED318
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<Delegation> Delegations
		{
			get
			{
				return this._Delegations;
			}
			set
			{
				this._Delegations = value;
				this.OnPropertyChanged("Delegations");
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x001EF12C File Offset: 0x001ED32C
		// (set) Token: 0x06002BDA RID: 11226 RVA: 0x001EF134 File Offset: 0x001ED334
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<PrincipalAddress> PrincipalAddresses
		{
			get
			{
				return this._PrincipalAddresses;
			}
			set
			{
				this._PrincipalAddresses = value;
				this.OnPropertyChanged("PrincipalAddresses");
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06002BDB RID: 11227 RVA: 0x001EF148 File Offset: 0x001ED348
		// (set) Token: 0x06002BDC RID: 11228 RVA: 0x001EF150 File Offset: 0x001ED350
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<PrincipalIdentityProvider> PrincipalIdentityProviders
		{
			get
			{
				return this._PrincipalIdentityProviders;
			}
			set
			{
				this._PrincipalIdentityProviders = value;
				this.OnPropertyChanged("PrincipalIdentityProviders");
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x001EF164 File Offset: 0x001ED364
		// (set) Token: 0x06002BDE RID: 11230 RVA: 0x001EF16C File Offset: 0x001ED36C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<PrincipalKey> PrincipalKeys
		{
			get
			{
				return this._PrincipalKeys;
			}
			set
			{
				this._PrincipalKeys = value;
				this.OnPropertyChanged("PrincipalKeys");
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x001EF180 File Offset: 0x001ED380
		// (set) Token: 0x06002BE0 RID: 11232 RVA: 0x001EF188 File Offset: 0x001ED388
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<PrincipalRuleGroup> PrincipalRuleGroups
		{
			get
			{
				return this._PrincipalRuleGroups;
			}
			set
			{
				this._PrincipalRuleGroups = value;
				this.OnPropertyChanged("PrincipalRuleGroups");
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06002BE1 RID: 11233 RVA: 0x001EF19C File Offset: 0x001ED39C
		// (remove) Token: 0x06002BE2 RID: 11234 RVA: 0x001EF1D4 File Offset: 0x001ED3D4
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002BE3 RID: 11235 RVA: 0x001EF209 File Offset: 0x001ED409
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x0400202F RID: 8239
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002030 RID: 8240
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private int _PrincipalType;

		// Token: 0x04002031 RID: 8241
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Name;

		// Token: 0x04002032 RID: 8242
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _DisplayName;

		// Token: 0x04002033 RID: 8243
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Description;

		// Token: 0x04002034 RID: 8244
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _TokenType;

		// Token: 0x04002035 RID: 8245
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private int? _TokenLifetime;

		// Token: 0x04002036 RID: 8246
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _AsymmetricTokenEncryptionRequired;

		// Token: 0x04002037 RID: 8247
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002038 RID: 8248
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002039 RID: 8249
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<Delegation> _Delegations = new global::System.Data.Services.Client.DataServiceCollection<Delegation>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x0400203A RID: 8250
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<PrincipalAddress> _PrincipalAddresses = new global::System.Data.Services.Client.DataServiceCollection<PrincipalAddress>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x0400203B RID: 8251
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<PrincipalIdentityProvider> _PrincipalIdentityProviders = new global::System.Data.Services.Client.DataServiceCollection<PrincipalIdentityProvider>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x0400203C RID: 8252
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<PrincipalKey> _PrincipalKeys = new global::System.Data.Services.Client.DataServiceCollection<PrincipalKey>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x0400203D RID: 8253
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<PrincipalRuleGroup> _PrincipalRuleGroups = new global::System.Data.Services.Client.DataServiceCollection<PrincipalRuleGroup>(null, global::System.Data.Services.Client.TrackingMode.None);
	}
}
