using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class AssociateExtensionActionHandler : BaseActionHandler
{
	private const string CLIENT_SIDE_COMPONENT_PROPERTIES_KEY = "clientSideComponentProperties";

	private const string CLIENT_SIDE_COMPONENT_ID_KEY = "clientSideComponentId";

	private const string TITLE_KEY = "title";

	private const string LOCATION_KEY = "location";

	private const string SCOPE_KEY = "scope";

	private const string REGISTRATION_ID_KEY = "registrationId";

	private const string REGISTRATION_TYPE_KEY = "registrationType";

	private const string SITE_SCOPE_VALUE = "Site";

	private const string WEB_SCOPE_VALUE = "Web";

	public override string Verb => "associateExtension";

	public override bool IsWebReusable => true;

	public AssociateExtensionActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		GetOptionalParameter<string>("title", action, out var result, bThrow: false);
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_AssociateSPFXExtension", result);
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		yield return onExecuteInternal(web, action, binaryDataDict);
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AssociateSPFXExtension", TaggingUtilities.ReserveTag(36828438u), TaggingUtilities.ReserveTag(36828439u), TaggingUtilities.ReserveTag(36828440u));
		try
		{
			GetOptionalParameter<string>("clientSideComponentProperties", action, out var result);
			GetOptionalParameter<string>("registrationId", action, out var result2);
			SPUserCustomActionRegistrationType result3 = SPUserCustomActionRegistrationType.None;
			if (GetOptionalParameter<string>("registrationType", action, out var result4) && !string.IsNullOrEmpty(result4) && !Enum.TryParse<SPUserCustomActionRegistrationType>(result4, out result3))
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(base.UICulture, "registrationType"));
			}
			string stringParameter = GetStringParameter("title", action);
			string stringParameter2 = GetStringParameter("location", action);
			string stringParameter3 = GetStringParameter("scope", action);
			Guid guidParameter = GetGuidParameter("clientSideComponentId", action);
			SPUserCustomActionCollection userCustomActions;
			if (string.Equals(stringParameter3, "Site", StringComparison.OrdinalIgnoreCase))
			{
				if (!web.IsRootWeb)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828441u), "AssociateSPFXExtension.onExecute: Web is not rootweb");
					return CommonOutcomes(PrefabOutcomes.ROOT_WEB_ONLY);
				}
				userCustomActions = web.Site.UserCustomActions;
			}
			else
			{
				if (!string.Equals(stringParameter3, "Web", StringComparison.OrdinalIgnoreCase))
				{
					throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(base.UICulture, "scope"));
				}
				userCustomActions = web.UserCustomActions;
			}
			SPUserCustomAction sPUserCustomAction = null;
			foreach (SPUserCustomAction item in (IEnumerable<SPUserCustomAction>)userCustomActions)
			{
				if (item.ClientSideComponentId == guidParameter)
				{
					sPUserCustomAction = item;
					break;
				}
			}
			if (sPUserCustomAction == null)
			{
				sPUserCustomAction = userCustomActions.Add();
				sPUserCustomAction.ClientSideComponentId = guidParameter;
			}
			sPUserCustomAction.Title = stringParameter;
			sPUserCustomAction.Location = stringParameter2;
			sPUserCustomAction.ClientSideComponentProperties = result;
			sPUserCustomAction.RegistrationId = result2;
			sPUserCustomAction.RegistrationType = result3;
			sPUserCustomAction.Update();
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828442u), ex);
			return ex.Outcome;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36828443u), ex2);
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
	}
}
