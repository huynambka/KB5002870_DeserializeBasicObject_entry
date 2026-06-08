using System.Text;

namespace Microsoft.SharePoint.SoapServer;

internal class CommonResponseData
{
	public StringBuilder PerfTrace { get; private set; }

	public bool WroteToResponse { get; private set; }

	public CommonResponseData()
	{
		PerfTrace = new StringBuilder();
		WroteToResponse = false;
	}

	public void SetWroteToResponse()
	{
		WroteToResponse = true;
	}
}
