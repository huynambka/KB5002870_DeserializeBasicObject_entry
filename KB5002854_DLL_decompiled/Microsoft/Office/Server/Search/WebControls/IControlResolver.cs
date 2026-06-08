using System.Web.UI;

namespace Microsoft.Office.Server.Search.WebControls;

public interface IControlResolver
{
	Control ResolveControl(string controlId);
}
