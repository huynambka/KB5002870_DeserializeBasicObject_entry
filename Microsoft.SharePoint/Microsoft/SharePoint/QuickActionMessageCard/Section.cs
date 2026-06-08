using System;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011E3 RID: 4579
	[ClientCallableType(ServerTypeId = "{B895E075-2C50-40B6-91C1-48B18EF130DD}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
	internal class Section
	{
		// Token: 0x1700370B RID: 14091
		// (get) Token: 0x0600B6BB RID: 46779 RVA: 0x0049587D File Offset: 0x00493A7D
		// (set) Token: 0x0600B6BC RID: 46780 RVA: 0x00495885 File Offset: 0x00493A85
		[ClientCallableProperty(Name = "heroImage")]
		[JsonProperty(PropertyName = "heroImage")]
		internal HeroImage HeroImage { get; set; }

		// Token: 0x1700370C RID: 14092
		// (get) Token: 0x0600B6BD RID: 46781 RVA: 0x0049588E File Offset: 0x00493A8E
		// (set) Token: 0x0600B6BE RID: 46782 RVA: 0x00495896 File Offset: 0x00493A96
		[ClientCallableProperty(Name = "activityTitle")]
		[JsonProperty(PropertyName = "activityTitle")]
		internal string ActivityTitle { get; set; }

		// Token: 0x1700370D RID: 14093
		// (get) Token: 0x0600B6BF RID: 46783 RVA: 0x0049589F File Offset: 0x00493A9F
		// (set) Token: 0x0600B6C0 RID: 46784 RVA: 0x004958A7 File Offset: 0x00493AA7
		[JsonProperty(PropertyName = "startGroup")]
		[ClientCallableProperty(Name = "startGroup")]
		public bool StartGroup { get; set; }

		// Token: 0x1700370E RID: 14094
		// (get) Token: 0x0600B6C1 RID: 46785 RVA: 0x004958B0 File Offset: 0x00493AB0
		// (set) Token: 0x0600B6C2 RID: 46786 RVA: 0x004958B8 File Offset: 0x00493AB8
		[ClientCallableProperty(Name = "activityImage")]
		[JsonProperty(PropertyName = "activityImage")]
		public string ActivityImage { get; set; }

		// Token: 0x1700370F RID: 14095
		// (get) Token: 0x0600B6C3 RID: 46787 RVA: 0x004958C1 File Offset: 0x00493AC1
		// (set) Token: 0x0600B6C4 RID: 46788 RVA: 0x004958C9 File Offset: 0x00493AC9
		[ClientCallableProperty(Name = "activityImageStyle")]
		[JsonProperty(PropertyName = "activityImageStyle")]
		public string ActivityImageStyle { get; set; }

		// Token: 0x17003710 RID: 14096
		// (get) Token: 0x0600B6C5 RID: 46789 RVA: 0x004958D2 File Offset: 0x00493AD2
		// (set) Token: 0x0600B6C6 RID: 46790 RVA: 0x004958DA File Offset: 0x00493ADA
		[ClientCallableProperty(Name = "activityText")]
		[JsonProperty(PropertyName = "activityText")]
		public string ActivityText { get; set; }

		// Token: 0x17003711 RID: 14097
		// (get) Token: 0x0600B6C7 RID: 46791 RVA: 0x004958E3 File Offset: 0x00493AE3
		// (set) Token: 0x0600B6C8 RID: 46792 RVA: 0x004958EB File Offset: 0x00493AEB
		[JsonProperty(PropertyName = "text")]
		[ClientCallableProperty(Name = "text")]
		public string Text { get; set; }
	}
}
