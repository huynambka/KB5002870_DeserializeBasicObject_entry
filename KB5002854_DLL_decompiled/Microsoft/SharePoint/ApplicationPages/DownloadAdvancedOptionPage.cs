using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DownloadAdvancedOptionPage : LayoutsPageBase
{
	private class CItem
	{
		public string thumbnailUrl;

		public string filename;

		public bool fNoPreview;

		public string description;
	}

	protected string L_DownloadPictures_Text = string.Empty;

	protected string L_AdvancedDownloadOptions_Text = string.Empty;

	protected string L_NoPreviewAvailable_Text = string.Empty;

	protected string titleStr = string.Empty;

	protected SPFolder rootFolder;

	protected byte[] content;

	protected string pageTitle = string.Empty;

	protected string strSelectedIds = string.Empty;

	protected string fullListUrl = string.Empty;

	protected string strListId = string.Empty;

	protected string returnUrl = string.Empty;

	protected SPSite spServer;

	protected SPWeb spWeb;

	protected SPPictureLibrary list;

	protected ArrayList itemsArray = new ArrayList();

	protected string rectGifSrc = "\"" + SPHttpUtility.UrlPathEncode("/" + SPUtility.ContextLayoutsFolder + "/images/rect.gif", true) + "\"";

	protected string backGifSrc = "\"" + SPHttpUtility.UrlPathEncode("/" + SPUtility.ContextLayoutsFolder + "/images/back.gif", true) + "\"";

	protected string imagePath = SPHttpUtility.UrlPathEncode("/" + SPUtility.ContextLayoutsFolder + "/images/", true);

	protected string verifiedSelectedIds;

	protected string verifiedImageIds;

	internal static string IDFilter = "<Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">{0}</Value></Eq>";

	protected SPListItemCollection GetItemsRecursive(int[] idArray, int start, int size)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.ViewXml = "<View Scope=\"Recursive\" ModerationType=\"Moderator\">";
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = start; i < start + size; i++)
		{
			int num = idArray[i];
			if (num > 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, IDFilter, new object[1] { num.ToString(CultureInfo.InvariantCulture) });
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Insert(0, "<Or>" + text);
					stringBuilder.Append("</Or>");
				}
				else
				{
					stringBuilder.Append(text);
				}
			}
		}
		val.ViewXml = val.ViewXml + "<Query><Where>" + stringBuilder.ToString() + "</Where></Query>";
		val.ViewXml += "<ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Description\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"EncodedAbsThumbnailUrl\" /><FieldRef Name=\"ImageWidth\" /></ViewFields></View>";
		if (((SPList)list).MultipleDataList)
		{
			val.MeetingInstanceId = -1;
		}
		return ((SPList)list).GetItems(val);
	}

	protected void ValidateSelectionIds(string strIds)
	{
		if (list == null || string.IsNullOrEmpty(strIds))
		{
			return;
		}
		string[] array = strIds.Split(';');
		if (array == null || array.Length == 0)
		{
			return;
		}
		int[] array2 = new int[array.Length];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				int num2 = int.Parse(array[i]);
				if (num2 >= 1)
				{
					array2[num++] = num2;
				}
			}
			catch
			{
			}
		}
		if (num == 0)
		{
			return;
		}
		for (int j = num; j < array.Length; j++)
		{
			array2[j] = int.MaxValue;
		}
		Array.Sort(array2);
		int num3 = 0;
		for (int k = 1; k < num; k++)
		{
			if (array2[k] != array2[num3])
			{
				num3++;
				array2[num3] = array2[k];
			}
		}
		for (int l = 0; l <= num3; l += 100)
		{
			int num4 = 100;
			if (l + num4 > num3 + 1)
			{
				num4 = num3 + 1 - l;
			}
			SPListItemCollection itemsRecursive = GetItemsRecursive(array2, l, num4);
			for (int m = l; m < l + num4; m++)
			{
				try
				{
					int num5 = array2[m];
					SPListItem itemById = itemsRecursive.GetItemById(num5);
					CItem cItem = new CItem();
					cItem.description = (string)((SPItem)itemById)["Description"];
					string filename = ((SPItem)itemById)["FileLeafRef"].ToString();
					try
					{
						if (((SPItem)itemById)["ImageWidth"].ToString().Length != 0)
						{
							cItem.thumbnailUrl = ((SPItem)itemById)["EncodedAbsThumbnailUrl"].ToString();
							if (string.IsNullOrEmpty(verifiedImageIds))
							{
								verifiedImageIds = num5.ToString();
							}
							else
							{
								verifiedImageIds = verifiedImageIds + ";" + num5;
							}
						}
					}
					catch
					{
						cItem.thumbnailUrl = imagePath + "icgen.gif";
						cItem.fNoPreview = true;
					}
					cItem.filename = filename;
					itemsArray.Add(cItem);
					if (string.IsNullOrEmpty(verifiedSelectedIds))
					{
						verifiedSelectedIds = num5.ToString();
					}
					else
					{
						verifiedSelectedIds = verifiedSelectedIds + ";" + num5;
					}
				}
				catch
				{
				}
			}
		}
	}

	protected string CreateThumbnailsPortion()
	{
		string text = string.Empty;
		for (int i = 0; i < itemsArray.Count; i++)
		{
			CItem cItem = (CItem)itemsArray[i];
			if (cItem != null)
			{
				int num = ((SPDocumentLibrary)list).ThumbnailSize + 10;
				object obj = text;
				text = string.Concat(obj, "<span class=thumbnail style='vertical-align:top;'><table width=\"", num, "\">");
				object obj2 = text;
				text = string.Concat(obj2, "<tr height=", num, "><td width=\"", num, "\" align=\"center\" verticalalign=\"middle\" class=\"ms-imglibthumbnail\">");
				if (cItem.fNoPreview)
				{
					text = text + "<span class=\"ms-formbody\">" + L_NoPreviewAvailable_Text + "</span>";
				}
				else
				{
					string text2 = text;
					text = text2 + "<img  style='border:0' src='" + cItem.thumbnailUrl + "' alt='" + SPEncode.HtmlEncode(cItem.description) + "' style='margin:3px'></img>";
				}
				text += "</td></tr>";
				text = text + "<tr><td><span class=ms-formbody style='width:170;overflow:hidden;text-overflow:ellipsis'>" + cItem.filename + "</span></td></tr>";
				text += "</table></span>";
			}
		}
		return text;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		spServer = SPControl.GetContextSite(((Control)(object)this).Context);
		spWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		L_DownloadPictures_Text = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "dladvopt_L_DownloadPictures_Text");
		L_AdvancedDownloadOptions_Text = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "dladvopt_L_AdvancedDownloadOptions_Text");
		L_NoPreviewAvailable_Text = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "dladvopt_L_NoPreviewAvailable_Text");
		try
		{
			strListId = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)this).Request, "List");
			strSelectedIds = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SelectedIds");
			Guid guid = new Guid(strListId);
			list = (SPPictureLibrary)spWeb.Lists[guid];
			pageTitle = ((SPList)list).Title;
			ValidateSelectionIds(strSelectedIds);
			fullListUrl = spWeb.Url + "/" + ((SPList)list).RootFolder.Url + "/";
			returnUrl = spWeb.Site.MakeFullUrl(((SPList)list).DefaultViewUrl);
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
			if (!string.IsNullOrEmpty(value))
			{
				returnUrl = returnUrl + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode(value);
			}
		}
		catch
		{
			SPUtility.Redirect(spWeb.Site.Url, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		if (((Page)this).Request.Params["ViewUI"] != null)
		{
			titleStr = L_DownloadPictures_Text;
		}
		else
		{
			titleStr = L_AdvancedDownloadOptions_Text;
		}
	}
}
