using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal abstract class TranslationServiceBehavior : IMachineTranslationServiceProxy, IDisposable
{
	protected IMachineTranslationServiceProxy m_innerService;

	public virtual int MaxSegmentLength => m_innerService.MaxSegmentLength;

	public TranslationServiceBehavior(IMachineTranslationServiceProxy innerService)
	{
		m_innerService = innerService;
		base._002Ector();
		if (innerService == null)
		{
			throw new ArgumentNullException("innerService");
		}
	}

	private void _007ETranslationServiceBehavior()
	{
		if (m_innerService is IDisposable disposable)
		{
			disposable.Dispose();
		}
		m_innerService = null;
	}

	public virtual void Connect()
	{
		throw new NotSupportedException();
	}

	public virtual void Disconnect()
	{
		throw new NotSupportedException();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public virtual bool CheckConnection()
	{
		throw new NotSupportedException();
	}

	public virtual string[] GetSupportedLanguages()
	{
		return m_innerService.GetSupportedLanguages();
	}

	public abstract IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object asyncState);

	public virtual string EndTranslate(IAsyncResult asyncResult)
	{
		Log.TraceTag(26019841u, Log.Category.MachineTranslation, Log.Level.Verbose, "TranslationServiceBehavior::EndTranslate begins");
		AsyncResult asyncResult2 = (AsyncResult)asyncResult;
		if (!asyncResult2.IsCompleted)
		{
			do
			{
				Thread.Sleep(5);
			}
			while (!asyncResult2.IsCompleted);
		}
		Log.TraceTag(26019842u, Log.Category.MachineTranslation, Log.Level.Verbose, "TranslationServiceBehavior::EndTranslate result is completed");
		if (asyncResult2.TranslationException != null)
		{
			Log.TraceTag(data: new object[1] { asyncResult2.TranslationException }, tag: 26019843u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "TranslationServiceBehavior::EndTranslate TranslationException occurred: {0}");
			throw asyncResult2.TranslationException;
		}
		string translation = GetTranslation(asyncResult2);
		asyncResult2.Context = null;
		return translation;
	}

	protected abstract string GetTranslation(AsyncResult result);

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007ETranslationServiceBehavior();
		}
		else
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
