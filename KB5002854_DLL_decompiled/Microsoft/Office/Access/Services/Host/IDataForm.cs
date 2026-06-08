using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Access.Services.Host;

internal interface IDataForm
{
	string ID { get; set; }

	IDataSource DataSource { get; }

	Panel Parent { get; }
}
