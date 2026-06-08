using System;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PortalApi : SitePage
{
	protected PageLevelError PageLevelError;

	protected override void OnLoad(EventArgs e)
	{
		Page.Response.Expires = -1;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		PortalApiCall pac = null;
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "Cmd");
		if (value == null)
		{
			DoFail();
			return;
		}
		try
		{
			bool flag = true;
			if (StringSupport.StringCompareInvariantCulture("PINTOMYPAGE", value, ignoreCase: true) == 0)
			{
				pac = new PortalApiCall(EHttpMethod.Post, new string[6] { "ListTitle", "ListViewUrl", "ReturnUrl", "BaseType", "ServerTemplate", "IconUrl" }, new string[6] { "QuickLinksTitle", "QuickLinksUrl", "QuickLinksReturnUrl", "BaseType", "ServerTemplate", "IconUrl" }, new string[1] { "Mode" }, new string[1] { "Link" }, EPage.QuickLinks, ResourceFileContext.LayoutsPageWithSubWeb);
			}
			else if (StringSupport.StringCompareInvariantCulture("MYSITE", value, ignoreCase: true) == 0)
			{
				UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
				if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
				{
					Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
					Guid partitionID = rawPartitionID;
					string mySitePortalUrl = proxy.GetMySitePortalUrl(SPControl.GetContextSite(HttpContext.Current).Zone, partitionID);
					if (!string.IsNullOrEmpty(mySitePortalUrl))
					{
						string text = UrlUtility.EnsureTrailingSlash(mySitePortalUrl) + "_layouts/MySite.aspx?Redirect=1";
						SPUtility.Redirect(text, (SPRedirectFlags)2, HttpContext.Current);
					}
				}
			}
			else if (StringSupport.StringCompareInvariantCulture("SEARCH", value, ignoreCase: true) == 0)
			{
				pac = new PortalApiCall(EHttpMethod.Get, new string[1] { "SearchString" }, new string[1] { "k" }, null, null, EPage.Search, ResourceFileContext.SiteURL);
			}
			if (flag)
			{
				DoRedirect(pac);
			}
		}
		catch (ThreadAbortException ex)
		{
			ULS.SendTraceTag(930115953u, ULSCat.msoulscat_portalapi_cs, ULSTraceLevel.Monitorable, "ThreadAbortException in PortalApi (probably caused by a Redirect) {0}", ex.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930115954u, ULSCat.msoulscat_portalapi_cs, ULSTraceLevel.High, "Exception in PortalApi {0}", ex2.ToString());
			DoFail();
		}
	}

	private void DoRedirect(PortalApiCall pac)
	{
		if (pac.ParamsIn.Length != pac.ParamsOut.Length)
		{
			throw new Exception("In and Out parameters do not match");
		}
		CURLBuilder cURLBuilder = new CURLBuilder(pac.RFC, pac.Page);
		if (pac.QueryStringNames.Length != pac.QueryStringValues.Length)
		{
			throw new Exception("QueryString Name and Values parameters do not match");
		}
		checked
		{
			for (int i = 0; i < pac.QueryStringNames.Length; i++)
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, pac.QueryStringNames[i]);
				if (value == null)
				{
					value = SPRequestParameterUtility.GetValue<string>(base.Request, pac.QueryStringNames[i], (SPRequestParameterSource)1);
				}
				if (value == null)
				{
					cURLBuilder.SetParam(pac.QueryStringNames[i], pac.QueryStringValues[i]);
				}
				else
				{
					cURLBuilder.SetParam(pac.QueryStringValues[i], value);
				}
			}
			if (pac.Method == EHttpMethod.Get)
			{
				for (int i = 0; i < pac.ParamsIn.Length; i++)
				{
					string value = SPRequestParameterUtility.GetValue<string>(base.Request, pac.ParamsIn[i]);
					if (value == null)
					{
						value = SPRequestParameterUtility.GetValue<string>(base.Request, pac.ParamsIn[i], (SPRequestParameterSource)1);
					}
					if (value != null)
					{
						cURLBuilder.SetParam(pac.ParamsOut[i], value);
					}
				}
				SPUtility.Redirect(cURLBuilder.URL, (SPRedirectFlags)64, HttpContext.Current);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < pac.ParamsIn.Length; i++)
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, pac.ParamsIn[i], (SPRequestParameterSource)1);
				if (string.IsNullOrEmpty(value))
				{
					value = SPRequestParameterUtility.GetValue<string>(base.Request, pac.ParamsIn[i]);
				}
				if (string.IsNullOrEmpty(value) && StringSupport.StringCompareInvariantCulture(pac.ParamsIn[i], "ReturnUrl", ignoreCase: true) == 0)
				{
					value = PageInfo.GetUrlReferer();
				}
				if (value != null && value.Length < 2048)
				{
					SPPageContentManager.RegisterHiddenField((Page)this, pac.ParamsOut[i], value);
				}
			}
			stringBuilder.Append("function SubmitData() { \n");
			stringBuilder.Append("var theform=document.forms[0]; \n");
			stringBuilder.Append("theform.action=\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(cURLBuilder.URL));
			stringBuilder.Append("\";\n");
			stringBuilder.Append("theform.submit(); } ");
			SPPageContentManager.RegisterStartupScript((Page)this, GetType(), "Startup", stringBuilder.ToString());
		}
	}

	private void DoFail()
	{
		ULS.SendTraceTag(930115955u, ULSCat.msoulscat_portalapi_cs, ULSTraceLevel.High, "Failed to redirect in PortalApi");
		PageLevelError.ErrorTextLocId = (LocStringId)5025;
		SPPageContentManager.RegisterStartupScript((Page)this, GetType(), "Startup", "function SubmitData(){}");
	}

	protected override void SavePageStateToPersistenceMedium(object ViewState)
	{
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return null;
	}
}
