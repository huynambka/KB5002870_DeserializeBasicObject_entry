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
	// Token: 0x020038F3 RID: 14579
	internal class SiteLogoSetActionHandler : BaseActionHandler
	{
		// Token: 0x06021C2A RID: 138282 RVA: 0x00BC6480 File Offset: 0x00BC4680
		public SiteLogoSetActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A98A RID: 43402
		// (get) Token: 0x06021C2B RID: 138283 RVA: 0x00BC6489 File Offset: 0x00BC4689
		public override string Verb
		{
			get
			{
				return "setSiteLogo";
			}
		}

		// Token: 0x1700A98B RID: 43403
		// (get) Token: 0x06021C2C RID: 138284 RVA: 0x00BC6490 File Offset: 0x00BC4690
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021C2D RID: 138285 RVA: 0x00BC6494 File Offset: 0x00BC4694
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_SetSiteLogo", new object[0]);
			return new string[] { text };
		}

		// Token: 0x06021C2E RID: 138286 RVA: 0x00BC64C0 File Offset: 0x00BC46C0
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			IEnumerable<StageExecutionOutcome> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SiteLogoSetActionHandler.onExecute", TaggingUtilities.ReserveTag(24958092U), TaggingUtilities.ReserveTag(24958093U), TaggingUtilities.ReserveTag(24958094U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_SiteLogoSet, SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24958095U), "SiteLogoSetActionHandler.onExecute: Web was null", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
					}
					else if (web.Site.GroupId != Guid.Empty)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513864U), "SiteLogoSetActionHandler.onExecute: Unable to set logo on group-connected site", null);
						enumerable = new StageExecutionOutcome[]
						{
							new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_SetSiteLogo_GroupError", new object[0]))
						};
					}
					else
					{
						JToken jtoken = base.SafelyGetToken(action, "url");
						string text;
						if (jtoken == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179168U), "Missing argument url", null);
							enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT) };
						}
						else if (!base.TryToObject<string>(jtoken, out text) || string.IsNullOrWhiteSpace(text))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179169U), "Incorrect type url", null);
							enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
						}
						else
						{
							Uri uri;
							if (text[0] == '/')
							{
								uri = new Uri(text, UriKind.Relative);
							}
							else
							{
								uri = new Uri(text, UriKind.Absolute);
							}
							web.SiteLogoUrl = uri.ToString();
							web.Update();
							spreliabilityMonitor.Success(null);
							enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS) };
						}
					}
				}
				catch (UriFormatException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24958096U), ex, null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24958097U), ex2, null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
				}
			}
			return enumerable;
		}

		// Token: 0x0401B248 RID: 111176
		private const string URLKey = "url";
	}
}
