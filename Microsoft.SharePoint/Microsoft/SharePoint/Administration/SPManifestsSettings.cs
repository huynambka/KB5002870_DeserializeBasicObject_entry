using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Manifest;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200093F RID: 2367
	[Guid("13B87B2B-1C0C-378D-8D29-6E409C882E81")]
	internal class SPManifestsSettings : SPPersistedObject
	{
		// Token: 0x17001BCF RID: 7119
		// (get) Token: 0x06006265 RID: 25189 RVA: 0x002E4F5B File Offset: 0x002E315B
		// (set) Token: 0x06006266 RID: 25190 RVA: 0x002E4F63 File Offset: 0x002E3163
		internal string ManifestsEndpoint
		{
			get
			{
				return this.m_ManifestsEndpoint;
			}
			set
			{
				this.m_ManifestsEndpoint = value;
			}
		}

		// Token: 0x17001BD0 RID: 7120
		// (get) Token: 0x06006267 RID: 25191 RVA: 0x002E4F6C File Offset: 0x002E316C
		// (set) Token: 0x06006268 RID: 25192 RVA: 0x002E4F74 File Offset: 0x002E3174
		internal Dictionary<string, SPProjectManifestInfo> Manifests
		{
			get
			{
				return this.m_Manifests;
			}
			set
			{
				this.m_ManifestsLastUpdate = DateTime.Now;
				this.m_Manifests = value;
			}
		}

		// Token: 0x17001BD1 RID: 7121
		// (get) Token: 0x06006269 RID: 25193 RVA: 0x002E4F88 File Offset: 0x002E3188
		// (set) Token: 0x0600626A RID: 25194 RVA: 0x002E4F90 File Offset: 0x002E3190
		internal Dictionary<string, ProjectManifestInfo> ConvertedManifests { get; set; }

		// Token: 0x17001BD2 RID: 7122
		// (get) Token: 0x0600626B RID: 25195 RVA: 0x002E4F99 File Offset: 0x002E3199
		internal DateTime ManifestsLastUpdate
		{
			get
			{
				return this.m_ManifestsLastUpdate;
			}
		}

		// Token: 0x0600626C RID: 25196 RVA: 0x002E4FA1 File Offset: 0x002E31A1
		public SPManifestsSettings()
		{
		}

		// Token: 0x0600626D RID: 25197 RVA: 0x002E4FCA File Offset: 0x002E31CA
		internal SPManifestsSettings(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x17001BD3 RID: 7123
		// (get) Token: 0x0600626E RID: 25198 RVA: 0x002E4FF8 File Offset: 0x002E31F8
		internal static SPManifestsSettings Current
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
				}
				SPManifestsSettings spmanifestsSettings = local.GetChild<SPManifestsSettings>("ManifestsSettings");
				if (spmanifestsSettings == null)
				{
					spmanifestsSettings = new SPManifestsSettings("ManifestsSettings", local, Guid.NewGuid());
				}
				return spmanifestsSettings;
			}
		}

		// Token: 0x04003AA6 RID: 15014
		private const string PersistedObjectManifestsSettingsKey = "ManifestsSettings";

		// Token: 0x04003AA7 RID: 15015
		[Persisted]
		private Dictionary<string, SPProjectManifestInfo> m_Manifests = new Dictionary<string, SPProjectManifestInfo>();

		// Token: 0x04003AA8 RID: 15016
		[Persisted]
		private string m_ManifestsEndpoint = "https://manifestpwestus.cloudapp.net/api/manifest";

		// Token: 0x04003AA9 RID: 15017
		[Persisted]
		private DateTime m_ManifestsLastUpdate = DateTime.MinValue;
	}
}
