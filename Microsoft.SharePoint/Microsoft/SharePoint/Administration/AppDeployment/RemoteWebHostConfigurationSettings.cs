using System;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D19 RID: 3353
	internal class RemoteWebHostConfigurationSettings
	{
		// Token: 0x06008F34 RID: 36660 RVA: 0x003E33C8 File Offset: 0x003E15C8
		public RemoteWebHostConfigurationSettings(string clientId, string clientSecret, string secondaryClientSecret, string lastClientSecretUpdate, string clientSecretExpirationDate, string realm, string sqlAzureConnectionString)
		{
			this.ClientId = clientId;
			this.ClientSecret = clientSecret;
			this.SecondaryClientSecret = secondaryClientSecret;
			this.LastClientSecretUpdate = lastClientSecretUpdate;
			this.ClientSecretExpirationDate = clientSecretExpirationDate;
			this.Realm = realm;
			this.SqlAzureConnectionString = sqlAzureConnectionString;
		}

		// Token: 0x17002ADE RID: 10974
		// (get) Token: 0x06008F35 RID: 36661 RVA: 0x003E3405 File Offset: 0x003E1605
		// (set) Token: 0x06008F36 RID: 36662 RVA: 0x003E340D File Offset: 0x003E160D
		public string ClientId { get; private set; }

		// Token: 0x17002ADF RID: 10975
		// (get) Token: 0x06008F37 RID: 36663 RVA: 0x003E3416 File Offset: 0x003E1616
		// (set) Token: 0x06008F38 RID: 36664 RVA: 0x003E341E File Offset: 0x003E161E
		public string ClientSecret { get; private set; }

		// Token: 0x17002AE0 RID: 10976
		// (get) Token: 0x06008F39 RID: 36665 RVA: 0x003E3427 File Offset: 0x003E1627
		// (set) Token: 0x06008F3A RID: 36666 RVA: 0x003E342F File Offset: 0x003E162F
		public string SecondaryClientSecret { get; private set; }

		// Token: 0x17002AE1 RID: 10977
		// (get) Token: 0x06008F3B RID: 36667 RVA: 0x003E3438 File Offset: 0x003E1638
		// (set) Token: 0x06008F3C RID: 36668 RVA: 0x003E3440 File Offset: 0x003E1640
		public string LastClientSecretUpdate { get; private set; }

		// Token: 0x17002AE2 RID: 10978
		// (get) Token: 0x06008F3D RID: 36669 RVA: 0x003E3449 File Offset: 0x003E1649
		// (set) Token: 0x06008F3E RID: 36670 RVA: 0x003E3451 File Offset: 0x003E1651
		public string ClientSecretExpirationDate { get; private set; }

		// Token: 0x17002AE3 RID: 10979
		// (get) Token: 0x06008F3F RID: 36671 RVA: 0x003E345A File Offset: 0x003E165A
		// (set) Token: 0x06008F40 RID: 36672 RVA: 0x003E3462 File Offset: 0x003E1662
		public string Realm { get; private set; }

		// Token: 0x17002AE4 RID: 10980
		// (get) Token: 0x06008F41 RID: 36673 RVA: 0x003E346B File Offset: 0x003E166B
		// (set) Token: 0x06008F42 RID: 36674 RVA: 0x003E3473 File Offset: 0x003E1673
		public string SqlAzureConnectionString { get; private set; }
	}
}
