namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

public class ClipboardServiceResponse
{
	public ClipboardServiceStatus Status { get; private set; }

	public object Result { get; private set; }

	public ClipboardServiceResponse(ClipboardServiceStatus status, object result)
	{
		Status = status;
		Result = result;
	}
}
