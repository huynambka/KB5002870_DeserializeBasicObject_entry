using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddDataConnectionFilePage : AdminPageBase
{
	private CheckBox _overwrite;

	private CheckBox _webAccessible;

	private HtmlInputFile _textFileName;

	private TextBox _category;

	protected CheckBox Overwrite
	{
		get
		{
			return _overwrite;
		}
		set
		{
			_overwrite = value;
		}
	}

	protected CheckBox WebAccessible
	{
		get
		{
			return _webAccessible;
		}
		set
		{
			_webAccessible = value;
		}
	}

	protected HtmlInputFile TextFileName
	{
		get
		{
			return _textFileName;
		}
		set
		{
			_textFileName = value;
		}
	}

	protected TextBox Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
		}
	}

	protected override string HelpOverrideKey => "IFSManageDataConnectionFileHelp";

	protected void UploadButtonClicked(object sender, EventArgs e)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		using (new GlobalStorageSingleContext())
		{
			if (!((Page)(object)this).IsValid)
			{
				return;
			}
			HttpFileCollection files = ((Control)(object)this).Context.Request.Files;
			if (files.Count == 0)
			{
				AdminPageBase.ReportError(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AddDataConnectionFileNoFilesToUploadFailure));
				return;
			}
			bool flag = false;
			FormsService local = FormsService.GetLocal();
			for (int i = 0; i < files.Count; i++)
			{
				HttpPostedFile httpPostedFile = files[i];
				if (httpPostedFile.ContentLength > 0)
				{
					byte[] buffer = new byte[httpPostedFile.ContentLength];
					int num = httpPostedFile.InputStream.Read(buffer, 0, httpPostedFile.ContentLength);
					if (num != httpPostedFile.ContentLength)
					{
						throw new SPException(SPResource.GetString("CouldNotUploadFile", new object[1] { httpPostedFile.FileName }));
					}
					using (TemporaryFolder temporaryFolder = TemporaryFolder.Create())
					{
						string fileName = Path.GetFileName(httpPostedFile.FileName);
						string text = Path.Combine(temporaryFolder.Location, fileName);
						using (FileStream output = new FileStream(text, FileMode.Create))
						{
							StreamUtils.CopyBinaryStream(new MemoryStream(buffer), output);
						}
						bool overwriteNotAllowedError = false;
						try
						{
							local.DataConnectionFiles.AddInternal(text, WebAccessible.Checked, Overwrite.Checked, Category.Text, out overwriteNotAllowedError);
						}
						catch (InfoPathLocalizedException ex)
						{
							if (overwriteNotAllowedError)
							{
								AdminPageBase.ReportError(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileUIOverwriteFailure), new object[1] { httpPostedFile.FileName }));
							}
							else
							{
								AdminPageBase.ReportError(ex.Message);
							}
						}
					}
					flag = true;
				}
				else
				{
					AdminPageBase.ReportError(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AddDataConnectionFileNoFilesToUploadFailure));
				}
			}
			if (!flag)
			{
				AdminPageBase.ReportError(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesErrorNoFilesToUpload));
			}
			else
			{
				HandleFinish();
			}
		}
	}
}
