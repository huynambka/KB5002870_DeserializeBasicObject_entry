using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebSite.Controls;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

[ComVisible(false)]
public class Upload : SharepointLayoutsPageBase
{
	public enum FileUploadStatus
	{
		Success,
		FileExists,
		NoDiskSpace,
		BadFile,
		DisallowedFormat,
		UploadFailure,
		FileNameTooLong
	}

	private const string ClassId = "Upload";

	protected string uploadResult = string.Empty;

	private static readonly List<string> ImageUploadAllowedFiles = new List<string>(WebConfigManager.GetConfigData("ImgUploadAllowedFiles").Split('|'));

	private SPWeb web;

	private SPSite site;

	private FileManager fileManager;

	private StorageData storageData;

	private bool isDuplicateFileAllowed;

	private bool optimizeImage;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "trickForm1", "document.form1 = document.getElementById('form1');", addScriptTags: true);
			uploadResult = string.Empty;
			site = SPContext.Current.Site;
			web = SPContext.Current.Web;
			SPUtility.EnsureAuthentication(web);
			if (((Page)this).IsPostBack)
			{
				if (((Page)this).Request.Files == null || ((Page)this).Request.Files.Count < 1)
				{
					throw new WebSiteException("No file to upload.");
				}
				fileManager = new FileManager(web);
				storageData = Utilities.GetStorage(site);
				string text = ((Page)this).Request.Form["overwriteImage"];
				if (!string.IsNullOrEmpty(text) && string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					isDuplicateFileAllowed = true;
				}
				string text2 = ((Page)this).Request.Form["optimizeImage"];
				if (!string.IsNullOrEmpty(text2) && string.Compare(text2, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					optimizeImage = true;
				}
				uploadResult = ProcessUpload(((Page)this).Request.Files[0]);
			}
		}
		catch (Exception ex)
		{
			string text3 = ((((Page)this).Request.Files == null || ((Page)this).Request.Files.Count < 1) ? string.Empty : GetFileName(((Page)this).Request.Files[0]));
			ULS.SendTraceTag(1731606881u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Upload", "Page_Load", "Exception thrown when processing file: " + text3), SPXDiagnosticCategory.GetExceptionString(ex));
			uploadResult = ComposeResponseMessage(FileUploadStatus.UploadFailure, text3);
		}
	}

	private static string GetFileName(HttpPostedFile uploadFile)
	{
		if (uploadFile != null && uploadFile.FileName != null)
		{
			return Path.GetFileName(uploadFile.FileName);
		}
		return string.Empty;
	}

	private string ComposeResponseMessage(FileUploadStatus result, string fileName)
	{
		return ComposeResponseMessage(result, fileName, null);
	}

	private string ComposeResponseMessage(FileUploadStatus result, string fileName, string convertedFileName)
	{
		string text = ((((Page)this).Request.Browser.Browser == "IE") ? "parent." : string.Empty);
		string text2 = AntiXss.JavaScriptEncode(fileName, false);
		if (string.IsNullOrEmpty(convertedFileName))
		{
			convertedFileName = (optimizeImage ? FileManager.GetConvertedImageFileName(fileName) : fileName);
		}
		string text3 = AntiXss.JavaScriptEncode(convertedFileName, false);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<script type='text/javascript'>{0}parent.ProcessServerResponse('{1}:{2}:{3}')</script>", text, result.ToString(), text2, text3);
		return stringBuilder.ToString();
	}

	private string ProcessUpload(HttpPostedFile uploadFile)
	{
		FileUploadStatus fileUploadStatus = FileUploadStatus.Success;
		string convertedFileName = null;
		try
		{
			fileUploadStatus = ValidateFileProperties(uploadFile);
			if (fileUploadStatus == FileUploadStatus.Success)
			{
				SPFile val = fileManager.AddImage(uploadFile.FileName, true, optimizeImage, uploadFile.InputStream);
				if (val != null)
				{
					convertedFileName = val.Name;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606882u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("Upload", "ProcessUpload", "Exception thrown when processing file: " + GetFileName(uploadFile)), SPXDiagnosticCategory.GetExceptionString(ex));
			fileUploadStatus = FileUploadStatus.DisallowedFormat;
		}
		return ComposeResponseMessage(fileUploadStatus, Path.GetFileName(uploadFile.FileName), convertedFileName);
	}

	private FileUploadStatus ValidateFileProperties(HttpPostedFile uploadFile)
	{
		FileUploadStatus result = FileUploadStatus.Success;
		string text = GetFileName(uploadFile);
		if (string.IsNullOrEmpty(text))
		{
			return FileUploadStatus.BadFile;
		}
		if (FileManager.IsFileNameTooLong(text))
		{
			return FileUploadStatus.FileNameTooLong;
		}
		if (-1 != text.IndexOf("\\", StringComparison.OrdinalIgnoreCase) || -1 != text.IndexOf("/", StringComparison.OrdinalIgnoreCase) || !FileManager.IsFileNameValid(text))
		{
			return FileUploadStatus.BadFile;
		}
		string[] array = Path.GetExtension(text).Split('.');
		if (array.Length < 2 || !ImageUploadAllowedFiles.Contains(array[1].ToLowerInvariant()))
		{
			return FileUploadStatus.DisallowedFormat;
		}
		long total = ((StorageData)(ref storageData)).Total;
		long num = ((StorageData)(ref storageData)).Used + uploadFile.InputStream.Length;
		if (total < num && total != 0)
		{
			return FileUploadStatus.NoDiskSpace;
		}
		if (optimizeImage)
		{
			text = FileManager.GetConvertedImageFileName(text);
		}
		if (fileManager.ImageExists(text) && !isDuplicateFileAllowed)
		{
			return FileUploadStatus.FileExists;
		}
		return result;
	}
}
