using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038F4 RID: 14580
	internal class ThemeApplyActionHandler : BaseActionHandler
	{
		// Token: 0x06021C2F RID: 138287 RVA: 0x00BC672C File Offset: 0x00BC492C
		public ThemeApplyActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x06021C30 RID: 138288 RVA: 0x00BC6735 File Offset: 0x00BC4935
		public ThemeApplyActionHandler(ActionHandlerParameters parameters, IThemeManager themeManager)
			: base(parameters)
		{
			this._themeManager = themeManager;
		}

		// Token: 0x1700A98C RID: 43404
		// (get) Token: 0x06021C31 RID: 138289 RVA: 0x00BC6745 File Offset: 0x00BC4945
		public override string Verb
		{
			get
			{
				return "applyTheme";
			}
		}

		// Token: 0x1700A98D RID: 43405
		// (get) Token: 0x06021C32 RID: 138290 RVA: 0x00BC674C File Offset: 0x00BC494C
		public override bool IsWebReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06021C33 RID: 138291 RVA: 0x00BC6750 File Offset: 0x00BC4950
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string empty;
			if (!base.TryToObject<string>(base.SafelyGetToken(action, "themeName"), out empty) || empty == null)
			{
				empty = string.Empty;
			}
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_ThemeApply", new object[] { empty });
			return new string[] { text };
		}

		// Token: 0x06021C34 RID: 138292 RVA: 0x00BC67A0 File Offset: 0x00BC49A0
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			IEnumerable<StageExecutionOutcome> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ApplyThemeActionHandler.onExecute", TaggingUtilities.ReserveTag(22857687U), TaggingUtilities.ReserveTag(22857688U), TaggingUtilities.ReserveTag(22857689U), SPLogType.Engagement, null))
			{
				string text = null;
				try
				{
					string stringParameter = base.GetStringParameter("themeName", action, false, false);
					IThemeManager themeManager;
					if (this._themeManager != null)
					{
						themeManager = this._themeManager;
					}
					else
					{
						if (web == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22857692U), "ApplyThemeActionHandler.onExecute: Web was null", null);
							return new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
						}
						themeManager = SPThemeManager.GetThemeManager(web);
					}
					SPThemeManager.JsonTheme tenantTheme = themeManager.GetTenantTheme(stringParameter);
					if (tenantTheme == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22857693U), "ApplyThemeActionHandler.onExecute: could not load theme", null);
						return new StageExecutionOutcome[]
						{
							new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_Theme_NotFound", new object[] { stringParameter }))
						};
					}
					text = themeManager.ApplyTheme(tenantTheme.name, tenantTheme.themeJson);
				}
				catch (InvalidOperationException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738898U), ex, null);
					return new StageExecutionOutcome[]
					{
						new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_Theme_Invalid", new object[0]))
					};
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22857694U), ex2, null);
					return new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG) };
				}
				if (string.IsNullOrEmpty(text))
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22857695U), "ApplyThemeActionHandler.onExecute: Failed to apply theme", null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG) };
				}
				else
				{
					spreliabilityMonitor.Success(null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS) };
				}
			}
			return enumerable;
		}

		// Token: 0x0401B249 RID: 111177
		private const string ThemeNameKey = "themeName";

		// Token: 0x0401B24A RID: 111178
		private IThemeManager _themeManager;
	}
}
