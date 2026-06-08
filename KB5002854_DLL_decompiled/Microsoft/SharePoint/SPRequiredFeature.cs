using System;

namespace Microsoft.SharePoint;

[Serializable]
internal class SPRequiredFeature
{
	public enum FailureReason
	{
		NotFound = 0,
		HiddenHasDependent = 1,
		DependentHasLowerScope = 2,
		HiddenDifferentScope = 3,
		Other = -1
	}

	public Guid ReqFeatureId;

	public string FeatureTitle;

	public string FeatureDescription;

	public Guid SolutionId;

	public string SolutionName;

	public string SolutionUrl;

	public string SolutionTitle;

	public string Scope;

	public FailureReason failureErrorCode;

	internal SPRequiredFeature(Guid id, string name, string featuredescription, Guid solutionid, string solutionname, string solutiontitle, string solutionurl, string scope, FailureReason errorCode)
	{
		ReqFeatureId = id;
		FeatureTitle = name;
		FeatureDescription = featuredescription;
		SolutionId = solutionid;
		SolutionName = solutionname;
		SolutionTitle = solutiontitle;
		SolutionUrl = solutionurl;
		Scope = scope;
		failureErrorCode = errorCode;
	}
}
