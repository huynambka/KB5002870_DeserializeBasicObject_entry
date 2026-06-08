using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E0 RID: 14560
	internal abstract class BaseActionHandler : IScriptActionHandler
	{
		// Token: 0x1700A965 RID: 43365
		// (get) Token: 0x06021B8A RID: 138122 RVA: 0x00BBF626 File Offset: 0x00BBD826
		protected CultureInfo UICulture
		{
			get
			{
				return this.uiCulture;
			}
		}

		// Token: 0x1700A966 RID: 43366
		// (get) Token: 0x06021B8B RID: 138123 RVA: 0x00BBF62E File Offset: 0x00BBD82E
		protected ActionTrigger Trigger
		{
			get
			{
				return this.trigger;
			}
		}

		// Token: 0x1700A967 RID: 43367
		// (get) Token: 0x06021B8C RID: 138124
		public abstract string Verb { get; }

		// Token: 0x1700A968 RID: 43368
		// (get) Token: 0x06021B8D RID: 138125 RVA: 0x00BBF636 File Offset: 0x00BBD836
		public virtual bool IsWebReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06021B8E RID: 138126 RVA: 0x00BBF63C File Offset: 0x00BBD83C
		public BaseActionHandler(ActionHandlerParameters parameters)
		{
			if (parameters == null)
			{
				this.uiCulture = null;
				this.webUrl = null;
				this.trigger = ActionTrigger.Default;
				return;
			}
			this.uiCulture = parameters.UICulture;
			this.webUrl = parameters.WebUrl;
			this.trigger = parameters.Trigger;
		}

		// Token: 0x06021B8F RID: 138127 RVA: 0x00BBF68C File Offset: 0x00BBD88C
		public void Execute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict, Action<int, StageExecutionOutcome> updateProgress)
		{
			using (SPMonitoredScope monitoredScope = EngineUtilities.GetMonitoredScope(action.verb, TraceSeverity.Medium))
			{
				int num = 0;
				foreach (StageExecutionOutcome stageExecutionOutcome in this.onExecute(web, action, binaryDataDict))
				{
					updateProgress(num++, stageExecutionOutcome);
				}
				if (monitoredScope != null)
				{
					ULS.SendTraceTag(36500893U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.BaseActionHandler.Execute: Verb: {0}, Stages: {1}, SQL Query Count: {2}, Time: {3}", new object[]
					{
						action.verb,
						num,
						monitoredScope.m_SqlQueryCounter.TotalQueryCount,
						monitoredScope.m_ExecutionTime.ElapsedTime.ToString()
					});
				}
			}
		}

		// Token: 0x06021B90 RID: 138128
		protected abstract IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict);

		// Token: 0x06021B91 RID: 138129
		public abstract ICollection<string> GetStages(ScriptAction action);

		// Token: 0x06021B92 RID: 138130 RVA: 0x00BBF774 File Offset: 0x00BBD974
		protected bool TryToObject<T>(JToken token, out T objectOfDesiredType)
		{
			if (token != null && BaseActionHandler.DoesTypeMatch(token, typeof(T)))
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

		// Token: 0x06021B93 RID: 138131 RVA: 0x00BBF7C4 File Offset: 0x00BBD9C4
		protected JToken SafelyGetToken(ScriptAction action, string key)
		{
			if (action == null || action.additionalData == null || !action.additionalData.ContainsKey(key))
			{
				return null;
			}
			return action.additionalData[key];
		}

		// Token: 0x06021B94 RID: 138132 RVA: 0x00BBF7ED File Offset: 0x00BBD9ED
		protected Guid GetGuidParameter(string key, JToken parentToken)
		{
			return this.GetGuidParameterInternal(key, this.GetParameter<string>(key, parentToken, true));
		}

		// Token: 0x06021B95 RID: 138133 RVA: 0x00BBF7FF File Offset: 0x00BBD9FF
		protected Guid GetGuidParameter(string key, ScriptAction action)
		{
			return this.GetGuidParameterInternal(key, this.GetParameter<string>(key, action, true));
		}

		// Token: 0x06021B96 RID: 138134 RVA: 0x00BBF814 File Offset: 0x00BBDA14
		private Guid GetGuidParameterInternal(string key, string unparsedParameter)
		{
			Guid guid;
			if (!Guid.TryParse(unparsedParameter, out guid))
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", new object[] { key })));
			}
			if (guid == Guid.Empty)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(this.UICulture, key));
			}
			return guid;
		}

		// Token: 0x06021B97 RID: 138135 RVA: 0x00BBF86E File Offset: 0x00BBDA6E
		protected string GetStringParameter(string key, JToken parentToken, bool allowNull = false, bool allowEmpty = false)
		{
			if (parentToken == null)
			{
				throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT));
			}
			return this.GetStringParameterInternal(key, parentToken[key], allowNull, allowEmpty);
		}

		// Token: 0x06021B98 RID: 138136 RVA: 0x00BBF891 File Offset: 0x00BBDA91
		protected string GetStringParameter(string key, ScriptAction action, bool allowNull = false, bool allowEmpty = false)
		{
			return this.GetStringParameterInternal(key, this.SafelyGetToken(action, key), allowNull, allowEmpty);
		}

		// Token: 0x06021B99 RID: 138137 RVA: 0x00BBF8A8 File Offset: 0x00BBDAA8
		private string GetStringParameterInternal(string key, JToken token, bool allowNull, bool allowEmpty)
		{
			string parameterInternal = this.GetParameterInternal<string>(key, token, allowNull);
			if (!allowEmpty && parameterInternal == string.Empty)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(this.UICulture, key));
			}
			return parameterInternal;
		}

		// Token: 0x06021B9A RID: 138138 RVA: 0x00BBF8E3 File Offset: 0x00BBDAE3
		protected T GetParameter<T>(string key, JToken parentToken, bool allowNull = true)
		{
			if (parentToken == null)
			{
				throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT));
			}
			return this.GetParameterInternal<T>(key, parentToken[key], allowNull);
		}

		// Token: 0x06021B9B RID: 138139 RVA: 0x00BBF904 File Offset: 0x00BBDB04
		protected T GetParameter<T>(string key, ScriptAction action, bool allowNull = true)
		{
			return this.GetParameterInternal<T>(key, this.SafelyGetToken(action, key), allowNull);
		}

		// Token: 0x06021B9C RID: 138140 RVA: 0x00BBF918 File Offset: 0x00BBDB18
		private T GetParameterInternal<T>(string key, JToken token, bool allowNull = true)
		{
			if (token == null)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterMissingOutcome(this.UICulture, key));
			}
			T t;
			if (!this.TryToObject<T>(token, out t))
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", new object[] { key })));
			}
			if (!allowNull && t == null)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(this.UICulture, key));
			}
			return t;
		}

		// Token: 0x06021B9D RID: 138141 RVA: 0x00BBF988 File Offset: 0x00BBDB88
		protected bool GetOptionalStringParameter(string key, ScriptAction action, out string result, bool allowNull = false, bool allowEmpty = false)
		{
			JToken jtoken = this.SafelyGetToken(action, key);
			if (jtoken == null)
			{
				result = null;
				return false;
			}
			if (!this.TryToObject<string>(jtoken, out result))
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", new object[] { key })));
			}
			if (!allowNull && result == null)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(this.UICulture, key));
			}
			if (!allowEmpty && result != null && result.Length == 0)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(this.UICulture, key));
			}
			return true;
		}

		// Token: 0x06021B9E RID: 138142 RVA: 0x00BBFA11 File Offset: 0x00BBDC11
		protected bool GetOptionalParameter<T>(string key, JToken parentToken, out T result, bool bThrow = true)
		{
			if (parentToken == null)
			{
				result = default(T);
				return false;
			}
			return this.GetOptionalParameterInternal<T>(key, parentToken[key], out result, bThrow);
		}

		// Token: 0x06021B9F RID: 138143 RVA: 0x00BBFA30 File Offset: 0x00BBDC30
		protected bool GetOptionalParameter<T>(string key, ScriptAction action, out T result, bool bThrow = true)
		{
			return this.GetOptionalParameterInternal<T>(key, this.SafelyGetToken(action, key), out result, bThrow);
		}

		// Token: 0x06021BA0 RID: 138144 RVA: 0x00BBFA44 File Offset: 0x00BBDC44
		private bool GetOptionalParameterInternal<T>(string key, JToken token, out T result, bool bThrow)
		{
			if (token == null)
			{
				result = default(T);
				return false;
			}
			if (this.TryToObject<T>(token, out result))
			{
				return true;
			}
			if (bThrow)
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_SpecificParameterWrongTypeException", new object[] { key })));
			}
			result = default(T);
			return false;
		}

		// Token: 0x06021BA1 RID: 138145 RVA: 0x00BBFA98 File Offset: 0x00BBDC98
		protected static StageExecutionOutcome CreateParameterMissingOutcome(CultureInfo uiCulture, string parameterName)
		{
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_SpecificParameterMissingException", new object[] { parameterName }));
		}

		// Token: 0x06021BA2 RID: 138146 RVA: 0x00BBFAC4 File Offset: 0x00BBDCC4
		protected static StageExecutionOutcome CreateResourceMissingOutcome(CultureInfo uiCulture, string parameterName)
		{
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_SpecificParameterResourceMissing", new object[] { parameterName }));
		}

		// Token: 0x06021BA3 RID: 138147 RVA: 0x00BBFAF0 File Offset: 0x00BBDCF0
		protected static StageExecutionOutcome CreateParameterInvalidOutcome(CultureInfo uiCulture, string parameterName)
		{
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_SpecificParameterInvalidValue", new object[] { parameterName }));
		}

		// Token: 0x06021BA4 RID: 138148 RVA: 0x00BBFB1A File Offset: 0x00BBDD1A
		protected virtual StageExecutionOutcome CommonOutcomes(BaseActionHandler.PrefabOutcomes outcome)
		{
			return BaseActionHandler.GetCommonOutcome(outcome, this.UICulture);
		}

		// Token: 0x06021BA5 RID: 138149 RVA: 0x00BBFB28 File Offset: 0x00BBDD28
		protected static StageExecutionOutcome GetCommonOutcome(BaseActionHandler.PrefabOutcomes outcome, CultureInfo cultureInfo)
		{
			switch (outcome)
			{
			case BaseActionHandler.PrefabOutcomes.SUCCESS:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Success);
			case BaseActionHandler.PrefabOutcomes.UNEXPECTED:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed);
			case BaseActionHandler.PrefabOutcomes.NOOP:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.NoOp);
			case BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_NotAllPropertiesPresentException", new object[0]));
			case BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_Generic_UnexpectedError", new object[0]));
			case BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_PropertiesAreOfWrongTypeException", new object[0]));
			case BaseActionHandler.PrefabOutcomes.ROOT_WEB_ONLY:
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, BaseActionHandler.LocalizedString(cultureInfo, "WebTemplateExtensionsFeature_ActionRequiresRootWebFailure", new object[0]));
			default:
			{
				string text = "Encountered an unsupported outcomes enum. This should NEVER happen and represents a coding bug.";
				ULS.SendTraceTag(22603915U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				return null;
			}
			}
		}

		// Token: 0x06021BA6 RID: 138150 RVA: 0x00BBFBE9 File Offset: 0x00BBDDE9
		protected virtual string LocalizedString(string stringKey, params object[] args)
		{
			return BaseActionHandler.LocalizedString(this.UICulture, stringKey, args);
		}

		// Token: 0x06021BA7 RID: 138151 RVA: 0x00BBFBF8 File Offset: 0x00BBDDF8
		internal static string LocalizedString(CultureInfo culture, string stringKey, params object[] args)
		{
			if (culture == null || string.IsNullOrEmpty(stringKey))
			{
				return string.Empty;
			}
			string localizedString = SPUtility.GetLocalizedString("$Resources:core," + stringKey, "core", (uint)culture.LCID);
			if (args != null && args.Length > 0)
			{
				return string.Format(culture, localizedString, args);
			}
			return localizedString;
		}

		// Token: 0x06021BA8 RID: 138152 RVA: 0x00BBFC48 File Offset: 0x00BBDE48
		internal static bool DoesTypeMatch(JToken token, Type t)
		{
			if (t.IsArray)
			{
				return token.Type == JTokenType.Array;
			}
			if (t == typeof(string))
			{
				return token.Type == JTokenType.String;
			}
			if (t == typeof(int))
			{
				return token.Type == JTokenType.Integer;
			}
			return t == typeof(bool) && token.Type == JTokenType.Boolean;
		}

		// Token: 0x0401B1B9 RID: 111033
		private CultureInfo uiCulture;

		// Token: 0x0401B1BA RID: 111034
		private string webUrl;

		// Token: 0x0401B1BB RID: 111035
		private ActionTrigger trigger;

		// Token: 0x020038E1 RID: 14561
		protected enum PrefabOutcomes
		{
			// Token: 0x0401B1BD RID: 111037
			SUCCESS,
			// Token: 0x0401B1BE RID: 111038
			UNEXPECTED,
			// Token: 0x0401B1BF RID: 111039
			NOOP,
			// Token: 0x0401B1C0 RID: 111040
			NOT_ALL_ARGUMENTS_PRESENT,
			// Token: 0x0401B1C1 RID: 111041
			SOMETHING_WENT_WRONG,
			// Token: 0x0401B1C2 RID: 111042
			ARGUMENTS_ARE_OF_WRONG_TYPE,
			// Token: 0x0401B1C3 RID: 111043
			ROOT_WEB_ONLY
		}
	}
}
