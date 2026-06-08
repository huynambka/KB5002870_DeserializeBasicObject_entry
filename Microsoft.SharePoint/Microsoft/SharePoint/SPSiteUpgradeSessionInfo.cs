using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint
{
	// Token: 0x02001684 RID: 5764
	internal sealed class SPSiteUpgradeSessionInfo
	{
		// Token: 0x1700477A RID: 18298
		// (get) Token: 0x0600EA18 RID: 59928 RVA: 0x005B946B File Offset: 0x005B766B
		// (set) Token: 0x0600EA19 RID: 59929 RVA: 0x005B9473 File Offset: 0x005B7673
		public Guid SiteId { get; internal set; }

		// Token: 0x1700477B RID: 18299
		// (get) Token: 0x0600EA1A RID: 59930 RVA: 0x005B947C File Offset: 0x005B767C
		// (set) Token: 0x0600EA1B RID: 59931 RVA: 0x005B9484 File Offset: 0x005B7684
		public Guid SessionId { get; internal set; }

		// Token: 0x1700477C RID: 18300
		// (get) Token: 0x0600EA1C RID: 59932 RVA: 0x005B948D File Offset: 0x005B768D
		// (set) Token: 0x0600EA1D RID: 59933 RVA: 0x005B9495 File Offset: 0x005B7695
		public string SessionXML { get; internal set; }

		// Token: 0x1700477D RID: 18301
		// (get) Token: 0x0600EA1E RID: 59934 RVA: 0x005B949E File Offset: 0x005B769E
		// (set) Token: 0x0600EA1F RID: 59935 RVA: 0x005B94A6 File Offset: 0x005B76A6
		public SPSiteUpgradeStatus Status { get; internal set; }

		// Token: 0x1700477E RID: 18302
		// (get) Token: 0x0600EA20 RID: 59936 RVA: 0x005B94AF File Offset: 0x005B76AF
		// (set) Token: 0x0600EA21 RID: 59937 RVA: 0x005B94B7 File Offset: 0x005B76B7
		public SPSiteUpgradeType UpgradeType { get; internal set; }

		// Token: 0x1700477F RID: 18303
		// (get) Token: 0x0600EA22 RID: 59938 RVA: 0x005B94C0 File Offset: 0x005B76C0
		// (set) Token: 0x0600EA23 RID: 59939 RVA: 0x005B94C8 File Offset: 0x005B76C8
		public int Errors { get; internal set; }

		// Token: 0x17004780 RID: 18304
		// (get) Token: 0x0600EA24 RID: 59940 RVA: 0x005B94D1 File Offset: 0x005B76D1
		// (set) Token: 0x0600EA25 RID: 59941 RVA: 0x005B94D9 File Offset: 0x005B76D9
		public int Warnings { get; internal set; }

		// Token: 0x17004781 RID: 18305
		// (get) Token: 0x0600EA26 RID: 59942 RVA: 0x005B94E2 File Offset: 0x005B76E2
		// (set) Token: 0x0600EA27 RID: 59943 RVA: 0x005B94EA File Offset: 0x005B76EA
		public DateTime RequestDate { get; internal set; }

		// Token: 0x17004782 RID: 18306
		// (get) Token: 0x0600EA28 RID: 59944 RVA: 0x005B94F3 File Offset: 0x005B76F3
		// (set) Token: 0x0600EA29 RID: 59945 RVA: 0x005B94FB File Offset: 0x005B76FB
		public DateTime StartTime { get; internal set; }

		// Token: 0x17004783 RID: 18307
		// (get) Token: 0x0600EA2A RID: 59946 RVA: 0x005B9504 File Offset: 0x005B7704
		// (set) Token: 0x0600EA2B RID: 59947 RVA: 0x005B950C File Offset: 0x005B770C
		public DateTime LastUpdated { get; internal set; }

		// Token: 0x17004784 RID: 18308
		// (get) Token: 0x0600EA2C RID: 59948 RVA: 0x005B9515 File Offset: 0x005B7715
		// (set) Token: 0x0600EA2D RID: 59949 RVA: 0x005B951D File Offset: 0x005B771D
		public int RetryCount { get; internal set; }

		// Token: 0x17004785 RID: 18309
		// (get) Token: 0x0600EA2E RID: 59950 RVA: 0x005B9526 File Offset: 0x005B7726
		// (set) Token: 0x0600EA2F RID: 59951 RVA: 0x005B952E File Offset: 0x005B772E
		public string LogFile { get; internal set; }

		// Token: 0x17004786 RID: 18310
		// (get) Token: 0x0600EA30 RID: 59952 RVA: 0x005B9537 File Offset: 0x005B7737
		// (set) Token: 0x0600EA31 RID: 59953 RVA: 0x005B953F File Offset: 0x005B773F
		public string ErrorFile { get; internal set; }

		// Token: 0x17004787 RID: 18311
		// (get) Token: 0x0600EA32 RID: 59954 RVA: 0x005B9548 File Offset: 0x005B7748
		// (set) Token: 0x0600EA33 RID: 59955 RVA: 0x005B9550 File Offset: 0x005B7750
		public bool SendEmail { get; internal set; }

		// Token: 0x17004788 RID: 18312
		// (get) Token: 0x0600EA34 RID: 59956 RVA: 0x005B9559 File Offset: 0x005B7759
		// (set) Token: 0x0600EA35 RID: 59957 RVA: 0x005B9561 File Offset: 0x005B7761
		internal int UserId { get; set; }

		// Token: 0x17004789 RID: 18313
		// (get) Token: 0x0600EA36 RID: 59958 RVA: 0x005B956C File Offset: 0x005B776C
		public SPUser RequestedUser
		{
			get
			{
				SPUser spuser = null;
				if (this.UserId > 0)
				{
					using (SPSite spsite = new SPSite(this.SiteId))
					{
						spuser = spsite.RootWeb.SiteUsers.GetByIDNoThrow(this.UserId);
					}
				}
				return spuser;
			}
		}

		// Token: 0x1700478A RID: 18314
		// (get) Token: 0x0600EA37 RID: 59959 RVA: 0x005B95C4 File Offset: 0x005B77C4
		// (set) Token: 0x0600EA38 RID: 59960 RVA: 0x005B95CC File Offset: 0x005B77CC
		internal SPSiteUpgradeInfo UpgradeInfo { get; set; }

		// Token: 0x0600EA39 RID: 59961 RVA: 0x005B95D5 File Offset: 0x005B77D5
		public SPSiteUpgradeSessionInfo()
		{
		}

		// Token: 0x0600EA3A RID: 59962 RVA: 0x005B95E0 File Offset: 0x005B77E0
		internal SPSiteUpgradeSessionInfo(SqlDataReader dr)
		{
			this.SiteId = dr.GetGuid(0);
			this.SessionId = dr.GetGuid(1);
			this.SessionXML = dr.GetString(2);
			this.Status = (SPSiteUpgradeStatus)Enum.ToObject(typeof(SPSiteUpgradeStatus), dr.GetInt32(3));
			this.UpgradeType = (SPSiteUpgradeType)dr.GetInt32(4);
			this.Errors = dr.GetInt32(5);
			this.Warnings = dr.GetInt32(6);
			this.RequestDate = dr.GetDateTime(7);
			this.StartTime = dr.GetDateTime(8);
			this.LastUpdated = dr.GetDateTime(9);
			this.RetryCount = dr.GetInt32(10);
			this.LogFile = dr.GetString(11);
			this.SendEmail = dr.GetBoolean(12);
			if (dr.FieldCount >= 14 && !dr.IsDBNull(13))
			{
				this.UserId = dr.GetInt32(13);
			}
			else
			{
				this.UserId = 0;
			}
			if (!string.IsNullOrEmpty(this.LogFile))
			{
				string extension = Path.GetExtension(this.LogFile);
				string text = "\\" + extension + "$";
				string text2 = "-error";
				string text3 = text2 + extension;
				Regex regex = new Regex(text);
				this.ErrorFile = regex.Replace(this.LogFile, text3);
			}
			else
			{
				this.ErrorFile = string.Empty;
			}
			this.UpgradeInfo = new SPSiteUpgradeInfo(this);
		}
	}
}
