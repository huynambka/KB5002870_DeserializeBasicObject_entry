using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D1 RID: 5073
	internal class GetFeaturesState
	{
		// Token: 0x0600CAC4 RID: 51908 RVA: 0x00513698 File Offset: 0x00511898
		internal GetFeaturesState(SPFeatureScope featureScope, Guid featureId, SPSolutionLevel solutionLevel)
		{
			if (SPFeatureScope.ScopeInvalid == featureScope)
			{
				throw new ArgumentOutOfRangeException("featureScope");
			}
			if (Guid.Empty == featureId)
			{
				throw new ArgumentOutOfRangeException("featureId");
			}
			this.m_featureScope = featureScope;
			this.m_filterOnId = true;
			this.m_featureId = featureId;
			this.m_solutionLevel = solutionLevel;
		}

		// Token: 0x0600CAC5 RID: 51909 RVA: 0x005136F0 File Offset: 0x005118F0
		internal GetFeaturesState(SPFeatureScope featureScope, Guid featureId, SPSolutionLevel solutionLevel, Version featureVersion)
		{
			if (SPFeatureScope.ScopeInvalid == featureScope)
			{
				throw new ArgumentOutOfRangeException("featureScope");
			}
			if (Guid.Empty == featureId)
			{
				throw new ArgumentOutOfRangeException("featureId");
			}
			if (null == featureVersion)
			{
				throw new ArgumentNullException("featureVersion");
			}
			if (featureVersion.Major < 0 || featureVersion.Minor < 0 || featureVersion.Build < 0 || featureVersion.Revision < 0)
			{
				throw new ArgumentOutOfRangeException("version");
			}
			this.m_featureScope = featureScope;
			this.m_filterOnId = true;
			this.m_filterOnVersion = true;
			this.m_featureId = featureId;
			this.m_featureVersion = featureVersion;
			this.m_solutionLevel = solutionLevel;
		}

		// Token: 0x0600CAC6 RID: 51910 RVA: 0x005137A0 File Offset: 0x005119A0
		internal GetFeaturesState(SPFeatureScope featureScope, Guid featureId, SPSolutionLevel solutionLevel, bool needsUpgrade)
		{
			if (SPFeatureScope.ScopeInvalid == featureScope)
			{
				throw new ArgumentOutOfRangeException("featureScope");
			}
			if (Guid.Empty == featureId)
			{
				throw new ArgumentOutOfRangeException("featureId");
			}
			this.m_featureScope = featureScope;
			this.m_filterOnId = true;
			this.m_filterOnNeedsUpgrade = true;
			this.m_featureId = featureId;
			this.m_solutionLevel = solutionLevel;
			this.m_needsUpgrade = needsUpgrade;
		}

		// Token: 0x0600CAC7 RID: 51911 RVA: 0x00513805 File Offset: 0x00511A05
		internal GetFeaturesState(SPFeatureScope featureScope, SPSolutionLevel solutionLevel, bool needsUpgrade)
		{
			if (SPFeatureScope.ScopeInvalid == featureScope)
			{
				throw new ArgumentOutOfRangeException("featureScope");
			}
			this.m_featureScope = featureScope;
			this.m_solutionLevel = solutionLevel;
			this.m_filterOnNeedsUpgrade = true;
			this.m_needsUpgrade = needsUpgrade;
		}

		// Token: 0x0600CAC8 RID: 51912 RVA: 0x00513838 File Offset: 0x00511A38
		internal GetFeaturesState(SPFeatureScope scope, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel)
		{
			if (SPFeatureScope.Web != scope)
			{
				ULS.SendTraceTag(2154712U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetFeaturesState on solutions only support Web scoped features.");
				throw new ArgumentOutOfRangeException("scope");
			}
			if (solutionWebId != null)
			{
				ULS.SendTraceTag(2154713U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetFeaturesState is not supported for Solutions associated with a Web.");
				throw new ArgumentOutOfRangeException("solutionWebId");
			}
			if (SPSolutionLevel.Active != solutionLevel)
			{
				ULS.SendTraceTag(2154714U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetFeaturesState is not supported for a solutionlevel other than SPSolutionLevel.Active.");
				throw new ArgumentOutOfRangeException("solutionLevel");
			}
			this.m_featureScope = scope;
			this.m_solutionLevel = solutionLevel;
			this.m_solutionId = solutionId;
			this.m_solutionWebId = solutionWebId;
			this.m_filterOnSolution = true;
		}

		// Token: 0x17003D48 RID: 15688
		// (get) Token: 0x0600CAC9 RID: 51913 RVA: 0x005138E4 File Offset: 0x00511AE4
		internal Guid FeatureId
		{
			get
			{
				return this.m_featureId;
			}
		}

		// Token: 0x17003D49 RID: 15689
		// (get) Token: 0x0600CACA RID: 51914 RVA: 0x005138EC File Offset: 0x00511AEC
		internal Version FeatureVersion
		{
			get
			{
				return this.m_featureVersion;
			}
		}

		// Token: 0x17003D4A RID: 15690
		// (get) Token: 0x0600CACB RID: 51915 RVA: 0x005138F4 File Offset: 0x00511AF4
		internal SPFeatureScope FeatureScope
		{
			get
			{
				return this.m_featureScope;
			}
		}

		// Token: 0x17003D4B RID: 15691
		// (get) Token: 0x0600CACC RID: 51916 RVA: 0x005138FC File Offset: 0x00511AFC
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17003D4C RID: 15692
		// (get) Token: 0x0600CACD RID: 51917 RVA: 0x00513904 File Offset: 0x00511B04
		internal Guid? SolutionWebId
		{
			get
			{
				return this.m_solutionWebId;
			}
		}

		// Token: 0x17003D4D RID: 15693
		// (get) Token: 0x0600CACE RID: 51918 RVA: 0x0051390C File Offset: 0x00511B0C
		internal SPSolutionLevel SolutionLevel
		{
			get
			{
				return this.m_solutionLevel;
			}
		}

		// Token: 0x17003D4E RID: 15694
		// (get) Token: 0x0600CACF RID: 51919 RVA: 0x00513914 File Offset: 0x00511B14
		internal bool NeedsUpgrade
		{
			get
			{
				return this.m_needsUpgrade;
			}
		}

		// Token: 0x17003D4F RID: 15695
		// (get) Token: 0x0600CAD0 RID: 51920 RVA: 0x0051391C File Offset: 0x00511B1C
		internal bool FilterOnId
		{
			get
			{
				return this.m_filterOnId;
			}
		}

		// Token: 0x17003D50 RID: 15696
		// (get) Token: 0x0600CAD1 RID: 51921 RVA: 0x00513924 File Offset: 0x00511B24
		internal bool FilterOnVersion
		{
			get
			{
				return this.m_filterOnVersion;
			}
		}

		// Token: 0x17003D51 RID: 15697
		// (get) Token: 0x0600CAD2 RID: 51922 RVA: 0x0051392C File Offset: 0x00511B2C
		internal bool FilterOnNeedsUpgrade
		{
			get
			{
				return this.m_filterOnNeedsUpgrade;
			}
		}

		// Token: 0x17003D52 RID: 15698
		// (get) Token: 0x0600CAD3 RID: 51923 RVA: 0x00513934 File Offset: 0x00511B34
		internal bool FilterOnSolution
		{
			get
			{
				return this.m_filterOnSolution;
			}
		}

		// Token: 0x040082BD RID: 33469
		private Guid m_featureId;

		// Token: 0x040082BE RID: 33470
		private Version m_featureVersion;

		// Token: 0x040082BF RID: 33471
		private SPFeatureScope m_featureScope;

		// Token: 0x040082C0 RID: 33472
		private Guid m_solutionId;

		// Token: 0x040082C1 RID: 33473
		private Guid? m_solutionWebId;

		// Token: 0x040082C2 RID: 33474
		private SPSolutionLevel m_solutionLevel;

		// Token: 0x040082C3 RID: 33475
		private bool m_needsUpgrade;

		// Token: 0x040082C4 RID: 33476
		private bool m_filterOnId;

		// Token: 0x040082C5 RID: 33477
		private bool m_filterOnVersion;

		// Token: 0x040082C6 RID: 33478
		private bool m_filterOnNeedsUpgrade;

		// Token: 0x040082C7 RID: 33479
		private bool m_filterOnSolution;
	}
}
