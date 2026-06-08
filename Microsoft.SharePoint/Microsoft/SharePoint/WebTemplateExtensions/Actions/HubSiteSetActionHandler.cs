using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038EC RID: 14572
	internal class HubSiteSetActionHandler : BaseActionHandler
	{
		// Token: 0x06021BE7 RID: 138215 RVA: 0x00BC22A4 File Offset: 0x00BC04A4
		public HubSiteSetActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A97B RID: 43387
		// (get) Token: 0x06021BE8 RID: 138216 RVA: 0x00BC22AD File Offset: 0x00BC04AD
		public override string Verb
		{
			get
			{
				return "joinHubSite";
			}
		}

		// Token: 0x1700A97C RID: 43388
		// (get) Token: 0x06021BE9 RID: 138217 RVA: 0x00BC22B4 File Offset: 0x00BC04B4
		public override bool IsWebReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06021BEA RID: 138218 RVA: 0x00BC22B8 File Offset: 0x00BC04B8
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text;
			if (base.GetOptionalParameter<string>("name", action, out text, false) && !string.IsNullOrEmpty(text))
			{
				return new string[] { this.LocalizedString("WebTemplateExtensionsFeature_Desc_SiteHubSetWithName", new object[] { text }) };
			}
			return new string[] { this.LocalizedString("WebTemplateExtensionsFeature_Desc_SiteHubSet", new object[0]) };
		}

		// Token: 0x06021BEB RID: 138219 RVA: 0x00BC237C File Offset: 0x00BC057C
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			IEnumerable<StageExecutionOutcome> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("HubSiteSetActionHandler.onExecute", TaggingUtilities.ReserveTag(24966371U), TaggingUtilities.ReserveTag(24966400U), TaggingUtilities.ReserveTag(24966401U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_JoinHubSite, SPLogType.Engagement, null))
			{
				try
				{
					JToken jtoken = base.SafelyGetToken(action, "hubSiteId");
					string text;
					Guid hubSiteId;
					if (jtoken == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179160U), "Missing argument hubSiteId", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT) };
					}
					else if (!base.TryToObject<string>(jtoken, out text) || text == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179161U), "Incorrect type hubSiteId", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
					}
					else if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RunSiteDesignScriptOnHubSiteJoin) && base.Trigger == ActionTrigger.JoinHubSite)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37030085U), "HubSiteSetActionHandler.onExecute: Unexpected context", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
					}
					else if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24966403U), "HubSiteSetActionHandler.onExecute: Web was null", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
					}
					else if (!web.IsRootWeb)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24966404U), "HubSiteSetActionHandler.onExecute: Web is not rootweb", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ROOT_WEB_ONLY) };
					}
					else if (!Guid.TryParse(text, out hubSiteId))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24966405U), "HubSiteSetActionHandler.onExecute: target wrong type", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
					}
					else
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(web.Url))
							{
								spsite.JoinHubSite(hubSiteId);
							}
						});
						spreliabilityMonitor.Success(null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS) };
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24966406U), ex, null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
				}
			}
			return enumerable;
		}

		// Token: 0x0401B1FE RID: 111102
		private const string HubSiteIdKey = "hubSiteId";

		// Token: 0x0401B1FF RID: 111103
		private const string NameKey = "name";
	}
}
