using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateExternalUrlPage : IncomingUrlPage
{
	protected TextBox txtResourceName;

	protected SPAlternateUrlCollection m_Collection;

	protected override SPAlternateUrlCollection Collection
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			if (!Page.IsPostBack)
			{
				return null;
			}
			if ((SPPersistedObject)(object)m_Collection == (SPPersistedObject)null)
			{
				m_Collection = new SPAlternateUrlCollection(txtResourceName.Text, SPFarm.Local);
			}
			return m_Collection;
		}
	}
}
