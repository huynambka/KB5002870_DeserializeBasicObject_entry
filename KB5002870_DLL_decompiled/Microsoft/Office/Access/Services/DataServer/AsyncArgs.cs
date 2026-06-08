using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal class AsyncArgs : MandatoryDisposeObject
{
	private Exception m_error;

	private object m_userState;

	internal object UserState
	{
		get
		{
			return m_userState;
		}
		set
		{
			m_userState = value;
		}
	}

	internal virtual Exception Exception
	{
		get
		{
			return m_error;
		}
		set
		{
			if (m_error != null)
			{
				ULS.SendTraceTag(78236u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "AsyncArgs.Exception: Exception is replaced in AsyncArgs object {0}. Original exception was: {1}", base.DisposableObjectId, m_error);
			}
			if (value == null)
			{
				_ = m_error;
			}
			m_error = value;
		}
	}

	internal bool HasError => Exception != null;
}
