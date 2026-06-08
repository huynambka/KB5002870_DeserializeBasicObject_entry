using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EditDocumentLink : HyperLink
{
	private string m_documentUrl = "";

	private bool m_isXmlForm;

	public string DocumentUrl
	{
		get
		{
			return m_documentUrl;
		}
		set
		{
			if (value == null)
			{
				value = "";
			}
			m_documentUrl = value;
		}
	}

	public bool IsXmlForm
	{
		get
		{
			return m_isXmlForm;
		}
		set
		{
			m_isXmlForm = value;
		}
	}

	public string RuntimeErrorText => SPResource.GetString("EditDocumentRuntimeError", "\n");

	public string DocumentErrorText
	{
		get
		{
			if (IsXmlForm)
			{
				return SPResource.GetString("EditDocumentError2");
			}
			return SPResource.GetString("EditDocumentError");
		}
	}

	private SPWeb Web => SPControl.GetContextWeb(Context);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		UpdateProperties();
		if (m_documentUrl.Length > 0)
		{
			ScriptLink.Register(this, Page, "groupeditempicker.js", localizable: false);
		}
	}

	private void UpdateProperties()
	{
		if (m_documentUrl.Length > 0)
		{
			try
			{
				string value = string.Empty;
				string value2 = string.Empty;
				SPSecurableObject securableObjectFromUrl = SPUtility.GetSecurableObjectFromUrl(Web, m_documentUrl);
				if (securableObjectFromUrl != null && securableObjectFromUrl.DoesUserHavePermissions(SPBasePermissions.UseClientIntegration))
				{
					value = SPUtility.MapToControl(Web, m_documentUrl, "");
					value2 = SPUtility.MapToApp(Web, m_documentUrl, "");
				}
				base.NavigateUrl = m_documentUrl;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("javascript:EditDocumentTemplate('");
				stringBuilder.Append(SPHttpUtility.UrlPathEncodeEx(m_documentUrl, allowHashParameter: true));
				stringBuilder.Append("','");
				if (IsXmlForm)
				{
					stringBuilder.Append("SharePoint.OpenXMLDocuments");
				}
				else
				{
					stringBuilder.Append(value);
				}
				stringBuilder.Append("',");
				if (IsXmlForm)
				{
					stringBuilder.Append("1");
				}
				else
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(",'");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(RuntimeErrorText));
				stringBuilder.Append("','");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(DocumentErrorText));
				stringBuilder.Append("','");
				stringBuilder.Append(value2);
				stringBuilder.Append("');return false;");
				base.Attributes["onclick"] = stringBuilder.ToString();
				Visible = true;
				return;
			}
			catch
			{
				base.NavigateUrl = "";
				base.Attributes["onclick"] = null;
				Visible = false;
				return;
			}
		}
		base.NavigateUrl = "";
		base.Attributes["onclick"] = null;
		Visible = false;
	}
}
