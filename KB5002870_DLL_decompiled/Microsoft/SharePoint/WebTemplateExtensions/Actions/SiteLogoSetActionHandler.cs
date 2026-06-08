using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class SiteLogoSetActionHandler : BaseActionHandler
{
	private const string URLKey = "url";

	public override string Verb => "setSiteLogo";

	public override bool IsWebReusable => true;

	public SiteLogoSetActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_SetSiteLogo");
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteLogoSetActionHandler.onExecute", TaggingUtilities.ReserveTag(24958092u), TaggingUtilities.ReserveTag(24958093u), TaggingUtilities.ReserveTag(24958094u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_SiteLogoSet);
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24958095u), "SiteLogoSetActionHandler.onExecute: Web was null");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
			}
			if (web.Site.GroupId != Guid.Empty)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513864u), "SiteLogoSetActionHandler.onExecute: Unable to set logo on group-connected site");
				return new StageExecutionOutcome[1]
				{
					new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_SetSiteLogo_GroupError"))
				};
			}
			JToken val = SafelyGetToken(action, "url");
			if (val == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179168u), "Missing argument url");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT) };
			}
			if (!TryToObject<string>(val, out var objectOfDesiredType) || string.IsNullOrWhiteSpace(objectOfDesiredType))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179169u), "Incorrect type url");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
			}
			Uri uri = ((objectOfDesiredType[0] != '/') ? new Uri(objectOfDesiredType, UriKind.Absolute) : new Uri(objectOfDesiredType, UriKind.Relative));
			web.SiteLogoUrl = uri.ToString();
			web.Update();
			sPReliabilityMonitor.Success();
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SUCCESS) };
		}
		catch (UriFormatException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24958096u), ex);
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24958097u), ex2);
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
		}
	}
}
