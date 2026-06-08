using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200038C RID: 908
	[global::System.Data.Services.Common.EntitySet("IdentityProviders")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class IdentityProvider : INotifyPropertyChanged
	{
		// Token: 0x06002AEF RID: 10991 RVA: 0x001EDE78 File Offset: 0x001EC078
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static IdentityProvider CreateIdentityProvider(long ID, long issuerId, bool systemReserved)
		{
			return new IdentityProvider
			{
				Id = ID,
				IssuerId = issuerId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x001EDEA1 File Offset: 0x001EC0A1
		// (set) Token: 0x06002AF1 RID: 10993 RVA: 0x001EDEA9 File Offset: 0x001EC0A9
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

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x001EDEBD File Offset: 0x001EC0BD
		// (set) Token: 0x06002AF3 RID: 10995 RVA: 0x001EDEC5 File Offset: 0x001EC0C5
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

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x001EDED9 File Offset: 0x001EC0D9
		// (set) Token: 0x06002AF5 RID: 10997 RVA: 0x001EDEE1 File Offset: 0x001EC0E1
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

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x001EDEF5 File Offset: 0x001EC0F5
		// (set) Token: 0x06002AF7 RID: 10999 RVA: 0x001EDEFD File Offset: 0x001EC0FD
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

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x001EDF11 File Offset: 0x001EC111
		// (set) Token: 0x06002AF9 RID: 11001 RVA: 0x001EDF19 File Offset: 0x001EC119
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string WebSSOProtocolType
		{
			get
			{
				return this._WebSSOProtocolType;
			}
			set
			{
				this._WebSSOProtocolType = value;
				this.OnPropertyChanged("WebSSOProtocolType");
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x001EDF2D File Offset: 0x001EC12D
		// (set) Token: 0x06002AFB RID: 11003 RVA: 0x001EDF35 File Offset: 0x001EC135
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Realm
		{
			get
			{
				return this._Realm;
			}
			set
			{
				this._Realm = value;
				this.OnPropertyChanged("Realm");
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x001EDF49 File Offset: 0x001EC149
		// (set) Token: 0x06002AFD RID: 11005 RVA: 0x001EDF51 File Offset: 0x001EC151
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string LoginLinkName
		{
			get
			{
				return this._LoginLinkName;
			}
			set
			{
				this._LoginLinkName = value;
				this.OnPropertyChanged("LoginLinkName");
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x001EDF65 File Offset: 0x001EC165
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x001EDF6D File Offset: 0x001EC16D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string LoginParameters
		{
			get
			{
				return this._LoginParameters;
			}
			set
			{
				this._LoginParameters = value;
				this.OnPropertyChanged("LoginParameters");
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x001EDF81 File Offset: 0x001EC181
		// (set) Token: 0x06002B01 RID: 11009 RVA: 0x001EDF89 File Offset: 0x001EC189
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

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002B02 RID: 11010 RVA: 0x001EDF9D File Offset: 0x001EC19D
		// (set) Token: 0x06002B03 RID: 11011 RVA: 0x001EDFB9 File Offset: 0x001EC1B9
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

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x001EDFCD File Offset: 0x001EC1CD
		// (set) Token: 0x06002B05 RID: 11013 RVA: 0x001EDFD5 File Offset: 0x001EC1D5
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<IdentityProviderAddress> IdentityProviderAddresses
		{
			get
			{
				return this._IdentityProviderAddresses;
			}
			set
			{
				this._IdentityProviderAddresses = value;
				this.OnPropertyChanged("IdentityProviderAddresses");
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x001EDFE9 File Offset: 0x001EC1E9
		// (set) Token: 0x06002B07 RID: 11015 RVA: 0x001EDFF1 File Offset: 0x001EC1F1
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<IdentityProviderClaimType> IdentityProviderClaimTypes
		{
			get
			{
				return this._IdentityProviderClaimTypes;
			}
			set
			{
				this._IdentityProviderClaimTypes = value;
				this.OnPropertyChanged("IdentityProviderClaimTypes");
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06002B08 RID: 11016 RVA: 0x001EE005 File Offset: 0x001EC205
		// (set) Token: 0x06002B09 RID: 11017 RVA: 0x001EE00D File Offset: 0x001EC20D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<IdentityProviderKey> IdentityProviderKeys
		{
			get
			{
				return this._IdentityProviderKeys;
			}
			set
			{
				this._IdentityProviderKeys = value;
				this.OnPropertyChanged("IdentityProviderKeys");
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x001EE021 File Offset: 0x001EC221
		// (set) Token: 0x06002B0B RID: 11019 RVA: 0x001EE029 File Offset: 0x001EC229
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

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06002B0C RID: 11020 RVA: 0x001EE03D File Offset: 0x001EC23D
		// (set) Token: 0x06002B0D RID: 11021 RVA: 0x001EE045 File Offset: 0x001EC245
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

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06002B0E RID: 11022 RVA: 0x001EE05C File Offset: 0x001EC25C
		// (remove) Token: 0x06002B0F RID: 11023 RVA: 0x001EE094 File Offset: 0x001EC294
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B10 RID: 11024 RVA: 0x001EE0C9 File Offset: 0x001EC2C9
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04001FD3 RID: 8147
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04001FD4 RID: 8148
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IssuerId;

		// Token: 0x04001FD5 RID: 8149
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _DisplayName;

		// Token: 0x04001FD6 RID: 8150
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Description;

		// Token: 0x04001FD7 RID: 8151
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _WebSSOProtocolType;

		// Token: 0x04001FD8 RID: 8152
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Realm;

		// Token: 0x04001FD9 RID: 8153
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _LoginLinkName;

		// Token: 0x04001FDA RID: 8154
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _LoginParameters;

		// Token: 0x04001FDB RID: 8155
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04001FDC RID: 8156
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04001FDD RID: 8157
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<IdentityProviderAddress> _IdentityProviderAddresses = new global::System.Data.Services.Client.DataServiceCollection<IdentityProviderAddress>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04001FDE RID: 8158
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<IdentityProviderClaimType> _IdentityProviderClaimTypes = new global::System.Data.Services.Client.DataServiceCollection<IdentityProviderClaimType>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04001FDF RID: 8159
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<IdentityProviderKey> _IdentityProviderKeys = new global::System.Data.Services.Client.DataServiceCollection<IdentityProviderKey>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04001FE0 RID: 8160
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Issuer _Issuer;

		// Token: 0x04001FE1 RID: 8161
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<PrincipalIdentityProvider> _PrincipalIdentityProviders = new global::System.Data.Services.Client.DataServiceCollection<PrincipalIdentityProvider>(null, global::System.Data.Services.Client.TrackingMode.None);
	}
}
