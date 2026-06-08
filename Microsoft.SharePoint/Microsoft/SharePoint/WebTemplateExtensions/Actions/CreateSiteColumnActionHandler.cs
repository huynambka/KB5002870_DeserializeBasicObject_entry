using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E8 RID: 14568
	internal class CreateSiteColumnActionHandler : BaseActionHandler
	{
		// Token: 0x06021BCC RID: 138188 RVA: 0x00BC1058 File Offset: 0x00BBF258
		public CreateSiteColumnActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A973 RID: 43379
		// (get) Token: 0x06021BCD RID: 138189 RVA: 0x00BC1061 File Offset: 0x00BBF261
		public override string Verb
		{
			get
			{
				return "createSiteColumn";
			}
		}

		// Token: 0x1700A974 RID: 43380
		// (get) Token: 0x06021BCE RID: 138190 RVA: 0x00BC1068 File Offset: 0x00BBF268
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BCF RID: 138191 RVA: 0x00BC106C File Offset: 0x00BBF26C
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text = null;
			if ((!base.TryToObject<string>(base.SafelyGetToken(action, "displayName"), out text) || text == null) && (!base.TryToObject<string>(base.SafelyGetToken(action, "internalName"), out text) || text == null))
			{
				text = string.Empty;
			}
			string text2 = this.LocalizedString("WebTemplateExtensionsFeature_Desc_CreateSiteColumn", new object[] { text });
			return new string[] { text2 };
		}

		// Token: 0x06021BD0 RID: 138192 RVA: 0x00BC11DC File Offset: 0x00BBF3DC
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			yield return this.onExecuteInternal(web, action, binaryDataDict);
			yield break;
		}

		// Token: 0x06021BD1 RID: 138193 RVA: 0x00BC1210 File Offset: 0x00BBF410
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateSiteColumnActionHandler.onExecute", TaggingUtilities.ReserveTag(36443778U), TaggingUtilities.ReserveTag(36443779U), TaggingUtilities.ReserveTag(36443780U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateSiteColumn, SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("fieldType", action, false, false);
					string stringParameter2 = base.GetStringParameter("internalName", action, false, false);
					bool parameter = base.GetParameter<bool>("isRequired", action, true);
					string text;
					if (!base.GetOptionalParameter<string>("group", action, out text, true) || text == string.Empty)
					{
						text = null;
					}
					bool flag;
					base.GetOptionalParameter<bool>("enforceUnique", action, out flag, true);
					string text2;
					base.GetOptionalParameter<string>("displayName", action, out text2, true);
					StageExecutionOutcome stageExecutionOutcome = ListCreateActionHandler.AddColumnInternal(stringParameter, stringParameter2, text2, parameter, false, null, flag, text, web.Fields, base.UICulture);
					spreliabilityMonitor.Success(null);
					stageExecutionOutcome2 = stageExecutionOutcome;
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36443781U), ex, null);
					stageExecutionOutcome2 = ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36443782U), ex2, null);
					stageExecutionOutcome2 = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome2;
		}

		// Token: 0x0401B1E5 RID: 111077
		private const string FieldTypeKey = "fieldType";

		// Token: 0x0401B1E6 RID: 111078
		private const string InternalNameKey = "internalName";

		// Token: 0x0401B1E7 RID: 111079
		private const string DisplayNameKey = "displayName";

		// Token: 0x0401B1E8 RID: 111080
		private const string IsRequiredKey = "isRequired";

		// Token: 0x0401B1E9 RID: 111081
		private const string GroupKey = "group";

		// Token: 0x0401B1EA RID: 111082
		private const string EnforceUniqueKey = "enforceUnique";
	}
}
