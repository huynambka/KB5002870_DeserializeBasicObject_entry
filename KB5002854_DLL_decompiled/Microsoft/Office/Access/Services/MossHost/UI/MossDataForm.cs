using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Access.Services.MossHost.UI;

internal class MossDataForm : IDataForm
{
	private DataFormWebPart m_dataFormWebPart;

	public string ID
	{
		get
		{
			return ((Control)(object)m_dataFormWebPart).ID;
		}
		set
		{
			((Control)(object)m_dataFormWebPart).ID = value;
		}
	}

	public IDataSource DataSource => m_dataFormWebPart.DataSource;

	public Panel Parent => ((Control)(object)m_dataFormWebPart).Parent as Panel;

	public MossDataForm(DataFormWebPart dataFormWebPart)
	{
		m_dataFormWebPart = dataFormWebPart;
	}
}
