using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[ValidationProperty("Text")]
public class InputFormTextBoxInt32 : InputFormTextBox
{
	public int Int32 => int.Parse(Text, NumberFormatInfo.CurrentInfo);

	public bool AllowNegative
	{
		get
		{
			object obj = ViewState["AllowNegative"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowNegative"] = value;
		}
	}

	public InputFormTextBoxInt32()
	{
		base.ErrorMessage = StringResourceManager.GetString((LocStringId)2743);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	public override void Validate()
	{
		base.ErrorMessage = StringResourceManager.GetString((LocStringId)2743);
		if (!Enabled)
		{
			m_fIsValid = true;
			return;
		}
		base.Validate();
		if (base.IsValid)
		{
			int num = 0;
			try
			{
				num = int.Parse(Text, NumberFormatInfo.CurrentInfo);
				m_fIsValid = true;
			}
			catch (FormatException)
			{
				m_fIsValid = false;
				base.ErrorMessage = StringResourceManager.GetString((LocStringId)2743);
			}
			catch (OverflowException)
			{
				m_fIsValid = false;
				base.ErrorMessage = StringResourceManager.GetString((LocStringId)2744);
			}
			catch (Exception)
			{
				m_fIsValid = false;
			}
			if (num < 0 && !AllowNegative)
			{
				m_fIsValid = false;
				base.ErrorMessage = StringResourceManager.GetString((LocStringId)2744);
			}
		}
	}
}
