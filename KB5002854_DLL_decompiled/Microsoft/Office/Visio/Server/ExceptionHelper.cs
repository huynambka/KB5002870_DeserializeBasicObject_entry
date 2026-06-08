using Microsoft.Office.Visio.Server.GraphicsServer;

namespace Microsoft.Office.Visio.Server;

internal static class ExceptionHelper
{
	public static VisioGraphicsServiceFault GenerateException(FaultCode code)
	{
		VisioGraphicsServiceFault visioGraphicsServiceFault = new VisioGraphicsServiceFault();
		visioGraphicsServiceFault.Error = code;
		return visioGraphicsServiceFault;
	}
}
