using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFeatureDependencyError
{
	internal enum SPFeatureDependencyErrorType
	{
		AutomaticNotInstalled = 0,
		AutomaticNotActivated = 1,
		Critcal = 100,
		ExplicitNotInstalled = 101,
		ExplicitNotActivated = 102,
		NotInSubscription = 103,
		ScopeMismatch = 104
	}

	internal readonly SPFeatureScope FeatureScope;

	internal readonly Guid FeatureId;

	internal readonly string FeatureDescription;

	internal readonly SPFeatureDependencyErrorType ErrorType;

	internal SPFeatureDependencyError(SPFeatureScope featureScope, Guid featureId, string featureDescription, SPFeatureDependencyErrorType errorType)
	{
		FeatureScope = featureScope;
		FeatureId = featureId;
		FeatureDescription = featureDescription;
		ErrorType = errorType;
	}

	internal string ToTableRow()
	{
		return string.Concat("<div class=\"ms-tableRow ms-verticalAlignTop ms-alignLeft \"> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ", SPHttpUtility.HtmlEncode(FeatureDescription), "</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ", SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_SPFeatureScope_" + FeatureScope)), "</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ", FeatureId, "</div> <div class=\"ms-tableCell\" style=\"padding-right: 10px;\"> ", SPHttpUtility.HtmlEncode(SPResource.GetString("WebTemplate_SPFeatureDependencyErrorType_" + ErrorType)), "</div> </div> ");
	}
}
