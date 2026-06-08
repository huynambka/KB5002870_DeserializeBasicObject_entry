using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.Server.Library;

internal sealed class SharePointWebPartUtility : ISharePointWebPartUtility
{
	private static SharePointWebPartUtility theInstance = new SharePointWebPartUtility();

	internal static ISharePointWebPartUtility GetInstance()
	{
		return theInstance;
	}

	private SharePointWebPartUtility()
	{
	}

	public bool IsWebPartOpenInWSS(WebPart webPart)
	{
		return !webPart.IsClosed;
	}
}
