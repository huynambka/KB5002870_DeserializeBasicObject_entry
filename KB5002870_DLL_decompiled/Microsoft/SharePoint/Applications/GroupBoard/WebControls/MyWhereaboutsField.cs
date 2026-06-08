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
public class MyWhereaboutsField : FormComponent, IValidator
{
	private const int MAX_FIELD_LENGTH = 100;

	private TextBox m_myWhereabouts;

	private bool m_fIsValid = true;

	private string m_errorMessage;

	protected override string DefaultTemplateName => "GroupBoardMyWhereaboutsField";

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
			if (ListItem["MyWhereabout1"] != null)
			{
				text = text + Convert.ToString(ListItem["MyWhereabout1"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyWhereabout2"] != null)
			{
				text = text + Convert.ToString(ListItem["MyWhereabout2"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyWhereabout3"] != null)
			{
				text = text + Convert.ToString(ListItem["MyWhereabout3"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyWhereabout4"] != null)
			{
				text = text + Convert.ToString(ListItem["MyWhereabout4"], CultureInfo.InvariantCulture) + "\r\n";
			}
			if (ListItem["MyWhereabout5"] != null)
			{
				text = text + Convert.ToString(ListItem["MyWhereabout5"], CultureInfo.InvariantCulture) + "\r\n";
			}
			m_myWhereabouts.Text = text;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.ControlMode == SPControlMode.Edit)
		{
			m_myWhereabouts = (TextBox)TemplateContainer.FindControl("txtMyWhereabouts");
			if (m_myWhereabouts == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "txtMyWhereabouts"));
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
		string text = m_myWhereabouts.Text;
		string[] array = text.Split(new string[1] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
		int length = array.GetLength(0);
		if (length < 0 || length > 5)
		{
			IsValid = false;
			ErrorMessage = SPResource.GetString("WAMyWhereaboutsFieldValidateErrorMessage");
			return;
		}
		for (int i = 0; i < length; i++)
		{
			if (array[i].Length > 100)
			{
				IsValid = false;
				ErrorMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WAMyWhereaboutsFieldValidateErrorMessage2"), new object[1] { Convert.ToString(100, CultureInfo.InvariantCulture) });
				return;
			}
		}
		if (IsValid)
		{
			ListItem["MyWhereabout1"] = ((length > 0) ? array[0] : null);
			length--;
			ListItem["MyWhereabout2"] = ((length > 0) ? array[1] : null);
			length--;
			ListItem["MyWhereabout3"] = ((length > 0) ? array[2] : null);
			length--;
			ListItem["MyWhereabout4"] = ((length > 0) ? array[3] : null);
			length--;
			ListItem["MyWhereabout5"] = ((length > 0) ? array[4] : null);
		}
	}
}
