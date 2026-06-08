using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000392 RID: 914
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("PrincipalAddresses")]
	internal class PrincipalAddress : INotifyPropertyChanged
	{
		// Token: 0x06002B7D RID: 11133 RVA: 0x001EEA04 File Offset: 0x001ECC04
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static PrincipalAddress CreatePrincipalAddress(long ID, long principalId, bool systemReserved)
		{
			return new PrincipalAddress
			{
				Id = ID,
				PrincipalId = principalId,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x001EEA2D File Offset: 0x001ECC2D
		// (set) Token: 0x06002B7F RID: 11135 RVA: 0x001EEA35 File Offset: 0x001ECC35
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

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06002B80 RID: 11136 RVA: 0x001EEA49 File Offset: 0x001ECC49
		// (set) Token: 0x06002B81 RID: 11137 RVA: 0x001EEA51 File Offset: 0x001ECC51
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

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x001EEA65 File Offset: 0x001ECC65
		// (set) Token: 0x06002B83 RID: 11139 RVA: 0x001EEA6D File Offset: 0x001ECC6D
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

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x001EEA81 File Offset: 0x001ECC81
		// (set) Token: 0x06002B85 RID: 11141 RVA: 0x001EEA89 File Offset: 0x001ECC89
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

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x001EEA9D File Offset: 0x001ECC9D
		// (set) Token: 0x06002B87 RID: 11143 RVA: 0x001EEAA5 File Offset: 0x001ECCA5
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

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x001EEAB9 File Offset: 0x001ECCB9
		// (set) Token: 0x06002B89 RID: 11145 RVA: 0x001EEAD5 File Offset: 0x001ECCD5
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

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x001EEAE9 File Offset: 0x001ECCE9
		// (set) Token: 0x06002B8B RID: 11147 RVA: 0x001EEAF1 File Offset: 0x001ECCF1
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

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06002B8C RID: 11148 RVA: 0x001EEB08 File Offset: 0x001ECD08
		// (remove) Token: 0x06002B8D RID: 11149 RVA: 0x001EEB40 File Offset: 0x001ECD40
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B8E RID: 11150 RVA: 0x001EEB75 File Offset: 0x001ECD75
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002011 RID: 8209
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002012 RID: 8210
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _PrincipalId;

		// Token: 0x04002013 RID: 8211
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _EndpointType;

		// Token: 0x04002014 RID: 8212
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Address;

		// Token: 0x04002015 RID: 8213
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002016 RID: 8214
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002017 RID: 8215
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Principal _Principal;
	}
}
