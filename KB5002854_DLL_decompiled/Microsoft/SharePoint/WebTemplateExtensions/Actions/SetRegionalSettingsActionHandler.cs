using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class SetRegionalSettingsActionHandler : BaseActionHandler
{
	private const string TimeZoneKey = "timeZone";

	private const string LocaleKey = "locale";

	private const string SortOrderKey = "sortOrder";

	private const string HourFormatKey = "hourFormat";

	public override string Verb => "setRegionalSettings";

	public override bool IsWebReusable => true;

	public SetRegionalSettingsActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_SetRegionalSettings");
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SetRegionalSettingsActionHandler.onExecute", TaggingUtilities.ReserveTag(36714374u), TaggingUtilities.ReserveTag(36714375u), TaggingUtilities.ReserveTag(36714376u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_SetRegionalSettings);
		try
		{
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36714377u), "SetRegionalSettingsActionHandler.onExecute: Web was null");
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
			}
			SPRegionalSettings regionalSettings = web.RegionalSettings;
			if (GetOptionalParameter<int>("timeZone", action, out var result))
			{
				if (result < 2 || result > 84 || result == 52)
				{
					throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
				}
				regionalSettings.TimeZone.ID = (ushort)result;
			}
			if (GetOptionalParameter<int>("locale", action, out var result2))
			{
				try
				{
					CultureInfo locale = new CultureInfo(result2);
					web.Locale = locale;
				}
				catch (InvalidOperationException)
				{
					throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
				}
			}
			int parameter = GetParameter<int>("sortOrder", action);
			if (parameter >= 0 && parameter <= 38)
			{
				regionalSettings.Collation = (short)parameter;
				if (GetOptionalParameter<string>("hourFormat", action, out var result3))
				{
					if (result3 == "12")
					{
						regionalSettings.Time24 = false;
					}
					else
					{
						if (!(result3 == "24"))
						{
							throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
						}
						regionalSettings.Time24 = true;
					}
				}
				web.Update();
				sPReliabilityMonitor.Success();
				return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.SUCCESS) };
			}
			throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36500929u), ex2);
			return new StageExecutionOutcome[1] { ex2.Outcome };
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36714379u), ex3);
			return new StageExecutionOutcome[1] { CommonOutcomes(PrefabOutcomes.UNEXPECTED) };
		}
	}
}
