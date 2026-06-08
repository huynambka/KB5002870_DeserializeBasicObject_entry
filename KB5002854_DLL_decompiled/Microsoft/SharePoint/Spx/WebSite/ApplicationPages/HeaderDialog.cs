using System;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class HeaderDialog : WebHostingDialogBase
{
	private const int MaxImageDimension = 120;

	private const string StyleFormat = "width: {0}px; height: {1}px;";

	protected Repeater imagesRepeater;

	protected string helpHookupScript = string.Empty;

	private FileManager fileManager;

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		int imageCount = 0;
		fileManager = new FileManager(((SharepointLayoutsPageBase)this).Web);
		DataTable fileData = GetFileData(out imageCount);
		if (fileData.Rows.Count > 0)
		{
			imagesRepeater.DataSource = fileData;
			imagesRepeater.DataBind();
			imagesRepeater.Visible = true;
		}
		else
		{
			imagesRepeater.Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((AdminPageBase)this).OnInit(e);
	}

	private static void GetSmallerImageSize(int maxImageDimension, int width, int height, out int newWidth, out int newHeight)
	{
		if (width <= maxImageDimension && height <= maxImageDimension)
		{
			newWidth = width;
			newHeight = height;
			return;
		}
		int num = ((width > height) ? width : height);
		int num2 = ((width > height) ? height : width);
		int num3 = maxImageDimension * num2 / num;
		newWidth = ((width > height) ? maxImageDimension : num3);
		newHeight = ((width > height) ? num3 : maxImageDimension);
	}

	private static string GetImageStyle(SPFile f)
	{
		string result = string.Empty;
		try
		{
			int width = (int)f.Properties["vti_lastwidth"];
			int height = (int)f.Properties["vti_lastheight"];
			GetSmallerImageSize(120, width, height, out var newWidth, out var newHeight);
			if (newWidth > 0 && newHeight > 0)
			{
				result = string.Format(CultureInfo.InvariantCulture, "width: {0}px; height: {1}px;", new object[2] { newWidth, newHeight });
			}
		}
		catch (InvalidCastException)
		{
		}
		catch (NullReferenceException)
		{
		}
		return result;
	}

	private DataTable GetFileData(out int imageCount)
	{
		DataTable dataTable = new DataTable("Pictures");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name");
		dataTable.Columns.Add("Url");
		dataTable.Columns.Add("ThumbnailUrl");
		dataTable.Columns.Add("Size");
		dataTable.Columns.Add("DateUploaded");
		dataTable.Columns.Add("Style");
		SPFile[] array = default(SPFile[]);
		string[] array2 = default(string[]);
		fileManager.GetImageGalleryData((FileOrderBy)0, (SortOrder)0, ref array, ref array2);
		imageCount = array.Length;
		for (int i = 0; i < imageCount; i++)
		{
			SPFile val = array[i];
			string imageStyle = GetImageStyle(val);
			dataTable.Rows.Add(val.Name, val.ServerRelativeUrl, array2[i], val.Length, val.TimeCreated.ToLocalTime().ToLongDateString(), imageStyle);
		}
		return dataTable;
	}
}
