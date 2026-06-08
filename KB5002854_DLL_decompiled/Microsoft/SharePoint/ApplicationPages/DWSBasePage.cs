using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class DWSBasePage : LayoutsPageBase
{
	private bool fInited;

	private bool fSourceInited;

	internal SPWeb Web;

	internal SPFile File;

	internal SPDocumentLibrary Doclib;

	internal SPListItem DocItem;

	internal string strLink = string.Empty;

	internal string strSourceFileName;

	internal SPWeb SourceWeb;

	internal SPFile SourceFile;

	internal SPList SourceDoclib;

	internal SPListItem SourceDocItem;

	internal string strSrcLink = string.Empty;

	internal void EnsureInfo()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		if (!fInited)
		{
			fInited = true;
			SPUtility.SetThreadCulture(Web);
			Web = SPControl.GetContextWeb(((Control)(object)this).Context);
			Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "list").Value;
			Doclib = (SPDocumentLibrary)Web.Lists[value];
			int value2 = SPRequestParameterUtility.GetValue<int?>(((Page)this).Request, "item").Value;
			SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
			DocItem = ((SPList)Doclib).GetItemById(value2);
			File = DocItem.File;
			string text = Web.Url + "/" + File.Url;
			strLink = "<a href=\"" + SPHttpUtility.UrlPathEncode(text, true) + "\">" + SPHttpUtility.HtmlEncode(text) + "</a>";
		}
	}

	internal void EnsureSourceInfo()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		if (fSourceInited)
		{
			return;
		}
		fSourceInited = true;
		string text = null;
		try
		{
			strSourceFileName = ((SPItem)DocItem)["_SourceUrl"].ToString();
			try
			{
				text = Web.Site.Url;
			}
			catch
			{
				text = Web.Url.Substring(0, Web.Url.IndexOf(Web.ServerRelativeUrl));
			}
			if (!strSourceFileName.StartsWith(text) || string.Compare(strSourceFileName, Web.Url + "/" + File.Url, ignoreCase: true) == 0)
			{
				strSourceFileName = "";
			}
		}
		catch
		{
			strSourceFileName = "";
		}
		if (!(strSourceFileName != ""))
		{
			return;
		}
		try
		{
			SPSite val = new SPSite(new Uri(strSourceFileName).ToString());
			SourceWeb = val.OpenWeb();
			if (SPKillSwitch.IsActivated(new Guid("E34E1911-A7D6-4047-8FBB-9B62D3E510AC"), "09/05/2016", "Use SPResourcePath KillSwitch"))
			{
				SourceFile = SourceWeb.GetFile(SPResourcePath.FromDecodedUrl(strSourceFileName));
			}
			else
			{
				SourceFile = SourceWeb.GetFile(strSourceFileName);
			}
			SourceDocItem = SourceFile.Item;
			SourceDoclib = SourceDocItem.ParentList;
			string text2 = SourceWeb.Url + "/" + SourceFile.Url;
			strSrcLink = "<a href=\"" + SPHttpUtility.UrlPathEncode(text2, true) + "\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
		}
		catch
		{
			SourceFile = null;
			SourceDocItem = null;
			SourceDoclib = null;
		}
	}

	internal void CopyWebParts(SPFile fileFrom, SPFile fileTo, SPWeb webTo)
	{
		//IL_00bc: Expected O, but got Unknown
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = Web.GetLimitedWebPartManager(fileFrom.Url, PersonalizationScope.Shared);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager2 = webTo.GetLimitedWebPartManager(fileTo.Url, PersonalizationScope.Shared);
				try
				{
					SPLimitedWebPartCollection webParts = limitedWebPartManager.WebParts;
					int num = 0;
					while (((ReadOnlyCollectionBase)(object)limitedWebPartManager2.WebParts).Count > 0)
					{
						limitedWebPartManager2.DeleteWebPart(limitedWebPartManager2.WebParts[0]);
					}
					try
					{
						while (true)
						{
							WebPart webPart = webParts[num];
							string zoneID = limitedWebPartManager.GetZoneID(webPart);
							int zoneIndex = webPart.ZoneIndex;
							if (webPart != null)
							{
								ListViewWebPart val = (ListViewWebPart)(object)((webPart is ListViewWebPart) ? webPart : null);
								if (val != null)
								{
									val.WebId = Web.ID;
								}
								limitedWebPartManager2.AddWebPart(webPart, zoneID, zoneIndex);
							}
							num++;
						}
					}
					catch (ArgumentOutOfRangeException)
					{
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			string text = WebPartPageResource.GetString("InvalidUrlArgument");
			if (((Exception)(object)ex3).Message != text)
			{
				throw;
			}
		}
	}
}
