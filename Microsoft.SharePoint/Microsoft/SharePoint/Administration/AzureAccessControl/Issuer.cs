using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000398 RID: 920
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("Issuers")]
	internal class Issuer : INotifyPropertyChanged
	{
		// Token: 0x06002C0D RID: 11277 RVA: 0x001EF5F8 File Offset: 0x001ED7F8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static Issuer CreateIssuer(long ID, bool systemReserved)
		{
			return new Issuer
			{
				Id = ID,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06002C0E RID: 11278 RVA: 0x001EF61A File Offset: 0x001ED81A
		// (set) Token: 0x06002C0F RID: 11279 RVA: 0x001EF622 File Offset: 0x001ED822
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

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06002C10 RID: 11280 RVA: 0x001EF636 File Offset: 0x001ED836
		// (set) Token: 0x06002C11 RID: 11281 RVA: 0x001EF63E File Offset: 0x001ED83E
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

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06002C12 RID: 11282 RVA: 0x001EF652 File Offset: 0x001ED852
		// (set) Token: 0x06002C13 RID: 11283 RVA: 0x001EF65A File Offset: 0x001ED85A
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

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06002C14 RID: 11284 RVA: 0x001EF66E File Offset: 0x001ED86E
		// (set) Token: 0x06002C15 RID: 11285 RVA: 0x001EF68A File Offset: 0x001ED88A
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

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06002C16 RID: 11286 RVA: 0x001EF69E File Offset: 0x001ED89E
		// (set) Token: 0x06002C17 RID: 11287 RVA: 0x001EF6A6 File Offset: 0x001ED8A6
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<Authorization> Authorizations
		{
			get
			{
				return this._Authorizations;
			}
			set
			{
				this._Authorizations = value;
				this.OnPropertyChanged("Authorizations");
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06002C18 RID: 11288 RVA: 0x001EF6BA File Offset: 0x001ED8BA
		// (set) Token: 0x06002C19 RID: 11289 RVA: 0x001EF6C2 File Offset: 0x001ED8C2
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<ConditionalRule> ConditionalRules
		{
			get
			{
				return this._ConditionalRules;
			}
			set
			{
				this._ConditionalRules = value;
				this.OnPropertyChanged("ConditionalRules");
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06002C1A RID: 11290 RVA: 0x001EF6D6 File Offset: 0x001ED8D6
		// (set) Token: 0x06002C1B RID: 11291 RVA: 0x001EF6DE File Offset: 0x001ED8DE
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<IdentityProvider> IdentityProviders
		{
			get
			{
				return this._IdentityProviders;
			}
			set
			{
				this._IdentityProviders = value;
				this.OnPropertyChanged("IdentityProviders");
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06002C1C RID: 11292 RVA: 0x001EF6F2 File Offset: 0x001ED8F2
		// (set) Token: 0x06002C1D RID: 11293 RVA: 0x001EF6FA File Offset: 0x001ED8FA
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceCollection<Rule> Rules
		{
			get
			{
				return this._Rules;
			}
			set
			{
				this._Rules = value;
				this.OnPropertyChanged("Rules");
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06002C1E RID: 11294 RVA: 0x001EF710 File Offset: 0x001ED910
		// (remove) Token: 0x06002C1F RID: 11295 RVA: 0x001EF748 File Offset: 0x001ED948
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002C20 RID: 11296 RVA: 0x001EF77D File Offset: 0x001ED97D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x04002050 RID: 8272
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002051 RID: 8273
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Name;

		// Token: 0x04002052 RID: 8274
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002053 RID: 8275
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002054 RID: 8276
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<Authorization> _Authorizations = new global::System.Data.Services.Client.DataServiceCollection<Authorization>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04002055 RID: 8277
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<ConditionalRule> _ConditionalRules = new global::System.Data.Services.Client.DataServiceCollection<ConditionalRule>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04002056 RID: 8278
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<IdentityProvider> _IdentityProviders = new global::System.Data.Services.Client.DataServiceCollection<IdentityProvider>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04002057 RID: 8279
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<Rule> _Rules = new global::System.Data.Services.Client.DataServiceCollection<Rule>(null, global::System.Data.Services.Client.TrackingMode.None);
	}
}
