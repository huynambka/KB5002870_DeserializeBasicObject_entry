using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class ThemeApplyActionHandler : BaseActionHandler
{
	private const string ThemeNameKey = "themeName";

	private IThemeManager _themeManager;

	public override string Verb => "applyTheme";

	public override bool IsWebReusable => false;

	public ThemeApplyActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public ThemeApplyActionHandler(ActionHandlerParameters parameters, IThemeManager themeManager)
		: base(parameters)
	{
		_themeManager = themeManager;
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		if (!TryToObject<string>(SafelyGetToken(action, "themeName"), out var objectOfDesiredType) || objectOfDesiredType == null)
		{
			objectOfDesiredType = string.Empty;
		}
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_ThemeApply", objectOfDesiredType);
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ApplyThemeActionHandler.onExecute", TaggingUtilities.ReserveTag(22857687u), TaggingUtilities.ReserveTag(22857688u), TaggingUtilities.ReserveTag(22857689u));
		string text = null;
		try
		{
			string stringParameter = GetStringParameter("themeName", action);
			IThemeManager themeManager;
			if (_themeManager != null)
			{
				themeManager = _themeManager;
			}
			else
			{
				if (web == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22857692u), "ApplyThemeActionHandler.onExecute: Web was null");
					return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
				}
				themeManager = SPThemeManager.GetThemeManager(web);
			}
			SPThemeManager.JsonTheme tenantTheme = themeManager.GetTenantTheme(stringParameter);
			if (tenantTheme == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22857693u), "ApplyThemeActionHandler.onExecute: could not load theme");
				return new StageExecutionOutcome[1]
				{
					new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_Theme_NotFound", stringParameter))
				};
			}
			text = themeManager.ApplyTheme(tenantTheme.name, tenantTheme.themeJson);
		}
		catch (InvalidOperationException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738898u), ex);
			return new StageExecutionOutcome[1]
			{
				new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_Theme_Invalid"))
			};
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22857694u), ex2);
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG) };
		}
		if (string.IsNullOrEmpty(text))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22857695u), "ApplyThemeActionHandler.onExecute: Failed to apply theme");
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG) };
		}
		sPReliabilityMonitor.Success();
		return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SUCCESS) };
	}
}
