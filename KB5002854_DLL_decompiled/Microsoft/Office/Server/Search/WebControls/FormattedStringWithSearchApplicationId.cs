using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FormattedStringWithSearchApplicationId : SPControl
{
	private string m_formatText;

	private bool m_appName;

	public string FormatText
	{
		get
		{
			return m_formatText;
		}
		set
		{
			m_formatText = value;
		}
	}

	public bool UseSearchApplicationName
	{
		get
		{
			return m_appName;
		}
		set
		{
			m_appName = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("SPEncodeMethod.HtmlEncode")]
	public SPEncodeMethod EncodeMethod
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (((Control)(object)this).ViewState["EncodeMethod"] == null)
			{
				return (SPEncodeMethod)1;
			}
			return (SPEncodeMethod)((Control)(object)this).ViewState["EncodeMethod"];
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			((Control)(object)this).ViewState["EncodeMethod"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected I4, but got Unknown
		if (!string.IsNullOrEmpty(FormatText))
		{
			Guid currentSearchApplicationId = SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(HttpContext.Current.Request);
			string text = string.Empty;
			if (UseSearchApplicationName)
			{
				SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
				text = ((SPPersistedObject)currentSearchApplication).Name;
			}
			else if (Guid.Empty != currentSearchApplicationId)
			{
				text = currentSearchApplicationId.ToString();
			}
			string[] args = new string[1] { SPHttpUtility.HtmlEncode(text) };
			string text2 = null;
			SPEncodeMethod encodeMethod = EncodeMethod;
			switch ((int)encodeMethod)
			{
			case 0:
				text2 = FormatText;
				break;
			case 1:
				text2 = SPHttpUtility.HtmlEncode(FormatText);
				break;
			case 2:
				text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(FormatText);
				break;
			case 3:
				text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(FormatText);
				break;
			}
			string empty = string.Empty;
			try
			{
				empty = string.Format(CultureInfo.InvariantCulture, text2, args);
			}
			catch (FormatException)
			{
				empty = string.Format(CultureInfo.InvariantCulture, EscapeForStringFormat(text2), args);
			}
			output.Write(empty);
		}
	}

	private string EscapeForStringFormat(string str)
	{
		Regex regex = new Regex("({(?![0-9]+})|(?<!{[0-9]+)})");
		return regex.Replace(str, "$1$1");
	}
}
