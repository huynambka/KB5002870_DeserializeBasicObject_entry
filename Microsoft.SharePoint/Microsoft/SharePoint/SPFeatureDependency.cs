using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013CC RID: 5068
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFeatureDependency
	{
		// Token: 0x17003D3C RID: 15676
		// (get) Token: 0x0600CAAA RID: 51882 RVA: 0x00513318 File Offset: 0x00511518
		public Guid FeatureId
		{
			get
			{
				return this.m_featidDependency;
			}
		}

		// Token: 0x17003D3D RID: 15677
		// (get) Token: 0x0600CAAB RID: 51883 RVA: 0x00513320 File Offset: 0x00511520
		public Version MinimumVersion
		{
			get
			{
				return this.m_minimumVersion;
			}
		}

		// Token: 0x17003D3E RID: 15678
		// (get) Token: 0x0600CAAC RID: 51884 RVA: 0x00513328 File Offset: 0x00511528
		public SPFeatureDependencyCollection Parent
		{
			get
			{
				return this.m_featdepcollParent;
			}
		}

		// Token: 0x17003D3F RID: 15679
		// (get) Token: 0x0600CAAD RID: 51885 RVA: 0x00513330 File Offset: 0x00511530
		// (set) Token: 0x0600CAAE RID: 51886 RVA: 0x00513338 File Offset: 0x00511538
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
			set
			{
				this.m_solutionId = value;
			}
		}

		// Token: 0x17003D40 RID: 15680
		// (get) Token: 0x0600CAAF RID: 51887 RVA: 0x00513341 File Offset: 0x00511541
		// (set) Token: 0x0600CAB0 RID: 51888 RVA: 0x00513349 File Offset: 0x00511549
		internal string SolutionTitle
		{
			get
			{
				return this.m_solutionTitle;
			}
			set
			{
				this.m_solutionTitle = value;
			}
		}

		// Token: 0x17003D41 RID: 15681
		// (get) Token: 0x0600CAB1 RID: 51889 RVA: 0x00513352 File Offset: 0x00511552
		// (set) Token: 0x0600CAB2 RID: 51890 RVA: 0x0051335A File Offset: 0x0051155A
		internal string SolutionName
		{
			get
			{
				return this.m_solutionName;
			}
			set
			{
				this.m_solutionName = value;
			}
		}

		// Token: 0x17003D42 RID: 15682
		// (get) Token: 0x0600CAB3 RID: 51891 RVA: 0x00513363 File Offset: 0x00511563
		// (set) Token: 0x0600CAB4 RID: 51892 RVA: 0x0051336B File Offset: 0x0051156B
		internal string SolutionUrl
		{
			get
			{
				return this.m_solutionUrl;
			}
			set
			{
				this.m_solutionUrl = value;
			}
		}

		// Token: 0x17003D43 RID: 15683
		// (get) Token: 0x0600CAB5 RID: 51893 RVA: 0x00513374 File Offset: 0x00511574
		// (set) Token: 0x0600CAB6 RID: 51894 RVA: 0x0051337C File Offset: 0x0051157C
		internal string FeatureTitle
		{
			get
			{
				return this.m_featureTitle;
			}
			set
			{
				this.m_featureTitle = value;
			}
		}

		// Token: 0x17003D44 RID: 15684
		// (get) Token: 0x0600CAB7 RID: 51895 RVA: 0x00513385 File Offset: 0x00511585
		// (set) Token: 0x0600CAB8 RID: 51896 RVA: 0x0051338D File Offset: 0x0051158D
		internal string FeatureDescription
		{
			get
			{
				return this.m_featureDescription;
			}
			set
			{
				this.m_featureDescription = value;
			}
		}

		// Token: 0x0600CAB9 RID: 51897 RVA: 0x00513398 File Offset: 0x00511598
		internal SPFeatureDependency(SPFeatureDependencyCollection featdepcoll, XmlNode xnDependency)
		{
			string text = SPUtility.XmlGetAttrVal(xnDependency, "FeatureId");
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", new object[]
				{
					"FeatureId",
					xnDependency.Name,
					featdepcoll.Parent.Id.ToString()
				}));
			}
			this.m_featidDependency = new Guid(text);
			string text2 = SPUtility.XmlGetAttrVal(xnDependency, "MinimumVersion");
			this.m_minimumVersion = SPUtility.CanonicalizeVersion(string.IsNullOrEmpty(text2) ? null : text2);
			this.m_featdepcollParent = featdepcoll;
			SPUtility.TryParseGuid(SPUtility.XmlGetAttrVal(xnDependency, "SolutionId"), out this.m_solutionId);
			this.m_solutionTitle = SPUtility.XmlGetAttrVal(xnDependency, "SolutionTitle");
			this.m_solutionName = SPUtility.XmlGetAttrVal(xnDependency, "SolutionName");
			this.m_solutionUrl = SPUtility.XmlGetAttrVal(xnDependency, "SolutionUrl");
			this.m_featureTitle = SPUtility.XmlGetAttrVal(xnDependency, "FeatureTitle");
			this.m_featureDescription = SPUtility.XmlGetAttrVal(xnDependency, "FeatureDescription");
		}

		// Token: 0x040082A0 RID: 33440
		internal const string m_attrMinimumVersion = "MinimumVersion";

		// Token: 0x040082A1 RID: 33441
		private Guid m_featidDependency;

		// Token: 0x040082A2 RID: 33442
		private Version m_minimumVersion;

		// Token: 0x040082A3 RID: 33443
		private SPFeatureDependencyCollection m_featdepcollParent;

		// Token: 0x040082A4 RID: 33444
		private Guid m_solutionId;

		// Token: 0x040082A5 RID: 33445
		private string m_solutionTitle;

		// Token: 0x040082A6 RID: 33446
		private string m_solutionName;

		// Token: 0x040082A7 RID: 33447
		private string m_solutionUrl;

		// Token: 0x040082A8 RID: 33448
		private string m_featureTitle;

		// Token: 0x040082A9 RID: 33449
		private string m_featureDescription;
	}
}
