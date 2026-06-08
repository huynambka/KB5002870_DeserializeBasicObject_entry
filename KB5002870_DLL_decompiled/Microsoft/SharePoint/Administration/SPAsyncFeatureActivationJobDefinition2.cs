using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

internal class SPAsyncFeatureActivationJobDefinition2 : SPAsyncFeatureActivationJobDefinition
{
	internal new const string DefaultName = "job-async-feature-activation2";

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinition2TimerJobTitle");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinition2TimerJobDescription");

	public override int BatchFetchLimit => 5;

	public SPAsyncFeatureActivationJobDefinition2()
	{
	}

	public SPAsyncFeatureActivationJobDefinition2(SPWebApplication webApplication)
		: base("job-async-feature-activation2", webApplication)
	{
	}

	public SPAsyncFeatureActivationJobDefinition2(string displayName, SPWebApplication webApplication)
		: base(displayName, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType;
	}
}
