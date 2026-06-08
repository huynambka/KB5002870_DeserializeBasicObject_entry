using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002421 RID: 9249
	internal static class SPPageStateContext
	{
		// Token: 0x17006D00 RID: 27904
		// (get) Token: 0x06016B8C RID: 93068 RVA: 0x008AD518 File Offset: 0x008AB718
		internal static SPListItem ContextualListItem
		{
			get
			{
				return SPContext.Current.ListItem;
			}
		}

		// Token: 0x17006D01 RID: 27905
		// (get) Token: 0x06016B8D RID: 93069 RVA: 0x008AD524 File Offset: 0x008AB724
		internal static SPList ContextualList
		{
			get
			{
				return SPContext.Current.List;
			}
		}

		// Token: 0x17006D02 RID: 27906
		// (get) Token: 0x06016B8E RID: 93070 RVA: 0x008AD530 File Offset: 0x008AB730
		public static SPWeb ContextualWeb
		{
			get
			{
				return SPContext.GetContext(HttpContext.Current).Web;
			}
		}

		// Token: 0x17006D03 RID: 27907
		// (get) Token: 0x06016B8F RID: 93071 RVA: 0x008AD541 File Offset: 0x008AB741
		public static SPUser ContextualUser
		{
			get
			{
				return SPPageStateContext.ContextualWeb.CurrentUser;
			}
		}

		// Token: 0x17006D04 RID: 27908
		// (get) Token: 0x06016B90 RID: 93072 RVA: 0x008AD550 File Offset: 0x008AB750
		public static SPFile ContextualFile
		{
			get
			{
				SPFile spfile;
				try
				{
					SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
					if (contextualListItem != null)
					{
						SPFile file = SPContext.Current.File;
						spfile = file;
					}
					else
					{
						spfile = null;
					}
				}
				catch (NullReferenceException)
				{
					spfile = null;
				}
				catch (SPException)
				{
					spfile = null;
				}
				return spfile;
			}
		}

		// Token: 0x06016B91 RID: 93073 RVA: 0x008AD5A0 File Offset: 0x008AB7A0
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
			return text != null && text != SPPageStateContext.ContextualUser.LoginName;
		}

		// Token: 0x06016B92 RID: 93074 RVA: 0x008AD600 File Offset: 0x008AB800
		internal static string GetListItemVersion(SPListItem item)
		{
			if (item != null)
			{
				string text = "0";
				try
				{
					if (item.GetValue("owshiddenversion", false) != null)
					{
						text = item["owshiddenversion"].ToString();
						ULS.SendTraceTag(909404214U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Got List Item Version = {0}, ListItem: {1}", new object[] { text, item.Name });
					}
					return text;
				}
				catch (NullReferenceException)
				{
					ULS.SendTraceTag(909404215U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Got List Item Version nonexistent, ListItem: {0}", new object[] { item.Name });
					return "0";
				}
			}
			ULS.SendTraceTag(909404217U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Got List Item Version, but item was null.");
			return string.Empty;
		}

		// Token: 0x17006D05 RID: 27909
		// (get) Token: 0x06016B93 RID: 93075 RVA: 0x008AD6C4 File Offset: 0x008AB8C4
		internal static string CurrentItemVersion
		{
			get
			{
				return SPPageStateContext.GetListItemVersion(SPPageStateContext.ContextualListItem);
			}
		}

		// Token: 0x17006D06 RID: 27910
		// (get) Token: 0x06016B94 RID: 93076 RVA: 0x008AD6D0 File Offset: 0x008AB8D0
		internal static string CurrentItemCheckoutOwnerId
		{
			get
			{
				string text = string.Empty;
				if (SPPageStateContext.ContextualListItem != null)
				{
					try
					{
						string text2 = SPPageStateContext.ContextualListItem["CheckedOutUserId"] as string;
						if (!string.IsNullOrEmpty(text2) && text2.IndexOf(";", StringComparison.OrdinalIgnoreCase) > 0)
						{
							text = text2.Substring(0, text2.IndexOf(";", StringComparison.OrdinalIgnoreCase));
						}
					}
					catch (ArgumentException)
					{
					}
				}
				return text;
			}
		}

		// Token: 0x17006D07 RID: 27911
		// (get) Token: 0x06016B95 RID: 93077 RVA: 0x008AD740 File Offset: 0x008AB940
		internal static string AuthoredItemVersion
		{
			get
			{
				if (HttpContext.Current == null)
				{
					return string.Empty;
				}
				int? num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form);
				if (num != null)
				{
					return num.Value.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			}
		}

		// Token: 0x06016B96 RID: 93078 RVA: 0x008AD793 File Offset: 0x008AB993
		internal static void SetAuthoredItemInformation(Page page, string version, string user)
		{
			SPPageContentManager.RegisterHiddenField(page, SPPageStateContext.AuthoringItemFormField, version);
			SPPageContentManager.RegisterHiddenField(page, "SPPageStateContext_PreviousAuthoringItemUser", user);
		}

		// Token: 0x17006D08 RID: 27912
		// (get) Token: 0x06016B97 RID: 93079 RVA: 0x008AD7AD File Offset: 0x008AB9AD
		// (set) Token: 0x06016B98 RID: 93080 RVA: 0x008AD7D1 File Offset: 0x008AB9D1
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

		// Token: 0x06016B99 RID: 93081 RVA: 0x008AD7F4 File Offset: 0x008AB9F4
		internal static bool IsPageCurrentlyInSomeEditMode(Page page)
		{
			return SPPageStateContext.GetContextualControlMode(page) == SPControlMode.Edit || SPPageStateContext.FormContextMode == SPControlMode.Edit;
		}

		// Token: 0x17006D09 RID: 27913
		// (get) Token: 0x06016B9A RID: 93082 RVA: 0x008AD809 File Offset: 0x008ABA09
		internal static Uri RealCurrentUri
		{
			get
			{
				return new Uri(SPAlternateUrl.ContextUri, HttpContext.Current.Request.RawUrl);
			}
		}

		// Token: 0x06016B9B RID: 93083 RVA: 0x008AD824 File Offset: 0x008ABA24
		internal static SPControlMode GetContextualControlMode(Page currentPage)
		{
			SPControlMode spcontrolMode = SPControlMode.Display;
			if (currentPage == null)
			{
				ULS.SendTraceTag(909404260U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ConsoleUtilies.GetContextualControlMode had no currentPage so the current SPWebPartManager mode cannot be retrieved.");
			}
			else
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(currentPage) as SPWebPartManager;
				if (spwebPartManager != null)
				{
					try
					{
						WebPartDisplayMode displayMode = spwebPartManager.GetDisplayMode();
						if (displayMode != null && displayMode.AllowPageDesign)
						{
							spcontrolMode = SPControlMode.Edit;
						}
					}
					catch (SPException ex)
					{
						spcontrolMode = SPControlMode.Display;
						ULS.SendTraceTag(909404261U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception getting DisplayMode from SPWebPartManager. {0}", new object[] { ex });
					}
					catch (NullReferenceException ex2)
					{
						spcontrolMode = SPControlMode.Display;
						ULS.SendTraceTag(909404272U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception getting DisplayMode from SPWebPartManager. {0}", new object[] { ex2 });
					}
				}
			}
			return spcontrolMode;
		}

		// Token: 0x17006D0A RID: 27914
		// (get) Token: 0x06016B9C RID: 93084 RVA: 0x008AD8E8 File Offset: 0x008ABAE8
		// (set) Token: 0x06016B9D RID: 93085 RVA: 0x008AD918 File Offset: 0x008ABB18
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
					ULS.SendTraceTag(909405240U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Setting [{0}] as the FormContext.FormMode for the current page", new object[] { value.ToString() });
					context.FormContext.FormMode = value;
					return;
				}
				if (formMode != value)
				{
					ULS.SendTraceTag(909405296U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "WARNING: Cannot change FormContext.FormMode to [{0}] because it is already set to [{1}]", new object[]
					{
						value.ToString(),
						formMode.ToString()
					});
				}
			}
		}

		// Token: 0x17006D0B RID: 27915
		// (get) Token: 0x06016B9E RID: 93086 RVA: 0x008AD9B6 File Offset: 0x008ABBB6
		public static bool ApprovalWorkflowConfigured
		{
			get
			{
				return SPPageStateContext.ContextualList != null && SPPageStateContext.ContextualList.DefaultContentApprovalWorkflowId != Guid.Empty;
			}
		}

		// Token: 0x0400E86C RID: 59500
		internal const string AuthoringUserFormField = "SPPageStateContext_PreviousAuthoringItemUser";

		// Token: 0x0400E86D RID: 59501
		internal const string AuthoringErrorQueryString = "PageStateError";

		// Token: 0x0400E86E RID: 59502
		internal const string ItemInLockingWorkflow = "ItemInLockingWorkflow";

		// Token: 0x0400E86F RID: 59503
		internal const string FormContextField = "MSOAuthoringConsole_FormContext";

		// Token: 0x0400E870 RID: 59504
		internal const string WorkflowEditContextField = "MSOAC_EditDuringWorkflow";

		// Token: 0x0400E871 RID: 59505
		internal static string AuthoringItemFormField = "SPPageStateContext_PreviousAuthoringVersion";
	}
}
