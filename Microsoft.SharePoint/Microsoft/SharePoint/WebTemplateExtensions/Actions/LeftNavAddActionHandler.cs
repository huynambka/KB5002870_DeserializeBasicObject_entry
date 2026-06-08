using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038EE RID: 14574
	internal class LeftNavAddActionHandler : BaseActionHandler
	{
		// Token: 0x06021BF2 RID: 138226 RVA: 0x00BC28E5 File Offset: 0x00BC0AE5
		public LeftNavAddActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A97F RID: 43391
		// (get) Token: 0x06021BF3 RID: 138227 RVA: 0x00BC28EE File Offset: 0x00BC0AEE
		public override string Verb
		{
			get
			{
				return "addNavLink";
			}
		}

		// Token: 0x1700A980 RID: 43392
		// (get) Token: 0x06021BF4 RID: 138228 RVA: 0x00BC28F5 File Offset: 0x00BC0AF5
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BF5 RID: 138229 RVA: 0x00BC28F8 File Offset: 0x00BC0AF8
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string empty;
			if (!base.TryToObject<string>(base.SafelyGetToken(action, "displayName"), out empty) || empty == null)
			{
				empty = string.Empty;
			}
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_LeftNavAdd", new object[] { empty });
			return new string[] { text };
		}

		// Token: 0x06021BF6 RID: 138230 RVA: 0x00BC2A4C File Offset: 0x00BC0C4C
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			yield return this.onExecuteInternal(web, action, binaryDataDict);
			yield break;
		}

		// Token: 0x06021BF7 RID: 138231 RVA: 0x00BC2A80 File Offset: 0x00BC0C80
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("LeftNavAddActionHandler.onExecute", TaggingUtilities.ReserveTag(24756375U), TaggingUtilities.ReserveTag(24756376U), TaggingUtilities.ReserveTag(24756377U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_LeftNavAdd, SPLogType.Engagement, null))
			{
				JToken jtoken = base.SafelyGetToken(action, "url");
				string text;
				if (jtoken == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179162U), "Missing argument url", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
				}
				else if (!base.TryToObject<string>(jtoken, out text) || text == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179163U), "Incorrect type url", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				}
				else if (web == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24756379U), "LeftNavAddActionHandler.onExecute: Web was null", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
				else
				{
					JToken jtoken2 = (action.additionalData.ContainsKey("displayName") ? action.additionalData["displayName"] : null);
					if (jtoken2 == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24756380U), "LeftNavAddActionHandler.onExecute: nameToken missing", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
					}
					else if (jtoken2.Type != JTokenType.String)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24756381U), "LeftNavAddActionHandler.onExecute: nameToken wrong type", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
					else
					{
						try
						{
							bool flag;
							Uri uri;
							if (action.additionalData.ContainsKey("isWebRelative") && base.TryToObject<bool>(action.additionalData["isWebRelative"], out flag) && flag)
							{
								uri = new Uri(SPUrlUtility.CombineUrl(web.Url, text));
							}
							else
							{
								uri = new Uri(text);
							}
							SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
							string text2 = jtoken2.ToObject<string>();
							string text3 = DeltaPage.ConvertMDSURLtoRegularURL(uri.ToString());
							bool flag2 = false;
							for (int i = 0; i < quickLaunch.Count; i++)
							{
								if (quickLaunch[i].Title.Equals(text2, StringComparison.OrdinalIgnoreCase))
								{
									string url = quickLaunch[i].Url;
									if (text3.Equals(url, StringComparison.InvariantCultureIgnoreCase))
									{
										flag2 = true;
										break;
									}
									if (url.Length > 0 && url[0] == '/' && url.Equals(DeltaPage.ConvertMDSURLtoRegularURL(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, text)), StringComparison.OrdinalIgnoreCase))
									{
										flag2 = true;
										break;
									}
								}
							}
							if (flag2)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34996867U), "LeftNavAddActionHandler.onExecute: link already present", null);
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
							}
							else
							{
								quickLaunch.AddAsLast(new SPNavigationNode(text2, uri.ToString()));
								spreliabilityMonitor.Success(null);
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
							}
						}
						catch (UriFormatException ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24756382U), ex, null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24756383U), ex2, null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
						}
					}
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x0401B203 RID: 111107
		private const string UrlKey = "url";

		// Token: 0x0401B204 RID: 111108
		private const string DisplayNameKey = "displayName";

		// Token: 0x0401B205 RID: 111109
		private const string IsWebRelativeKey = "isWebRelative";
	}
}
