using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class FeatureActivateActionHandler : BaseActionHandler
{
	private const string FeatureIdKey = "featureId";

	public override string Verb => "activateSPFeature";

	public override bool IsWebReusable => true;

	public FeatureActivateActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		Guid result = Guid.Empty;
		if (TryToObject<string>(SafelyGetToken(action, "featureId"), out var objectOfDesiredType) && objectOfDesiredType != null && Guid.TryParse(objectOfDesiredType, out result) && result != Guid.Empty)
		{
			return new string[1] { LocalizedString("WTE_FeatureActivateAction_Name", result) };
		}
		return new string[1] { LocalizedString("WTE_FeatureActivateAction_Name", string.Empty) };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor actionMonitor = new SPReliabilityMonitor("WTE_FeatureActivateAction", TaggingUtilities.ReserveTag(22111391u), TaggingUtilities.ReserveTag(22111392u), TaggingUtilities.ReserveTag(22111393u));
		if (web == null)
		{
			actionMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22111394u), "WTE_FeatureActivateAction: Web was null");
			yield return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
			yield break;
		}
		Guid featureGuid = Guid.Empty;
		bool failed = false;
		JToken token = SafelyGetToken(action, "featureId");
		string strGuid;
		if (token == null)
		{
			actionMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179156u), "Missing argument featureGuid");
			yield return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		else if (!TryToObject<string>(token, out strGuid) || strGuid == null)
		{
			actionMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179157u), "Incorrect type featureGuid");
			yield return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		else if (Guid.TryParse(strGuid, out featureGuid) && featureGuid != Guid.Empty)
		{
			if (web.Features[featureGuid] == null)
			{
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						web.Features.Add(featureGuid);
					}
				}
				catch (Exception ex)
				{
					actionMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816258u), ex);
					failed = true;
				}
			}
			if (failed)
			{
				yield return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
				yield break;
			}
			actionMonitor.Success();
			yield return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		else
		{
			actionMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22816259u), "FeatureActivateActionHandler.OnExecute: Invalid feature guid");
			yield return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
	}
}
