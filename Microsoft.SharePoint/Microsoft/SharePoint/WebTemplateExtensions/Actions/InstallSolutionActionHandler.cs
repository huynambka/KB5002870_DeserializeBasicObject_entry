using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038ED RID: 14573
	internal class InstallSolutionActionHandler : BaseActionHandler
	{
		// Token: 0x06021BEC RID: 138220 RVA: 0x00BC2618 File Offset: 0x00BC0818
		public InstallSolutionActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A97D RID: 43389
		// (get) Token: 0x06021BED RID: 138221 RVA: 0x00BC2621 File Offset: 0x00BC0821
		public override string Verb
		{
			get
			{
				return "installSolution";
			}
		}

		// Token: 0x1700A97E RID: 43390
		// (get) Token: 0x06021BEE RID: 138222 RVA: 0x00BC2628 File Offset: 0x00BC0828
		public override bool IsWebReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06021BEF RID: 138223 RVA: 0x00BC262C File Offset: 0x00BC082C
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text;
			if (!SPKillSwitch.IsActivated(InstallSolutionActionHandler.UseSolutionNameKillSwitch, "4/16/2018", "UseSolutionName") && base.GetOptionalParameter<string>("name", action, out text, false) && !string.IsNullOrEmpty(text))
			{
				return new string[] { this.LocalizedString("WebTemplateExtensionsFeature_Desc_InstallNamedSPFXSolution", new object[] { text }) };
			}
			return new string[] { this.LocalizedString("WebTemplateExtensionsFeature_Desc_InstallSPFXSolution", new object[0]) };
		}

		// Token: 0x06021BF0 RID: 138224 RVA: 0x00BC26A8 File Offset: 0x00BC08A8
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			IEnumerable<StageExecutionOutcome> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("InstallSPFXSolution.onExecute", TaggingUtilities.ReserveTag(36992199U), TaggingUtilities.ReserveTag(36992200U), TaggingUtilities.ReserveTag(36992201U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_InstallSPFXSolution, SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36992202U), "InstallSPFXSolutionActionHandler.onExecute: Web was null", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
					}
					else
					{
						JToken jtoken = base.SafelyGetToken(action, "id");
						uint num = TaggingUtilities.ReserveTag(36992203U);
						string text;
						if (jtoken == null)
						{
							spreliabilityMonitor.ExpectedFailure(num, "Missing argument id", null);
							enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT) };
						}
						else if (!base.TryToObject<string>(jtoken, out text) || string.IsNullOrWhiteSpace(text))
						{
							spreliabilityMonitor.ExpectedFailure(num, "Incorrect type id", null);
							enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE) };
						}
						else
						{
							Guid empty = Guid.Empty;
							if (Guid.TryParse(text, out empty) && empty != Guid.Empty)
							{
								text = empty.ToString("D");
							}
							SPCorporateCatalogAppMetadata spcorporateCatalogAppMetadata = null;
							try
							{
								spcorporateCatalogAppMetadata = web.TenantAppCatalog.Client_AvailableApps.GetById(text);
							}
							catch (ResourceNotFoundException ex)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36992204U), ex, null);
								return new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG) };
							}
							spcorporateCatalogAppMetadata.Install(web, false);
							spreliabilityMonitor.Success(null);
							enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS) };
						}
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36992205U), ex2, null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
				}
			}
			return enumerable;
		}

		// Token: 0x0401B200 RID: 111104
		private const string IDKey = "id";

		// Token: 0x0401B201 RID: 111105
		private const string NameKey = "name";

		// Token: 0x0401B202 RID: 111106
		private static readonly Guid UseSolutionNameKillSwitch = new Guid("22c76832-a946-4809-a486-69daea16104a");
	}
}
