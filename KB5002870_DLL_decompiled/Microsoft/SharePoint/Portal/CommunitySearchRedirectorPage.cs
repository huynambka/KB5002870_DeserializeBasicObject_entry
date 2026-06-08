using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommunitySearchRedirectorPage : LayoutsPageBase
{
	internal const string WebParameterName = "Web";

	internal const string ListParameterName = "List";

	internal const string ItemIdParameterName = "ID";

	internal const string MessageRedirectUrlTemplate = "{0}/{1}/Flat.aspx?Paged=TRUE&p_Modified={2}&p_ID={3}&RootFolder={4}&PageFirstRow=1&TreeField=Folders&TreeValue={5}&ProcessQStringToCAML=1&&View={6}";

	protected PlaceHolder ListFormWebPartPlaceHolder;

	private static string BuildRedirectUrl(SPList list, SPListItem item)
	{
		ULS.SendTraceTag(139338u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: Building redirection url for list: \"" + list.ID.ToString("B", CultureInfo.InvariantCulture) + "\" and item #" + ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture) + ".");
		string text = null;
		string text2 = list.ParentWeb.Url.ToString(CultureInfo.InvariantCulture);
		string text3 = list.RootFolder.Url.ToString(CultureInfo.InvariantCulture);
		string text4 = ((DateTime)item[SPBuiltInFieldId.Modified]).Subtract(new TimeSpan(0, 0, 1)).ToUniversalTime().ToString("yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
		string s = ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
		int num = int.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
		int num2 = checked(num - 1);
		int num3 = (int)item[SPBuiltInFieldId.ParentFolderId];
		SPListItem itemById = list.GetItemById(num3);
		string text5 = (string)itemById[SPBuiltInFieldId.FileRef];
		string text6 = (string)itemById[SPBuiltInFieldId.Title];
		string text7 = list.Views.GetViewByBaseViewId("2").ID.ToString("B", CultureInfo.InvariantCulture);
		text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/Flat.aspx?Paged=TRUE&p_Modified={2}&p_ID={3}&RootFolder={4}&PageFirstRow=1&TreeField=Folders&TreeValue={5}&ProcessQStringToCAML=1&&View={6}", text2, text3, SPEncode.UrlEncode(text4), num2.ToString(CultureInfo.InvariantCulture), SPEncode.UrlEncode(text5), SPEncode.UrlEncode(text6), text7);
		ULS.SendTraceTag(139339u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: Redirecting url: \"" + text + "\"");
		return text;
	}

	private void AddListFormWebPart(SPList list, int itemId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListFormWebPart val = new ListFormWebPart();
		val.ListId = list.ID;
		val.PageType = (PAGETYPE)4;
		val.ListItemId = itemId;
		((Part)(object)val).ChromeType = PartChromeType.None;
		ListFormWebPart child = val;
		ListFormWebPartPlaceHolder.Controls.Add((Control)(object)child);
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = true;
		LocStringId val = (LocStringId)8163;
		string text = null;
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Web");
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "List");
		string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ID");
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "Web");
		Guid? guid2 = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "List");
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ID");
		if (string.IsNullOrEmpty(value2))
		{
			val = (LocStringId)8154;
			ULS.SendTraceTag(139341u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: List parameter is missing.");
		}
		else if (string.IsNullOrEmpty(value3))
		{
			val = (LocStringId)8155;
			ULS.SendTraceTag(139342u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: ID parameter is missing.");
		}
		else if (!string.IsNullOrEmpty(value) && !guid.HasValue)
		{
			val = (LocStringId)8157;
			ULS.SendTraceTag(139343u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: Web parameter is not a valid Guid.");
		}
		else if (!guid2.HasValue)
		{
			val = (LocStringId)8156;
			ULS.SendTraceTag(139344u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: List parameter is not a valid Guid.");
		}
		else if (!num.HasValue)
		{
			val = (LocStringId)8158;
			ULS.SendTraceTag(139345u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: ID parameter is not a valid integer.");
		}
		else
		{
			SPSite site = SPContext.Current.Site;
			if (!guid.HasValue)
			{
				guid = SPContext.Current.Web.ID;
			}
			SPWeb val2 = site.OpenWeb(guid.Value);
			try
			{
				if (val2 != null)
				{
					SPList val3 = null;
					try
					{
						val3 = val2.Lists.GetList(guid2.Value, false);
					}
					catch (SPException)
					{
						val = (LocStringId)8160;
						ULS.SendTraceTag(139346u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: List Guid does not identify a List.");
					}
					if (val3 != null)
					{
						if (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SearchRedirect") == "0")
						{
							AddListFormWebPart(val3, num.Value);
							flag2 = false;
						}
						else
						{
							SPListItem val4 = null;
							try
							{
								val4 = val3.GetItemById(num.Value);
							}
							catch (SPException)
							{
								val = (LocStringId)8161;
								ULS.SendTraceTag(139347u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: Item ID does not identify an Item.");
							}
							if (val4 != null)
							{
								text = BuildRedirectUrl(val3, val4);
								flag = true;
							}
						}
					}
				}
				else
				{
					val = (LocStringId)8159;
					ULS.SendTraceTag(139348u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySearchRedirector.Page_Load: Web Guid does not identify a Web.");
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		if (!flag2)
		{
			return;
		}
		try
		{
			if (flag)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text = ServerApplication.GetMappedUrl(ServerApplication.GetCanonicalUrl(text));
					text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
					if (!SPUtility.Redirect(text, (SPRedirectFlags)66, ((Control)(object)this).Context))
					{
						val = (LocStringId)8162;
						flag = false;
					}
				}
			}
			else
			{
				ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString(val));
			}
		}
		catch (ThreadAbortException)
		{
			throw;
		}
	}
}
