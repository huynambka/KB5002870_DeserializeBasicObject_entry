using System;
using System.Runtime.CompilerServices;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class LanguageBehavior : TranslationServiceBehavior
{
	private class NoOpAsyncResult : AsyncResult
	{
		public NoOpAsyncResult(AsyncCallback callback, object asyncState)
			: base(callback, asyncState)
		{
		}
	}

	private LanguageSelector m_languages;

	public LanguageBehavior(IMachineTranslationServiceProxy innerService, LanguageSelector languages)
	{
		m_languages = languages;
		base._002Ector(innerService);
		try
		{
			if (m_languages == null)
			{
				throw new ArgumentNullException("languages");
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

	public unsafe sealed override IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object asyncState)
	{
		string text = null;
		string text2 = null;
		CheckLanguages(sourceLanguage, targetLanguage, &text, &text2);
		if (text != null && string.CompareOrdinal(text, text2) == 0)
		{
			Log.TraceTag(2209954u, Log.Category.MachineTranslation, Log.Level.Verbose, "LanguageBehavior: BeginTranslate performing no-op due to equal source and target languages", new object[0]);
			NoOpAsyncResult noOpAsyncResult = new NoOpAsyncResult(callback, asyncState);
			noOpAsyncResult.Context = textSegment;
			noOpAsyncResult.Signal();
			return noOpAsyncResult;
		}
		return m_innerService.BeginTranslate(text, text2, textSegment, callback, asyncState);
	}

	public sealed override string EndTranslate(IAsyncResult asyncResult)
	{
		if (asyncResult is NoOpAsyncResult noOpAsyncResult)
		{
			return (string)noOpAsyncResult.Context;
		}
		return m_innerService.EndTranslate(asyncResult);
	}

	protected sealed override string GetTranslation(AsyncResult result)
	{
		return null;
	}

	private unsafe void CheckLanguages(string sourceLanguage, string targetLanguage, string* supportedSourceLanguage, string* supportedTargetLanguage)
	{
		bool flag = sourceLanguage == null;
		string text = ((!flag) ? m_languages.GetSupportedLanguage(sourceLanguage) : null);
		System.Runtime.CompilerServices.Unsafe.Write(supportedSourceLanguage, text);
		string text2 = System.Runtime.CompilerServices.Unsafe.Write(supportedTargetLanguage, m_languages.GetSupportedLanguage(targetLanguage));
		int num = ((*supportedSourceLanguage == null && !flag) ? 1 : 0);
		bool flag2 = (byte)num != 0;
		bool flag3 = text2 == null;
		if (flag2 || flag3)
		{
			Log.TraceTag(data: new object[2] { sourceLanguage, targetLanguage }, tag: 2209955u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "LanguageBehavior: BeginTranslate failed due to invalid language pair: src:{0} tgt:{1}");
			throw new LanguageNotSupportedException(flag2, flag3);
		}
	}
}
