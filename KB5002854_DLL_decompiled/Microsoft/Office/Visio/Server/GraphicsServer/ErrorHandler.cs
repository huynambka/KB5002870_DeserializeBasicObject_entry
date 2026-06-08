namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class ErrorHandler
{
	public static VisioGraphicsServiceFault GenerateException(FaultCode code)
	{
		VisioGraphicsServiceFault visioGraphicsServiceFault = new VisioGraphicsServiceFault();
		visioGraphicsServiceFault.Error = code;
		return visioGraphicsServiceFault;
	}
}
