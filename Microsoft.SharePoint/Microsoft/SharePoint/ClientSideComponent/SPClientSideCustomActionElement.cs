using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010BC RID: 4284
	[DataContract]
	internal class SPClientSideCustomActionElement
	{
		// Token: 0x0600AC7F RID: 44159 RVA: 0x00456D0C File Offset: 0x00454F0C
		internal SPClientSideCustomActionElement(SPCustomActionElement customAction)
		{
			if (customAction == null)
			{
				throw new ArgumentNullException("customAction");
			}
			this.Title = customAction.Title;
			this.Location = customAction.Location;
			this.ClientSideComponentId = customAction.ClientSideComponentId;
			this.ClientSideComponentProperties = customAction.ClientSideComponentProperties;
			this.RegistrationType = customAction.RegistrationType;
			this.RegistrationId = customAction.RegistrationId;
			this.Sequence = customAction.Sequence;
			this.RequireSiteAdministrator = customAction.RequireSiteAdministrator;
			this.Rights = customAction.Rights_Client;
			this.Id = customAction.Id;
		}

		// Token: 0x1700341E RID: 13342
		// (get) Token: 0x0600AC80 RID: 44160 RVA: 0x00456DA5 File Offset: 0x00454FA5
		// (set) Token: 0x0600AC81 RID: 44161 RVA: 0x00456DAD File Offset: 0x00454FAD
		[DataMember(Name = "title")]
		internal string Title { get; private set; }

		// Token: 0x1700341F RID: 13343
		// (get) Token: 0x0600AC82 RID: 44162 RVA: 0x00456DB6 File Offset: 0x00454FB6
		// (set) Token: 0x0600AC83 RID: 44163 RVA: 0x00456DBE File Offset: 0x00454FBE
		[DataMember(Name = "location")]
		internal string Location { get; private set; }

		// Token: 0x17003420 RID: 13344
		// (get) Token: 0x0600AC84 RID: 44164 RVA: 0x00456DC7 File Offset: 0x00454FC7
		// (set) Token: 0x0600AC85 RID: 44165 RVA: 0x00456DCF File Offset: 0x00454FCF
		[DataMember(Name = "registrationType")]
		internal string RegistrationType { get; private set; }

		// Token: 0x17003421 RID: 13345
		// (get) Token: 0x0600AC86 RID: 44166 RVA: 0x00456DD8 File Offset: 0x00454FD8
		// (set) Token: 0x0600AC87 RID: 44167 RVA: 0x00456DE0 File Offset: 0x00454FE0
		[DataMember(Name = "registrationId")]
		internal string RegistrationId { get; private set; }

		// Token: 0x17003422 RID: 13346
		// (get) Token: 0x0600AC88 RID: 44168 RVA: 0x00456DE9 File Offset: 0x00454FE9
		// (set) Token: 0x0600AC89 RID: 44169 RVA: 0x00456DF1 File Offset: 0x00454FF1
		[DataMember(Name = "clientSideComponentId")]
		internal Guid ClientSideComponentId { get; private set; }

		// Token: 0x17003423 RID: 13347
		// (get) Token: 0x0600AC8A RID: 44170 RVA: 0x00456DFA File Offset: 0x00454FFA
		// (set) Token: 0x0600AC8B RID: 44171 RVA: 0x00456E02 File Offset: 0x00455002
		[DataMember(Name = "clientSideComponentProperties")]
		internal string ClientSideComponentProperties { get; private set; }

		// Token: 0x17003424 RID: 13348
		// (get) Token: 0x0600AC8C RID: 44172 RVA: 0x00456E0B File Offset: 0x0045500B
		// (set) Token: 0x0600AC8D RID: 44173 RVA: 0x00456E13 File Offset: 0x00455013
		[DataMember(Name = "sequence")]
		internal int Sequence { get; private set; }

		// Token: 0x17003425 RID: 13349
		// (get) Token: 0x0600AC8E RID: 44174 RVA: 0x00456E1C File Offset: 0x0045501C
		// (set) Token: 0x0600AC8F RID: 44175 RVA: 0x00456E24 File Offset: 0x00455024
		[DataMember(Name = "requireSiteAdministrator")]
		internal bool RequireSiteAdministrator { get; private set; }

		// Token: 0x17003426 RID: 13350
		// (get) Token: 0x0600AC90 RID: 44176 RVA: 0x00456E2D File Offset: 0x0045502D
		// (set) Token: 0x0600AC91 RID: 44177 RVA: 0x00456E35 File Offset: 0x00455035
		[DataMember(Name = "rights")]
		internal SPBasePermissions_Client Rights { get; private set; }

		// Token: 0x17003427 RID: 13351
		// (get) Token: 0x0600AC92 RID: 44178 RVA: 0x00456E3E File Offset: 0x0045503E
		// (set) Token: 0x0600AC93 RID: 44179 RVA: 0x00456E46 File Offset: 0x00455046
		[DataMember(Name = "id")]
		internal string Id { get; private set; }
	}
}
