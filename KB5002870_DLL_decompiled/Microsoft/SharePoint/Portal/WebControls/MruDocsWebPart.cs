using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class MruDocsWebPart : WebPart, ICallbackEventHandler
{
	private int recentDocsMax = 15;

	private static Assembly dataProviderAssembly;

	private static Type dataProviderType;

	private static Dictionary<string, string> applicationToProgIdMap;

	[DefaultValue("2")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string BaseViewID { get; set; }

	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(true)]
	public int RecentDocsMax
	{
		get
		{
			return recentDocsMax;
		}
		set
		{
			recentDocsMax = value;
		}
	}

	private static string ViewTitle => SPUtility.GetLocalizedString("$Resources:core,MRUDocsWebPartTitle;", "core", checked((uint)CultureInfo.CurrentUICulture.LCID));

	private static Assembly DataProviderAssembly
	{
		get
		{
			if (dataProviderAssembly == null)
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					dataProviderAssembly = Assembly.Load(MruDocsSettings.Instance.MruDocsDataProviderAssemblyName);
				}
			}
			return dataProviderAssembly;
		}
	}

	private static Type DataProviderType
	{
		get
		{
			if (dataProviderType == null)
			{
				dataProviderType = DataProviderAssembly.GetType(MruDocsSettings.Instance.MruDocsDataProviderTypeName);
			}
			return dataProviderType;
		}
	}

	private static Dictionary<string, string> ApplicationToProgIdMap
	{
		get
		{
			if (applicationToProgIdMap == null || applicationToProgIdMap.Count == 0)
			{
				applicationToProgIdMap = new Dictionary<string, string>();
				applicationToProgIdMap.Add("Word", "Word.Document");
				applicationToProgIdMap.Add("Publisher", "Publisher.Document");
				applicationToProgIdMap.Add("PowerPoint", "PowerPoint.Slide");
				applicationToProgIdMap.Add("Visio", "Visio.Drawing");
				applicationToProgIdMap.Add("Access", "");
				applicationToProgIdMap.Add("Excel", "Excel.Sheet");
				applicationToProgIdMap.Add("InfoPath", "InfoPath.Document");
				applicationToProgIdMap.Add("Project", "");
				applicationToProgIdMap.Add("OneNote", "Onenote.Notebook");
			}
			return applicationToProgIdMap;
		}
	}

	internal static IEnumerable<MruDocsData> GetMruDocsData()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MruDocsWebPart.GetMruDocsData");
		try
		{
			IEnumerable<IMruDocumentItem> documentList = null;
			IMruDocsDataProvider mruDocsDataProvider = (IMruDocsDataProvider)Activator.CreateInstance(DataProviderType);
			string currentUserPUID = GetCurrentUserPUID();
			if (mruDocsDataProvider.TryGetUserMru(currentUserPUID, out documentList))
			{
				return (from doc in documentList
					orderby doc.IsPinned descending, doc.Timestamp descending
					select doc).Select((IMruDocumentItem mruDocumentItem, int index) => new MruDocsData(index, mruDocumentItem.FileName, mruDocumentItem.DocumentUrl, mruDocumentItem.Application, mruDocumentItem.IsPinned, mruDocumentItem.Timestamp, GetIconUrl(mruDocumentItem)));
			}
			return Enumerable.Empty<MruDocsData>();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3978757u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MruDocsWebPart.GetMruDocsData:Exception {0}", ex.ToString());
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetListData()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MruDocsWebPart.GetListData");
		try
		{
			IEnumerable<IMruDocumentItem> documentList = null;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"Row\":");
			stringBuilder.Append("[");
			try
			{
				IMruDocsDataProvider mruDocsDataProvider = (IMruDocsDataProvider)Activator.CreateInstance(DataProviderType);
				string currentUserPUID = GetCurrentUserPUID();
				if (!mruDocsDataProvider.TryGetUserMru(currentUserPUID, out documentList))
				{
					return null;
				}
				documentList = (from doc in documentList
					orderby doc.IsPinned descending, doc.Timestamp descending
					select doc).Take(RecentDocsMax);
				int num = 0;
				foreach (IMruDocumentItem item in documentList)
				{
					MruDocsData mruDocsData = new MruDocsData(num, item.FileName, item.DocumentUrl, item.Application, item.IsPinned, item.Timestamp, GetIconUrl(item));
					if (num > 0)
					{
						stringBuilder.Append(",");
					}
					mruDocsData.WriteTo(stringBuilder);
					num = checked(num + 1);
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2434698u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MruDocsWebPart.GetListData. Exception {0}", ex.ToString());
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(2434699u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MruDocsWebPart.GetListData:Exception {0}", ex2.ToString());
			}
			catch (SecurityNegotiationException ex3)
			{
				ULS.SendTraceTag(2434700u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MruDocsWebPart.GetListData failed. Could not establish a secure session. Exception: {0}", ex3.ToString());
			}
			catch (EndpointNotFoundException ex4)
			{
				ULS.SendTraceTag(2434701u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MruDocsWebPart.GetListData failed. Endpoint not found. Exception: {0}", ex4.ToString());
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(2434702u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "MruDocsWebPart.GetListData failed. Unkonwn exception. Exception: {0}", ex5.ToString());
			}
			stringBuilder.Append("]");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetIconUrl(IMruDocumentItem mruDocumentItem)
	{
		string text = string.Empty;
		int num = mruDocumentItem.FileName.LastIndexOf('.');
		if (num == -1 && ApplicationToProgIdMap.ContainsKey(mruDocumentItem.Application))
		{
			text = ApplicationToProgIdMap[mruDocumentItem.Application];
		}
		string text2 = SPUtility.MapToIcon(SPContext.Current.Web, mruDocumentItem.FileName, text, (IconSize)0);
		return SPUrlUtility.CombineUrl("/" + SPUtility.ContextLayoutsFolder + "/images/", text2);
	}

	private static string GetCurrentUserPUID()
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		string text = null;
		if (currentPrincipal != null)
		{
			IIdentity identity = currentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val != null)
			{
				List<Claim> list = new List<Claim>(val.Claims.FindAll((Predicate<Claim>)((Claim x) => object.Equals(x.ClaimType, SPClaimTypes.ProviderUserKey))));
				if (list != null && list.Count > 0)
				{
					text = list[0].Value;
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Split('@')[0];
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2434704u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "{0}:{1}", "MruDocsWebPart.GetCurrentUserPUID: Did not expect identity to be null");
			}
		}
		return text;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(Page);
		if (pageProfile != null && pageProfile.IsSelf)
		{
			ScriptLink.Register((Control)this, Page, "clienttemplates.js", false, false);
			ScriptLink.Register((Control)this, Page, "MruDocs.js", false, false);
			string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "globalArg_" + ID, "MruDocsReceiveData", "globalContext_" + ID, "MruDocsFetchDataError", useAsync: true);
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "FetchMruDocsDataFromServer", GetScriptForCallBack(callbackEventReference));
			SPPageContentManager.RegisterStartupScript(Page, GetType(), ID, GetStartupScript());
		}
		else
		{
			Visible = false;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		try
		{
			writer.AddAttribute("id", "script" + ID);
			writer.RenderBeginTag("div");
			writer.RenderEndTag();
			writer.AddAttribute("id", "scriptPaging" + ID);
			writer.RenderBeginTag("div");
			writer.RenderEndTag();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2434706u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MruDocsWebPart.RenderWebPart:Exception", ex.ToString());
			throw;
		}
		base.Render(writer);
	}

	private string GetScriptForCallBack(string sCallBackFunctionInvocation)
	{
		return "\r\n                        var globalArg_" + ID + ";\r\n                        var globalContext_" + ID + ";\r\n                        function FetchMruDocsDataFromServer(arg, context)\r\n                        {\r\n                            globalArg_" + ID + " =  arg ;\r\n                            globalContext_" + ID + " = context;\r\n                            setTimeout(\"" + sCallBackFunctionInvocation + "\", 0);\r\n                        }";
	}

	public string GetCallbackResult()
	{
		return GetListData();
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
	}

	private string GetStartupScript()
	{
		return "\r\n                         var ctx=new ContextInfo();\r\n                         ctx.wpq='" + SPHttpUtility.EcmaScriptStringLiteralEncode(ID) + "';\r\n                         ctx.ctxId='ctx" + ID + "';\r\n                         ctx.ListTitle='" + SPHttpUtility.EcmaScriptStringLiteralEncode(ViewTitle) + "';\r\n                         ctx.Templates={};\r\n                         ctx.BasePermissions=new BasePermissions();\r\n                         ctx.ListData={\"Row\" : [] };\r\n                         ctx.BaseViewID=" + SPHttpUtility.EcmaScriptStringLiteralEncode("2") + ";\r\n                         ctx.LocalStorageCacheTTL=" + MruDocsSettings.Instance.MruDocsWebpartCacheExpiryTimeInSecs + ";\r\n                         ctx.RecentDocsMax =" + RecentDocsMax + ";\r\n                         ctx.NumberOfItemsToDisplayMax = 5;\r\n                         ctx.CountOfItems = 0;\r\n                         ctx.ListTemplateType=200;\r\n                         ctx.listBaseType=0;\r\n                         ctx.listTemplate=200;\r\n                         ctx.IsClientRendering=true;\r\n                         ctx.view='MruDocs';\r\n                         g_ctxDict['ctx" + ID + "']=ctx;\r\n                         RenderListView(ctx, ctx.wpq);";
	}
}
