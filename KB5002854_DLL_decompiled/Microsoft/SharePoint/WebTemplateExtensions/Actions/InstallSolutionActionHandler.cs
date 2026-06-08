using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class InstallSolutionActionHandler : BaseActionHandler
{
	private const string IDKey = "id";

	private const string NameKey = "name";

	private static readonly Guid UseSolutionNameKillSwitch = new Guid("22c76832-a946-4809-a486-69daea16104a");

	public override string Verb => "installSolution";

	public override bool IsWebReusable => false;

	public InstallSolutionActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		if (!SPKillSwitch.IsActivated(UseSolutionNameKillSwitch, "4/16/2018", "UseSolutionName") && GetOptionalParameter<string>("name", action, out var result, bThrow: false) && !string.IsNullOrEmpty(result))
		{
			return new string[1] { LocalizedString("WebTemplateExtensionsFeature_Desc_InstallNamedSPFXSolution", result) };
		}
		return new string[1] { LocalizedString("WebTemplateExtensionsFeature_Desc_InstallSPFXSolution") };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("InstallSPFXSolution.onExecute", TaggingUtilities.ReserveTag(36992199u), TaggingUtilities.ReserveTag(36992200u), TaggingUtilities.ReserveTag(36992201u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_InstallSPFXSolution);
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36992202u), "InstallSPFXSolutionActionHandler.onExecute: Web was null");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
			}
			JToken val = SafelyGetToken(action, "id");
			uint tag = TaggingUtilities.ReserveTag(36992203u);
			if (val == null)
			{
				sPReliabilityMonitor.ExpectedFailure(tag, "Missing argument id");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT) };
			}
			if (!TryToObject<string>(val, out var objectOfDesiredType) || string.IsNullOrWhiteSpace(objectOfDesiredType))
			{
				sPReliabilityMonitor.ExpectedFailure(tag, "Incorrect type id");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
			}
			Guid result = Guid.Empty;
			if (Guid.TryParse(objectOfDesiredType, out result) && result != Guid.Empty)
			{
				objectOfDesiredType = result.ToString("D");
			}
			SPCorporateCatalogAppMetadata sPCorporateCatalogAppMetadata = null;
			try
			{
				sPCorporateCatalogAppMetadata = web.TenantAppCatalog.Client_AvailableApps.GetById(objectOfDesiredType);
			}
			catch (ResourceNotFoundException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36992204u), ex);
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG) };
			}
			sPCorporateCatalogAppMetadata.Install(web, allowLegacyApps: false);
			sPReliabilityMonitor.Success();
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SUCCESS) };
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36992205u), ex2);
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
		}
	}
}
