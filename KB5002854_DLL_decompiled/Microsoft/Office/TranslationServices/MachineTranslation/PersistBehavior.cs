using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class PersistBehavior : TranslationServiceBehavior
{
	private class Translation
	{
		private string _003Cbacking_store_003EValue;

		private AsyncResult _003Cbacking_store_003EPrevious;

		private AsyncResult _003Cbacking_store_003ENext;

		private Guid _003Cbacking_store_003ECorrelationId;

		public Guid CorrelationId
		{
			get
			{
				return _003Cbacking_store_003ECorrelationId;
			}
			set
			{
				_003Cbacking_store_003ECorrelationId = value;
			}
		}

		public AsyncResult Next
		{
			get
			{
				return _003Cbacking_store_003ENext;
			}
			set
			{
				_003Cbacking_store_003ENext = value;
			}
		}

		public AsyncResult Previous
		{
			get
			{
				return _003Cbacking_store_003EPrevious;
			}
			set
			{
				_003Cbacking_store_003EPrevious = value;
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
	}

	private AsyncResult m_resultFirst;

	private bool m_fConnected;

	private bool m_fExceededQuota;

	private DateTime m_tryAgainTime;

	public override int MaxSegmentLength
	{
		get
		{
			Monitor.Enter(this);
			try
			{
				EnsureConnected();
				return m_innerService.MaxSegmentLength;
			}
			catch (Exception ex)
			{
				Log.TraceTag(data: new object[1] { ex }, tag: 26019809u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "PersistBehavior::MaxSegmentLength::get exception occurred: {0}");
				throw ex;
			}
			finally
			{
				Monitor.Exit(this);
			}
		}
	}

	public PersistBehavior(IMachineTranslationServiceProxy innerService)
		: base(innerService)
	{
	}

	private void _007EPersistBehavior()
	{
		if (m_fConnected)
		{
			m_innerService.Disconnect();
		}
	}

	public sealed override string[] GetSupportedLanguages()
	{
		Monitor.Enter(this);
		try
		{
			EnsureConnected();
			return m_innerService.GetSupportedLanguages();
		}
		catch (Exception ex)
		{
			Log.TraceTag(data: new object[1] { ex }, tag: 26019808u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "PersistBehavior::GetSupportedLanguages exception occurred: {0}");
			throw ex;
		}
		finally
		{
			Monitor.Exit(this);
		}
	}

	public sealed override IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object asyncState)
	{
		ServiceUnavailableException ex = null;
		Exception ex2 = null;
		Log.TraceTag(26019810u, Log.Category.MachineTranslation, Log.Level.Verbose, "PersistBehavior:BeginTranslate called");
		AsyncResult asyncResult = new AsyncResult(callback, asyncState);
		Translation translation = (Translation)(asyncResult.Context = new Translation());
		Guid correlationId = Log.CorrelationGet();
		translation.CorrelationId = correlationId;
		Monitor.Enter(this);
		bool flag = m_fConnected;
		try
		{
			Log.TraceTag(313428u, Log.Category.MachineTranslation, Log.Level.Verbose, "PersistBehavior: Beginning translation");
			if (m_fExceededQuota)
			{
				CheckQuotaExceededStatus();
			}
			while (true)
			{
				EnsureConnected();
				Exception ex3 = null;
				try
				{
					m_innerService.BeginTranslate(sourceLanguage, targetLanguage, textSegment, OnTranslationComplete, asyncResult);
					if (!asyncResult.IsCompleted)
					{
						AsyncResult resultFirst = m_resultFirst;
						if (resultFirst != null)
						{
							translation.Next = resultFirst;
							((Translation)m_resultFirst.Context).Previous = asyncResult;
						}
						m_resultFirst = asyncResult;
					}
				}
				catch (ServiceUnavailableException ex4)
				{
					flag = !CheckForExceededQuota(ex4) && flag;
					if (!m_innerService.CheckConnection())
					{
						Disconnect(ex4);
						if (flag)
						{
							flag = false;
							continue;
						}
					}
					Log.TraceTag(data: new object[1] { ex4 }, tag: 313429u, category: Log.Category.MachineTranslation, level: Log.Level.Warning, formatString: "PersistBehavior: BeginTranslate failed: {0}");
					throw ex4;
				}
				catch (Exception ex5)
				{
					Log.TraceTag(data: new object[1] { ex5 }, tag: 313430u, category: Log.Category.MachineTranslation, level: Log.Level.Warning, formatString: "PersistBehavior: BeginTranslate failed: {0}");
					throw ex5;
				}
				break;
			}
		}
		finally
		{
			Monitor.Exit(this);
		}
		return asyncResult;
	}

	protected sealed override string GetTranslation(AsyncResult result)
	{
		return ((Translation)result.Context).Value;
	}

	private void EnsureConnected()
	{
		Exception ex = null;
		if (!m_fConnected)
		{
			Log.TraceTag(313431u, Log.Category.MachineTranslation, Log.Level.Verbose, "PersistBehavior: Creating translation service");
			try
			{
				m_innerService.Connect();
				m_fConnected = true;
			}
			catch (Exception ex2)
			{
				Log.TraceTag(data: new object[1] { ex2 }, tag: 313432u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "PersistBehavior: Error creating service: {0}");
				throw ex2;
			}
		}
	}

	private unsafe void Disconnect(Exception ex)
	{
		Log.TraceTag(data: new object[1] { ex }, tag: 313433u, category: Log.Category.MachineTranslation, level: Log.Level.Verbose, formatString: "PersistBehavior: Disconnecting translation service due to exception: {0}");
		if (m_resultFirst != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CorrelationStarter correlationStarter);
			do
			{
				Log.CorrelationStart(((Translation)m_resultFirst.Context).CorrelationId);
				try
				{
					m_resultFirst.TranslationException = ex;
					Signal(m_resultFirst);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CorrelationStarter*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002ETranslationServices_002EMachineTranslation_002ECorrelationStarter_002E_007Bdtor_007D), &correlationStarter);
					throw;
				}
				Log.CorrelationEnd();
			}
			while (m_resultFirst != null);
		}
		m_innerService.Disconnect();
		m_fConnected = false;
	}

	private void Signal(AsyncResult result)
	{
		Translation translation = (Translation)result.Context;
		if (result.TranslationException != null)
		{
			result.Context = null;
		}
		if (translation.Previous != null)
		{
			((Translation)translation.Previous.Context).Next = translation.Next;
		}
		if (translation.Next != null)
		{
			((Translation)translation.Next.Context).Previous = translation.Previous;
		}
		if (m_resultFirst == result)
		{
			m_resultFirst = translation.Next;
		}
		result.Signal();
	}

	private unsafe void OnTranslationComplete(IAsyncResult asyncResult)
	{
		ServiceUnavailableException ex = null;
		Exception ex2 = null;
		Log.TraceTag(26019811u, Log.Category.MachineTranslation, Log.Level.Verbose, "PersistBehavior::OnTranslationComplete start");
		AsyncResult asyncResult2 = (AsyncResult)asyncResult.AsyncState;
		Translation translation = (Translation)asyncResult2.Context;
		Log.CorrelationStart(translation.CorrelationId);
		try
		{
			Monitor.Enter(this);
			try
			{
				if (!asyncResult2.IsCompleted)
				{
					try
					{
						translation.Value = m_innerService.EndTranslate(asyncResult);
						Signal(asyncResult2);
						Log.TraceTag(631059u, Log.Category.MachineTranslation, Log.Level.Verbose, "PersistBehavior: EndTranslate succeeded");
					}
					catch (ServiceUnavailableException ex3)
					{
						CheckForExceededQuota(ex3);
						if (!m_innerService.CheckConnection())
						{
							Disconnect(ex3);
						}
						else
						{
							asyncResult2.TranslationException = ex3;
							Signal(asyncResult2);
						}
					}
					catch (Exception translationException)
					{
						asyncResult2.TranslationException = translationException;
						Signal(asyncResult2);
					}
					if (asyncResult2.TranslationException != null)
					{
						Log.TraceTag(data: new object[1] { asyncResult2.TranslationException }, tag: 313436u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "PersistBehavior: EndTranslate failed: {0}");
					}
					goto IL_0131;
				}
				Log.TraceTag(26019840u, Log.Category.MachineTranslation, Log.Level.Verbose, "PersistBehavior::OnTranslationComplete result is already completed");
			}
			finally
			{
				Monitor.Exit(this);
			}
		}
		catch
		{
			//try-fault
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CorrelationStarter correlationStarter);
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CorrelationStarter*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002ETranslationServices_002EMachineTranslation_002ECorrelationStarter_002E_007Bdtor_007D), &correlationStarter);
			throw;
		}
		Log.CorrelationEnd();
		return;
		IL_0131:
		Log.CorrelationEnd();
	}

	private void CheckQuotaExceededStatus()
	{
		if (DateTime.Now.CompareTo(m_tryAgainTime) < 0)
		{
			Log.TraceTag(927770u, Log.Category.MachineTranslation, Log.Level.Warning, "PersistBehavior: Blocking translation due to quota exceeded.");
			throw new ServiceUnavailableException(null, ServiceUnavailableReason.ExceededQuota);
		}
		m_fExceededQuota = false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool CheckForExceededQuota(ServiceUnavailableException ex)
	{
		if (ex.Reason != ServiceUnavailableReason.ExceededQuota)
		{
			return false;
		}
		m_fExceededQuota = true;
		int suggestedWaitMilliseconds = ex.SuggestedWaitMilliseconds;
		suggestedWaitMilliseconds = ((suggestedWaitMilliseconds == -1) ? 60000 : suggestedWaitMilliseconds);
		DateTime tryAgainTime = DateTime.Now.AddMilliseconds(suggestedWaitMilliseconds);
		m_tryAgainTime = tryAgainTime;
		Log.TraceTag(data: new object[1] { m_tryAgainTime }, tag: 927771u, category: Log.Category.MachineTranslation, level: Log.Level.Warning, formatString: "PersistBehavior: Quota exceeded. Will try again at {0}");
		return true;
	}

	[HandleProcessCorruptedStateExceptions]
	protected sealed override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				_007EPersistBehavior();
				return;
			}
			finally
			{
				base.Dispose(A_0: true);
			}
		}
		base.Dispose(A_0: false);
	}
}
