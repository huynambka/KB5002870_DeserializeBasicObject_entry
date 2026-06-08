using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000390 RID: 912
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("IdentityProviderClaimTypes")]
	internal class IdentityProviderClaimType : INotifyPropertyChanged
	{
		// Token: 0x06002B51 RID: 11089 RVA: 0x001EE678 File Offset: 0x001EC878
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static IdentityProviderClaimType CreateIdentityProviderClaimType(long ID, long claimTypeId, long identityProviderId, bool systemReserved)
		{
			return new IdentityProviderClaimType
			{
				Id = ID,
				ClaimTypeId = claimTypeId,
				IdentityProviderId = identityProviderId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x001EE6A8 File Offset: 0x001EC8A8
		// (set) Token: 0x06002B53 RID: 11091 RVA: 0x001EE6B0 File Offset: 0x001EC8B0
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

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x001EE6C4 File Offset: 0x001EC8C4
		// (set) Token: 0x06002B55 RID: 11093 RVA: 0x001EE6CC File Offset: 0x001EC8CC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public long ClaimTypeId
		{
			get
			{
				return this._ClaimTypeId;
			}
			set
			{
				this._ClaimTypeId = value;
				this.OnPropertyChanged("ClaimTypeId");
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002B56 RID: 11094 RVA: 0x001EE6E0 File Offset: 0x001EC8E0
		// (set) Token: 0x06002B57 RID: 11095 RVA: 0x001EE6E8 File Offset: 0x001EC8E8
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

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x001EE6FC File Offset: 0x001EC8FC
		// (set) Token: 0x06002B59 RID: 11097 RVA: 0x001EE704 File Offset: 0x001EC904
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

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x001EE718 File Offset: 0x001EC918
		// (set) Token: 0x06002B5B RID: 11099 RVA: 0x001EE734 File Offset: 0x001EC934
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

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002B5C RID: 11100 RVA: 0x001EE748 File Offset: 0x001EC948
		// (set) Token: 0x06002B5D RID: 11101 RVA: 0x001EE750 File Offset: 0x001EC950
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public ClaimType ClaimType
		{
			get
			{
				return this._ClaimType;
			}
			set
			{
				this._ClaimType = value;
				this.OnPropertyChanged("ClaimType");
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x001EE764 File Offset: 0x001EC964
		// (set) Token: 0x06002B5F RID: 11103 RVA: 0x001EE76C File Offset: 0x001EC96C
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

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06002B60 RID: 11104 RVA: 0x001EE780 File Offset: 0x001EC980
		// (remove) Token: 0x06002B61 RID: 11105 RVA: 0x001EE7B8 File Offset: 0x001EC9B8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B62 RID: 11106 RVA: 0x001EE7ED File Offset: 0x001EC9ED
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04001FFE RID: 8190
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04001FFF RID: 8191
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _ClaimTypeId;

		// Token: 0x04002000 RID: 8192
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IdentityProviderId;

		// Token: 0x04002001 RID: 8193
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002002 RID: 8194
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002003 RID: 8195
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private ClaimType _ClaimType;

		// Token: 0x04002004 RID: 8196
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private IdentityProvider _IdentityProvider;
	}
}
