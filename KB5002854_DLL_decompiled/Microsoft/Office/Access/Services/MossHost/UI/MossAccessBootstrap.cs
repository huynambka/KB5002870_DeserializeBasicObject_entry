using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.UI;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost.UI;

public class MossAccessBootstrap : ApplicationCookie
{
	protected const string QueryStringPage = "Page";

	protected const string QueryStringDesign = "Design";

	private const string QueryStringEmbedded = "Embedded";

	private const string QueryStringBlank = "Blank";

	private readonly AccessBootstrap m_accessBootstrap;

	private bool m_isAppPage;

	public bool IsApplicationPage
	{
		get
		{
			return m_isAppPage;
		}
		set
		{
			m_isAppPage = value;
		}
	}

	public virtual bool InDesign
	{
		get
		{
			return !string.IsNullOrEmpty(Context.Request.QueryString["Design"]);
		}
		set
		{
		}
	}

	protected bool IsEmbedded => !string.IsNullOrEmpty(Context.Request.QueryString["Embedded"]);

	public MossAccessBootstrap()
		: base("script")
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		m_accessBootstrap = new AccessBootstrap();
	}

	protected override void OnInit(EventArgs e)
	{
		if (SharePointHelperMethods.IsSearchCrawlerRequest())
		{
			ULS.SendTraceTag(4781020u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossAccessBootstrap.OnInit: Search Crawler request detected. Aborting operation");
			return;
		}
		base.OnInit(e);
		if (Context.Items["RequestStartTime"] == null)
		{
			Context.Items.Add("RequestStartTime", DateTime.Now);
		}
		m_accessBootstrap.OnInitWrapper(Page);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (SharePointHelperMethods.IsSearchCrawlerRequest())
		{
			ULS.SendTraceTag(4331613u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossAccessBootstrap.OnLoad: Search Crawler request detected. Aborting operation");
			return;
		}
		ScriptLink.EnableScriptGlobalization = true;
		AccessBootstrap.OnLoadWrapper();
		base.OnLoad(e);
	}

	private static void RenderUserLicensingErrorWebPartUI(HtmlTextWriter writer)
	{
		uint localeId = SPContext.Current.Web.RegionalSettings.LocaleId;
		string message = string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:RequiredUserLicenseMissingTitle", "core", localeId), new object[1] { BrandStrings.Access });
		string localizedString = SPUtility.GetLocalizedString("$Resources:RequiredUserLicenseMissingDetails", "core", localeId);
		RenderErrorWebPartUI(writer, message, localizedString);
	}

	private static void RenderErrorWebPartUI(HtmlTextWriter writer, string message, string details)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		WebPartError val = new WebPartError(message, details);
		try
		{
			((Control)(object)val).RenderControl(writer);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "MossAccessBootStrap:Render");
		monitoredScopeToLogResponseData.AppendNote("IsApplicationPage", IsApplicationPage.ToString());
		try
		{
			if (SharePointHelperMethods.IsSearchCrawlerRequest())
			{
				ULS.SendTraceTag(4478730u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossAccessBootstrap.Render: Search Crawler request detected. Aborting operation");
			}
			else if (!ApplicationHost.CheckUserHasAccessServicesLicense())
			{
				RenderUserLicensingErrorWebPartUI(writer);
			}
			else if (!ApplicationHost.IsAccessServicesEnabled(ContextScope.Current.Application.Url.AbsoluteUri))
			{
				RenderErrorWebPartUI(writer, StringManager.GetString(StringManager.StringId.AccessOffError), string.Empty);
			}
			else
			{
				RenderAccessBootstrap(writer);
			}
		}
		catch (AccessServerMessageIdException ex)
		{
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			if (ex.CanReturnMessageToClient)
			{
				throw new SPException(ex.Message, (Exception)ex);
			}
			throw;
		}
		finally
		{
			ULS.SendTraceTag(2131671u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossAccessBootstrap.Render ended.");
		}
	}

	private void RenderAccessBootstrap(HtmlTextWriter writer)
	{
		ULS.SendTraceTag(2131670u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "MossAccessBootstrap.Render started.");
		using (new RequestCache())
		{
			TimeSpan timeSpan = DateTime.Now - (DateTime)Context.Items["RequestStartTime"];
			AccessBootstrap.RenderWrapper();
			string formName = GetFormName();
			List<ParameterValue> formParameters = GetFormParameters();
			if (!string.IsNullOrWhiteSpace(formName))
			{
				Application application = ContextScope.Current.Application;
				uint hashCode = (uint)application.ServerReferenceId.GetHashCode();
				int hostId = ApplicationHost.SessionHost.HostId;
				writer.Write("<script type=\"text/javascript\">var renderStartDate = new Date(); var renderStartTime = renderStartDate.getTime(); var browserSqmEnabled = " + BrowserCeipEnabled().ToString().ToLowerInvariant() + "; var applicationHash = " + hashCode.ToString(CultureInfo.InvariantCulture) + "; var applicationHostId = " + hostId.ToString(CultureInfo.InvariantCulture) + "; var bootstrapForm = ");
				FormXmlParser formXmlParser = GetFormXmlParser(writer, formName, formParameters);
				writer.Write("var defaultView = ");
				if (IsApplicationPage)
				{
					string value = Context.Request.QueryString["_cdt"];
					string text = Context.Request.QueryString["_cdv"];
					if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
					{
						WriteForm(text, writer, null);
						writer.Write("if(!window.location.hash) window.location.hash = 'Tile={0}&View={1}';", HttpUtility.JavaScriptStringEncode(value), HttpUtility.JavaScriptStringEncode(text));
					}
					else
					{
						RenderDefaultView(writer, formXmlParser);
					}
				}
				else
				{
					writer.Write("null;");
				}
				string formNameEncoded = StringUtilities.EncodeForHttpHeader(formName, encodeUnicode: true);
				writer.Write("var processingDuration = " + Convert.ToInt64(timeSpan.TotalMilliseconds).ToString(CultureInfo.InvariantCulture) + "; ");
				LoadFormInScript(formName, writer, formNameEncoded);
				writer.Write("</script>");
			}
			base.Render(writer);
		}
	}

	protected virtual void RenderDefaultView(HtmlTextWriter writer, FormXmlParser parser)
	{
		if (parser is AppHomeFormXmlParser appHomeFormXmlParser)
		{
			WriteForm(appHomeFormXmlParser.GetDefaultView(), writer, null);
		}
		else
		{
			writer.Write("null;");
		}
	}

	protected virtual void LoadFormInScript(string formName, HtmlTextWriter writer, string formNameEncoded)
	{
		if (!IsEmbedded)
		{
			writer.Write("Access.Helper.writeProfilerMark('AppHomeFormLoadStarted');");
			writer.Write("Access.AccessApplication.LoadInlineForm('" + base.RelativeWebUrlEncoded + "','appBox','" + formNameEncoded + "',bootstrapForm.FormDefinition,bootstrapForm.FormStyle,bootstrapForm.Recordset,bootstrapForm.BootstrapContext,null,false,null,null,false,defaultView,null,bootstrapForm.DataBaseInfo,bootstrapForm.ErrorOccurred,bootstrapForm.CorrelationId,bootstrapForm.Timestamp, bootstrapForm.ErrorMessage, bootstrapForm.PageReloadTimeout); ");
			writer.Write("Access.Helper.writeProfilerMark('AppHomeFormLoadEnded');");
		}
	}

	protected virtual FormXmlParser GetFormXmlParser(HtmlTextWriter writer, string formName, List<ParameterValue> parameterValues)
	{
		return WriteForm(formName, writer, parameterValues);
	}

	private List<ParameterValue> GetFormParameters()
	{
		List<ParameterValue> list = new List<ParameterValue>();
		if (!IsApplicationPage)
		{
			string[] allKeys = Context.Request.QueryString.AllKeys;
			foreach (string text in allKeys)
			{
				if (!IsKnownParameter(text))
				{
					string value = Context.Request.QueryString[text];
					list.Add(new ParameterValue(text, value));
				}
			}
		}
		return list;
	}

	private static bool IsKnownParameter(string key)
	{
		if (!key.Equals("Page", StringComparison.OrdinalIgnoreCase) && !key.Equals("Design", StringComparison.OrdinalIgnoreCase) && !key.Equals("_cdt", StringComparison.OrdinalIgnoreCase))
		{
			return key.Equals("_cdv", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private string GetFormName()
	{
		string text = GetDefaultFormName();
		if (InDesign)
		{
			text = GetDesignerFormName(text);
		}
		else if (!string.IsNullOrEmpty(Context.Request.QueryString["Page"]))
		{
			text = Context.Request.QueryString["Page"];
		}
		return text;
	}

	protected virtual string GetDefaultFormName()
	{
		return "_AppHomeForm";
	}

	protected virtual string GetDesignerFormName(string formName)
	{
		formName = (string.IsNullOrEmpty(Context.Request.QueryString["Page"]) ? null : Context.Request.QueryString["Page"]);
		return formName;
	}

	protected FormXmlParser WriteForm(string formName, HtmlTextWriter writer, List<ParameterValue> parameterValues)
	{
		FormXmlParser parser = null;
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "WriteForm"))
		{
			if (!string.IsNullOrEmpty(formName))
			{
				PageLet form = GetForm(formName, parameterValues, out parser);
				writer.Write(FormWriter.GetFormJSON(form));
				writer.Write("; ");
			}
			else
			{
				writer.Write("null; ");
			}
		}
		return parser;
	}

	protected virtual PageLet GetForm(string formName, List<ParameterValue> parameterValues, out FormXmlParser parser)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		FormWriterGetFormParameters val = new FormWriterGetFormParameters(parameterValues ?? null);
		val.FormName = formName;
		val.IncludeBootstrapContext = true;
		FormWriterGetFormParameters val2 = val;
		return FormWriter.GetForm(val2, ref parser);
	}

	private static bool BrowserCeipEnabled()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		bool result = false;
		try
		{
			SPFarm local = SPFarm.Local;
			SPDiagnosticsService local2 = SPDiagnosticsService.Local;
			if (local2.CEIPEnabled && ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>().BrowserCEIPEnabled)
			{
				SafeSPSite site = Microsoft.Office.Access.Services.Host.MossHost.GetContextSite().Site;
				SPWebApplication webApplication = site.WebApplication;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)webApplication && (result = webApplication.BrowserCEIPEnabled))
				{
					SPSiteSubscription siteSubscription = site.SiteSubscription;
					if (siteSubscription != null)
					{
						SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
						try
						{
							SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
							settings.TryGetProperty("BSqmEnabled", ref result);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
				}
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}
}
