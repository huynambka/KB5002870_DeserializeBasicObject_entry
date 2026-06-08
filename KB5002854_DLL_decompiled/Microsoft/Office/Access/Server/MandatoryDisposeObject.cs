using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal abstract class MandatoryDisposeObject : IDisposable
{
	private static int s_id;

	private int m_id;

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
	}

	~MandatoryDisposeObject()
	{
		if (Constructed)
		{
			ULS.SendTraceTag(5276621u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "MandatoryDisposeObject.~MandatoryDisposeObject: MandatoryDisposeObject with id={0} and type {1} was not disposed of.", m_id, GetType());
		}
		try
		{
			ObjectFinalized();
		}
		catch (Exception)
		{
			ULS.SendTraceTag(5276623u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "MandatoryDisposeObject.~MandatoryDisposeObject: Exception when calling ObjectFinalized() on derived class.");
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
		ULS.SendTraceTag(5276624u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "MandatoryDisposeObject.MandatoryDisposeObject: Instantiating new MandatoryDisposeObject. mdoid={0}, Type={1}", num, type);
		return num;
	}

	protected virtual void ObjectFinalized()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			ULS.SendTraceTag(5276626u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "MandatoryDisposeObject.Dispose: Disposing MandatoryDisposeObject. mdoid={0}, Type={1}", m_id, GetType());
		}
	}
}
