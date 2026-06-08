using System;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages;

public class AssocWrkflPage : WrkAssocPage
{
	protected override void OnLoad(EventArgs ea)
	{
		base.OnLoad(ea);
		AssociationOnLoad(ea);
		if (((Page)(object)this).Request.Params["IsPostBack"] == null)
		{
			if (m_assocTemplate == null)
			{
				m_formData = m_baseTemplate.AssociationData;
			}
			else
			{
				m_formData = m_assocTemplate.AssociationData;
			}
			if (string.IsNullOrEmpty(m_formData))
			{
				m_formData = null;
			}
		}
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
		PerformAssociation();
		string url = CUtil.StrGetRelativeUrl((Page)(object)this, "WrkSetng.aspx", null) + m_strQueryParams;
		((Page)(object)this).Response.Redirect(url);
	}
}
