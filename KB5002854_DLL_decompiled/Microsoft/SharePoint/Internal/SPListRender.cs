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

namespace Microsoft.SharePoint.Internal;

public sealed class SPListRender : IDeferredRenderWithControlledFlush, IDeferredRender
{
	private static readonly Guid AddRequiredFieldsRenderOptionKillSwitch = new Guid("ddc96c40-7de4-4b54-88db-418741b55237");

	private SPList m_list;

	private readonly string[] unsupportedQueryStrings = new string[5] { "viewid", "sortfield", "sortdir", "groupby", "filterfield1" };

	private string payloadString = "var g_payload={{\"parameters\":{{\"__metadata\":{{\"type\":\"SP.RenderListDataParameters\"}},\"RenderOptions\":{0},\"AllowMultipleValueFilterForTaxonomyFields\":{1}}}}};";

	public DeferredRenderPriority Priority => DeferredRenderPriority.High;

	public SPListRender(SPList list)
	{
		m_list = list;
	}

	public bool SkipFlush()
	{
		return true;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListRender", TaggingUtilities.ReserveTag(19144866u), TaggingUtilities.ReserveTag(19144867u), TaggingUtilities.ReserveTag(19144896u));
		using (new SPMonitoredScope("SPListRender", TraceSeverity.High))
		{
			bool flag = false;
			SPContext current = SPContext.Current;
			if (!shouldSkipRendering(out var unsupportedParams))
			{
				writer.AddAttribute("type", "text/javascript");
				if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
				{
					CSPHelpers.AddCSPNonceAttribute(writer);
				}
				else
				{
					string value = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
					if (!string.IsNullOrEmpty(value))
					{
						writer.AddAttribute("nonce", value);
					}
				}
				writer.RenderBeginTag("script");
				writer.Write("var g_deferDataLoadTime = new Date().getTime();");
				try
				{
					SPRenderListDataParameters sPRenderListDataParameters = new SPRenderListDataParameters();
					sPRenderListDataParameters.RenderOptions = SPRenderListDataOptions.ContextInfo | SPRenderListDataOptions.ListData | SPRenderListDataOptions.ListSchema | SPRenderListDataOptions.ListContentType | SPRenderListDataOptions.Visualization | SPRenderListDataOptions.ViewMetadata;
					if (m_list != null && m_list.BaseType == SPBaseType.DocumentLibrary)
					{
						sPRenderListDataParameters.RenderOptions |= SPRenderListDataOptions.Spotlight;
					}
					if (current != null && current.Web != null && current.Web.WebTemplateId != 64)
					{
						sPRenderListDataParameters.RenderOptions |= SPRenderListDataOptions.QuickLaunch;
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListDataRenderOptionChange))
					{
						sPRenderListDataParameters.RenderOptions |= SPRenderListDataOptions.EnableMediaTAUrls;
					}
					sPRenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields = true;
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FetchRequiredFieldsInListData) && !SPKillSwitch.IsActivated(AddRequiredFieldsRenderOptionKillSwitch, "12/7/2017", "Add Required Fields Render Option"))
					{
						sPRenderListDataParameters.AddRequiredFields = true;
						payloadString = "var g_payload={{\"parameters\":{{\"__metadata\":{{\"type\":\"SP.RenderListDataParameters\"}},\"RenderOptions\":{0},\"AllowMultipleValueFilterForTaxonomyFields\":{1}, \"AddRequiredFields\":{2}}}}};";
						writer.Write(string.Format(CultureInfo.InvariantCulture, payloadString, new object[3]
						{
							(int)sPRenderListDataParameters.RenderOptions,
							sPRenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields.ToString().ToLower(CultureInfo.InvariantCulture),
							sPRenderListDataParameters.AddRequiredFields.ToString().ToLower(CultureInfo.InvariantCulture)
						}));
					}
					else
					{
						writer.Write(string.Format(CultureInfo.InvariantCulture, payloadString, new object[2]
						{
							(int)sPRenderListDataParameters.RenderOptions,
							sPRenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields.ToString().ToLower(CultureInfo.InvariantCulture)
						}));
					}
					writer.Write("var g_listData = ");
					sPRenderListDataParameters.DeferredRender = true;
					SPRenderListDataOverrideParameters sPRenderListDataOverrideParameters = getSPRenderListDataOverrideParameters();
					m_list.RenderListDataAsStreamInternal(sPRenderListDataParameters, sPRenderListDataOverrideParameters, writer);
				}
				catch (Exception ex)
				{
					writer.Write("\"\"");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19144897u), ex);
					ULS.SendTraceTag(19144898u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An exception occured while rendering list view in deferred SPListRender control: {0}", ex.Message);
					flag = true;
				}
				writer.Write(";");
				writer.Write("if (typeof DeferredListDataComplete != \"undefined\" && DeferredListDataComplete) { DeferredListDataComplete(); }");
				writer.RenderEndTag();
				if (!flag)
				{
					sPReliabilityMonitor.Success();
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19144899u), "Skip list data rendering becasue of unsupported query strings: " + string.Join(",", unsupportedParams));
			}
		}
	}

	private SPRenderListDataOverrideParameters getSPRenderListDataOverrideParameters()
	{
		SPRenderListDataOverrideParameters sPRenderListDataOverrideParameters = new SPRenderListDataOverrideParameters();
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "id");
			sPRenderListDataOverrideParameters.RootFolder = value;
		}
		return sPRenderListDataOverrideParameters;
	}

	private bool shouldSkipRendering(out string[] unsupportedParams)
	{
		unsupportedParams = new string[0];
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			unsupportedParams = unsupportedQueryStrings.Where((string queryString) => SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, queryString)).ToArray();
		}
		return unsupportedParams.Length > 0;
	}
}
