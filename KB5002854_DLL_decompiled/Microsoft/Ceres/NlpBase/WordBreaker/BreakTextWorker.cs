using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal sealed class BreakTextWorker
{
	private readonly WordBreaker wordBreaker;

	private readonly TextReader reader;

	private readonly BlockingQueue<List<WordBreakerOutput>> Outputs;

	private readonly int bufferSize;

	private volatile bool success;

	private string failureMessage;

	private bool run;

	private volatile bool done;

	private readonly object mutex = new object();

	internal string FailureMessage => failureMessage;

	internal bool Success
	{
		get
		{
			lock (mutex)
			{
				while (!done)
				{
					WorkerMonitor.Wait(mutex, 1000);
				}
			}
			return success;
		}
	}

	public BreakTextWorker(WordBreaker wordBreaker, TextReader reader, BlockingQueue<List<WordBreakerOutput>> outputs)
		: this(wordBreaker, reader, outputs, 1000)
	{
	}

	internal BreakTextWorker(WordBreaker wordBreaker, TextReader reader, BlockingQueue<List<WordBreakerOutput>> outputs, int bufferSize)
	{
		this.wordBreaker = wordBreaker;
		this.reader = reader;
		this.bufferSize = bufferSize;
		Outputs = outputs;
	}

	internal void Run()
	{
		if (run)
		{
			throw new InvalidOperationException("This method can only be called once.");
		}
		run = true;
		TextSource source = default(TextSource);
		WordBreakerAdapter wordBreakerAdapter = new WordBreakerAdapter(reader, ref source, Outputs, bufferSize);
		try
		{
			wordBreaker.BreakText(ref source, wordBreakerAdapter);
			success = true;
		}
		catch (Exception ex)
		{
			failureMessage = ex.ToString();
		}
		try
		{
			wordBreakerAdapter.Flush();
			Outputs.Close();
		}
		finally
		{
			lock (mutex)
			{
				done = true;
				WorkerMonitor.PulseAll(mutex);
			}
		}
	}
}
