using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class HubSiteSetActionHandler : BaseActionHandler
{
	private const string HubSiteIdKey = "hubSiteId";

	private const string NameKey = "name";

	public override string Verb => "joinHubSite";

	public override bool IsWebReusable => false;

	public HubSiteSetActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		if (GetOptionalParameter<string>("name", action, out var result, bThrow: false) && !string.IsNullOrEmpty(result))
		{
			return new string[1] { LocalizedString("WebTemplateExtensionsFeature_Desc_SiteHubSetWithName", result) };
		}
		return new string[1] { LocalizedString("WebTemplateExtensionsFeature_Desc_SiteHubSet") };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HubSiteSetActionHandler.onExecute", TaggingUtilities.ReserveTag(24966371u), TaggingUtilities.ReserveTag(24966400u), TaggingUtilities.ReserveTag(24966401u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_JoinHubSite);
		try
		{
			JToken val = SafelyGetToken(action, "hubSiteId");
			if (val == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179160u), "Missing argument hubSiteId");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT) };
			}
			if (!TryToObject<string>(val, out var objectOfDesiredType) || objectOfDesiredType == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179161u), "Incorrect type hubSiteId");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RunSiteDesignScriptOnHubSiteJoin) && base.Trigger == ActionTrigger.JoinHubSite)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37030085u), "HubSiteSetActionHandler.onExecute: Unexpected context");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
			}
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24966403u), "HubSiteSetActionHandler.onExecute: Web was null");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
			}
			if (!web.IsRootWeb)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24966404u), "HubSiteSetActionHandler.onExecute: Web is not rootweb");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.ROOT_WEB_ONLY) };
			}
			if (!Guid.TryParse(objectOfDesiredType, out var hubSiteId))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24966405u), "HubSiteSetActionHandler.onExecute: target wrong type");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(web.Url);
				sPSite.JoinHubSite(hubSiteId);
			});
			sPReliabilityMonitor.Success();
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SUCCESS) };
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24966406u), ex);
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
		}
	}
}
