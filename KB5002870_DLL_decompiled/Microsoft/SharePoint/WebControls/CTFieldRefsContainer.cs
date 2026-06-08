using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

public class CTFieldRefsContainer : SPControl, INamingContainer
{
	private CTFieldRefs m_parent;

	public CTFieldRefsContainer(CTFieldRefs parent)
	{
		m_parent = parent;
	}
}
