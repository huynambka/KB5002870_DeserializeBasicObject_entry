using System;
using System.Globalization;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DD1 RID: 7633
	public class SPMigrationMappingData
	{
		// Token: 0x06012DCC RID: 77260 RVA: 0x00740796 File Offset: 0x0073E996
		protected SPMigrationMappingData()
		{
		}

		// Token: 0x06012DCD RID: 77261 RVA: 0x0074079E File Offset: 0x0073E99E
		public SPMigrationMappingData(bool includesKey)
		{
			this.m_IncludesKey = includesKey;
		}

		// Token: 0x06012DCE RID: 77262 RVA: 0x007407AD File Offset: 0x0073E9AD
		public SPMigrationMappingData(string newName)
		{
			if (string.IsNullOrEmpty(newName))
			{
				ULS.SendTraceTag(20283722U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The newName is null or empty.");
				throw new ArgumentNullException("newName");
			}
			this.m_MigratedName = newName;
			this.m_IncludesKey = false;
		}

		// Token: 0x06012DCF RID: 77263 RVA: 0x007407EC File Offset: 0x0073E9EC
		public SPMigrationMappingData(string newName, string newKey)
		{
			if (string.IsNullOrEmpty(newName))
			{
				ULS.SendTraceTag(20283723U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The newName is null or empty.");
				throw new ArgumentNullException("newName");
			}
			if (string.IsNullOrEmpty(newKey))
			{
				ULS.SendTraceTag(20283724U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The newKey is null or empty.");
				throw new ArgumentNullException("newKey");
			}
			this.m_MigratedName = newName;
			this.m_MigratedKey = newKey;
			this.m_IncludesKey = true;
		}

		// Token: 0x06012DD0 RID: 77264 RVA: 0x00740866 File Offset: 0x0073EA66
		public SPMigrationMappingData(string newName, string newKey, string newEmail)
			: this(newName, newKey)
		{
			if (!string.IsNullOrEmpty(newEmail))
			{
				this.m_MigratedEmail = newEmail;
				return;
			}
			this.m_MigratedEmail = null;
		}

		// Token: 0x17005B0F RID: 23311
		// (get) Token: 0x06012DD1 RID: 77265 RVA: 0x00740887 File Offset: 0x0073EA87
		// (set) Token: 0x06012DD2 RID: 77266 RVA: 0x0074088F File Offset: 0x0073EA8F
		public virtual bool IncludesKey
		{
			get
			{
				return this.m_IncludesKey;
			}
			protected set
			{
				this.m_IncludesKey = value;
			}
		}

		// Token: 0x17005B10 RID: 23312
		// (get) Token: 0x06012DD3 RID: 77267 RVA: 0x00740898 File Offset: 0x0073EA98
		// (set) Token: 0x06012DD4 RID: 77268 RVA: 0x007408A0 File Offset: 0x0073EAA0
		public virtual string MigratedName
		{
			get
			{
				return this.m_MigratedName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(20283725U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null or empty.");
					throw new ArgumentNullException("value");
				}
				this.m_MigratedNameClaim = null;
				this.m_MigratedName = value;
			}
		}

		// Token: 0x17005B11 RID: 23313
		// (get) Token: 0x06012DD5 RID: 77269 RVA: 0x007408D9 File Offset: 0x0073EAD9
		// (set) Token: 0x06012DD6 RID: 77270 RVA: 0x007408E1 File Offset: 0x0073EAE1
		public virtual string MigratedTitle
		{
			get
			{
				return this.m_MigratedTitle;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(20283726U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null or empty.");
					throw new ArgumentNullException("value");
				}
				this.m_MigratedTitle = value;
			}
		}

		// Token: 0x17005B12 RID: 23314
		// (get) Token: 0x06012DD7 RID: 77271 RVA: 0x00740914 File Offset: 0x0073EB14
		internal SPClaim MigratedNameClaim
		{
			get
			{
				SPClaim spclaim = null;
				if (this.m_MigratedNameClaim != null)
				{
					spclaim = this.m_MigratedNameClaim;
				}
				else if (SPClaimProviderManager.IsEncodedClaim(this.m_MigratedName))
				{
					try
					{
						this.m_MigratedNameClaim = SPClaimProviderManager.Local.DecodeClaim(this.m_MigratedName);
						spclaim = this.m_MigratedNameClaim;
					}
					catch (Exception)
					{
					}
				}
				return spclaim;
			}
		}

		// Token: 0x17005B13 RID: 23315
		// (get) Token: 0x06012DD8 RID: 77272 RVA: 0x00740974 File Offset: 0x0073EB74
		// (set) Token: 0x06012DD9 RID: 77273 RVA: 0x0074097C File Offset: 0x0073EB7C
		public virtual string MigratedKey
		{
			get
			{
				return this.m_MigratedKey;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(20283727U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null or empty.");
					throw new ArgumentNullException("value");
				}
				this.m_MigratedKeyClaim = null;
				this.m_MigratedKey = value;
				this.m_IncludesKey = true;
			}
		}

		// Token: 0x17005B14 RID: 23316
		// (get) Token: 0x06012DDA RID: 77274 RVA: 0x007409BC File Offset: 0x0073EBBC
		internal SPClaim MigratedKeyClaim
		{
			get
			{
				SPClaim spclaim = null;
				if (this.m_MigratedKeyClaim != null)
				{
					spclaim = this.m_MigratedKeyClaim;
				}
				else if (SPClaimProviderManager.IsEncodedClaim(this.m_MigratedKey))
				{
					try
					{
						this.m_MigratedKeyClaim = SPClaimProviderManager.Local.DecodeClaim(this.m_MigratedKey);
						spclaim = this.m_MigratedKeyClaim;
					}
					catch (Exception)
					{
					}
				}
				return spclaim;
			}
		}

		// Token: 0x17005B15 RID: 23317
		// (get) Token: 0x06012DDB RID: 77275 RVA: 0x00740A1C File Offset: 0x0073EC1C
		// (set) Token: 0x06012DDC RID: 77276 RVA: 0x00740A24 File Offset: 0x0073EC24
		public virtual string MigratedEmail
		{
			get
			{
				return this.m_MigratedEmail;
			}
			set
			{
				this.m_MigratedEmail = value;
			}
		}

		// Token: 0x06012DDD RID: 77277 RVA: 0x00740A30 File Offset: 0x0073EC30
		internal virtual string LogString()
		{
			if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
			{
				return string.Format(CultureInfo.InvariantCulture, "Mapped Name: '{0}', Mapped Key '{1}', Mapped Title: '{2}', Mapped Email: '{3}'.", new object[]
				{
					this.m_MigratedName ?? string.Empty,
					this.m_MigratedKey ?? string.Empty,
					this.m_MigratedTitle ?? string.Empty,
					this.m_MigratedEmail ?? string.Empty
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "Mapped Name: '{0}', Mapped Key '{1}', Mapped Title: '{2}'.", new object[]
			{
				this.m_MigratedName ?? string.Empty,
				this.m_MigratedKey ?? string.Empty,
				this.m_MigratedTitle ?? string.Empty
			});
		}

		// Token: 0x0400C613 RID: 50707
		private bool m_IncludesKey;

		// Token: 0x0400C614 RID: 50708
		private string m_MigratedName;

		// Token: 0x0400C615 RID: 50709
		private string m_MigratedTitle;

		// Token: 0x0400C616 RID: 50710
		private SPClaim m_MigratedNameClaim;

		// Token: 0x0400C617 RID: 50711
		private string m_MigratedKey;

		// Token: 0x0400C618 RID: 50712
		private SPClaim m_MigratedKeyClaim;

		// Token: 0x0400C619 RID: 50713
		private string m_MigratedEmail;
	}
}
