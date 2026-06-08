using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditDataConnectionFilePage : AdminPageBase
{
	private const string FileNameQueryParameterName = "fileName";

	private const string FileIdQueryParameterName = "fileId";

	private const string ViewStatePropertyFileId = "FileId";

	private CheckBox _webAccessible;

	private TextBox _name;

	private TextBox _description;

	private Guid _fileId;

	private Label _labelPageHeader;

	private TextBox _category;

	private TextBox _references;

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

	protected TextBox Name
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

	protected TextBox Description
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

	protected Label LabelPageHeader
	{
		get
		{
			return _labelPageHeader;
		}
		set
		{
			_labelPageHeader = value;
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

	protected TextBox References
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
			DataConnectionFile dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles)[_fileId];
			LabelPageHeader.Text = SPHttpUtility.HtmlEncode(((SPPersistedObject)dataConnectionFile).Name);
			Name.Text = dataConnectionFile.DisplayName;
			Description.Text = dataConnectionFile.Description;
			Category.Text = dataConnectionFile.Category;
			WebAccessible.Checked = dataConnectionFile.WebAccessible;
			string[] array = dataConnectionFile.EnumerateDependants();
			if (array.Length == 0)
			{
				array = new string[1] { InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileReferencesNoReferencesString) };
			}
			StringBuilder stringBuilder = new StringBuilder();
			string[] array2 = array;
			foreach (string value in array2)
			{
				stringBuilder.Append(value);
				stringBuilder.Append("\n");
			}
			References.Text = stringBuilder.ToString();
		}
		else
		{
			object obj = ((Control)(object)this).ViewState["FileId"];
			if (obj != null)
			{
				_fileId = (Guid)obj;
			}
		}
	}

	protected void ModifyButtonClicked(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		try
		{
			FormsService local = FormsService.GetLocal();
			DataConnectionFile dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)local.DataConnectionFiles)[_fileId];
			dataConnectionFile.DisplayName = Name.Text;
			dataConnectionFile.Description = Description.Text;
			dataConnectionFile.WebAccessible = WebAccessible.Checked;
			dataConnectionFile.Category = Category.Text;
			((SPPersistedObject)dataConnectionFile).Update();
			HandleFinish();
		}
		catch (InfoPathLocalizedException ex)
		{
			AdminPageBase.ReportError(ex.Message);
		}
	}
}
