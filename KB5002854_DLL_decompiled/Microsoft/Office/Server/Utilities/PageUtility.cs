using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PageUtility
{
	private const string propNamePagesListName = "__PagesListName";

	private const string PropNamePagesListId = "__PagesListId";

	public static SPControlMode FormContextMode
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context == null || context.FormContext == null)
			{
				return (SPControlMode)0;
			}
			return context.FormContext.FormMode;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			SPContext context = SPContext.GetContext(HttpContext.Current);
			SPControlMode formMode = context.FormContext.FormMode;
			if ((int)value != 0)
			{
				ULS.SendTraceTag(929462835u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Setting [{0}] as the FormContext.FormMode for the current page", ((object)value).ToString());
				context.FormContext.FormMode = value;
			}
			else if (formMode != value)
			{
				ULS.SendTraceTag(929462836u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "WARNING: Cannot change FormContext.FormMode to [{0}] because it is already set to [{1}]", ((object)value).ToString(), ((object)formMode).ToString());
			}
		}
	}

	public static string PropNamePagesListName => "__PagesListName";

	public static string DefaultPagesListName => SPUtility.GetLocalizedString("$Resources:osrvcore,List_Pages_UrlName;", (string)null, checked((uint)Thread.CurrentThread.CurrentUICulture.LCID));

	private PageUtility()
	{
	}

	public static bool IsPageCurrentlyInSomeEditMode(Page page)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)GetContextualControlMode(page) != 2)
		{
			return (int)FormContextMode == 2;
		}
		return true;
	}

	public static SPControlMode GetContextualControlMode(Page currentPage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SPControlMode result = (SPControlMode)1;
		if (currentPage == null)
		{
			ULS.SendTraceTag(929462832u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ConsoleUtilies.GetContextualControlMode had no currentPage so the current SPWebPartManager mode cannot be retrieved.");
		}
		else
		{
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(currentPage);
			SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
			if (val != null)
			{
				try
				{
					WebPartDisplayMode displayMode = val.GetDisplayMode();
					if (displayMode != null && displayMode.AllowPageDesign)
					{
						result = (SPControlMode)2;
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					result = (SPControlMode)1;
					ULS.SendExceptionTag(929462833u, ULSCat.msoulscat_CMS_Publishing, (Exception)(object)ex2, "Exception getting DisplayMode from SPWebPartManager");
				}
				catch (NullReferenceException ex3)
				{
					result = (SPControlMode)1;
					ULS.SendExceptionTag(929462834u, ULSCat.msoulscat_CMS_Publishing, ex3, "Exception getting DisplayMode from SPWebPartManager");
				}
			}
		}
		return result;
	}

	public static string GetPagesListName(SPWeb web)
	{
		//IL_006a: Expected O, but got Unknown
		CommonUtility.ConfirmNotNull(web, "web");
		if (!((StringDictionary)(object)web.Properties).ContainsKey("__PagesListName"))
		{
			if (web.AllProperties.ContainsKey("__PagesListId"))
			{
				string text = web.AllProperties["__PagesListId"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					SPList val = null;
					try
					{
						val = web.Lists[new Guid(text)];
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(3699270u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Pages list:'{0}', does not exist in web:'{1}'. Exception:'{2}'", text, web.ID, ex2);
					}
					if (val != null && val.RootFolder != null)
					{
						string name = val.RootFolder.Name;
						((StringDictionary)(object)web.Properties)["__PagesListName"] = name;
						return name;
					}
				}
			}
			return SPUtility.GetLocalizedString("$Resources:osrvcore,List_Pages_UrlName;", (string)null, web.Language);
		}
		return ((StringDictionary)(object)web.Properties)["__PagesListName"].ToString();
	}

	public static void SetPagesListName(SPWeb web, string name)
	{
		CommonUtility.ConfirmNotNull(web, "web");
		CommonUtility.ConfirmNotNull(name, "name");
		((StringDictionary)(object)web.Properties)["__PagesListName"] = name;
	}
}
