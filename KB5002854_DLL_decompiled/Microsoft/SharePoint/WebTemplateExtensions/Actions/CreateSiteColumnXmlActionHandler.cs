using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class CreateSiteColumnXmlActionHandler : BaseActionHandler
{
	private const string SchemaXmlKey = "schemaXml";

	private const string PushChangesKey = "pushChanges";

	public override string Verb => "createSiteColumnXml";

	public override bool IsWebReusable => true;

	public CreateSiteColumnXmlActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		string text = null;
		if (GetOptionalParameter<string>("schemaXml", action, out var result, bThrow: false) && !string.IsNullOrEmpty(result))
		{
			text = ListCreateActionHandler.GetInternalNameFromFieldXml(result);
		}
		return new string[1] { LocalizedString("WebTemplateExtensionsFeature_Desc_CreateSiteColumnXML", text ?? string.Empty) };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		return new StageExecutionOutcome[1] { onExecuteInternal(web, action, binaryDataDict) };
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateSiteColumnXmlActionHandler.onExecute", TaggingUtilities.ReserveTag(36992194u), TaggingUtilities.ReserveTag(36992195u), TaggingUtilities.ReserveTag(36992196u));
		try
		{
			string stringParameter = GetStringParameter("schemaXml", action);
			string internalNameFromFieldXml = ListCreateActionHandler.GetInternalNameFromFieldXml(stringParameter);
			if (string.IsNullOrEmpty(internalNameFromFieldXml))
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_Desc_AddFieldToListXMLInvalid")));
			}
			if (!GetOptionalParameter<bool>("pushChanges", action, out var result))
			{
				result = true;
			}
			SPField sPField = null;
			try
			{
				sPField = web.Fields.GetFieldByInternalName(internalNameFromFieldXml);
			}
			catch (ArgumentException)
			{
			}
			if (sPField == null)
			{
				web.Fields.AddFieldAsXml(stringParameter, addToDefaultView: false, SPAddFieldOptions.AddFieldInternalNameHint);
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			bool flag = false;
			if (!string.Equals(sPField.SchemaXml, stringParameter))
			{
				sPField.SchemaXml = stringParameter;
				sPField.Update(result);
				flag = true;
			}
			sPReliabilityMonitor.Success();
			if (flag)
			{
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			return CommonOutcomes(PrefabOutcomes.NOOP);
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36992197u), ex2);
			return ex2.Outcome;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36992198u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}
}
