using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038F1 RID: 14577
	internal class SetRegionalSettingsActionHandler : BaseActionHandler
	{
		// Token: 0x06021C1F RID: 138271 RVA: 0x00BC5E3F File Offset: 0x00BC403F
		public SetRegionalSettingsActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A986 RID: 43398
		// (get) Token: 0x06021C20 RID: 138272 RVA: 0x00BC5E48 File Offset: 0x00BC4048
		public override string Verb
		{
			get
			{
				return "setRegionalSettings";
			}
		}

		// Token: 0x1700A987 RID: 43399
		// (get) Token: 0x06021C21 RID: 138273 RVA: 0x00BC5E4F File Offset: 0x00BC404F
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021C22 RID: 138274 RVA: 0x00BC5E54 File Offset: 0x00BC4054
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_SetRegionalSettings", new object[0]);
			return new string[] { text };
		}

		// Token: 0x06021C23 RID: 138275 RVA: 0x00BC5E80 File Offset: 0x00BC4080
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			IEnumerable<StageExecutionOutcome> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SetRegionalSettingsActionHandler.onExecute", TaggingUtilities.ReserveTag(36714374U), TaggingUtilities.ReserveTag(36714375U), TaggingUtilities.ReserveTag(36714376U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_SetRegionalSettings, SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36714377U), "SetRegionalSettingsActionHandler.onExecute: Web was null", null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
					}
					else
					{
						SPRegionalSettings regionalSettings = web.RegionalSettings;
						int num;
						if (base.GetOptionalParameter<int>("timeZone", action, out num, true))
						{
							if (num < 2 || num > 84 || num == 52)
							{
								throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
							}
							regionalSettings.TimeZone.ID = (ushort)num;
						}
						int num2;
						if (base.GetOptionalParameter<int>("locale", action, out num2, true))
						{
							try
							{
								CultureInfo cultureInfo = new CultureInfo(num2);
								web.Locale = cultureInfo;
							}
							catch (InvalidOperationException)
							{
								throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
							}
						}
						int parameter = base.GetParameter<int>("sortOrder", action, true);
						if (parameter < 0 || parameter > 38)
						{
							throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
						}
						regionalSettings.Collation = (short)parameter;
						string text;
						if (base.GetOptionalParameter<string>("hourFormat", action, out text, true))
						{
							if (text == "12")
							{
								regionalSettings.Time24 = false;
							}
							else
							{
								if (!(text == "24"))
								{
									throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
								}
								regionalSettings.Time24 = true;
							}
						}
						web.Update();
						spreliabilityMonitor.Success(null);
						enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS) };
					}
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36500929U), ex, null);
					enumerable = new StageExecutionOutcome[] { ex.Outcome };
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36714379U), ex2, null);
					enumerable = new StageExecutionOutcome[] { this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED) };
				}
			}
			return enumerable;
		}

		// Token: 0x0401B23F RID: 111167
		private const string TimeZoneKey = "timeZone";

		// Token: 0x0401B240 RID: 111168
		private const string LocaleKey = "locale";

		// Token: 0x0401B241 RID: 111169
		private const string SortOrderKey = "sortOrder";

		// Token: 0x0401B242 RID: 111170
		private const string HourFormatKey = "hourFormat";
	}
}
