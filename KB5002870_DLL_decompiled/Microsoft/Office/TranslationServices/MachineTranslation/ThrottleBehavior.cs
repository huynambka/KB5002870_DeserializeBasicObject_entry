using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class ThrottleBehavior : TranslationServiceBehavior
{
	private struct PendingTranslation
	{
		public string sourceLanguage;

		public string targetLanguage;

		public string value;

		public AsyncResult result;
	}

	private int m_maxRequests;

	private int m_requests;

	private Queue<PendingTranslation> m_pendingTranslations;

	public ThrottleBehavior(IMachineTranslationServiceProxy innerService, int maxRequests)
	{
		m_maxRequests = maxRequests;
		m_pendingTranslations = new Queue<PendingTranslation>();
		base._002Ector(innerService);
		try
		{
			if (maxRequests < 1)
			{
				throw new ArgumentOutOfRangeException("maxRequests");
			}
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	public sealed override IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object asyncState)
	{
		Queue<PendingTranslation> pendingTranslations = m_pendingTranslations;
		PendingTranslation item = new PendingTranslation
		{
			sourceLanguage = sourceLanguage,
			targetLanguage = targetLanguage,
			value = textSegment,
			result = new AsyncResult(callback, asyncState)
		};
		Monitor.Enter(this);
		try
		{
			pendingTranslations.Enqueue(item);
		}
		finally
		{
			Monitor.Exit(this);
		}
		DispatchTranslation();
		return item.result;
	}

	protected sealed override string GetTranslation(AsyncResult result)
	{
		return m_innerService.EndTranslate((IAsyncResult)result.Context);
	}

	private void DispatchTranslation()
	{
		Exception ex = null;
		while (true)
		{
			PendingTranslation pendingTranslation = default(PendingTranslation);
			Monitor.Enter(this);
			try
			{
				if (m_pendingTranslations.Count == 0)
				{
					break;
				}
				int maxRequests = m_maxRequests;
				if (m_requests >= maxRequests)
				{
					Log.TraceTag(data: new object[2] { maxRequests, m_pendingTranslations.Count }, tag: 313439u, category: Log.Category.MachineTranslation, level: Log.Level.Verbose, formatString: "ThrottleBehavior: Throttle limit of {0} reached; {1} translation(s) queued");
					break;
				}
				pendingTranslation = m_pendingTranslations.Dequeue();
				Interlocked.Increment(ref m_requests);
			}
			finally
			{
				Monitor.Exit(this);
			}
			try
			{
				m_innerService.BeginTranslate(pendingTranslation.sourceLanguage, pendingTranslation.targetLanguage, pendingTranslation.value, OnTranslationComplete, pendingTranslation.result);
				break;
			}
			catch (Exception translationException)
			{
				Interlocked.Decrement(ref m_requests);
				AsyncResult result = pendingTranslation.result;
				result.TranslationException = translationException;
				result.Signal();
			}
		}
	}

	private void OnTranslationComplete(IAsyncResult asyncResult)
	{
		AsyncResult asyncResult2 = (AsyncResult)asyncResult.AsyncState;
		asyncResult2.Context = asyncResult;
		Interlocked.Decrement(ref m_requests);
		DispatchTranslation();
		asyncResult2.Signal();
	}
}
