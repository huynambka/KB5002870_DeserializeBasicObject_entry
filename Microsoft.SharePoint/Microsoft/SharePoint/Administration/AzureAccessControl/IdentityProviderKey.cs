using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200038E RID: 910
	[global::System.Data.Services.Common.EntitySet("IdentityProviderKeys")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class IdentityProviderKey : INotifyPropertyChanged
	{
		// Token: 0x06002B25 RID: 11045 RVA: 0x001EE2BC File Offset: 0x001EC4BC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static IdentityProviderKey CreateIdentityProviderKey(long ID, long identityProviderId, bool systemReserved, DateTime startDate, DateTime endDate)
		{
			return new IdentityProviderKey
			{
				Id = ID,
				IdentityProviderId = identityProviderId,
				SystemReserved = systemReserved,
				StartDate = startDate,
				EndDate = endDate
			};
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x001EE2F4 File Offset: 0x001EC4F4
		// (set) Token: 0x06002B27 RID: 11047 RVA: 0x001EE2FC File Offset: 0x001EC4FC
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

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x001EE310 File Offset: 0x001EC510
		// (set) Token: 0x06002B29 RID: 11049 RVA: 0x001EE318 File Offset: 0x001EC518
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

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x001EE32C File Offset: 0x001EC52C
		// (set) Token: 0x06002B2B RID: 11051 RVA: 0x001EE334 File Offset: 0x001EC534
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

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06002B2C RID: 11052 RVA: 0x001EE348 File Offset: 0x001EC548
		// (set) Token: 0x06002B2D RID: 11053 RVA: 0x001EE350 File Offset: 0x001EC550
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Usage
		{
			get
			{
				return this._Usage;
			}
			set
			{
				this._Usage = value;
				this.OnPropertyChanged("Usage");
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x001EE364 File Offset: 0x001EC564
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x001EE36C File Offset: 0x001EC56C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Type
		{
			get
			{
				return this._Type;
			}
			set
			{
				this._Type = value;
				this.OnPropertyChanged("Type");
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x001EE380 File Offset: 0x001EC580
		// (set) Token: 0x06002B31 RID: 11057 RVA: 0x001EE39C File Offset: 0x001EC59C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public byte[] Value
		{
			get
			{
				if (this._Value != null)
				{
					return (byte[])this._Value.Clone();
				}
				return null;
			}
			set
			{
				this._Value = value;
				this.OnPropertyChanged("Value");
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x001EE3B0 File Offset: 0x001EC5B0
		// (set) Token: 0x06002B33 RID: 11059 RVA: 0x001EE3CC File Offset: 0x001EC5CC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public byte[] Password
		{
			get
			{
				if (this._Password != null)
				{
					return (byte[])this._Password.Clone();
				}
				return null;
			}
			set
			{
				this._Password = value;
				this.OnPropertyChanged("Password");
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06002B34 RID: 11060 RVA: 0x001EE3E0 File Offset: 0x001EC5E0
		// (set) Token: 0x06002B35 RID: 11061 RVA: 0x001EE3E8 File Offset: 0x001EC5E8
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

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06002B36 RID: 11062 RVA: 0x001EE3FC File Offset: 0x001EC5FC
		// (set) Token: 0x06002B37 RID: 11063 RVA: 0x001EE404 File Offset: 0x001EC604
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public DateTime StartDate
		{
			get
			{
				return this._StartDate;
			}
			set
			{
				this._StartDate = value;
				this.OnPropertyChanged("StartDate");
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x001EE418 File Offset: 0x001EC618
		// (set) Token: 0x06002B39 RID: 11065 RVA: 0x001EE420 File Offset: 0x001EC620
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public DateTime EndDate
		{
			get
			{
				return this._EndDate;
			}
			set
			{
				this._EndDate = value;
				this.OnPropertyChanged("EndDate");
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x001EE434 File Offset: 0x001EC634
		// (set) Token: 0x06002B3B RID: 11067 RVA: 0x001EE450 File Offset: 0x001EC650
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

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06002B3C RID: 11068 RVA: 0x001EE464 File Offset: 0x001EC664
		// (set) Token: 0x06002B3D RID: 11069 RVA: 0x001EE46C File Offset: 0x001EC66C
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

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06002B3E RID: 11070 RVA: 0x001EE480 File Offset: 0x001EC680
		// (remove) Token: 0x06002B3F RID: 11071 RVA: 0x001EE4B8 File Offset: 0x001EC6B8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B40 RID: 11072 RVA: 0x001EE4ED File Offset: 0x001EC6ED
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04001FEB RID: 8171
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04001FEC RID: 8172
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _IdentityProviderId;

		// Token: 0x04001FED RID: 8173
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _DisplayName;

		// Token: 0x04001FEE RID: 8174
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Usage;

		// Token: 0x04001FEF RID: 8175
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Type;

		// Token: 0x04001FF0 RID: 8176
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Value;

		// Token: 0x04001FF1 RID: 8177
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Password;

		// Token: 0x04001FF2 RID: 8178
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04001FF3 RID: 8179
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private DateTime _StartDate;

		// Token: 0x04001FF4 RID: 8180
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private DateTime _EndDate;

		// Token: 0x04001FF5 RID: 8181
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04001FF6 RID: 8182
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private IdentityProvider _IdentityProvider;
	}
}
