using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.Server.Library;

internal interface ISharePointWebPartUtility
{
	bool IsWebPartOpenInWSS(WebPart webPart);
}
