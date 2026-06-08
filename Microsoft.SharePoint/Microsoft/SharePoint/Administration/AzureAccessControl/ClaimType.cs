using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200038F RID: 911
	[global::System.Data.Services.Common.EntitySet("ClaimTypes")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class ClaimType : INotifyPropertyChanged
	{
		// Token: 0x06002B42 RID: 11074 RVA: 0x001EE514 File Offset: 0x001EC714
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static ClaimType CreateClaimType(long ID, bool systemReserved)
		{
			return new ClaimType
			{
				Id = ID,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06002B43 RID: 11075 RVA: 0x001EE536 File Offset: 0x001EC736
		// (set) Token: 0x06002B44 RID: 11076 RVA: 0x001EE53E File Offset: 0x001EC73E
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

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x001EE552 File Offset: 0x001EC752
		// (set) Token: 0x06002B46 RID: 11078 RVA: 0x001EE55A File Offset: 0x001EC75A
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public string Uri
		{
			get
			{
				return this._Uri;
			}
			set
			{
				this._Uri = value;
				this.OnPropertyChanged("Uri");
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06002B47 RID: 11079 RVA: 0x001EE56E File Offset: 0x001EC76E
		// (set) Token: 0x06002B48 RID: 11080 RVA: 0x001EE576 File Offset: 0x001EC776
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

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06002B49 RID: 11081 RVA: 0x001EE58A File Offset: 0x001EC78A
		// (set) Token: 0x06002B4A RID: 11082 RVA: 0x001EE5A6 File Offset: 0x001EC7A6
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

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06002B4B RID: 11083 RVA: 0x001EE5BA File Offset: 0x001EC7BA
		// (set) Token: 0x06002B4C RID: 11084 RVA: 0x001EE5C2 File Offset: 0x001EC7C2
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

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06002B4D RID: 11085 RVA: 0x001EE5D8 File Offset: 0x001EC7D8
		// (remove) Token: 0x06002B4E RID: 11086 RVA: 0x001EE610 File Offset: 0x001EC810
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002B4F RID: 11087 RVA: 0x001EE645 File Offset: 0x001EC845
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04001FF8 RID: 8184
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04001FF9 RID: 8185
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Uri;

		// Token: 0x04001FFA RID: 8186
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04001FFB RID: 8187
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04001FFC RID: 8188
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<IdentityProviderClaimType> _IdentityProviderClaimTypes = new global::System.Data.Services.Client.DataServiceCollection<IdentityProviderClaimType>(null, global::System.Data.Services.Client.TrackingMode.None);
	}
}
