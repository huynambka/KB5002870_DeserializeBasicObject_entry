using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DmPlaceholderPage : LayoutsPageBase
{
	private SPContentType m_ct;

	private SPContentTypeCollection m_ctc;

	private SPList m_list;

	private string m_reason;

	protected SPContentType WssContentType
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (m_ct == null)
			{
				string text = ((Page)this).Request.QueryString["ctid"];
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(text);
				m_ct = WssContentTypes[val];
			}
			return m_ct;
		}
	}

	protected SPContentTypeCollection WssContentTypes
	{
		get
		{
			if (m_ctc == null)
			{
				if (CurrentList == null)
				{
					m_ctc = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes;
				}
				else
				{
					m_ctc = CurrentList.ContentTypes;
				}
			}
			return m_ctc;
		}
	}

	protected SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				string text = ((Page)this).Request.QueryString["list"];
				if (!string.IsNullOrEmpty(text))
				{
					m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(text)];
				}
			}
			return m_list;
		}
	}

	protected string Reason
	{
		get
		{
			if (m_reason == null)
			{
				m_reason = ((Page)this).Request.QueryString["reason"];
			}
			return m_reason;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
	}
}
