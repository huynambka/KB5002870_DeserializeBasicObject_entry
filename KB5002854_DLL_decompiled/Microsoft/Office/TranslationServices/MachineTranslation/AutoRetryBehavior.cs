using System;
using System.Threading;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class AutoRetryBehavior : TranslationServiceBehavior
{
	private class Translation
	{
		private string _003Cbacking_store_003ESourceLanguage;

		private string _003Cbacking_store_003ETargetLanguage;

		private string _003Cbacking_store_003EValue;

		private int _003Cbacking_store_003ERetries;

		private Timer _003Cbacking_store_003ETimer;

		public Timer Timer
		{
			get
			{
				return _003Cbacking_store_003ETimer;
			}
			set
			{
				_003Cbacking_store_003ETimer = value;
			}
		}

		public int Retries
		{
			get
			{
				return _003Cbacking_store_003ERetries;
			}
			set
			{
				_003Cbacking_store_003ERetries = value;
			}
		}

		public string Value
		{
			get
			{
				return _003Cbacking_store_003EValue;
			}
			set
			{
				_003Cbacking_store_003EValue = value;
			}
		}

		public string TargetLanguage
		{
			get
			{
				return _003Cbacking_store_003ETargetLanguage;
			}
			set
			{
				_003Cbacking_store_003ETargetLanguage = value;
			}
		}

		public string SourceLanguage
		{
			get
			{
				return _003Cbacking_store_003ESourceLanguage;
			}
			set
			{
				_003Cbacking_store_003ESourceLanguage = value;
			}
		}
	}

	private int m_retries;

	private int m_maxWait;

	public AutoRetryBehavior(IMachineTranslationServiceProxy innerService, int retries, int maxWaitMilliseconds)
	{
		m_retries = retries;
		m_maxWait = maxWaitMilliseconds;
		base._002Ector(innerService);
		try
		{
			if (retries < 1)
			{
				throw new ArgumentOutOfRangeException("retries");
			}
			if (maxWaitMilliseconds < 0)
			{
				throw new ArgumentOutOfRangeException("maxWaitMilliseconds");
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
		AsyncResult asyncResult = new AsyncResult(callback, asyncState);
		Translation translation = new Translation();
		translation.SourceLanguage = sourceLanguage;
		translation.TargetLanguage = targetLanguage;
		translation.Value = textSegment;
		translation.Retries = m_retries;
		asyncResult.Context = translation;
		m_innerService.BeginTranslate(sourceLanguage, targetLanguage, textSegment, OnTranslationComplete, asyncResult);
		return asyncResult;
	}

	protected sealed override string GetTranslation(AsyncResult result)
	{
		return ((Translation)result.Context).Value;
	}

	private void OnTranslationComplete(IAsyncResult asyncResult)
	{
		Exception ex = null;
		AsyncResult asyncResult2 = (AsyncResult)asyncResult.AsyncState;
		Translation translation = (Translation)asyncResult2.Context;
		try
		{
			translation.Value = m_innerService.EndTranslate(asyncResult);
		}
		catch (ServiceUnavailableException ex2)
		{
			int suggestedWaitMilliseconds = ex2.SuggestedWaitMilliseconds;
			if (translation.Retries > 0 && suggestedWaitMilliseconds >= 0 && suggestedWaitMilliseconds <= m_maxWait)
			{
				Log.TraceTag(data: new object[1] { suggestedWaitMilliseconds }, tag: 313426u, category: Log.Category.MachineTranslation, level: Log.Level.Verbose, formatString: "AutoRetryBehavior: Possible intermittent error; retrying in {0} ms");
				int retries = translation.Retries - 1;
				translation.Retries = retries;
				translation.Timer = new Timer(OnRetryTranslation, asyncResult2, suggestedWaitMilliseconds, -1);
				return;
			}
			asyncResult2.TranslationException = ex2;
			asyncResult2.Context = null;
		}
		catch (Exception translationException)
		{
			asyncResult2.TranslationException = translationException;
			asyncResult2.Context = null;
		}
		asyncResult2.Signal();
	}

	private void OnRetryTranslation(object state)
	{
		AsyncResult asyncResult = (AsyncResult)state;
		Translation translation = (Translation)asyncResult.Context;
		((IDisposable)translation.Timer)?.Dispose();
		translation.Timer = null;
		try
		{
			m_innerService.BeginTranslate(translation.SourceLanguage, translation.TargetLanguage, translation.Value, OnTranslationComplete, asyncResult);
		}
		catch (Exception translationException)
		{
			asyncResult.TranslationException = translationException;
			asyncResult.Context = null;
			asyncResult.Signal();
		}
	}
}
