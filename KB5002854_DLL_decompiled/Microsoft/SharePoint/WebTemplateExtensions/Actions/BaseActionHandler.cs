using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal abstract class BaseActionHandler : IScriptActionHandler
{
	protected enum PrefabOutcomes
	{
		SUCCESS,
		UNEXPECTED,
		NOOP,
		NOT_ALL_ARGUMENTS_PRESENT,
		SOMETHING_WENT_WRONG,
		ARGUMENTS_ARE_OF_WRONG_TYPE,
		ROOT_WEB_ONLY
	}

	private CultureInfo uiCulture;

	private string webUrl;

	private ActionTrigger trigger;

	protected CultureInfo UICulture => uiCulture;

	protected ActionTrigger Trigger => trigger;

	public abstract string Verb { get; }

	public virtual bool IsWebReusable => false;

	public BaseActionHandler(ActionHandlerParameters parameters)
	{
		if (parameters == null)
		{
			uiCulture = null;
			webUrl = null;
			trigger = ActionTrigger.Default;
		}
		else
		{
			uiCulture = parameters.UICulture;
			webUrl = parameters.WebUrl;
			trigger = parameters.Trigger;
		}
	}

	public void Execute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict, Action<int, StageExecutionOutcome> updateProgress)
	{
		using SPMonitoredScope sPMonitoredScope = EngineUtilities.GetMonitoredScope(action.verb, TraceSeverity.Medium);
		int num = 0;
		foreach (StageExecutionOutcome item in onExecute(web, action, binaryDataDict))
		{
			updateProgress(num++, item);
		}
		if (sPMonitoredScope != null)
		{
			ULS.SendTraceTag(36500893u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.BaseActionHandler.Execute: Verb: {0}, Stages: {1}, SQL Query Count: {2}, Time: {3}", action.verb, num, sPMonitoredScope.m_SqlQueryCounter.TotalQueryCount, sPMonitoredScope.m_ExecutionTime.ElapsedTime.ToString());
		}
	}

	protected abstract IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict);

	public abstract ICollection<string> GetStages(ScriptAction action);

	protected bool TryToObject<T>(JToken token, out T objectOfDesiredType)
	{
		if (token != null && DoesTypeMatch(token, typeof(T)))
		{
			try
			{
				objectOfDesiredType = token.ToObject<T>();
				return true;
			}
			catch (ArgumentException)
			{
			}
		}
		objectOfDesiredType = default(T);
		return false;
	}

	protected JToken SafelyGetToken(ScriptAction action, string key)
	{
		if (action == null || action.additionalData == null || !action.additionalData.ContainsKey(key))
		{
			return null;
		}
		return action.additionalData[key];
	}

	protected Guid GetGuidParameter(string key, JToken parentToken)
	{
		return GetGuidParameterInternal(key, GetParameter<string>(key, parentToken));
	}

	protected Guid GetGuidParameter(string key, ScriptAction action)
	{
		return GetGuidParameterInternal(key, GetParameter<string>(key, action));
	}

	private Guid GetGuidParameterInternal(string key, string unparsedParameter)
	{
		if (!Guid.TryParse(unparsedParameter, out var result))
		{
			throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", key)));
		}
		if (result == Guid.Empty)
		{
			throw new ActionArgumentException(CreateParameterInvalidOutcome(UICulture, key));
		}
		return result;
	}

	protected string GetStringParameter(string key, JToken parentToken, bool allowNull = false, bool allowEmpty = false)
	{
		if (parentToken == null)
		{
			throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT));
		}
		return GetStringParameterInternal(key, parentToken[(object)key], allowNull, allowEmpty);
	}

	protected string GetStringParameter(string key, ScriptAction action, bool allowNull = false, bool allowEmpty = false)
	{
		return GetStringParameterInternal(key, SafelyGetToken(action, key), allowNull, allowEmpty);
	}

	private string GetStringParameterInternal(string key, JToken token, bool allowNull, bool allowEmpty)
	{
		string parameterInternal = GetParameterInternal<string>(key, token, allowNull);
		if (!allowEmpty && parameterInternal == string.Empty)
		{
			throw new ActionArgumentException(CreateParameterInvalidOutcome(UICulture, key));
		}
		return parameterInternal;
	}

	protected T GetParameter<T>(string key, JToken parentToken, bool allowNull = true)
	{
		if (parentToken == null)
		{
			throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT));
		}
		return GetParameterInternal<T>(key, parentToken[(object)key], allowNull);
	}

	protected T GetParameter<T>(string key, ScriptAction action, bool allowNull = true)
	{
		return GetParameterInternal<T>(key, SafelyGetToken(action, key), allowNull);
	}

	private T GetParameterInternal<T>(string key, JToken token, bool allowNull = true)
	{
		if (token == null)
		{
			throw new ActionArgumentException(CreateParameterMissingOutcome(UICulture, key));
		}
		if (!TryToObject<T>(token, out var objectOfDesiredType))
		{
			throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", key)));
		}
		if (!allowNull && objectOfDesiredType == null)
		{
			throw new ActionArgumentException(CreateParameterInvalidOutcome(UICulture, key));
		}
		return objectOfDesiredType;
	}

	protected bool GetOptionalStringParameter(string key, ScriptAction action, out string result, bool allowNull = false, bool allowEmpty = false)
	{
		JToken val = SafelyGetToken(action, key);
		if (val == null)
		{
			result = null;
			return false;
		}
		if (!TryToObject<string>(val, out result))
		{
			throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", key)));
		}
		if (!allowNull && result == null)
		{
			throw new ActionArgumentException(CreateParameterInvalidOutcome(UICulture, key));
		}
		if (!allowEmpty && result != null && result.Length == 0)
		{
			throw new ActionArgumentException(CreateParameterInvalidOutcome(UICulture, key));
		}
		return true;
	}

	protected bool GetOptionalParameter<T>(string key, JToken parentToken, out T result, bool bThrow = true)
	{
		if (parentToken == null)
		{
			result = default(T);
			return false;
		}
		return GetOptionalParameterInternal<T>(key, parentToken[(object)key], out result, bThrow);
	}

	protected bool GetOptionalParameter<T>(string key, ScriptAction action, out T result, bool bThrow = true)
	{
		return GetOptionalParameterInternal<T>(key, SafelyGetToken(action, key), out result, bThrow);
	}

	private bool GetOptionalParameterInternal<T>(string key, JToken token, out T result, bool bThrow)
	{
		if (token == null)
		{
			result = default(T);
			return false;
		}
		if (!TryToObject<T>(token, out result))
		{
			if (bThrow)
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", key)));
			}
			result = default(T);
			return false;
		}
		return true;
	}

	protected static StageExecutionOutcome CreateParameterMissingOutcome(CultureInfo uiCulture, string parameterName)
	{
		return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(uiCulture, "WebTemplateExtensionsFeature_SpecificParameterMissingException", parameterName));
	}

	protected static StageExecutionOutcome CreateResourceMissingOutcome(CultureInfo uiCulture, string parameterName)
	{
		return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(uiCulture, "WebTemplateExtensionsFeature_SpecificParameterResourceMissing", parameterName));
	}

	protected static StageExecutionOutcome CreateParameterInvalidOutcome(CultureInfo uiCulture, string parameterName)
	{
		return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(uiCulture, "WebTemplateExtensionsFeature_SpecificParameterInvalidValue", parameterName));
	}

	protected virtual StageExecutionOutcome CommonOutcomes(PrefabOutcomes outcome)
	{
		return GetCommonOutcome(outcome, UICulture);
	}

	protected static StageExecutionOutcome GetCommonOutcome(PrefabOutcomes outcome, CultureInfo cultureInfo)
	{
		switch (outcome)
		{
		case PrefabOutcomes.SUCCESS:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Success);
		case PrefabOutcomes.UNEXPECTED:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed);
		case PrefabOutcomes.NOOP:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.NoOp);
		case PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_NotAllPropertiesPresentException"));
		case PrefabOutcomes.SOMETHING_WENT_WRONG:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_Generic_UnexpectedError"));
		case PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_PropertiesAreOfWrongTypeException"));
		case PrefabOutcomes.ROOT_WEB_ONLY:
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_ActionRequiresRootWebFailure"));
		default:
		{
			string output = "Encountered an unsupported outcomes enum. This should NEVER happen and represents a coding bug.";
			ULS.SendTraceTag(22603915u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, output);
			return null;
		}
		}
	}

	protected virtual string LocalizedString(string stringKey, params object[] args)
	{
		return LocalizedString(UICulture, stringKey, args);
	}

	internal static string LocalizedString(CultureInfo culture, string stringKey, params object[] args)
	{
		if (culture != null && !string.IsNullOrEmpty(stringKey))
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core," + stringKey, "core", (uint)culture.LCID);
			if (args != null && args.Length > 0)
			{
				return string.Format(culture, localizedString, args);
			}
			return localizedString;
		}
		return string.Empty;
	}

	internal static bool DoesTypeMatch(JToken token, Type t)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		if (t.IsArray)
		{
			return (int)token.Type == 2;
		}
		if (t == typeof(string))
		{
			return (int)token.Type == 8;
		}
		if (t == typeof(int))
		{
			return (int)token.Type == 6;
		}
		if (t == typeof(bool))
		{
			return (int)token.Type == 9;
		}
		return false;
	}
}
