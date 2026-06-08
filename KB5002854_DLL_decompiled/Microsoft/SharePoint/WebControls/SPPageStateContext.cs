using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal static class SPPageStateContext
{
	internal const string AuthoringUserFormField = "SPPageStateContext_PreviousAuthoringItemUser";

	internal const string AuthoringErrorQueryString = "PageStateError";

	internal const string ItemInLockingWorkflow = "ItemInLockingWorkflow";

	internal const string FormContextField = "MSOAuthoringConsole_FormContext";

	internal const string WorkflowEditContextField = "MSOAC_EditDuringWorkflow";

	internal static string AuthoringItemFormField = "SPPageStateContext_PreviousAuthoringVersion";

	internal static SPListItem ContextualListItem => SPContext.Current.ListItem;

	internal static SPList ContextualList => SPContext.Current.List;

	public static SPWeb ContextualWeb => SPContext.GetContext(HttpContext.Current).Web;

	public static SPUser ContextualUser => ContextualWeb.CurrentUser;

	public static SPFile ContextualFile
	{
		get
		{
			try
			{
				SPListItem contextualListItem = ContextualListItem;
				if (contextualListItem != null)
				{
					return SPContext.Current.File;
				}
				return null;
			}
			catch (NullReferenceException)
			{
				return null;
			}
			catch (SPException)
			{
				return null;
			}
		}
	}

	internal static string CurrentItemVersion => GetListItemVersion(ContextualListItem);

	internal static string CurrentItemCheckoutOwnerId
	{
		get
		{
			string result = string.Empty;
			if (ContextualListItem != null)
			{
				try
				{
					string text = ContextualListItem["CheckedOutUserId"] as string;
					if (!string.IsNullOrEmpty(text) && text.IndexOf(";", StringComparison.OrdinalIgnoreCase) > 0)
					{
						result = text.Substring(0, text.IndexOf(";", StringComparison.OrdinalIgnoreCase));
					}
				}
				catch (ArgumentException)
				{
				}
			}
			return result;
		}
	}

	internal static string AuthoredItemVersion
	{
		get
		{
			if (HttpContext.Current != null)
			{
				int? num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, AuthoringItemFormField, SPRequestParameterSource.Form);
				if (num.HasValue)
				{
					return num.Value.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			}
			return string.Empty;
		}
	}

	internal static string AuthoredItemOwner
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SPPageStateContext_PreviousAuthoringItemUser", SPRequestParameterSource.Form);
			}
			return string.Empty;
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Request.Form["SPPageStateContext_PreviousAuthoringItemUser"] = value;
			}
		}
	}

	internal static Uri RealCurrentUri => new Uri(SPAlternateUrl.ContextUri, HttpContext.Current.Request.RawUrl);

	public static SPControlMode FormContextMode
	{
		get
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.FormContext != null)
			{
				return context.FormContext.FormMode;
			}
			return SPControlMode.Invalid;
		}
		set
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			SPControlMode formMode = context.FormContext.FormMode;
			if (value != SPControlMode.Invalid)
			{
				ULS.SendTraceTag(909405240u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Setting [{0}] as the FormContext.FormMode for the current page", value.ToString());
				context.FormContext.FormMode = value;
			}
			else if (formMode != value)
			{
				ULS.SendTraceTag(909405296u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "WARNING: Cannot change FormContext.FormMode to [{0}] because it is already set to [{1}]", value.ToString(), formMode.ToString());
			}
		}
	}

	public static bool ApprovalWorkflowConfigured
	{
		get
		{
			if (ContextualList != null && ContextualList.DefaultContentApprovalWorkflowId != Guid.Empty)
			{
				return true;
			}
			return false;
		}
	}

	internal static bool IsCheckedOutByOtherUser(SPFile file)
	{
		if (file == null)
		{
			return false;
		}
		string text;
		try
		{
			object obj = file.Properties["vti_sourcecontrolcheckedoutby"];
			if (obj == null)
			{
				return false;
			}
			text = (string)obj;
		}
		catch (SPException)
		{
			return true;
		}
		if (text != null)
		{
			return text != ContextualUser.LoginName;
		}
		return false;
	}

	internal static string GetListItemVersion(SPListItem item)
	{
		if (item != null)
		{
			string text = "0";
			try
			{
				if (item.GetValue("owshiddenversion", bThrowException: false) != null)
				{
					text = item["owshiddenversion"].ToString();
					ULS.SendTraceTag(909404214u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Got List Item Version = {0}, ListItem: {1}", text, item.Name);
				}
				return text;
			}
			catch (NullReferenceException)
			{
				ULS.SendTraceTag(909404215u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Got List Item Version nonexistent, ListItem: {0}", item.Name);
				return "0";
			}
		}
		ULS.SendTraceTag(909404217u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Got List Item Version, but item was null.");
		return string.Empty;
	}

	internal static void SetAuthoredItemInformation(Page page, string version, string user)
	{
		SPPageContentManager.RegisterHiddenField(page, AuthoringItemFormField, version);
		SPPageContentManager.RegisterHiddenField(page, "SPPageStateContext_PreviousAuthoringItemUser", user);
	}

	internal static bool IsPageCurrentlyInSomeEditMode(Page page)
	{
		if (GetContextualControlMode(page) != SPControlMode.Edit)
		{
			return FormContextMode == SPControlMode.Edit;
		}
		return true;
	}

	internal static SPControlMode GetContextualControlMode(Page currentPage)
	{
		SPControlMode result = SPControlMode.Display;
		if (currentPage == null)
		{
			ULS.SendTraceTag(909404260u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ConsoleUtilies.GetContextualControlMode had no currentPage so the current SPWebPartManager mode cannot be retrieved.");
		}
		else if (WebPartManager.GetCurrentWebPartManager(currentPage) is SPWebPartManager sPWebPartManager)
		{
			try
			{
				WebPartDisplayMode displayMode = sPWebPartManager.GetDisplayMode();
				if (displayMode != null && displayMode.AllowPageDesign)
				{
					result = SPControlMode.Edit;
				}
			}
			catch (SPException ex)
			{
				result = SPControlMode.Display;
				ULS.SendTraceTag(909404261u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception getting DisplayMode from SPWebPartManager. {0}", ex);
			}
			catch (NullReferenceException ex2)
			{
				result = SPControlMode.Display;
				ULS.SendTraceTag(909404272u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception getting DisplayMode from SPWebPartManager. {0}", ex2);
			}
		}
		return result;
	}
}
