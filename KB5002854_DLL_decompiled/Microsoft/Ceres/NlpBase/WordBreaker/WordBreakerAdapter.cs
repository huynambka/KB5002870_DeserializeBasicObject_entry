using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class WordBreakerAdapter : IWordSink, IWordSink2, IPhraseSink
{
	private const int MaxOverlappingWindowSize = 2000;

	internal const uint AbortTokenization = 2147500036u;

	private readonly BlockingQueue<List<WordBreakerOutput>> OutputQueue;

	private List<WordBreakerOutput> wordBreakerOutput;

	private readonly TextReader Reader;

	private readonly int Buffersize;

	private readonly char[] buffer;

	private int windowStart;

	private int lastSourceEnd;

	private string textSourceBuffer;

	private readonly StringBuilder workBuffer;

	private Exception outOfMemoryException;

	public int TokensSuccessfullyConsumed { get; private set; }

	public int AltTokensSuccessfullyConsumed { get; private set; }

	public int TokensProduced { get; private set; }

	public int AltTokensProduced { get; private set; }

	public int IllegalTokenPositions { get; private set; }

	public int ExceptionsRaised { get; private set; }

	internal WordBreakerAdapter(TextReader reader, ref TextSource source, BlockingQueue<List<WordBreakerOutput>> outputQueue)
		: this(reader, ref source, outputQueue, 1000)
	{
	}

	internal WordBreakerAdapter(TextReader reader, ref TextSource source, BlockingQueue<List<WordBreakerOutput>> outputQueue, int buffersize)
	{
		Reader = reader;
		Buffersize = buffersize;
		OutputQueue = outputQueue;
		source.FillTextBufferFunction = FillTextBuffer;
		wordBreakerOutput = new List<WordBreakerOutput>();
		buffer = new char[Buffersize];
		workBuffer = new StringBuilder();
		TokensSuccessfullyConsumed = 0;
		AltTokensSuccessfullyConsumed = 0;
		TokensProduced = 0;
		AltTokensProduced = 0;
		IllegalTokenPositions = 0;
		ExceptionsRaised = 0;
		outOfMemoryException = null;
		FillTextBuffer(ref source);
	}

	public uint FillTextBuffer(ref TextSource textSource)
	{
		Flush();
		int num = textSource.End - textSource.Cur;
		if (num > 2000)
		{
			return 0u;
		}
		workBuffer.Length = 0;
		if (num != 0)
		{
			workBuffer.Append(textSource.Buffer.Substring(textSource.Cur, num));
		}
		windowStart += textSource.Cur;
		int num2 = Reader.Read(buffer, 0, Buffersize - num);
		textSource.Cur = 0;
		textSource.End = num2 + num;
		lastSourceEnd = textSource.End;
		workBuffer.Append(buffer, 0, num2);
		workBuffer.Replace('\0', ' ');
		textSource.Buffer = workBuffer.ToString();
		textSourceBuffer = textSource.Buffer;
		if (num2 > 0)
		{
			return 0u;
		}
		return 2147751808u;
	}

	public void PutWord(int offset, IntPtr inputBuffer, int length, int position, int tokenType)
	{
		TokensProduced++;
		try
		{
			if (IllegalWordBreakerOutput(position, length))
			{
				IllegalTokenPositions++;
				return;
			}
			wordBreakerOutput.Add(CreateOutput(WordBreakerOutputType.Word, offset, position, length, inputBuffer, tokenType));
			TokensSuccessfullyConsumed++;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(5841366u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "The Wordbreaker run out of memory inside the TokenAdapter while adding a new Token. Tokens produced: {0}. Tokens consumed: {1}. Trace: {2}", new object[3]
			{
				TokensProduced + AltTokensProduced,
				TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed,
				ex2.StackTrace
			});
			outOfMemoryException = ex2;
		}
		catch (Exception ex3)
		{
			ExceptionsRaised++;
			ULS.SendTraceTag(5841367u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting Word failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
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
				return;
			}
			wordBreakerOutput.Add(CreateOutput(WordBreakerOutputType.AlternativeWord, offset, position, length, inputBuffer, tokenType));
			AltTokensSuccessfullyConsumed++;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(5841368u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "The Wordbreaker run out of memory inside the TokenAdapter while adding a new altToken. Tokens produced: {0}. Tokens consumed: {1}. Trace: {2}", new object[3]
			{
				TokensProduced + AltTokensProduced,
				TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed,
				ex2.StackTrace
			});
			outOfMemoryException = ex2;
		}
		catch (Exception ex3)
		{
			ExceptionsRaised++;
			ULS.SendTraceTag(5841369u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting altWord failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
		}
	}

	public void PutWord(int offset, IntPtr inputBuffer, int length, int position)
	{
		TokensProduced++;
		try
		{
			if (IllegalWordBreakerOutput(position, length))
			{
				IllegalTokenPositions++;
				return;
			}
			wordBreakerOutput.Add(CreateOutput(WordBreakerOutputType.Word, offset, position, length, inputBuffer, 0));
			TokensSuccessfullyConsumed++;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(5841370u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "The Wordbreaker run out of memory inside the TokenAdapter while adding a new Token. Tokens produced: {0}. Tokens consumed: {1}. Trace: {2}", new object[3]
			{
				TokensProduced + AltTokensProduced,
				TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed,
				ex2.StackTrace
			});
			outOfMemoryException = ex2;
		}
		catch (Exception ex3)
		{
			ExceptionsRaised++;
			ULS.SendTraceTag(5841371u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting Word failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
		}
	}

	public void PutAltWord(int offset, IntPtr inputBuffer, int length, int position)
	{
		AltTokensProduced++;
		try
		{
			if (IllegalWordBreakerOutput(position, length))
			{
				IllegalTokenPositions++;
				return;
			}
			wordBreakerOutput.Add(CreateOutput(WordBreakerOutputType.AlternativeWord, offset, position, length, inputBuffer, 0));
			AltTokensSuccessfullyConsumed++;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(5841372u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "The Wordbreaker run out of memory inside the TokenAdapter while adding a new altToken. Tokens produced: {0}. Tokens consumed: {1}. Trace: {2}", new object[3]
			{
				TokensProduced + AltTokensProduced,
				TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed,
				ex2.StackTrace
			});
			outOfMemoryException = ex2;
		}
		catch (Exception ex3)
		{
			ExceptionsRaised++;
			ULS.SendTraceTag(5841373u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, "Putting altWord failed:: {0} trace: {1}", new object[2] { ex3.Message, ex3.StackTrace });
		}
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
		if (offset <= lastSourceEnd && length <= lastSourceEnd && offset + length <= lastSourceEnd && offset >= 0)
		{
			return length <= 0;
		}
		return true;
	}

	private WordBreakerOutput CreateOutput(WordBreakerOutputType type, int bufferLength, int position, int length, IntPtr inputBuffer, int ullTypeMask)
	{
		return new WordBreakerOutput
		{
			WordBreakerOutputType = type,
			Start = windowStart + position,
			End = windowStart + position + length,
			OutputForm = Marshal.PtrToStringUni(inputBuffer, bufferLength),
			TypeMask = ullTypeMask
		};
	}

	internal void Flush()
	{
		if (wordBreakerOutput.Count > 0)
		{
			OutputQueue.Enqueue(wordBreakerOutput);
			wordBreakerOutput = new List<WordBreakerOutput>();
		}
	}

	public bool IsRunSatisfactory()
	{
		int num = TokensProduced + AltTokensProduced;
		if (num == 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(5841374u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "The Wordbreaker did not produce any tokens for the current run.");
			}
			return true;
		}
		float num2 = (TokensSuccessfullyConsumed + AltTokensSuccessfullyConsumed) / num;
		bool flag = (double)num2 > 0.95;
		if (!flag)
		{
			ULS.SendTraceTag(5841375u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Token adapter lost a significant number of tokens. Tokens Produced: {0}; Added {1}; IllegalPositions {2}; Exceptions {3}", new object[4]
			{
				TokensProduced + AltTokensProduced,
				TokensSuccessfullyConsumed + TokensSuccessfullyConsumed,
				IllegalTokenPositions,
				ExceptionsRaised
			});
		}
		return flag;
	}

	public void ReThrowOutOfMemoryException()
	{
		if (outOfMemoryException != null)
		{
			throw outOfMemoryException;
		}
	}
}
