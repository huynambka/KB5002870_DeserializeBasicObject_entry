using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public sealed class WordBreakerContext : IDisposable
{
	internal WordBreaker LastWordBreakerUsed { get; set; }

	internal string LastLanguageUsed { get; set; }

	internal WordBreakerTokenAdapter Adapter { get; private set; }

	public string LastErrorMessage { get; internal set; }

	public WordBreakerProcessingStatus LastStatus { get; internal set; }

	public string LastWordBreakerDescription
	{
		get
		{
			if (LastWordBreakerUsed != null)
			{
				return LastWordBreakerUsed.Description;
			}
			return "<no wordbreaker>";
		}
	}

	public string LastWordBreakerLanguage => LastLanguageUsed;

	public int LastTokensDelivered
	{
		get
		{
			if (LastWordBreakerUsed != null)
			{
				return LastWordBreakerUsed.LastOnTokenCalls;
			}
			return 0;
		}
	}

	public int LastProcessingTime
	{
		get
		{
			if (LastWordBreakerUsed != null)
			{
				return LastWordBreakerUsed.LastProcessingTime;
			}
			return 0;
		}
	}

	public int LastProcessedInput
	{
		get
		{
			if (LastWordBreakerUsed != null)
			{
				return LastWordBreakerUsed.LastProcessedInput;
			}
			return 0;
		}
	}

	public int DocumentsProcessed { get; private set; }

	public int NumberOfTimeOutAborts { get; private set; }

	public int NumberOfTruncations { get; private set; }

	public int NumberOfFallBacks { get; private set; }

	public void IncrementDocumentCounter()
	{
		LastWordBreakerUsed.LastCountOfDocuments += 1;
		DocumentsProcessed++;
	}

	public void IncrementTimeOutCounter()
	{
		LastWordBreakerUsed.LastCountOfTimedOutDocuments += 1;
		NumberOfTimeOutAborts++;
	}

	public void IncrementTruncationCounter()
	{
		LastWordBreakerUsed.LastCountOfTruncatedFields += 1;
		NumberOfTruncations++;
	}

	public void IncrementFallBackCounter()
	{
		NumberOfFallBacks++;
	}

	internal WordBreakerContext()
	{
		Adapter = new WordBreakerTokenAdapter();
	}

	internal void Tokenize(TextReader reader, IWordBreakerConsumer consumer)
	{
		LastErrorMessage = string.Empty;
		LastStatus = WordBreakerProcessingStatus.Complete;
		try
		{
			TextSource source = default(TextSource);
			Adapter.Reset(reader, ref source, consumer);
			LastWordBreakerUsed.BreakText(ref source, Adapter);
			consumer.Flush();
		}
		catch (TargetInvocationException ex)
		{
			uint num = 0u;
			if (ex.InnerException != null)
			{
				num = (uint)ex.InnerException.HResult;
			}
			if (num != 2147751693u)
			{
				LastErrorMessage = string.Format(CultureInfo.InvariantCulture, "Wordbreaker encountered an error while in native code HRESULT: {0}", new object[1] { num });
				LastStatus = WordBreakerProcessingStatus.InternalError;
				if (LastWordBreakerUsed != null)
				{
					LastWordBreakerUsed.LastCountOfInternalErrors += 1;
				}
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			LastErrorMessage = string.Format(CultureInfo.InvariantCulture, "Tokenizer aborted processing due to an internal error: {0} stacktrace: {1}", new object[2] { ex4.Message, ex4.StackTrace });
			LastStatus = WordBreakerProcessingStatus.InternalError;
			if (LastWordBreakerUsed != null)
			{
				LastWordBreakerUsed.LastCountOfInternalErrors += 1;
			}
		}
	}

	public void Dispose()
	{
		if (LastWordBreakerUsed != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2127634u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "Disposing context {0} : returning wordbreaker ({1}) for language {2}", new object[3]
				{
					GetHashCode().ToString("x", CultureInfo.InvariantCulture),
					LastWordBreakerUsed.Description,
					LastLanguageUsed
				});
			}
			WordBreakerService.Instance.ReturnWordBreaker(LastWordBreakerUsed, LastLanguageUsed, this);
			LastWordBreakerUsed = null;
		}
		if (Adapter != null)
		{
			Adapter.Dispose();
		}
	}

	public bool IsRunSatisfactory()
	{
		return Adapter.IsRunSatisfactory();
	}
}
