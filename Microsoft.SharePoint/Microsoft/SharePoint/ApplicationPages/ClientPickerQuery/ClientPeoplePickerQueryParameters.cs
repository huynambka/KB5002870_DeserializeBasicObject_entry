using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery
{
	// Token: 0x02000D80 RID: 3456
	[ClientCallableType(Name = "ClientPeoplePickerQueryParameters", ServerTypeId = "{AC9358C6-E9B1-4514-BF6E-106ACBFB19CE}", ValueObject = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ClientPeoplePickerQueryParameters
	{
		// Token: 0x060094D9 RID: 38105 RVA: 0x003FE1AA File Offset: 0x003FC3AA
		[ClientCallable]
		public ClientPeoplePickerQueryParameters()
		{
		}

		// Token: 0x060094DA RID: 38106 RVA: 0x003FE1B4 File Offset: 0x003FC3B4
		[ClientCallable]
		public ClientPeoplePickerQueryParameters(ClientPeoplePickerQueryParameters src)
		{
			this.QueryString = src.QueryString;
			this.Web = src.Web;
			this.UrlZone = src.UrlZone;
			this.UrlZoneSpecified = src.UrlZoneSpecified;
			this.ForceClaims = src.ForceClaims;
			this.AllUrlZones = src.AllUrlZones;
			this.PrincipalType = src.PrincipalType;
			this.WebApplicationID = src.WebApplicationID;
			this.SharePointGroupID = src.SharePointGroupID;
			this.AllowEmailAddresses = src.AllowEmailAddresses;
			this.AllowOnlyEmailAddresses = src.AllowOnlyEmailAddresses;
			this.EnabledClaimProviders = src.EnabledClaimProviders;
			this.MaximumEntitySuggestions = src.MaximumEntitySuggestions;
			this.PrincipalSource = src.PrincipalSource;
			this.SharePointGroup = src.SharePointGroup;
			this.SharePointGroupUsers = src.SharePointGroupUsers;
			this.Required = src.Required;
			this.AllowMultipleEntities = src.AllowMultipleEntities;
			this.QuerySettings = src.QuerySettings;
		}

		// Token: 0x17002CB1 RID: 11441
		// (get) Token: 0x060094DB RID: 38107 RVA: 0x003FE2AB File Offset: 0x003FC4AB
		// (set) Token: 0x060094DC RID: 38108 RVA: 0x003FE2B3 File Offset: 0x003FC4B3
		[ClientCallable]
		public SPWeb Web { get; set; }

		// Token: 0x17002CB2 RID: 11442
		// (get) Token: 0x060094DD RID: 38109 RVA: 0x003FE2BC File Offset: 0x003FC4BC
		// (set) Token: 0x060094DE RID: 38110 RVA: 0x003FE2C4 File Offset: 0x003FC4C4
		[ClientCallable]
		public bool Required { get; set; }

		// Token: 0x17002CB3 RID: 11443
		// (get) Token: 0x060094DF RID: 38111 RVA: 0x003FE2CD File Offset: 0x003FC4CD
		// (set) Token: 0x060094E0 RID: 38112 RVA: 0x003FE2D5 File Offset: 0x003FC4D5
		[ClientCallable]
		public bool AllowMultipleEntities { get; set; }

		// Token: 0x17002CB4 RID: 11444
		// (get) Token: 0x060094E1 RID: 38113 RVA: 0x003FE2DE File Offset: 0x003FC4DE
		// (set) Token: 0x060094E2 RID: 38114 RVA: 0x003FE2E6 File Offset: 0x003FC4E6
		[ClientCallable]
		public string QueryString { get; set; }

		// Token: 0x17002CB5 RID: 11445
		// (get) Token: 0x060094E3 RID: 38115 RVA: 0x003FE2EF File Offset: 0x003FC4EF
		// (set) Token: 0x060094E4 RID: 38116 RVA: 0x003FE2F7 File Offset: 0x003FC4F7
		[ClientCallable]
		public SPUrlZone UrlZone { get; set; }

		// Token: 0x17002CB6 RID: 11446
		// (get) Token: 0x060094E5 RID: 38117 RVA: 0x003FE300 File Offset: 0x003FC500
		// (set) Token: 0x060094E6 RID: 38118 RVA: 0x003FE308 File Offset: 0x003FC508
		[ClientCallable]
		public bool UrlZoneSpecified { get; set; }

		// Token: 0x17002CB7 RID: 11447
		// (get) Token: 0x060094E7 RID: 38119 RVA: 0x003FE311 File Offset: 0x003FC511
		// (set) Token: 0x060094E8 RID: 38120 RVA: 0x003FE319 File Offset: 0x003FC519
		[ClientCallable]
		public bool AllUrlZones { get; set; }

		// Token: 0x17002CB8 RID: 11448
		// (get) Token: 0x060094E9 RID: 38121 RVA: 0x003FE322 File Offset: 0x003FC522
		// (set) Token: 0x060094EA RID: 38122 RVA: 0x003FE32A File Offset: 0x003FC52A
		[ClientCallable]
		public SPPrincipalType PrincipalType { get; set; }

		// Token: 0x17002CB9 RID: 11449
		// (get) Token: 0x060094EB RID: 38123 RVA: 0x003FE333 File Offset: 0x003FC533
		// (set) Token: 0x060094EC RID: 38124 RVA: 0x003FE33B File Offset: 0x003FC53B
		[ClientCallable]
		public Guid WebApplicationID { get; set; }

		// Token: 0x17002CBA RID: 11450
		// (get) Token: 0x060094ED RID: 38125 RVA: 0x003FE344 File Offset: 0x003FC544
		// (set) Token: 0x060094EE RID: 38126 RVA: 0x003FE34C File Offset: 0x003FC54C
		[ClientCallable]
		public int SharePointGroupID { get; set; }

		// Token: 0x17002CBB RID: 11451
		// (get) Token: 0x060094EF RID: 38127 RVA: 0x003FE355 File Offset: 0x003FC555
		// (set) Token: 0x060094F0 RID: 38128 RVA: 0x003FE35D File Offset: 0x003FC55D
		[ClientCallable]
		public bool ForceClaims { get; set; }

		// Token: 0x17002CBC RID: 11452
		// (get) Token: 0x060094F1 RID: 38129 RVA: 0x003FE366 File Offset: 0x003FC566
		// (set) Token: 0x060094F2 RID: 38130 RVA: 0x003FE36E File Offset: 0x003FC56E
		[ClientCallable]
		public bool AllowEmailAddresses { get; set; }

		// Token: 0x17002CBD RID: 11453
		// (get) Token: 0x060094F3 RID: 38131 RVA: 0x003FE377 File Offset: 0x003FC577
		// (set) Token: 0x060094F4 RID: 38132 RVA: 0x003FE37F File Offset: 0x003FC57F
		[ClientCallable]
		public bool AllowOnlyEmailAddresses { get; set; }

		// Token: 0x17002CBE RID: 11454
		// (get) Token: 0x060094F5 RID: 38133 RVA: 0x003FE388 File Offset: 0x003FC588
		// (set) Token: 0x060094F6 RID: 38134 RVA: 0x003FE390 File Offset: 0x003FC590
		[ClientCallable]
		public string EnabledClaimProviders { get; set; }

		// Token: 0x17002CBF RID: 11455
		// (get) Token: 0x060094F7 RID: 38135 RVA: 0x003FE399 File Offset: 0x003FC599
		// (set) Token: 0x060094F8 RID: 38136 RVA: 0x003FE3A1 File Offset: 0x003FC5A1
		[ClientCallable]
		public int MaximumEntitySuggestions { get; set; }

		// Token: 0x17002CC0 RID: 11456
		// (get) Token: 0x060094F9 RID: 38137 RVA: 0x003FE3AA File Offset: 0x003FC5AA
		// (set) Token: 0x060094FA RID: 38138 RVA: 0x003FE3B2 File Offset: 0x003FC5B2
		[ClientCallable]
		public SPPrincipalSource PrincipalSource { get; set; }

		// Token: 0x17002CC1 RID: 11457
		// (get) Token: 0x060094FB RID: 38139 RVA: 0x003FE3BB File Offset: 0x003FC5BB
		// (set) Token: 0x060094FC RID: 38140 RVA: 0x003FE3C3 File Offset: 0x003FC5C3
		internal SPGroup SharePointGroup { get; set; }

		// Token: 0x17002CC2 RID: 11458
		// (get) Token: 0x060094FD RID: 38141 RVA: 0x003FE3CC File Offset: 0x003FC5CC
		// (set) Token: 0x060094FE RID: 38142 RVA: 0x003FE3D4 File Offset: 0x003FC5D4
		internal SPUserCollection SharePointGroupUsers { get; set; }

		// Token: 0x17002CC3 RID: 11459
		// (get) Token: 0x060094FF RID: 38143 RVA: 0x003FE3DD File Offset: 0x003FC5DD
		// (set) Token: 0x06009500 RID: 38144 RVA: 0x003FE3E5 File Offset: 0x003FC5E5
		[ClientCallable]
		public PeoplePickerQuerySettings QuerySettings { get; set; }
	}
}
