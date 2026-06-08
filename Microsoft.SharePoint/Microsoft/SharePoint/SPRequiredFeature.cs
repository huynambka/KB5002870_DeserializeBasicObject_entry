using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015F5 RID: 5621
	[Serializable]
	internal class SPRequiredFeature
	{
		// Token: 0x0600E52B RID: 58667 RVA: 0x005A0554 File Offset: 0x0059E754
		internal SPRequiredFeature(Guid id, string name, string featuredescription, Guid solutionid, string solutionname, string solutiontitle, string solutionurl, string scope, SPRequiredFeature.FailureReason errorCode)
		{
			this.ReqFeatureId = id;
			this.FeatureTitle = name;
			this.FeatureDescription = featuredescription;
			this.SolutionId = solutionid;
			this.SolutionName = solutionname;
			this.SolutionTitle = solutiontitle;
			this.SolutionUrl = solutionurl;
			this.Scope = scope;
			this.failureErrorCode = errorCode;
		}

		// Token: 0x04009021 RID: 36897
		public Guid ReqFeatureId;

		// Token: 0x04009022 RID: 36898
		public string FeatureTitle;

		// Token: 0x04009023 RID: 36899
		public string FeatureDescription;

		// Token: 0x04009024 RID: 36900
		public Guid SolutionId;

		// Token: 0x04009025 RID: 36901
		public string SolutionName;

		// Token: 0x04009026 RID: 36902
		public string SolutionUrl;

		// Token: 0x04009027 RID: 36903
		public string SolutionTitle;

		// Token: 0x04009028 RID: 36904
		public string Scope;

		// Token: 0x04009029 RID: 36905
		public SPRequiredFeature.FailureReason failureErrorCode;

		// Token: 0x020015F6 RID: 5622
		public enum FailureReason
		{
			// Token: 0x0400902B RID: 36907
			NotFound,
			// Token: 0x0400902C RID: 36908
			HiddenHasDependent,
			// Token: 0x0400902D RID: 36909
			DependentHasLowerScope,
			// Token: 0x0400902E RID: 36910
			HiddenDifferentScope,
			// Token: 0x0400902F RID: 36911
			Other = -1
		}
	}
}
