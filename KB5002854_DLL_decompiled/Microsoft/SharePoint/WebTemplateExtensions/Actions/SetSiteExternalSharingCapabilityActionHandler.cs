using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class SetSiteExternalSharingCapabilityActionHandler : BaseActionHandler
{
	private const string CapabilityKey = "capability";

	private const string DisabledValue = "Disabled";

	private const string ExistingExternalUserSharingOnlyValue = "ExistingExternalUserSharingOnly";

	private const string ExternalUserSharingOnlyValue = "ExternalUserSharingOnly";

	private const string ExternalUserAndGuestSharingValue = "ExternalUserAndGuestSharing";

	public override string Verb => "setSiteExternalSharingCapability";

	public override bool IsWebReusable => true;

	public SetSiteExternalSharingCapabilityActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_SetSiteExternalSharingCapability");
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		yield return onExecuteInternal(web, action, binaryDataDict);
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SetSiteSharingCapabilityActionHandler.onExecute", TaggingUtilities.ReserveTag(35682312u), TaggingUtilities.ReserveTag(35682313u), TaggingUtilities.ReserveTag(35682314u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_SetSiteExternalSharingCapability);
		try
		{
			JToken val = SafelyGetToken(action, "capability");
			uint tag = TaggingUtilities.ReserveTag(35682315u);
			if (val == null)
			{
				sPReliabilityMonitor.ExpectedFailure(tag, "invalid argument capability");
				return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
			}
			if (!TryToObject<string>(val, out var objectOfDesiredType) || objectOfDesiredType == null)
			{
				sPReliabilityMonitor.ExpectedFailure(tag, "invalid argument capability");
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			if (!web.IsRootWeb)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35682316u), "Requires root web");
				return CommonOutcomes(PrefabOutcomes.ROOT_WEB_ONLY);
			}
			SPSite site = web.Site;
			switch (objectOfDesiredType)
			{
			case "Disabled":
				site.ShareByEmailEnabled = false;
				site.ShareByLinkEnabled = false;
				site.AllowGuestUserSignIn = false;
				break;
			case "ExistingExternalUserSharingOnly":
				site.ShareByEmailEnabled = false;
				site.ShareByLinkEnabled = false;
				site.AllowGuestUserSignIn = true;
				break;
			case "ExternalUserSharingOnly":
				site.ShareByEmailEnabled = true;
				site.ShareByLinkEnabled = false;
				site.AllowGuestUserSignIn = true;
				break;
			case "ExternalUserAndGuestSharing":
				site.ShareByEmailEnabled = true;
				site.ShareByLinkEnabled = true;
				site.AllowGuestUserSignIn = true;
				break;
			default:
				sPReliabilityMonitor.ExpectedFailure(tag, "invalid argument capability");
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(35682317u), ex);
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
	}
}
