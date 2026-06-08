using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class CreateSiteColumnActionHandler : BaseActionHandler
{
	private const string FieldTypeKey = "fieldType";

	private const string InternalNameKey = "internalName";

	private const string DisplayNameKey = "displayName";

	private const string IsRequiredKey = "isRequired";

	private const string GroupKey = "group";

	private const string EnforceUniqueKey = "enforceUnique";

	public override string Verb => "createSiteColumn";

	public override bool IsWebReusable => true;

	public CreateSiteColumnActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		string objectOfDesiredType = null;
		if ((!TryToObject<string>(SafelyGetToken(action, "displayName"), out objectOfDesiredType) || objectOfDesiredType == null) && (!TryToObject<string>(SafelyGetToken(action, "internalName"), out objectOfDesiredType) || objectOfDesiredType == null))
		{
			objectOfDesiredType = string.Empty;
		}
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_CreateSiteColumn", objectOfDesiredType);
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		yield return onExecuteInternal(web, action, binaryDataDict);
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateSiteColumnActionHandler.onExecute", TaggingUtilities.ReserveTag(36443778u), TaggingUtilities.ReserveTag(36443779u), TaggingUtilities.ReserveTag(36443780u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateSiteColumn);
		try
		{
			string stringParameter = GetStringParameter("fieldType", action);
			string stringParameter2 = GetStringParameter("internalName", action);
			bool parameter = GetParameter<bool>("isRequired", action);
			if (!GetOptionalParameter<string>("group", action, out var result) || result == string.Empty)
			{
				result = null;
			}
			GetOptionalParameter<bool>("enforceUnique", action, out var result2);
			GetOptionalParameter<string>("displayName", action, out var result3);
			StageExecutionOutcome result4 = ListCreateActionHandler.AddColumnInternal(stringParameter, stringParameter2, result3, parameter, addToDefaultView: false, null, result2, result, web.Fields, base.UICulture);
			sPReliabilityMonitor.Success();
			return result4;
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36443781u), ex);
			return ex.Outcome;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36443782u), ex2);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}
}
