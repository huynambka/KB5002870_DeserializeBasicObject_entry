using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038F2 RID: 14578
	internal class SetSiteExternalSharingCapabilityActionHandler : BaseActionHandler
	{
		// Token: 0x06021C24 RID: 138276 RVA: 0x00BC60EC File Offset: 0x00BC42EC
		public SetSiteExternalSharingCapabilityActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A988 RID: 43400
		// (get) Token: 0x06021C25 RID: 138277 RVA: 0x00BC60F5 File Offset: 0x00BC42F5
		public override string Verb
		{
			get
			{
				return "setSiteExternalSharingCapability";
			}
		}

		// Token: 0x1700A989 RID: 43401
		// (get) Token: 0x06021C26 RID: 138278 RVA: 0x00BC60FC File Offset: 0x00BC42FC
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021C27 RID: 138279 RVA: 0x00BC6100 File Offset: 0x00BC4300
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_SetSiteExternalSharingCapability", new object[0]);
			return new string[] { text };
		}

		// Token: 0x06021C28 RID: 138280 RVA: 0x00BC6230 File Offset: 0x00BC4430
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			yield return this.onExecuteInternal(web, action, binaryDataDict);
			yield break;
		}

		// Token: 0x06021C29 RID: 138281 RVA: 0x00BC6264 File Offset: 0x00BC4464
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SetSiteSharingCapabilityActionHandler.onExecute", TaggingUtilities.ReserveTag(35682312U), TaggingUtilities.ReserveTag(35682313U), TaggingUtilities.ReserveTag(35682314U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_SetSiteExternalSharingCapability, SPLogType.Engagement, null))
			{
				try
				{
					JToken jtoken = base.SafelyGetToken(action, "capability");
					uint num = TaggingUtilities.ReserveTag(35682315U);
					string text;
					if (jtoken == null)
					{
						spreliabilityMonitor.ExpectedFailure(num, "invalid argument capability", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
					}
					else if (!base.TryToObject<string>(jtoken, out text) || text == null)
					{
						spreliabilityMonitor.ExpectedFailure(num, "invalid argument capability", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
					else if (!web.IsRootWeb)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35682316U), "Requires root web", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ROOT_WEB_ONLY);
					}
					else
					{
						SPSite site = web.Site;
						string text2;
						if ((text2 = text) != null)
						{
							if (!(text2 == "Disabled"))
							{
								if (!(text2 == "ExistingExternalUserSharingOnly"))
								{
									if (!(text2 == "ExternalUserSharingOnly"))
									{
										if (!(text2 == "ExternalUserAndGuestSharing"))
										{
											goto IL_0184;
										}
										site.ShareByEmailEnabled = true;
										site.ShareByLinkEnabled = true;
										site.AllowGuestUserSignIn = true;
									}
									else
									{
										site.ShareByEmailEnabled = true;
										site.ShareByLinkEnabled = false;
										site.AllowGuestUserSignIn = true;
									}
								}
								else
								{
									site.ShareByEmailEnabled = false;
									site.ShareByLinkEnabled = false;
									site.AllowGuestUserSignIn = true;
								}
							}
							else
							{
								site.ShareByEmailEnabled = false;
								site.ShareByLinkEnabled = false;
								site.AllowGuestUserSignIn = false;
							}
							spreliabilityMonitor.Success(null);
							return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
						IL_0184:
						spreliabilityMonitor.ExpectedFailure(num, "invalid argument capability", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(35682317U), ex, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x0401B243 RID: 111171
		private const string CapabilityKey = "capability";

		// Token: 0x0401B244 RID: 111172
		private const string DisabledValue = "Disabled";

		// Token: 0x0401B245 RID: 111173
		private const string ExistingExternalUserSharingOnlyValue = "ExistingExternalUserSharingOnly";

		// Token: 0x0401B246 RID: 111174
		private const string ExternalUserSharingOnlyValue = "ExternalUserSharingOnly";

		// Token: 0x0401B247 RID: 111175
		private const string ExternalUserAndGuestSharingValue = "ExternalUserAndGuestSharing";
	}
}
