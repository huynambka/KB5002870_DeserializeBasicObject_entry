using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class FCCResultValue
{
	private Utility.TriState m_fccStatus;

	private FCCAction m_fccAction;

	private string m_fccResultContent;

	public Utility.TriState Status => m_fccStatus;

	public FCCAction Action => m_fccAction;

	public string RediretUrl
	{
		get
		{
			if (m_fccAction != FCCAction.RedirectDirectly)
			{
				throw new InvalidOperationException();
			}
			return m_fccResultContent;
		}
	}

	public string HeadHtml
	{
		get
		{
			if (m_fccAction != FCCAction.PushFCCJavaScript)
			{
				throw new InvalidOperationException();
			}
			return m_fccResultContent;
		}
	}

	public FCCResultValue(Utility.TriState status, FCCAction action, string content)
	{
		if (!action.FValidate())
		{
			throw new ArgumentException("Status parameter is not a valid FCCStatus type.");
		}
		m_fccStatus = status;
		m_fccAction = action;
		m_fccResultContent = content ?? string.Empty;
	}
}
