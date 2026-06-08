using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200038B RID: 907
	[global::System.Data.Services.Common.EntitySet("ServiceKeys")]
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	internal class ServiceKey : INotifyPropertyChanged
	{
		// Token: 0x06002AD4 RID: 10964 RVA: 0x001EDC3C File Offset: 0x001EBE3C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static ServiceKey CreateServiceKey(long ID, bool isPrimary, bool systemReserved, DateTime startDate, DateTime endDate)
		{
			return new ServiceKey
			{
				Id = ID,
				IsPrimary = isPrimary,
				SystemReserved = systemReserved,
				StartDate = startDate,
				EndDate = endDate
			};
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x001EDC74 File Offset: 0x001EBE74
		// (set) Token: 0x06002AD6 RID: 10966 RVA: 0x001EDC7C File Offset: 0x001EBE7C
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

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x001EDC90 File Offset: 0x001EBE90
		// (set) Token: 0x06002AD8 RID: 10968 RVA: 0x001EDC98 File Offset: 0x001EBE98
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

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x001EDCAC File Offset: 0x001EBEAC
		// (set) Token: 0x06002ADA RID: 10970 RVA: 0x001EDCB4 File Offset: 0x001EBEB4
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

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002ADB RID: 10971 RVA: 0x001EDCC8 File Offset: 0x001EBEC8
		// (set) Token: 0x06002ADC RID: 10972 RVA: 0x001EDCE4 File Offset: 0x001EBEE4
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

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x001EDCF8 File Offset: 0x001EBEF8
		// (set) Token: 0x06002ADE RID: 10974 RVA: 0x001EDD14 File Offset: 0x001EBF14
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

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x001EDD28 File Offset: 0x001EBF28
		// (set) Token: 0x06002AE0 RID: 10976 RVA: 0x001EDD30 File Offset: 0x001EBF30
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

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x001EDD44 File Offset: 0x001EBF44
		// (set) Token: 0x06002AE2 RID: 10978 RVA: 0x001EDD4C File Offset: 0x001EBF4C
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

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x001EDD60 File Offset: 0x001EBF60
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x001EDD68 File Offset: 0x001EBF68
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

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x001EDD7C File Offset: 0x001EBF7C
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x001EDD84 File Offset: 0x001EBF84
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

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x001EDD98 File Offset: 0x001EBF98
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x001EDDA0 File Offset: 0x001EBFA0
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

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x001EDDB4 File Offset: 0x001EBFB4
		// (set) Token: 0x06002AEA RID: 10986 RVA: 0x001EDDD0 File Offset: 0x001EBFD0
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

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06002AEB RID: 10987 RVA: 0x001EDDE4 File Offset: 0x001EBFE4
		// (remove) Token: 0x06002AEC RID: 10988 RVA: 0x001EDE1C File Offset: 0x001EC01C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002AED RID: 10989 RVA: 0x001EDE51 File Offset: 0x001EC051
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04001FC7 RID: 8135
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04001FC8 RID: 8136
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Usage;

		// Token: 0x04001FC9 RID: 8137
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Type;

		// Token: 0x04001FCA RID: 8138
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Value;

		// Token: 0x04001FCB RID: 8139
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Password;

		// Token: 0x04001FCC RID: 8140
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _IsPrimary;

		// Token: 0x04001FCD RID: 8141
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04001FCE RID: 8142
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private DateTime _StartDate;

		// Token: 0x04001FCF RID: 8143
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private DateTime _EndDate;

		// Token: 0x04001FD0 RID: 8144
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _DisplayName;

		// Token: 0x04001FD1 RID: 8145
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;
	}
}
