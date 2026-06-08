using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class WordBreakerTokenAdapter : IWordSink, IWordSink2, IPhraseSink, IDisposable
{
	internal const uint AbortTokenization = 2147500036u;

	private const int BufferSize = 4096;

	private readonly char[] buffer = new char[4096];

	private IWordBreakerConsumer consumer;

	private TextReader textReader;

	private int windowStart;

	private int lastSourceEnd;

	private Exception outOfMemoryException;

	private volatile bool abort;

	public int TokensSuccessfullyConsumed { get; private set; }

	public int AltTokensSuccessfullyConsumed { get; private set; }

	public int TokensProduced { get; private set; }

	public int AltTokensProduced { get; private set; }

	public int IllegalTokenPositions { get; private set; }

	public int ExceptionsRaised { get; private set; }

	internal int LastRunsTokensSuccessfullyAdded => TokensSuccessfullyConsumed;

	internal int LastRunsAltTokenCount => AltTokensSuccessfullyConsumed;

	internal int LastRunsTextProcessed => windowStart + lastSourceEnd;

	internal bool GotAborted()
	{
		if (outOfMemoryException != null)
		{
			throw outOfMemoryException;
		}
		return abort;
	}

	internal void Reset(TextReader reader, ref TextSource source, IWordBreakerConsumer wbConsumer)
	{
		consumer = wbConsumer;
		textReader = reader;
		abort = false;
		windowStart = 0;
		lastSourceEnd = 0;
		TokensSuccessfullyConsumed = 0;
		AltTokensSuccessfullyConsumed = 0;
		TokensProduced = 0;
		AltTokensProduced = 0;
		IllegalTokenPositions = 0;
		ExceptionsRaised = 0;
		outOfMemoryException = null;
		source.FillTextBufferFunction = FillTextBuffer;
		FillTextBuffer(ref source);
	}

	public uint FillTextBuffer(ref TextSource textSource)
	{
		try
		{
			if (abort)
			{
				return 2147751693u;
			}
			int num = textSource.End - textSource.Cur;
			if (num != 0 && textSource.Cur > 0)
			{
				Array.Copy(buffer, textSource.Cur, buffer, 0, num);
			}
			windowStart += textSource.Cur;
			int num2 = textReader.Read(buffer, num, 4096 - num);
			textSource.Cur = 0;
			textSource.End = num2 + num;
			lastSourceEnd = textSource.End;
			textSource.Buffer = new string(buffer, 0, textSource.End);
			if (textSource.End > 0)
			{
				return 0u;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(6164740u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, ex2.StackTrace);
			outOfMemoryException = ex2;
			abort = true;
			return 2147500037u;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(6164741u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting Word failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
			abort = true;
			return 2147500037u;
		}
		return 2147751681u;
	}

	public void PutWord(int offset, IntPtr inputBuffer, int length, int position, int tokenType)
	{
		TokensProduced++;
		try
		{
			if (IllegalWordBreakerOutput(position, length))
			{
				IllegalTokenPositions++;
			}
			else if (!abort)
			{
				abort = !consumer.OnToken(CreateOutput(WordBreakerOutputType.Word, offset, position, length, inputBuffer, tokenType));
				TokensSuccessfullyConsumed++;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(5841376u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, ex2.StackTrace);
			outOfMemoryException = ex2;
			abort = true;
		}
		catch (Exception ex3)
		{
			ExceptionsRaised++;
			ULS.SendTraceTag(5841377u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting Word failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
		}
	}

	public void PutAltWord(int offset, IntPtr inputBuffer, int length, int position, int tokenType)
	{
		AltTokensProduced++;
		try
		{
			if (IllegalWordBreakerOutput(position, length))
			{
				IllegalTokenPositions++;
			}
			else if (!abort)
			{
				abort = !consumer.OnToken(CreateOutput(WordBreakerOutputType.AlternativeWord, offset, position, length, inputBuffer, tokenType));
				AltTokensSuccessfullyConsumed++;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(5841378u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, ex2.StackTrace);
			outOfMemoryException = ex2;
			abort = true;
		}
		catch (Exception ex3)
		{
			ExceptionsRaised++;
			ULS.SendTraceTag(5841379u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting altWord failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
		}
	}

	public void PutWord(int offset, IntPtr inputBuffer, int length, int position)
	{
		PutWord(offset, inputBuffer, length, position, -1);
	}

	public void PutAltWord(int offset, IntPtr inputBuffer, int length, int position)
	{
		PutAltWord(offset, inputBuffer, length, position, -1);
	}

	public void StartAltPhrase()
	{
	}

	public void EndAltPhrase()
	{
	}

	public void PutBreak(BreakTypes breakType)
	{
	}

	public void PutSmallPhrase(IntPtr nounBuffer, int nounLength, IntPtr modifierBuffer, int modifierLength, int attachmentType)
	{
	}

	public void PutPhrase(IntPtr phraseBuffer, int phraseLength)
	{
	}

	private bool IllegalWordBreakerOutput(int offset, int length)
	{
		if (offset <= lastSourceEnd && offset + length <= lastSourceEnd && offset >= 0)
		{
			return length <= 0;
		}
		return true;
	}

	private WordBreakerOutput CreateOutput(WordBreakerOutputType type, int bufferLength, int position, int length, IntPtr inputBuffer, int ullTypeMask)
	{
		WordBreakerOutput result = new WordBreakerOutput
		{
			WordBreakerOutputType = type,
			Start = windowStart + position,
			End = windowStart + position + length,
			TypeMask = ullTypeMask
		};
		if (ullTypeMask > 0)
		{
			result.OutputForm = Marshal.PtrToStringUni(inputBuffer, bufferLength);
		}
		else if (-1 == ullTypeMask)
		{
			string text = Marshal.PtrToStringUni(inputBuffer, bufferLength);
			string text2 = new string(buffer, position, length);
			if (text2 != text)
			{
				result.OutputForm = text;
			}
			result.TypeMask = 0;
		}
		return result;
	}

	public void Dispose()
	{
		consumer = null;
		textReader = null;
		abort = true;
	}

	public bool IsRunSatisfactory()
	{
		int num = TokensProduced + AltTokensProduced;
		if (num == 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(5841408u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "The Wordbreaker did not produce any tokens for the current run.");
			}
			return true;
		}
		float num2 = (TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed) / num;
		bool flag = (double)num2 > 0.95;
		if (!flag)
		{
			ULS.SendTraceTag(5841409u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Token adapter lost a significant number of tokens. Tokens Produced: {0}; Added {1}; IllegalPositions {2}; Exceptions {3}", new object[4]
			{
				TokensProduced + AltTokensProduced,
				TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed,
				IllegalTokenPositions,
				ExceptionsRaised
			});
		}
		return flag;
	}
}
