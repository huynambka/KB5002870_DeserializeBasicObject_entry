using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyContactInfoField : FormComponent, IValidator
{
	private const int MAX_FIELD_LENGTH = 100;

	private TextBox m_myContactInfo;

	private bool m_fIsValid = true;

	private string m_errorMessage;

	protected override string DefaultTemplateName => "GroupBoardMyContactInfoField";

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_fIsValid;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_fIsValid = value;
		}
	}

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_errorMessage;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_errorMessage = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Validators.Add(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsPostBack && base.ControlMode == SPControlMode.Edit)
		{
			string text = string.Empty;
			if (ListItem["MyContactInfo1"] != null)
			{
				text = text + Convert.ToString(ListItem["MyContactInfo1"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyContactInfo2"] != null)
			{
				text = text + Convert.ToString(ListItem["MyContactInfo2"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyContactInfo3"] != null)
			{
				text = text + Convert.ToString(ListItem["MyContactInfo3"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyContactInfo4"] != null)
			{
				text = text + Convert.ToString(ListItem["MyContactInfo4"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyContactInfo5"] != null)
			{
				text = text + Convert.ToString(ListItem["MyContactInfo5"], CultureInfo.InvariantCulture) + "\r\n";
			}
			m_myContactInfo.Text = text;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.ControlMode == SPControlMode.Edit)
		{
			m_myContactInfo = (TextBox)TemplateContainer.FindControl("txtMyContactInfo");
			if (m_myContactInfo == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "txtMyContactInfo"));
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
		if (!IsValid)
		{
			if (string.IsNullOrEmpty(ErrorMessage))
			{
				ErrorMessage = SPResource.GetString("InvalidFieldValue");
			}
			output.Write("<span class=\"ms-formvalidation\">");
			SPHttpUtility.HtmlEncode(ErrorMessage, output);
			output.Write("</span><br>");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Validate()
	{
		if (!Visible)
		{
			return;
		}
		string text = m_myContactInfo.Text;
		string[] array = text.Split(new string[1] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
		int length = array.GetLength(0);
		if (length < 0 || length > 5)
		{
			IsValid = false;
			ErrorMessage = SPResource.GetString("WAMyContactInfoFieldValidateErrorMessage");
			return;
		}
		for (int i = 0; i < length; i++)
		{
			if (array[i].Length > 100)
			{
				IsValid = false;
				ErrorMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WAMyContactInfoFieldValidateErrorMessage2"), new object[1] { Convert.ToString(100, CultureInfo.InvariantCulture) });
				return;
			}
		}
		if (IsValid)
		{
			ListItem["MyContactInfo1"] = ((length > 0) ? array[0] : null);
			length--;
			ListItem["MyContactInfo2"] = ((length > 0) ? array[1] : null);
			length--;
			ListItem["MyContactInfo3"] = ((length > 0) ? array[2] : null);
			length--;
			ListItem["MyContactInfo4"] = ((length > 0) ? array[3] : null);
			length--;
			ListItem["MyContactInfo5"] = ((length > 0) ? array[4] : null);
		}
	}
}
