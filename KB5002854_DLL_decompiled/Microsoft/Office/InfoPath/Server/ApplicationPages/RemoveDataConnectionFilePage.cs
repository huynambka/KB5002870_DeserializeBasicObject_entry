using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RemoveDataConnectionFilePage : AdminPageBase
{
	private const string FileNameQueryParameterName = "fileName";

	private const string FileIdQueryParameterName = "fileId";

	private const string ViewStatePropertyFileId = "FileId";

	private CheckBox _webAccessible;

	private Label _name;

	private Label _description;

	private Label _fileName;

	private Label _category;

	private Guid _fileId;

	private Label _references;

	private Image _warningIcon;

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

	protected Label Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	protected Label Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	protected Label FileName
	{
		get
		{
			return _fileName;
		}
		set
		{
			_fileName = value;
		}
	}

	protected Label Category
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

	protected Label References
	{
		get
		{
			return _references;
		}
		set
		{
			_references = value;
		}
	}

	protected Image WarningIcon
	{
		get
		{
			return _warningIcon;
		}
		set
		{
			_warningIcon = value;
		}
	}

	protected override string HelpOverrideKey => "IFSManageDataConnectionFileHelp";

	protected override void OnLoad(EventArgs e)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text = ((Control)(object)this).Context.Request.QueryString["fileId"];
			if (text != null)
			{
				try
				{
					_fileId = new Guid(text);
				}
				catch (FormatException)
				{
				}
			}
			if (_fileId == Guid.Empty)
			{
				throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "fileId" }));
			}
			((Control)(object)this).ViewState["FileId"] = _fileId;
		}
		else
		{
			object obj = ((Control)(object)this).ViewState["FileId"];
			if (obj != null)
			{
				_fileId = (Guid)obj;
			}
		}
		DataConnectionFile dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles)[_fileId];
		FileName.Text = SPHttpUtility.HtmlEncode(((SPPersistedObject)dataConnectionFile).Name);
		Description.Text = SPHttpUtility.HtmlEncode(dataConnectionFile.Description);
		WebAccessible.Checked = dataConnectionFile.WebAccessible;
		Name.Text = SPHttpUtility.HtmlEncode(dataConnectionFile.DisplayName);
		Category.Text = SPHttpUtility.HtmlEncode(dataConnectionFile.Category);
		string[] array = dataConnectionFile.EnumerateDependants();
		if (array.Length > 0)
		{
			References.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileReferencesString), new object[1] { array.Length }));
			References.Visible = true;
			WarningIcon.ImageUrl = UrlManager.GetFilePath(ServerFile.VerifySolutionWarningImage);
			WarningIcon.Visible = true;
		}
		else
		{
			References.Visible = false;
			WarningIcon.Visible = false;
		}
	}

	protected void RemoveButtonClicked(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		try
		{
			FormsService local = FormsService.GetLocal();
			((SPPersistedChildCollection<DataConnectionFile>)local.DataConnectionFiles).Remove(_fileId);
			HandleFinish();
		}
		catch (InfoPathLocalizedException ex)
		{
			AdminPageBase.ReportError(ex.Message);
		}
	}
}
