using System;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x020014F0 RID: 5360
	public sealed class SPListRender : IDeferredRenderWithControlledFlush, IDeferredRender
	{
		// Token: 0x0600D99C RID: 55708 RVA: 0x005539D0 File Offset: 0x00551BD0
		public SPListRender(SPList list)
		{
			this.m_list = list;
		}

		// Token: 0x170042F3 RID: 17139
		// (get) Token: 0x0600D99D RID: 55709 RVA: 0x00553A2B File Offset: 0x00551C2B
		public DeferredRenderPriority Priority
		{
			get
			{
				return DeferredRenderPriority.High;
			}
		}

		// Token: 0x0600D99E RID: 55710 RVA: 0x00553A32 File Offset: 0x00551C32
		public bool SkipFlush()
		{
			return true;
		}

		// Token: 0x0600D99F RID: 55711 RVA: 0x00553A38 File Offset: 0x00551C38
		public void PostRender(HtmlTextWriter writer)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListRender", TaggingUtilities.ReserveTag(19144866U), TaggingUtilities.ReserveTag(19144867U), TaggingUtilities.ReserveTag(19144896U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("SPListRender", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
				{
					bool flag = false;
					SPContext spcontext = SPContext.Current;
					string[] array;
					if (!this.shouldSkipRendering(out array))
					{
						writer.AddAttribute("type", "text/javascript");
						if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
						{
							CSPHelpers.AddCSPNonceAttribute(writer);
						}
						else
						{
							string text = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
							if (!string.IsNullOrEmpty(text))
							{
								writer.AddAttribute("nonce", text);
							}
						}
						writer.RenderBeginTag("script");
						writer.Write("var g_deferDataLoadTime = new Date().getTime();");
						try
						{
							SPRenderListDataParameters sprenderListDataParameters = new SPRenderListDataParameters();
							sprenderListDataParameters.RenderOptions = SPRenderListDataOptions.ContextInfo | SPRenderListDataOptions.ListData | SPRenderListDataOptions.ListSchema | SPRenderListDataOptions.ListContentType | SPRenderListDataOptions.Visualization | SPRenderListDataOptions.ViewMetadata;
							if (this.m_list != null && this.m_list.BaseType == SPBaseType.DocumentLibrary)
							{
								sprenderListDataParameters.RenderOptions |= SPRenderListDataOptions.Spotlight;
							}
							if (spcontext != null && spcontext.Web != null && spcontext.Web.WebTemplateId != 64)
							{
								sprenderListDataParameters.RenderOptions |= SPRenderListDataOptions.QuickLaunch;
							}
							if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListDataRenderOptionChange))
							{
								sprenderListDataParameters.RenderOptions |= SPRenderListDataOptions.EnableMediaTAUrls;
							}
							sprenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields = true;
							if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FetchRequiredFieldsInListData) && !SPKillSwitch.IsActivated(SPListRender.AddRequiredFieldsRenderOptionKillSwitch, "12/7/2017", "Add Required Fields Render Option"))
							{
								sprenderListDataParameters.AddRequiredFields = true;
								this.payloadString = "var g_payload={{\"parameters\":{{\"__metadata\":{{\"type\":\"SP.RenderListDataParameters\"}},\"RenderOptions\":{0},\"AllowMultipleValueFilterForTaxonomyFields\":{1}, \"AddRequiredFields\":{2}}}}};";
								writer.Write(string.Format(CultureInfo.InvariantCulture, this.payloadString, new object[]
								{
									(int)sprenderListDataParameters.RenderOptions,
									sprenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields.ToString().ToLower(CultureInfo.InvariantCulture),
									sprenderListDataParameters.AddRequiredFields.ToString().ToLower(CultureInfo.InvariantCulture)
								}));
							}
							else
							{
								writer.Write(string.Format(CultureInfo.InvariantCulture, this.payloadString, new object[]
								{
									(int)sprenderListDataParameters.RenderOptions,
									sprenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields.ToString().ToLower(CultureInfo.InvariantCulture)
								}));
							}
							writer.Write("var g_listData = ");
							sprenderListDataParameters.DeferredRender = true;
							SPRenderListDataOverrideParameters sprenderListDataOverrideParameters = this.getSPRenderListDataOverrideParameters();
							this.m_list.RenderListDataAsStreamInternal(sprenderListDataParameters, sprenderListDataOverrideParameters, writer);
						}
						catch (Exception ex)
						{
							writer.Write("\"\"");
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19144897U), ex, null);
							ULS.SendTraceTag(19144898U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An exception occured while rendering list view in deferred SPListRender control: {0}", new object[] { ex.Message });
							flag = true;
						}
						writer.Write(";");
						writer.Write("if (typeof DeferredListDataComplete != \"undefined\" && DeferredListDataComplete) { DeferredListDataComplete(); }");
						writer.RenderEndTag();
						if (!flag)
						{
							spreliabilityMonitor.Success(null);
						}
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19144899U), "Skip list data rendering becasue of unsupported query strings: " + string.Join(",", array), null);
					}
				}
			}
		}

		// Token: 0x0600D9A0 RID: 55712 RVA: 0x00553DCC File Offset: 0x00551FCC
		private SPRenderListDataOverrideParameters getSPRenderListDataOverrideParameters()
		{
			SPRenderListDataOverrideParameters sprenderListDataOverrideParameters = new SPRenderListDataOverrideParameters();
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "id");
				sprenderListDataOverrideParameters.RootFolder = value;
			}
			return sprenderListDataOverrideParameters;
		}

		// Token: 0x0600D9A1 RID: 55713 RVA: 0x00553E24 File Offset: 0x00552024
		private bool shouldSkipRendering(out string[] unsupportedParams)
		{
			unsupportedParams = new string[0];
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				unsupportedParams = this.unsupportedQueryStrings.Where<string>((string queryString) => SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, queryString)).ToArray<string>();
			}
			return unsupportedParams.Length > 0;
		}

		// Token: 0x040089F0 RID: 35312
		private static readonly Guid AddRequiredFieldsRenderOptionKillSwitch = new Guid("ddc96c40-7de4-4b54-88db-418741b55237");

		// Token: 0x040089F1 RID: 35313
		private SPList m_list;

		// Token: 0x040089F2 RID: 35314
		private readonly string[] unsupportedQueryStrings = new string[] { "viewid", "sortfield", "sortdir", "groupby", "filterfield1" };

		// Token: 0x040089F3 RID: 35315
		private string payloadString = "var g_payload={{\"parameters\":{{\"__metadata\":{{\"type\":\"SP.RenderListDataParameters\"}},\"RenderOptions\":{0},\"AllowMultipleValueFilterForTaxonomyFields\":{1}}}}};";
	}
}
