using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038EA RID: 14570
	internal class FeatureActivateActionHandler : BaseActionHandler
	{
		// Token: 0x06021BD8 RID: 138200 RVA: 0x00BC15C0 File Offset: 0x00BBF7C0
		public FeatureActivateActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A977 RID: 43383
		// (get) Token: 0x06021BD9 RID: 138201 RVA: 0x00BC15C9 File Offset: 0x00BBF7C9
		public override string Verb
		{
			get
			{
				return "activateSPFeature";
			}
		}

		// Token: 0x1700A978 RID: 43384
		// (get) Token: 0x06021BDA RID: 138202 RVA: 0x00BC15D0 File Offset: 0x00BBF7D0
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BDB RID: 138203 RVA: 0x00BC15D4 File Offset: 0x00BBF7D4
		public override ICollection<string> GetStages(ScriptAction action)
		{
			Guid empty = Guid.Empty;
			string text;
			if (base.TryToObject<string>(base.SafelyGetToken(action, "featureId"), out text) && text != null && Guid.TryParse(text, out empty) && empty != Guid.Empty)
			{
				return new string[] { this.LocalizedString("WTE_FeatureActivateAction_Name", new object[] { empty }) };
			}
			return new string[] { this.LocalizedString("WTE_FeatureActivateAction_Name", new object[] { string.Empty }) };
		}

		// Token: 0x06021BDC RID: 138204 RVA: 0x00BC1AF0 File Offset: 0x00BBFCF0
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			SPReliabilityMonitor actionMonitor = new SPReliabilityMonitor("WTE_FeatureActivateAction", TaggingUtilities.ReserveTag(22111391U), TaggingUtilities.ReserveTag(22111392U), TaggingUtilities.ReserveTag(22111393U), SPLogType.Engagement, null);
			if (web == null)
			{
				actionMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22111394U), "WTE_FeatureActivateAction: Web was null", null);
				yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				yield break;
			}
			Guid featureGuid = Guid.Empty;
			bool failed = false;
			JToken token = base.SafelyGetToken(action, "featureId");
			if (token == null)
			{
				actionMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179156U), "Missing argument featureGuid", null);
				yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
				yield break;
			}
			string strGuid;
			if (!base.TryToObject<string>(token, out strGuid) || strGuid == null)
			{
				actionMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179157U), "Incorrect type featureGuid", null);
				yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				yield break;
			}
			if (Guid.TryParse(strGuid, out featureGuid) && featureGuid != Guid.Empty)
			{
				if (web.Features[featureGuid] == null)
				{
					try
					{
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
						{
							web.Features.Add(featureGuid);
						}
						goto IL_02A0;
					}
					catch (Exception ex)
					{
						actionMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816258U), ex, null);
						failed = true;
						goto IL_02A0;
					}
					goto IL_0256;
				}
				IL_02A0:
				if (failed)
				{
					yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
					yield break;
				}
				actionMonitor.Success(null);
				yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
				yield break;
			}
			IL_0256:
			actionMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22816259U), "FeatureActivateActionHandler.OnExecute: Invalid feature guid", null);
			yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			yield break;
			yield break;
		}

		// Token: 0x0401B1ED RID: 111085
		private const string FeatureIdKey = "featureId";
	}
}
