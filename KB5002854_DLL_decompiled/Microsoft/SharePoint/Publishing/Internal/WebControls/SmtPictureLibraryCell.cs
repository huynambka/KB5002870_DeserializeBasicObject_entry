using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtPictureLibraryCell : WebControl
{
	private const string ConstThumbnailTableBeginFormat = "    <div class=\"ms-assetitem-thumbnail-unselected \" title=\"{0}\">\n    <table class=\"ms-assetitem-thumbnail-unselected \">\n        <tr ><TD class=\"ms-assetitem-thumbnail-imagecell \" ><div>\n";

	private const string ConstThumbnailTableMiddle = "        </div></TD></tr>\n        <tr><TD nowrap class=\"ms-assetitem-thumbnail-infocell-unselected \">\n";

	private const string ConstThumbnailTableEnd = "        </TD></tr></table></div>\n";

	private const string ConstThumbnailInfoLineFormat = "<DIV class=\"ms-assetitem-thumbnail-infoline \">{0}</DIV>";

	private const string ConstThumbnailInfoLineFormatLtr = "<DIV class=\"ms-assetitem-thumbnail-infoline \" dir=\"ltr\">{0}</DIV>";

	private const int ConstFileIconSize = 32;

	private string rawencodeddata;

	private SMObjectList parentObjectList;

	private string colname;

	private string objectid = string.Empty;

	private string thumbnail = string.Empty;

	private string pictureSize = string.Empty;

	private string fname = string.Empty;

	private string filesz = string.Empty;

	private bool isImageThumbnail = true;

	private string extension = string.Empty;

	private string fileNameAndHiddenData = string.Empty;

	private string fileInfoText = string.Empty;

	private Image thumbImage;

	public string RawData
	{
		set
		{
			rawencodeddata = value;
		}
	}

	public SMObjectList ParentObjectList
	{
		get
		{
			return parentObjectList;
		}
		set
		{
			parentObjectList = value;
		}
	}

	public string ColumnName => colname;

	public string EncodedId
	{
		get
		{
			return objectid;
		}
		set
		{
			objectid = value;
		}
	}

	public string ThumbnailUrl
	{
		get
		{
			return thumbnail;
		}
		set
		{
			thumbnail = value;
		}
	}

	public string PictureSize
	{
		get
		{
			return pictureSize;
		}
		set
		{
			pictureSize = value;
		}
	}

	public string FileName
	{
		get
		{
			return fname;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				fname = string.Empty;
			}
			else
			{
				fname = value;
			}
		}
	}

	public string FileSize
	{
		get
		{
			return filesz;
		}
		set
		{
			filesz = value;
		}
	}

	public bool IsImageThumbnail
	{
		get
		{
			return isImageThumbnail;
		}
		set
		{
			isImageThumbnail = value;
		}
	}

	public string FileExt
	{
		get
		{
			return extension;
		}
		set
		{
			extension = value;
		}
	}

	public string FilenameAndHiddenData
	{
		get
		{
			return fileNameAndHiddenData;
		}
		set
		{
			fileNameAndHiddenData = value;
		}
	}

	public string FileInfoText
	{
		get
		{
			return fileInfoText;
		}
		set
		{
			fileInfoText = value;
		}
	}

	private SmtPictureLibraryCell()
	{
	}

	public SmtPictureLibraryCell(string column)
	{
		colname = column;
	}

	protected override bool OnBubbleEvent(object source, EventArgs args)
	{
		return false;
	}

	protected override void CreateChildControls()
	{
		Controls.Clear();
		thumbImage = new Image();
		thumbImage.ImageAlign = ImageAlign.AbsMiddle;
		Controls.Add(thumbImage);
		base.ChildControlsCreated = true;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("    <div class=\"ms-assetitem-thumbnail-unselected \" title=\"{0}\">\n    <table class=\"ms-assetitem-thumbnail-unselected \">\n        <tr ><TD class=\"ms-assetitem-thumbnail-imagecell \" ><div>\n", thumbImage.AlternateText);
		base.Render(writer);
		writer.Write("        </div></TD></tr>\n        <tr><TD nowrap class=\"ms-assetitem-thumbnail-infocell-unselected \">\n");
		writer.Write("<DIV class=\"ms-assetitem-thumbnail-infoline \">{0}</DIV>", FilenameAndHiddenData);
		writer.Write("<DIV class=\"ms-assetitem-thumbnail-infoline \" dir=\"ltr\">{0}</DIV>", FileInfoText);
		writer.Write("        </TD></tr></table></div>\n");
	}

	public override void DataBind()
	{
		OnDataBinding(EventArgs.Empty);
		EnsureChildControls();
		ClearChildViewState();
		TrackViewState();
		if (Initialize() == 0)
		{
			Visible = false;
			return;
		}
		Visible = true;
		FileInfoText = ConvertFileSizeToK();
		if (!string.IsNullOrEmpty(FileExt))
		{
			FileInfoText = FileInfoText + " (" + FileExt + ")";
		}
		string text = FileName;
		checked
		{
			if (!string.IsNullOrEmpty(FileName) && !string.IsNullOrEmpty(FileExt) && FileName.Length - (1 + FileExt.Length) > 0)
			{
				text = FileName.Substring(0, FileName.Length - (1 + FileExt.Length));
			}
			thumbImage.ImageUrl = ThumbnailUrl;
			if (string.IsNullOrEmpty(PictureSize))
			{
				thumbImage.AlternateText = text;
			}
			else
			{
				thumbImage.AlternateText = text + "\n" + PictureSize;
			}
			if (!IsImageThumbnail)
			{
				thumbImage.Height = Unit.Pixel(32);
				thumbImage.Width = Unit.Pixel(32);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "<input type=\"checkbox\" Name=\"SMItem\" ID=\"{0}\" Value=\"{0}\" style=\"DISPLAY: NONE\">", new object[1] { EncodedId });
			string text3 = string.Empty;
			if (ParentObjectList != null)
			{
				text3 = ParentObjectList.AssetUrlHiddenMarkup(FileName, EncodedId);
			}
			FilenameAndHiddenData = text + text2 + text3;
		}
	}

	private string ConvertFileSizeToK()
	{
		long result = 0L;
		if (long.TryParse(FileSize, out result))
		{
			result /= 1024;
			string text = Convert.ToString(result, CultureInfo.InvariantCulture);
			return text + "K";
		}
		return string.Empty;
	}

	private int Initialize()
	{
		if (string.IsNullOrEmpty(rawencodeddata))
		{
			ULS.SendTraceTag(913275240u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Raw data for the item in thumbnail view was empty");
			return 0;
		}
		StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
		string[] array = rawencodeddata.Split(SMPictureLibraryData.DataSeparator, options);
		switch (array.Length)
		{
		case 2:
			EncodedId = array[0];
			ThumbnailUrl = array[1];
			break;
		case 3:
			EncodedId = array[0];
			ThumbnailUrl = array[1];
			FileName = array[2];
			break;
		case 4:
			EncodedId = array[0];
			ThumbnailUrl = array[1];
			FileName = array[2];
			FileSize = array[3];
			break;
		case 5:
			EncodedId = array[0];
			ThumbnailUrl = array[1];
			FileName = array[2];
			FileSize = array[3];
			IsImageThumbnail = bool.FalseString != array[4];
			break;
		case 6:
			EncodedId = array[0];
			ThumbnailUrl = array[1];
			FileName = array[2];
			FileSize = array[3];
			IsImageThumbnail = bool.FalseString != array[4];
			FileExt = array[5];
			break;
		case 7:
			EncodedId = array[0];
			ThumbnailUrl = array[1];
			FileName = array[2];
			FileSize = array[3];
			IsImageThumbnail = bool.FalseString != array[4];
			FileExt = array[5];
			PictureSize = array[6];
			break;
		}
		return array.Length;
	}
}
