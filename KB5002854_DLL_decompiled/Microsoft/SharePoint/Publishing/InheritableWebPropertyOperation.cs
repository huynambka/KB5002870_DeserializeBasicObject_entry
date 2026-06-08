using System;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class InheritableWebPropertyOperation
{
	public delegate void SetWebProperty(SPWeb webToChange, SPWeb parentWeb);

	private string propInheritFlagPropertyName;

	private SetWebProperty setWebProperty;

	public InheritableWebPropertyOperation(string propInheritFlagPropertyName, SetWebProperty setWebProperty)
	{
		this.propInheritFlagPropertyName = propInheritFlagPropertyName;
		this.setWebProperty = setWebProperty;
	}

	public string PushPropertyDown(PublishingWeb startingArea, string successUrl, string failureUrl, out LongRunningOperationJob job)
	{
		return RunJob(startingArea, IsWebPropertyInheriting, MakePropertyChange, PropertyPushdownFinished, successUrl, failureUrl, shouldElevate: true, out job);
	}

	public string ResetPropertyValue(PublishingWeb startingArea, string successUrl, string failureUrl, out LongRunningOperationJob job)
	{
		return RunJob(startingArea, (LroWssAreaPropertyPushdown lro, SPWeb web) => true, ResetPropertyInheritanceChange, PropertyPushdownFinished, successUrl, failureUrl, shouldElevate: false, out job);
	}

	private bool IsWebPropertyInheriting(LroWssAreaPropertyPushdown lro, SPWeb web)
	{
		return CommonUtilities.GetBooleanProperty(web.AllProperties, propInheritFlagPropertyName, defaultValue: false);
	}

	private void ResetPropertyInheritanceChange(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(webToChange, delegate
		{
			setWebProperty(webToChange, parentWeb);
			webToChange.AllProperties[propInheritFlagPropertyName] = true.ToString();
			UpdateWeb(webToChange, lro);
		});
	}

	private void MakePropertyChange(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(webToChange, delegate
		{
			setWebProperty(webToChange, parentWeb);
			UpdateWeb(webToChange, lro);
		});
	}

	private static string RunJob(PublishingWeb startingArea, LroWssAreaPropertyPushdown.IsWebInheriting isInheriting, LroWssAreaPropertyPushdown.MakeInheritanceChange makeChange, LroWssAreaPropertyPushdown.OperationFinished operationFinished, string successUrl, string failureUrl, bool shouldElevate, out LongRunningOperationJob job)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		job = new LroWssAreaPropertyPushdown(startingArea, isInheriting, makeChange, operationFinished);
		job.NavigateWhenDoneUrl = successUrl;
		job.RetryNavigateUrl = failureUrl;
		job.RedirectWhenFinished = true;
		job.Title = Resources.GetString("LroAreaProperty");
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = job as LroWssAreaPropertyPushdown;
		lroWssAreaPropertyPushdown.ShouldElevate = shouldElevate;
		return job.Start(startingArea.Web);
	}

	private static void UpdateWeb(SPWeb webToChange, LroWssAreaPropertyPushdown lro)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			webToChange.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			lro.SetError((Exception)(object)ex2, string.Concat("<type>Web <guid>", webToChange.ID, "</guid><url>", webToChange.ServerRelativeUrl, "</url><name>", webToChange.Name, "</name>"));
			lro.OperationSuccessful = false;
		}
	}

	private static void PropertyPushdownFinished(LroWssAreaPropertyPushdown job)
	{
		_ = job.OperationSuccessful;
	}
}
