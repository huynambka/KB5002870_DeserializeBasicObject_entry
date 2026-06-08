using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal abstract class MandatoryDisposeObject : IDisposable
{
	private static int s_id;

	private readonly int m_id;

	private readonly Guid m_correlation;

	private bool m_constructed = true;

	internal int DisposableObjectId => m_id;

	protected virtual bool Constructed
	{
		get
		{
			return m_constructed;
		}
		set
		{
			m_constructed = value;
		}
	}

	internal MandatoryDisposeObject()
	{
		m_id = ConstructorCode(GetType());
		m_correlation = ULS.CorrelationGetVisibleID();
		ULS.SendTraceTag(2433349u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Verbose, "MandatoryDisposeObject.MandatoryDisposeObject: ID: '{0}'.", m_id);
	}

	~MandatoryDisposeObject()
	{
		if (Constructed)
		{
			ULS.ShipAssertTag(77892u, ULSCat.msoulscat_ACCSRV_Unknown, false, "MandatoryDisposeObject.~MandatoryDisposeObject: MandatoryDisposeObject finalized without being disposed. ID: '{0}'. Type: '{1}'. Correlation: '{2}'.", m_id, GetType(), m_correlation);
		}
		try
		{
			ObjectFinalized();
		}
		catch (Exception)
		{
			ULS.SendTraceTag(77893u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Unexpected, "MandatoryDisposeObject.~MandatoryDisposeObject: Exception when calling ObjectFinalized() on derived class.");
		}
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		try
		{
			Dispose(disposing: true);
		}
		finally
		{
			GC.SuppressFinalize(this);
		}
	}

	internal static int ConstructorCode(Type type)
	{
		int num = Interlocked.Increment(ref s_id);
		ULS.SendTraceTag(77894u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Verbose, "MandatoryDisposeObject.ConstructorCode: Instantiating new MandatoryDisposeObject. ID: '{0}'. Type: '{1}'.", num, type);
		return num;
	}

	protected virtual void ObjectFinalized()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			ULS.SendTraceTag(77896u, ULSCat.msoulscat_ACCSRV_Unknown, ULSTraceLevel.Verbose, "MandatoryDisposeObject.Dispose: Disposing MandatoryDisposeObject. ID: '{0}'. Type: '{1}'.", m_id, GetType());
		}
	}
}
