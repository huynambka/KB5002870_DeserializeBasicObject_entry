using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal sealed class CorrelationMaker
{
	private sealed class CorrelationScope : MandatoryUsingObject, IDisposable
	{
		void IDisposable.Dispose()
		{
			GC.SuppressFinalize(this);
			ULS.CorrelationEnd();
		}
	}

	private readonly byte[] m_randomRunBytes;

	private readonly byte[] m_cidSignature;

	private int m_nextId;

	internal CorrelationMaker(byte[] randomRunBytes, byte[] signature)
	{
		m_randomRunBytes = randomRunBytes;
		m_cidSignature = signature;
	}

	internal CorrelationMaker(byte[] signature)
		: this(new Random(Environment.TickCount).Next(), signature)
	{
	}

	internal CorrelationMaker(int randomRun, byte[] signature)
		: this(BitConverter.GetBytes(randomRun), signature)
	{
	}

	internal CorrelationMaker(CorrelationMaker correlationMaker, byte[] signature)
		: this(correlationMaker.m_randomRunBytes, signature)
	{
	}

	internal static IDisposable EnterCorrelationScope(Guid guid)
	{
		ULS.CorrelationStart(guid);
		return new CorrelationScope();
	}

	internal Guid GetNextCorrelationId(out int id)
	{
		id = Interlocked.Increment(ref m_nextId);
		return GetNextCorrelationId(id);
	}

	internal Guid GetNextCorrelationId(int id)
	{
		short b = BitConverter.ToInt16(m_randomRunBytes, 0);
		short c = BitConverter.ToInt16(m_randomRunBytes, 2);
		return new Guid(id, b, c, m_cidSignature);
	}

	internal IDisposable EnterCorrelationScope()
	{
		int id;
		return EnterCorrelationScope(GetNextCorrelationId(out id));
	}

	internal IDisposable EnterCorrelationScope(int id)
	{
		return EnterCorrelationScope(GetNextCorrelationId(id));
	}
}
