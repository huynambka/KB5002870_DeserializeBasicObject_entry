using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200038D RID: 909
	[global::System.Data.Services.Common.EntitySet("IdentityProviderAddresses")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class IdentityProviderAddress : INotifyPropertyChanged
	{
		// Token: 0x06002B12 RID: 11026 RVA: 0x001EE124 File Offset: 0x001EC324
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static IdentityProviderAddress CreateIdentityProviderAddress(long ID, long identityProviderId, bool systemReserved)
		{
			return new IdentityProviderAddress
			{
				Id = ID,
				IdentityProviderId = identityProviderId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06002B13 RID: 11027 RVA: 0x001EE14D File Offset: 0x001EC34D
		// (set) Token: 0x06002B14 RID: 11028 RVA: 0x001EE155 File Offset: 0x001EC355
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

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x001EE169 File Offset: 0x001EC369
		// (set) Token: 0x06002B16 RID: 11030 RVA: 0x001EE171 File Offset: 0x001EC371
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

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002B17 RID: 11031 RVA: 0x001EE185 File Offset: 0x001EC385
		// (set) Token: 0x06002B18 RID: 11032 RVA: 0x001EE18D File Offset: 0x001EC38D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string EndpointType
		{
			get
			{
				return this._EndpointType;
			}
			set
			{
				this._EndpointType = value;
				this.OnPropertyChanged("EndpointType");
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x001EE1A1 File Offset: 0x001EC3A1
		// (set) Token: 0x06002B1A RID: 11034 RVA: 0x001EE1A9 File Offset: 0x001EC3A9
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Address
		{
			get
			{
				return this._Address;
			}
			set
			{
				this._Address = value;
				this.OnPropertyChanged("Address");
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002B1B RID: 11035 RVA: 0x001EE1BD File Offset: 0x001EC3BD
		// (set) Token: 0x06002B1C RID: 11036 RVA: 0x001EE1C5 File Offset: 0x001EC3C5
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

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06002B1D RID: 11037 RVA: 0x001EE1D9 File Offset: 0x001EC3D9
		// (set) Token: 0x06002B1E RID: 11038 RVA: 0x001EE1F5 File Offset: 0x001EC3F5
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

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06002B1F RID: 11039 RVA: 0x001EE209 File Offset: 0x001EC409
		// (set) Token: 0x06002B20 RID: 11040 RVA: 0x001EE211 File Offset: 0x001EC411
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

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06002B21 RID: 11041 RVA: 0x001EE228 File Offset: 0x001EC428
		// (remove) Token: 0x06002B22 RID: 11042 RVA: 0x001EE260 File Offset: 0x001EC460
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B23 RID: 11043 RVA: 0x001EE295 File Offset: 0x001EC495
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04001FE3 RID: 8163
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04001FE4 RID: 8164
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IdentityProviderId;

		// Token: 0x04001FE5 RID: 8165
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _EndpointType;

		// Token: 0x04001FE6 RID: 8166
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Address;

		// Token: 0x04001FE7 RID: 8167
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04001FE8 RID: 8168
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04001FE9 RID: 8169
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private IdentityProvider _IdentityProvider;
	}
}
