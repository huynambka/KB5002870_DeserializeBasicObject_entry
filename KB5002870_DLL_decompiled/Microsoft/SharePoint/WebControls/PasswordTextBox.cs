using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ValidationProperty("Password")]
public class PasswordTextBox : WebControl, IPostBackDataHandler
{
	private const char InvalidPasswordCharacter = '`';

	private const int FakePasswordLength = 8;

	private const int EnterKey = 13;

	private const int BackSpaceKey = 8;

	private const int DeleteKey = 46;

	public int Columns
	{
		get
		{
			object obj = ViewState["Columns"];
			if (obj != null)
			{
				return (int)obj;
			}
			return 0;
		}
		set
		{
			ViewState["Columns"] = value;
		}
	}

	public string Password => ViewState["Password"] as string;

	public SecureString SecurePassword
	{
		get
		{
			SecureString secureString = new SecureString();
			string password = Password;
			foreach (char c in password)
			{
				secureString.AppendChar(c);
			}
			return secureString;
		}
	}

	public bool EditingPreviouslySavedPassword
	{
		get
		{
			object obj = ViewState["EditingPreviouslySavedPassword"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["EditingPreviouslySavedPassword"] = value;
		}
	}

	public bool PasswordWasChanged
	{
		get
		{
			object obj = ViewState["PasswordWasChanged"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
	}

	public event EventHandler PasswordChanged;

	public PasswordTextBox()
		: base(HtmlTextWriterTag.Input)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		string text = postCollection[postDataKey];
		bool flag = true;
		for (int i = 0; i < text.Length; i++)
		{
			if (text[i] == '`')
			{
				flag = false;
				break;
			}
		}
		bool flag2 = false;
		if (!EditingPreviouslySavedPassword && Password == null)
		{
			flag2 = true;
		}
		else if (flag)
		{
			if (!EditingPreviouslySavedPassword)
			{
				if (!Password.Equals(text))
				{
					flag2 = true;
				}
			}
			else if (!PasswordWasChanged)
			{
				flag2 = true;
			}
			else if (!Password.Equals(text))
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			SetPassword(text);
			SetPasswordWasChanged(passwordWasChanged: true);
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
		OnPasswordChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddAttributesToRender(HtmlTextWriter output)
	{
		base.AddAttributesToRender(output);
		output.AddAttribute(HtmlTextWriterAttribute.Type, "password");
		output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
		output.AddAttribute(HtmlTextWriterAttribute.Name, UniqueID);
		output.AddAttribute(HtmlTextWriterAttribute.AutoComplete, "off");
		if (Columns > 0)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Size, Columns.ToString(CultureInfo.InvariantCulture));
		}
		output.AddAttribute("onkeydown", "if (event.keyCode == " + 8.ToString(CultureInfo.InvariantCulture) + " || event.keyCode == " + 46.ToString(CultureInfo.InvariantCulture) + ") { return onkeypress(); }");
		output.AddAttribute("onkeypress", "if (event.keyCode != " + 13.ToString(CultureInfo.InvariantCulture) + ") {if (this.getAttribute('untouched') == '1') { this.value=''; this.setAttribute('untouched', '0'); if (event.keyCode == " + 8.ToString(CultureInfo.InvariantCulture) + ") { return false; } }}");
		output.AddAttribute("untouched", "1");
		string value = string.Empty;
		if (EditingPreviouslySavedPassword || PasswordWasChanged)
		{
			int num = 8;
			if (PasswordWasChanged)
			{
				num = Password.Length;
			}
			StringBuilder stringBuilder = new StringBuilder(num);
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append('`');
			}
			value = stringBuilder.ToString();
		}
		output.AddAttribute(HtmlTextWriterAttribute.Value, value);
	}

	protected virtual void OnPasswordChanged(EventArgs args)
	{
		if (this.PasswordChanged != null)
		{
			this.PasswordChanged(this, args);
		}
	}

	private void SetPassword(string password)
	{
		ViewState["Password"] = password;
	}

	private void SetPasswordWasChanged(bool passwordWasChanged)
	{
		ViewState["PasswordWasChanged"] = passwordWasChanged;
	}
}
