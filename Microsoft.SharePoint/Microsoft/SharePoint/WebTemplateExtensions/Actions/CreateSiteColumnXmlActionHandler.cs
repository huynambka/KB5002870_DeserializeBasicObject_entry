using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E9 RID: 14569
	internal class CreateSiteColumnXmlActionHandler : BaseActionHandler
	{
		// Token: 0x06021BD2 RID: 138194 RVA: 0x00BC1370 File Offset: 0x00BBF570
		public CreateSiteColumnXmlActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A975 RID: 43381
		// (get) Token: 0x06021BD3 RID: 138195 RVA: 0x00BC1379 File Offset: 0x00BBF579
		public override string Verb
		{
			get
			{
				return "createSiteColumnXml";
			}
		}

		// Token: 0x1700A976 RID: 43382
		// (get) Token: 0x06021BD4 RID: 138196 RVA: 0x00BC1380 File Offset: 0x00BBF580
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BD5 RID: 138197 RVA: 0x00BC1384 File Offset: 0x00BBF584
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text = null;
			string text2;
			if (base.GetOptionalParameter<string>("schemaXml", action, out text2, false) && !string.IsNullOrEmpty(text2))
			{
				text = ListCreateActionHandler.GetInternalNameFromFieldXml(text2);
			}
			return new string[] { this.LocalizedString("WebTemplateExtensionsFeature_Desc_CreateSiteColumnXML", new object[] { text ?? string.Empty }) };
		}

		// Token: 0x06021BD6 RID: 138198 RVA: 0x00BC13E0 File Offset: 0x00BBF5E0
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			return new StageExecutionOutcome[] { this.onExecuteInternal(web, action, binaryDataDict) };
		}

		// Token: 0x06021BD7 RID: 138199 RVA: 0x00BC1404 File Offset: 0x00BBF604
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateSiteColumnXmlActionHandler.onExecute", TaggingUtilities.ReserveTag(36992194U), TaggingUtilities.ReserveTag(36992195U), TaggingUtilities.ReserveTag(36992196U), SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("schemaXml", action, false, false);
					string internalNameFromFieldXml = ListCreateActionHandler.GetInternalNameFromFieldXml(stringParameter);
					if (string.IsNullOrEmpty(internalNameFromFieldXml))
					{
						throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_Desc_AddFieldToListXMLInvalid", new object[0])));
					}
					bool flag;
					if (!base.GetOptionalParameter<bool>("pushChanges", action, out flag, true))
					{
						flag = true;
					}
					SPField spfield = null;
					try
					{
						spfield = web.Fields.GetFieldByInternalName(internalNameFromFieldXml);
					}
					catch (ArgumentException)
					{
					}
					if (spfield == null)
					{
						web.Fields.AddFieldAsXml(stringParameter, false, SPAddFieldOptions.AddFieldInternalNameHint);
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
					else
					{
						bool flag2 = false;
						if (!string.Equals(spfield.SchemaXml, stringParameter))
						{
							spfield.SchemaXml = stringParameter;
							spfield.Update(flag);
							flag2 = true;
						}
						spreliabilityMonitor.Success(null);
						if (flag2)
						{
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
						else
						{
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
						}
					}
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36992197U), ex, null);
					stageExecutionOutcome = ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36992198U), ex2, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x0401B1EB RID: 111083
		private const string SchemaXmlKey = "schemaXml";

		// Token: 0x0401B1EC RID: 111084
		private const string PushChangesKey = "pushChanges";
	}
}
