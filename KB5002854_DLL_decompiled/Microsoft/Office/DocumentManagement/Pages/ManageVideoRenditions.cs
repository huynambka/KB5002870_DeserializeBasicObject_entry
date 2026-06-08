using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.Pages;

public class ManageVideoRenditions : LayoutsPageBase
{
	private const string XsltListViewWebPartId = "WebPartListView";

	private const string ViewManageVideoRendition = "ManageVideoRendition";

	private const string BaseViewID = "1";

	private const string ViewFlag = "1";

	private const uint DefaultViewRowLimit = 20u;

	private const string DefaultViewXslLink = "main.xsl";

	private const string DefaultViewToobarType = "None";

	private const string DefaultViewQuery = "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='Text'>{0}</Value></BeginsWith></Where>";

	private const int DefaultLowestBitRateItemIndex = 0;

	private const int DefaultLowestBitRateItemId = -1;

	private static Guid s_guidUseSPResourcePath = new Guid("{93015CDB-7D60-4FE0-8BD1-2FB2FBE684DF}");

	protected PlaceHolder ListViewWebPartPlaceHolder;

	protected XsltListViewWebPart xsltListViewWebPart;

	protected HtmlAnchor UploadVideoRenditionLink;

	protected DropDownList DropDownListAvailableVideoRenditions;

	protected List<VideoRendition> AvaiableVideoRenditions;

	protected DocSetRibbonActions RibbonActions;

	private string selectedVideoRenditionID;

	private string selectedVideoRendition;

	private Control listViewWebPartToolbar;

	private string redirectUrl;

	private VideoSet currentVideoSet;

	private SPList currentList;

	private SPListItem currentItem;

	protected Control ListViewWebPartToolbar
	{
		get
		{
			if (listViewWebPartToolbar == null)
			{
				foreach (Control control in ((Control)(object)xsltListViewWebPart).Controls)
				{
					if (control.GetType() == typeof(ViewToolBar))
					{
						listViewWebPartToolbar = control;
						break;
					}
				}
			}
			return listViewWebPartToolbar;
		}
	}

	protected string RedirectUrl
	{
		get
		{
			if (string.IsNullOrEmpty(redirectUrl))
			{
				string text = ((Page)this).Request.QueryString["Source"];
				redirectUrl = (string.IsNullOrEmpty(text) ? CurrentVideoSet.WelcomePageUrl : text);
			}
			return redirectUrl;
		}
	}

	protected VideoSet CurrentVideoSet
	{
		get
		{
			if (currentVideoSet == null)
			{
				currentVideoSet = VideoSet.GetVideoSet(CurrentItem.Folder, CurrentItem);
			}
			return currentVideoSet;
		}
	}

