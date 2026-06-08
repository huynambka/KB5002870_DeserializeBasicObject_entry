using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal sealed class CommunicationObjectCloseWrapper : IDisposable
{
	private ICommunicationObject _communicationObject;

	private bool _disposed;

	public CommunicationObjectCloseWrapper(ICommunicationObject communicationObject)
	{
		_communicationObject = communicationObject;
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		if (!disposing || _communicationObject == null)
		{
			return;
		}
		bool flag = false;
		try
		{
			_communicationObject.Close();
			flag = true;
			ULS.SendTraceTag(2883597u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "communication object close wrapper: communication object state after Close(): {0}", _communicationObject.State);
		}
		catch (CommunicationObjectFaultedException ex)
		{
			ULS.SendTraceTag(2883598u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "communication object close wrapper: exception closing communication object, {0}", ex);
		}
		catch (TimeoutException ex2)
		{
			ULS.SendTraceTag(2883599u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "communication object close wrapper: exception closing communication object, {0}", ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(2883600u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex3, "communication object close wrapper: exception closing communication object");
			throw;
		}
		finally
		{
			if (!flag)
			{
				ULS.SendTraceTag(2883601u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "communication object close wrapper: communication object aborting");
				_communicationObject.Abort();
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
