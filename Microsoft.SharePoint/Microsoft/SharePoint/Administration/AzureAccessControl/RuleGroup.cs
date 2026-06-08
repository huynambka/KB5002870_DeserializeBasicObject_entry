using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x02000396 RID: 918
	[global::System.Data.Services.Common.DataServiceKey("Id")]
	[global::System.Data.Services.Common.EntitySet("RuleGroups")]
	internal class RuleGroup : INotifyPropertyChanged
	{
		// Token: 0x06002BE5 RID: 11237 RVA: 0x001EF27C File Offset: 0x001ED47C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public static RuleGroup CreateRuleGroup(long ID, bool systemReserved)
		{
			return new RuleGroup
			{
				Id = ID,
				SystemReserved = systemReserved
			};
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x001EF29E File Offset: 0x001ED49E
		// (set) Token: 0x06002BE7 RID: 11239 RVA: 0x001EF2A6 File Offset: 0x001ED4A6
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

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x001EF2BA File Offset: 0x001ED4BA
		// (set) Token: 0x06002BE9 RID: 11241 RVA: 0x001EF2C2 File Offset: 0x001ED4C2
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

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x001EF2D6 File Offset: 0x001ED4D6
		// (set) Token: 0x06002BEB RID: 11243 RVA: 0x001EF2DE File Offset: 0x001ED4DE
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

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x001EF2F2 File Offset: 0x001ED4F2
		// (set) Token: 0x06002BED RID: 11245 RVA: 0x001EF30E File Offset: 0x001ED50E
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

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x001EF322 File Offset: 0x001ED522
		// (set) Token: 0x06002BEF RID: 11247 RVA: 0x001EF32A File Offset: 0x001ED52A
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

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06002BF0 RID: 11248 RVA: 0x001EF33E File Offset: 0x001ED53E
		// (set) Token: 0x06002BF1 RID: 11249 RVA: 0x001EF346 File Offset: 0x001ED546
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

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x001EF35A File Offset: 0x001ED55A
		// (set) Token: 0x06002BF3 RID: 11251 RVA: 0x001EF362 File Offset: 0x001ED562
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

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x001EF376 File Offset: 0x001ED576
		// (set) Token: 0x06002BF5 RID: 11253 RVA: 0x001EF37E File Offset: 0x001ED57E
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

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06002BF6 RID: 11254 RVA: 0x001EF394 File Offset: 0x001ED594
		// (remove) Token: 0x06002BF7 RID: 11255 RVA: 0x001EF3CC File Offset: 0x001ED5CC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002BF8 RID: 11256 RVA: 0x001EF401 File Offset: 0x001ED601
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected virtual void OnPropertyChanged(string property)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(property));
			}
		}

		// Token: 0x0400203F RID: 8255
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private long _Id;

		// Token: 0x04002040 RID: 8256
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private string _Name;

		// Token: 0x04002041 RID: 8257
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private bool _SystemReserved;

		// Token: 0x04002042 RID: 8258
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private byte[] _Version;

		// Token: 0x04002043 RID: 8259
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<Authorization> _Authorizations = new global::System.Data.Services.Client.DataServiceCollection<Authorization>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04002044 RID: 8260
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<ConditionalRule> _ConditionalRules = new global::System.Data.Services.Client.DataServiceCollection<ConditionalRule>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04002045 RID: 8261
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<PrincipalRuleGroup> _PrincipalRuleGroups = new global::System.Data.Services.Client.DataServiceCollection<PrincipalRuleGroup>(null, global::System.Data.Services.Client.TrackingMode.None);

		// Token: 0x04002046 RID: 8262
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceCollection<Rule> _Rules = new global::System.Data.Services.Client.DataServiceCollection<Rule>(null, global::System.Data.Services.Client.TrackingMode.None);
	}
}