	protected SPList CurrentList
	{
		get
		{
			if (currentList == null)
			{
				currentList = SPContext.Current.List;
				if (currentList == null)
				{
					string guidString = ((Page)this).Request.QueryString["List"];
					Guid guid = CommonUtility.GuidFromString(guidString);
					if (Guid.Empty != guid)
					{
						currentList = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid];
					}
				}
			}
			return currentList;
		}
	}

	protected SPListItem CurrentItem
	{
		get
		{
			if (currentItem == null)
			{
				currentItem = SPContext.Current.ListItem;
			}
			return currentItem;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		AddListViewWebPart();
		SetLinkUploadVideoRendition();
		AvaiableVideoRenditions = new List<VideoRendition>();
	}

	private void AddListViewWebPart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		xsltListViewWebPart = new XsltListViewWebPart();
		((Control)(object)xsltListViewWebPart).ID = "WebPartListView";
		((DataFormWebPart)xsltListViewWebPart).ListId = CurrentList.ID;
		SPView val = null;
		try
		{
			val = CurrentList.Views["ManageVideoRendition"];
		}
		catch (ArgumentException)
		{
			AddManageVideoRenditionView();
		}
		xsltListViewWebPart.ViewFlag = "1";
		((DataFormWebPart)xsltListViewWebPart).XmlDefinition = val.SchemaXml;
		((BaseXsltListWebPart)xsltListViewWebPart).ViewGuid = val.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		((Part)(object)xsltListViewWebPart).ChromeType = PartChromeType.None;
		xsltListViewWebPart.DisableViewSelectorMenu = true;
		xsltListViewWebPart.InplaceSearchEnabled = false;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListViewFilePickerMode))
		{
			xsltListViewWebPart.IsFilePickerMode = true;
		}
		ListViewWebPartPlaceHolder.Controls.Add((Control)(object)xsltListViewWebPart);
	}

	private void SetLinkUploadVideoRendition()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SP.SOD.executeFunc(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.OpenPopUpPage\", function(){ SP.UI.ModalDialog.OpenPopUpPage('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetWebLayoutsFolder(SPContext.Current.Web)));
		stringBuilder.Append("uploadex.aspx?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("List", CurrentList.ID.ToString("B")));
		stringBuilder.Append("&");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("RootFolder", CurrentItem.Folder.ServerRelativeUrl));
		stringBuilder.Append("', SP.UI.ModalDialog.RefreshPage); });");
		UploadVideoRenditionLink.HRef = "javascript:{}";
		UploadVideoRenditionLink.Attributes["onclick"] = stringBuilder.ToString();
	}

	private void AddManageVideoRenditionView()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		bool isViewCreated = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected O, but got Unknown
			SPSite val = new SPSite(((UnsecuredLayoutsPageBase)this).Web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(((UnsecuredLayoutsPageBase)this).Web.ID);
				try
				{
					SPList val3 = val2.Lists[CurrentList.ID];
					SPView val4 = null;
					foreach (SPView item in (SPBaseCollection)val3.Views)
					{
						SPView val5 = item;
						if (val5.BaseViewID.Equals("1", StringComparison.OrdinalIgnoreCase))
						{
							val4 = val5;
							break;
						}
					}
					bool allowUnsafeUpdates = val2.AllowUnsafeUpdates;
					try
					{
						val2.AllowUnsafeUpdates = true;
						val4 = ((val4 != null) ? val4.Clone("ManageVideoRendition", 20u, true, false) : CreateEmptyView());
						InitializeViewProperties(val4);
						val4.Update();
						isViewCreated = true;
					}
					finally
					{
						val2.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (isViewCreated)
		{
			SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private static void InitializeViewProperties(SPView view)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		SPViewFieldCollection viewFields = view.ViewFields;
		viewFields.DeleteAll();
		viewFields.Add("LinkFilename");
		viewFields.Add("VideoRenditionLabel");
		viewFields.Add("VideoRenditionBitRate");
		viewFields.Add("VideoWidthInPixels");
		viewFields.Add("VideoHeightInPixels");
		string query = string.Format(CultureInfo.InvariantCulture, "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='Text'>{0}</Value></BeginsWith></Where>", new object[1] { ((object)ContentTypeId.Video/*cast due to .constrained prefix*/).ToString() });
		view.Query = query;
		view.Scope = (SPViewScope)3;
		view.XslLink = "main.xsl";
		view.Hidden = true;
	}

	private void HideListViewWebPartToolBar()
	{
		if (ListViewWebPartToolbar != null)
		{
			ListViewWebPartToolbar.Visible = false;
		}
	}

	private SPView CreateEmptyView()
	{
		return CurrentList.Views.Add("ManageVideoRendition", new StringCollection(), string.Empty, 20u, true, false);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		HideListViewWebPartToolBar();
		PopulateAvailableVideoRenditions();
	}

	private void PopulateAvailableVideoRenditions()
	{
		if (DropDownListAvailableVideoRenditions.Items.Count > 0)
		{
			selectedVideoRenditionID = DropDownListAvailableVideoRenditions.Items[DropDownListAvailableVideoRenditions.SelectedIndex].Value;
		}
		else
		{
			selectedVideoRendition = CommonUtilities.GetUrlFieldValue(CurrentItem, FieldId.VideoSetUserOverrideEncoding);
			if (!string.IsNullOrEmpty(selectedVideoRendition))
			{
				selectedVideoRendition = CommonUtilities.GetServerRelativeUrlFromFullUrl(selectedVideoRendition);
			}
			SPListItem val = null;
			try
			{
				if (!string.IsNullOrEmpty(selectedVideoRendition))
				{
					val = ((UnsecuredLayoutsPageBase)this).Web.GetListItem(selectedVideoRendition);
				}
			}
			catch (FileNotFoundException)
			{
				val = null;
			}
			if (val != null)
			{
				selectedVideoRenditionID = ((SPItem)val).ID.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				selectedVideoRenditionID = string.Empty;
			}
		}
		QueryAndSortAvailableRenditions();
		if (string.IsNullOrEmpty(selectedVideoRenditionID))
		{
			return;
		}
		string empty = string.Empty;
		for (int i = 0; i < DropDownListAvailableVideoRenditions.Items.Count; i++)
		{
			empty = DropDownListAvailableVideoRenditions.Items[i].Value;
			if (empty.Equals(selectedVideoRenditionID, StringComparison.OrdinalIgnoreCase))
			{
				DropDownListAvailableVideoRenditions.SelectedIndex = i;
				break;
			}
		}
	}

	private void QueryAndSortAvailableRenditions()
	{
		string webUrl = ((UnsecuredLayoutsPageBase)this).Web.Url;
		SortedList<int, VideoRendition> renditionsByBitRate = new SortedList<int, VideoRendition>();
		Dictionary<int, string> bitRateToItemIdMap = new Dictionary<int, string>();
		int missingBitRate = int.MaxValue;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessItemsInFolder(CurrentList, CurrentItem.Folder, fRecursive: false, fIncludeFolderItems: false, delegate(SPListItem item)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Expected O, but got Unknown
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.Video))
			{
				string textFieldValue = CommonUtilities.GetTextFieldValue(item, FieldId.VideoRenditionLabel);
				string text = null;
				string uriString = CommonUtilities.ConcatUrls(webUrl, item.Url);
				Uri uri = new Uri(uriString);
				string value = ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
				int num = missingBitRate--;
				if (item[FieldId.VideoRenditionBitRate] != null)
				{
					num = (int)item[FieldId.VideoRenditionBitRate];
					while (bitRateToItemIdMap.ContainsKey(num))
					{
						num--;
					}
				}
				bitRateToItemIdMap.Add(num, value);
				renditionsByBitRate.Add(num, new VideoRendition(textFieldValue, uri, text));
			}
		}, null);
		DropDownListAvailableVideoRenditions.Items.Clear();
		AvaiableVideoRenditions.Clear();
		DropDownListAvailableVideoRenditions.Items.Add(new ListItem(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.ManageVideoRenditions_DefaultRenditionSelection_Title, CultureInfo.CurrentUICulture), (-1).ToString(CultureInfo.InvariantCulture)));
		IOrderedEnumerable<KeyValuePair<int, VideoRendition>> orderedEnumerable = renditionsByBitRate.OrderByDescending((KeyValuePair<int, VideoRendition> d) => d.Key);
		foreach (KeyValuePair<int, VideoRendition> item in orderedEnumerable)
		{
			AvaiableVideoRenditions.Add(item.Value);
			DropDownListAvailableVideoRenditions.Items.Add(new ListItem(item.Value.Label, bitRateToItemIdMap[item.Key]));
		}
	}

	protected void OnSave(object o, EventArgs e)
	{
		if (DropDownListAvailableVideoRenditions.Items.Count > 0)
		{
			int selectedIndex = DropDownListAvailableVideoRenditions.SelectedIndex;
			string value = DropDownListAvailableVideoRenditions.Items[selectedIndex].Value;
			int result;
			string text = ((int.TryParse(value, out result) && result != -1) ? CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, CurrentList.GetItemById(result).Url) : string.Empty);
			CommonUtilities.SetUrlFieldValue(CurrentItem, FieldId.VideoSetUserOverrideEncoding, text);
		}
		SaveVideoRenditionsInfo();
		RedirectToSourcePage();
	}

	protected void OnCancel(object o, EventArgs e)
	{
		SaveVideoRenditionsInfo();
		RedirectToSourcePage();
	}

	private void SaveVideoRenditionsInfo()
	{
		CurrentVideoSet.Renditions = AvaiableVideoRenditions;
		if (AvaiableVideoRenditions != null && AvaiableVideoRenditions.Count > 0)
		{
			CurrentVideoSet.DefaultEncoding = AvaiableVideoRenditions[AvaiableVideoRenditions.Count - 1].Source.ToString();
		}
		CurrentVideoSet.Save();
	}

	private void RedirectToSourcePage()
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "ManageVideoRenditions.RedirectToSourcePageKillSwitch"))
		{
			SPUtility.Redirect(RedirectUrl, (SPRedirectFlags)64, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect(RedirectUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}
}
