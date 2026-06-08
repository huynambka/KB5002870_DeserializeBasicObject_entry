using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming;

public class Operation
{
	private class PopToken : IDisposable
	{
		private Operation currentOperation;

		public PopToken(Operation currentOperation)
		{
			this.currentOperation = currentOperation;
		}

		public void Dispose()
		{
			if (operationStack.Value.Peek() != currentOperation)
			{
				throw new InvalidOperationException();
			}
			if (Interlocked.Decrement(ref currentOperation.references) == 0 && currentOperation.onComplete != null)
			{
				currentOperation.onComplete();
			}
			operationStack.Value.Pop();
		}
	}

	private static readonly ThreadLocal<Stack<Operation>> operationStack = new ThreadLocal<Stack<Operation>>(CreateOperationStack);

	private static readonly Operation Null = new Operation(Guid.Empty, null, null);

	private Guid correlationId;

	private Action onComplete;

	private int references;

	private int? retries;

	private int sequenceNumber;

	private Server server;

	private DateTime? utcTimeout;

	public Guid CorrelationId => correlationId;

	public static Operation Current => Stack.Peek();

	public int? Retries
	{
		get
		{
			return retries;
		}
		set
		{
			retries = value;
		}
	}

	public Server Server => server;

	private static Stack<Operation> Stack => operationStack.Value;

	public DateTime? UtcTimeout
	{
		get
		{
			return utcTimeout;
		}
		set
		{
			utcTimeout = value;
		}
	}

	private Operation(Guid correlationId, Server server, Action onComplete)
	{
		this.correlationId = correlationId;
		this.onComplete = onComplete;
		references = 1;
		retries = null;
		this.server = server;
		sequenceNumber = 0;
		utcTimeout = null;
	}

	private static Stack<Operation> CreateOperationStack()
	{
		Stack<Operation> stack = new Stack<Operation>();
		stack.Push(Null);
		return stack;
	}

	internal int GetNextEventNumber()
	{
		return Interlocked.Increment(ref sequenceNumber);
	}

	public static IDisposable Push()
	{
		return Push(Guid.NewGuid());
	}

	public static IDisposable Push(Guid correlationId)
	{
		return Push(correlationId, null);
	}

	public static IDisposable Push(Guid correlationId, Server server)
	{
		return Push(correlationId, server, null);
	}

	public static IDisposable Push(Guid correlationId, Server server, Action onComplete)
	{
		return Push(new Operation(correlationId, server, onComplete));
	}

	public static IDisposable Push(Operation newOperation)
	{
		if (newOperation == null)
		{
			throw new ArgumentNullException("newOperation");
		}
		operationStack.Value.Push(newOperation);
		return new PopToken(newOperation);
	}

	private static IDisposable Push(Operation newOperation, bool addReference)
	{
		if (Thread.VolatileRead(ref newOperation.references) == 0)
		{
			throw new InvalidOperationException();
		}
		operationStack.Value.Push(newOperation);
		if (addReference)
		{
			Interlocked.Increment(ref newOperation.references);
		}
		return new PopToken(newOperation);
	}
}
