using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000394 RID: 916
	[global::System.Data.Services.Common.EntitySet("PrincipalKeys")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class PrincipalKey : INotifyPropertyChanged
	{
		// Token: 0x06002BA3 RID: 11171 RVA: 0x001EED38 File Offset: 0x001ECF38
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static PrincipalKey CreatePrincipalKey(long ID, long principalId, bool isPrimary, bool systemReserved, DateTime startDate, DateTime endDate)
		{
			return new PrincipalKey
			{
				Id = ID,
				PrincipalId = principalId,
				IsPrimary = isPrimary,
				SystemReserved = systemReserved,
				StartDate = startDate,
				EndDate = endDate
			};
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x001EED78 File Offset: 0x001ECF78
		// (set) Token: 0x06002BA5 RID: 11173 RVA: 0x001EED80 File Offset: 0x001ECF80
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

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x001EED94 File Offset: 0x001ECF94
		// (set) Token: 0x06002BA7 RID: 11175 RVA: 0x001EED9C File Offset: 0x001ECF9C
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

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x001EEDB0 File Offset: 0x001ECFB0
		// (set) Token: 0x06002BA9 RID: 11177 RVA: 0x001EEDB8 File Offset: 0x001ECFB8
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

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06002BAA RID: 11178 RVA: 0x001EEDCC File Offset: 0x001ECFCC
		// (set) Token: 0x06002BAB RID: 11179 RVA: 0x001EEDD4 File Offset: 0x001ECFD4
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public bool IsPrimary
		{
			get
			{
				return this._IsPrimary;
			}
			set
			{
				this._IsPrimary = value;
				this.OnPropertyChanged("IsPrimary");
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06002BAC RID: 11180 RVA: 0x001EEDE8 File Offset: 0x001ECFE8
		// (set) Token: 0x06002BAD RID: 11181 RVA: 0x001EEDF0 File Offset: 0x001ECFF0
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

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06002BAE RID: 11182 RVA: 0x001EEE04 File Offset: 0x001ED004
		// (set) Token: 0x06002BAF RID: 11183 RVA: 0x001EEE0C File Offset: 0x001ED00C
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

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x001EEE20 File Offset: 0x001ED020
		// (set) Token: 0x06002BB1 RID: 11185 RVA: 0x001EEE3C File Offset: 0x001ED03C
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

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x001EEE50 File Offset: 0x001ED050
		// (set) Token: 0x06002BB3 RID: 11187 RVA: 0x001EEE6C File Offset: 0x001ED06C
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

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x001EEE80 File Offset: 0x001ED080
		// (set) Token: 0x06002BB5 RID: 11189 RVA: 0x001EEE88 File Offset: 0x001ED088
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

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x001EEE9C File Offset: 0x001ED09C
		// (set) Token: 0x06002BB7 RID: 11191 RVA: 0x001EEEA4 File Offset: 0x001ED0A4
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

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06002BB8 RID: 11192 RVA: 0x001EEEB8 File Offset: 0x001ED0B8
		// (set) Token: 0x06002BB9 RID: 11193 RVA: 0x001EEEC0 File Offset: 0x001ED0C0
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

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x001EEED4 File Offset: 0x001ED0D4
		// (set) Token: 0x06002BBB RID: 11195 RVA: 0x001EEEF0 File Offset: 0x001ED0F0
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

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x001EEF04 File Offset: 0x001ED104
		// (set) Token: 0x06002BBD RID: 11197 RVA: 0x001EEF0C File Offset: 0x001ED10C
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

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06002BBE RID: 11198 RVA: 0x001EEF20 File Offset: 0x001ED120
		// (remove) Token: 0x06002BBF RID: 11199 RVA: 0x001EEF58 File Offset: 0x001ED158
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002BC0 RID: 11200 RVA: 0x001EEF8D File Offset: 0x001ED18D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002021 RID: 8225
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002022 RID: 8226
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _PrincipalId;

		// Token: 0x04002023 RID: 8227
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _DisplayName;

		// Token: 0x04002024 RID: 8228
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _IsPrimary;

		// Token: 0x04002025 RID: 8229
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Type;

		// Token: 0x04002026 RID: 8230
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Usage;

		// Token: 0x04002027 RID: 8231
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Value;

		// Token: 0x04002028 RID: 8232
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Password;

		// Token: 0x04002029 RID: 8233
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x0400202A RID: 8234
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private DateTime _StartDate;

		// Token: 0x0400202B RID: 8235
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private DateTime _EndDate;

		// Token: 0x0400202C RID: 8236
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x0400202D RID: 8237
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private Principal _Principal;
	}
}
