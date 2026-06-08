using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal class VideoSetEmbedCodeGenerator
{
	internal class EmbedCodeListItemData
	{
		internal bool IsPathResolved { get; set; }

		internal bool IsVideoSet { get; set; }

		internal string ExternalEmbedCode { get; set; }

		internal string BaseSource { get; set; }

		internal Unit Width { get; set; }

		internal Unit Height { get; set; }

		internal string Title { get; set; }

		internal string Description { get; set; }

		internal uint Duration { get; set; }

		internal string PreviewSource { get; set; }
	}

	internal class EmbedCodeConfigurationData
	{
		internal string Source { get; set; }

		internal string PreviewImageSource { get; set; }
	}

	private const string PathArgumentName = "videoPath";

	private const string IFrameTemplate = "<iframe type='text/html' width='{0}' height='{1}' src='{2}' data-title='{3}' data-description='{4}' data-duration='{5}'></iframe>";

	private string videoPath;

	private EmbedCodeConfiguration properties;

	internal VideoSetEmbedCodeGenerator(string videoPath, EmbedCodeConfiguration properties)
	{
		if (string.IsNullOrEmpty(videoPath))
		{
			throw new ArgumentNullException("videoPath");
		}
		this.videoPath = videoPath;
		this.properties = properties;
	}

	internal string GetEmbedCode()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		EmbedCodeConfigurationData embedCodeConfigurationData = new EmbedCodeConfigurationData();
		embedCodeConfigurationData.Source = videoPath;
		if (properties != null)
		{
			embedCodeConfigurationData.PreviewImageSource = properties.PreviewImagePath;
		}
		EmbedCodeListItemData embedCodeListItemData = null;
		try
		{
			embedCodeListItemData = CommonUtilities.RunActionOnListItemFromUrl(videoPath, (object)embedCodeConfigurationData, new SPListItemActionDelegate(GetListItemDataForEmbedCode)) as EmbedCodeListItemData;
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendExceptionTag(648266u, ULSCat.msoulscat_DLC_DM, ex);
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(648267u, ULSCat.msoulscat_DLC_DM, ex2);
		}
		if (embedCodeListItemData == null)
		{
			throw new ArgumentException("videoPath");
		}
		if (!string.IsNullOrEmpty(embedCodeListItemData.ExternalEmbedCode))
		{
			return embedCodeListItemData.ExternalEmbedCode;
		}
		return GetFullEmbedCode(embedCodeListItemData);
	}

	private string GetFullEmbedCode(EmbedCodeListItemData listItemData)
	{
		uint num = (uint)listItemData.Width.Value;
		uint num2 = (uint)listItemData.Height.Value;
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (properties != null)
		{
			if (properties.PixelWidth != 0)
			{
				num = properties.PixelWidth;
			}
			if (properties.PixelHeight != 0)
			{
				num2 = properties.PixelHeight;
			}
			if (properties.StartTime != 0 && (listItemData.Duration == 0 || (listItemData.Duration != 0 && properties.StartTime <= listItemData.Duration)))
			{
				nameValueCollection.Add("t", properties.StartTime.ToString(CultureInfo.InvariantCulture));
			}
			if (properties.AutoPlay)
			{
				nameValueCollection.Add("auto", "1");
			}
			if (properties.Loop)
			{
				nameValueCollection.Add("loop", "1");
			}
			if (properties.DisplayTitle)
			{
				nameValueCollection.Add("title", "1");
			}
			if (listItemData.IsVideoSet)
			{
				if (properties.LinkToVideoHomePage)
				{
					nameValueCollection.Add("lHome", "1");
				}
				if (properties.LinkToOwnerProfilePage)
				{
					nameValueCollection.Add("lOwner", "1");
				}
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "<iframe type='text/html' width='{0}' height='{1}' src='{2}' data-title='{3}' data-description='{4}' data-duration='{5}'></iframe>", num, num2, SPHttpUtility.HtmlUrlAttributeEncode(listItemData.BaseSource + CommonUtilities.ToQueryString(nameValueCollection, true)), HttpEncodingUtility.HtmlAttributeEncode(listItemData.Title), HttpEncodingUtility.HtmlAttributeEncode(listItemData.Description), listItemData.Duration);
	}

	internal static EmbedCodeListItemData GetListItemDataForEmbedCode(SPListItem targetItem, object data)
	{
		if (!(data is EmbedCodeConfigurationData embedCodeConfigurationData))
		{
			throw new ArgumentNullException("data");
		}
		Guid siteId = Guid.Empty;
		Guid webId = Guid.Empty;
		Guid listId = Guid.Empty;
		Guid folderId = Guid.Empty;
		int itemId = -1;
		bool flag = false;
		EmbedCodeListItemData embedCodeListItemData = new EmbedCodeListItemData();
		if (targetItem != null)
		{
			webId = targetItem.Web.ID;
			siteId = targetItem.Web.Site.ID;
			if (targetItem.File != null && targetItem.File.ParentFolder != null && VideoSet.IsVideoSet(targetItem.File.ParentFolder.ProgID))
			{
				targetItem = targetItem.File.ParentFolder.Item;
			}
			embedCodeListItemData.IsVideoSet = targetItem.Folder != null && VideoSet.IsVideoSet(targetItem.Folder.ProgID);
			if (embedCodeListItemData.IsVideoSet)
			{
				folderId = targetItem.Folder.UniqueId;
			}
			else
			{
				itemId = ((SPItem)targetItem).ID;
				listId = targetItem.ParentList.ID;
			}
			flag = true;
			if (embedCodeListItemData.IsVideoSet)
			{
				VideoSet videoSet = VideoSet.GetVideoSet(targetItem.Folder, targetItem);
				if (!string.IsNullOrEmpty(videoSet.ExternalEmbedCode))
				{
					embedCodeListItemData.ExternalEmbedCode = videoSet.ExternalEmbedCode;
					return embedCodeListItemData;
				}
			}
			embedCodeListItemData.Width = CommonUtilities.GetVideoDimensionInPixels(targetItem, FieldId.VideoWidthInPixels);
			embedCodeListItemData.Height = CommonUtilities.GetVideoDimensionInPixels(targetItem, FieldId.VideoHeightInPixels);
			embedCodeListItemData.Title = CommonUtilities.GetFieldValueIfContains(targetItem, FieldId.Title) as string;
			embedCodeListItemData.Description = CommonUtilities.GetFieldValueIfContains(targetItem, FieldId.VideoSetDescription) as string;
			if (((SPItem)targetItem).Fields.Contains(SPBuiltInFieldId.AlternateThumbnailUrl))
			{
				embedCodeListItemData.PreviewSource = CommonUtilities.GetUrlFieldValue(targetItem, SPBuiltInFieldId.AlternateThumbnailUrl);
			}
			object fieldValueIfContains = CommonUtilities.GetFieldValueIfContains(targetItem, DlcFieldIds.VideoLengthInSeconds);
			if (fieldValueIfContains != null)
			{
				embedCodeListItemData.Duration = Convert.ToUInt32(fieldValueIfContains, CultureInfo.InvariantCulture);
			}
		}
		if (embedCodeListItemData.Width.Value == 0.0)
		{
			embedCodeListItemData.Width = MediaConstants.DefaultMediaWebPartWidth;
		}
		if (embedCodeListItemData.Height.Value == 0.0)
		{
			embedCodeListItemData.Height = MediaConstants.DefaultMediaWebPartHeight;
		}
		string source = embedCodeConfigurationData.Source;
		string previewImageUrl = ((!string.IsNullOrEmpty(embedCodeConfigurationData.PreviewImageSource)) ? embedCodeConfigurationData.PreviewImageSource : embedCodeListItemData.PreviewSource);
		string embedPlayerPageWebRelativeSource = GetEmbedPlayerPageWebRelativeSource(flag ? null : source, siteId, webId, folderId, listId, itemId, previewImageUrl);
		string text = null;
		if (targetItem != null && targetItem.Web != null)
		{
			text = targetItem.Web.Url;
		}
		else if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			text = SPContext.Current.Web.Url;
		}
		embedCodeListItemData.BaseSource = (string.IsNullOrEmpty(text) ? embedPlayerPageWebRelativeSource : SPUrlUtility.CombineUrl(text, embedPlayerPageWebRelativeSource));
		return embedCodeListItemData;
	}

	internal static string GetEmbedPlayerPageWebRelativeSource(string externalSource, Guid siteId, Guid webId, Guid folderId, Guid listId, int itemId, string previewImageUrl)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (string.IsNullOrEmpty(externalSource))
		{
			nameValueCollection.Add("site", siteId.ToString("N", CultureInfo.InvariantCulture));
			nameValueCollection.Add("web", webId.ToString("N", CultureInfo.InvariantCulture));
			if (folderId != Guid.Empty)
			{
				nameValueCollection.Add("folder", folderId.ToString("N", CultureInfo.InvariantCulture));
			}
			else
			{
				nameValueCollection.Add("list", listId.ToString("N", CultureInfo.InvariantCulture));
				nameValueCollection.Add("item", itemId.ToString(CultureInfo.InvariantCulture));
			}
		}
		else
		{
			nameValueCollection.Add("extSrc", externalSource);
		}
		if (!string.IsNullOrEmpty(previewImageUrl))
		{
			nameValueCollection.Add("img", previewImageUrl);
		}
		return SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "videoembedplayer.aspx" + CommonUtilities.ToQueryString(nameValueCollection, false));
	}
}
