using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.SecureStoreService.Server;

internal class StackTraceLogger<ContextType>
{
	private const int DefaultStackVariants = 32;

	private const int MaxStackTraceLen = 12288;

	private Func<StackTrace, string> addStackHash;

	private ConcurrentDictionary<StackTrace, string> stackHash;

	public Action<StackTrace, string, string> WriteStack { get; private set; }

	public Action<string, ContextType> WriteLog { get; private set; }

	public StackTraceLogger(Action<StackTrace, string, string> writeStack, Action<string, ContextType> writeLog, int numVariants)
	{
		WriteStack = writeStack;
		WriteLog = writeLog;
		addStackHash = GenerateStackHash;
		stackHash = new ConcurrentDictionary<StackTrace, string>(Environment.ProcessorCount, numVariants, StackTraceComparer.Default);
	}

	public StackTraceLogger(Action<StackTrace, string, string> writeStack, Action<string, ContextType> writeLog)
		: this(writeStack, writeLog, 32)
	{
	}

	public void LogStack(StackTrace stack, ContextType context)
	{
		string orAdd = stackHash.GetOrAdd(stack, addStackHash);
		WriteLog(orAdd, context);
	}

	public void LogStack(int skipFrames, ContextType context)
	{
		LogStack(new StackTrace(1 + skipFrames, fNeedFileInfo: false), context);
	}

	public void LogStack(ContextType context)
	{
		LogStack(1, context);
	}

	private string GenerateStackHash(StackTrace stack)
	{
		string text = stack.ToString();
		if (text.Length > 12288)
		{
			text = text.Substring(0, 12288);
		}
		byte[] bytes = Encoding.Unicode.GetBytes(text);
		SHA1 sHA = SHA1.Create();
		byte[] inArray = sHA.ComputeHash(bytes);
		string text2 = Convert.ToBase64String(inArray);
		WriteStack(stack, text, text2);
		return text2;
	}
}
