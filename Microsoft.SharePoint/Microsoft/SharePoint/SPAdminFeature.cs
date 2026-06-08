using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013C7 RID: 5063
	[Guid("F1D1C8DF-D82F-4a2c-A53B-A0998634353C")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPAdminFeature : SPPersistedObject
	{
		// Token: 0x0600CA5A RID: 51802 RVA: 0x0050FFE4 File Offset: 0x0050E1E4
		public SPAdminFeature()
		{
		}

		// Token: 0x17003D26 RID: 15654
		// (get) Token: 0x0600CA5B RID: 51803 RVA: 0x0050FFEC File Offset: 0x0050E1EC
		internal Guid FeatureId
		{
			get
			{
				return this.m_featid;
			}
		}

		// Token: 0x17003D27 RID: 15655
		// (get) Token: 0x0600CA5C RID: 51804 RVA: 0x0050FFF4 File Offset: 0x0050E1F4
		// (set) Token: 0x0600CA5D RID: 51805 RVA: 0x0051001C File Offset: 0x0050E21C
		internal Version FeatureVersion
		{
			get
			{
				if (!this.versionCanonicalized)
				{
					this.m_version = SPUtility.CanonicalizeVersion(this.m_version);
					this.versionCanonicalized = true;
				}
				return this.m_version;
			}
			set
			{
				this.m_version = SPUtility.CanonicalizeVersion(value);
			}
		}

		// Token: 0x17003D28 RID: 15656
		// (get) Token: 0x0600CA5E RID: 51806 RVA: 0x0051002A File Offset: 0x0050E22A
		internal Guid WebAppId
		{
			get
			{
				return this.m_guidWebApp;
			}
		}

		// Token: 0x17003D29 RID: 15657
		// (get) Token: 0x0600CA5F RID: 51807 RVA: 0x00510032 File Offset: 0x0050E232
		internal new string Properties
		{
			get
			{
				return this.m_sProperties;
			}
		}

		// Token: 0x17003D2A RID: 15658
		// (get) Token: 0x0600CA60 RID: 51808 RVA: 0x0051003C File Offset: 0x0050E23C
		internal int Hash
		{
			get
			{
				if (this.FeatureVersion != null)
				{
					return this.FeatureVersion.GetHashCode() ^ this.FeatureId.GetHashCode();
				}
				return this.FeatureId.GetHashCode();
			}
		}

		// Token: 0x0600CA61 RID: 51809 RVA: 0x0051008C File Offset: 0x0050E28C
		internal SPAdminFeature(SPPersistedObject objParent, SPFeature feat, Guid guidWebApp)
			: base("", objParent)
		{
			SPFeatureScope scope = feat.Definition.Scope;
			this.m_featid = feat.DefinitionId;
			this.m_guidWebApp = guidWebApp;
			this.m_sProperties = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(feat.Properties);
			base.Name = SPAdminFeature.BuildAdminFeatureName(feat.DefinitionId, guidWebApp);
			this.m_version = feat.Version;
		}

		// Token: 0x0600CA62 RID: 51810 RVA: 0x005100F4 File Offset: 0x0050E2F4
		internal static string BuildAdminFeatureName(Guid featid, Guid guidWebApp)
		{
			return string.Format(CultureInfo.InvariantCulture, "Feature/{0}/{1}", new object[]
			{
				featid.ToString(),
				guidWebApp.ToString()
			});
		}

		// Token: 0x0600CA63 RID: 51811 RVA: 0x0051013A File Offset: 0x0050E33A
		internal void CommitPropertiesFromXml(string xmlProperties)
		{
			this.m_sProperties = xmlProperties;
			base.Update();
		}

		// Token: 0x04008287 RID: 33415
		private bool versionCanonicalized;

		// Token: 0x04008288 RID: 33416
		[Persisted]
		private Guid m_featid;

		// Token: 0x04008289 RID: 33417
		[Persisted]
		private Guid m_guidWebApp;

		// Token: 0x0400828A RID: 33418
		[Persisted]
		private string m_sProperties;

		// Token: 0x0400828B RID: 33419
		[Persisted]
		private Version m_version;
	}
}
