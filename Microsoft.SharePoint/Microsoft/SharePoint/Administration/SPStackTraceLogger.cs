using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BED RID: 3053
	internal class SPStackTraceLogger<ContextType>
	{
		// Token: 0x170026FB RID: 9979
		// (get) Token: 0x0600836D RID: 33645 RVA: 0x003AD1DD File Offset: 0x003AB3DD
		// (set) Token: 0x0600836E RID: 33646 RVA: 0x003AD1E5 File Offset: 0x003AB3E5
		public Action<StackTrace, string, string> WriteStack { get; private set; }

		// Token: 0x170026FC RID: 9980
		// (get) Token: 0x0600836F RID: 33647 RVA: 0x003AD1EE File Offset: 0x003AB3EE
		// (set) Token: 0x06008370 RID: 33648 RVA: 0x003AD1F6 File Offset: 0x003AB3F6
		public Action<string, ContextType> WriteLog { get; private set; }

		// Token: 0x06008371 RID: 33649 RVA: 0x003AD1FF File Offset: 0x003AB3FF
		public SPStackTraceLogger(Action<StackTrace, string, string> writeStack, Action<string, ContextType> writeLog, int numVariants)
		{
			this.WriteStack = writeStack;
			this.WriteLog = writeLog;
			this.addStackHash = new Func<StackTrace, string>(this.GenerateStackHash);
			this.stackHash = new ConcurrentDictionary<StackTrace, string>(Environment.ProcessorCount, numVariants, StackTraceComparer.Default);
		}

		// Token: 0x06008372 RID: 33650 RVA: 0x003AD23D File Offset: 0x003AB43D
		public SPStackTraceLogger(Action<StackTrace, string, string> writeStack, Action<string, ContextType> writeLog)
			: this(writeStack, writeLog, 32)
		{
		}

		// Token: 0x06008373 RID: 33651 RVA: 0x003AD24C File Offset: 0x003AB44C
		public void LogStack(StackTrace stack, ContextType context)
		{
			string orAdd = this.stackHash.GetOrAdd(stack, this.addStackHash);
			this.WriteLog(orAdd, context);
		}

		// Token: 0x06008374 RID: 33652 RVA: 0x003AD279 File Offset: 0x003AB479
		public void LogStack(int skipFrames, ContextType context)
		{
			this.LogStack(new StackTrace(1 + skipFrames, false), context);
		}

		// Token: 0x06008375 RID: 33653 RVA: 0x003AD28B File Offset: 0x003AB48B
		public void LogStack(ContextType context)
		{
			this.LogStack(1, context);
		}

		// Token: 0x06008376 RID: 33654 RVA: 0x003AD298 File Offset: 0x003AB498
		private string GenerateStackHash(StackTrace stack)
		{
			string text = stack.ToString();
			if (text.Length > 12288)
			{
				text = text.Substring(0, 12288);
			}
			byte[] bytes = Encoding.Unicode.GetBytes(text);
			SHA1 sha = SHA1.Create();
			byte[] array = sha.ComputeHash(bytes);
			string text2 = Convert.ToBase64String(array);
			this.WriteStack(stack, text, text2);
			return text2;
		}

		// Token: 0x040049DC RID: 18908
		private const int DefaultStackVariants = 32;

		// Token: 0x040049DD RID: 18909
		private const int MaxStackTraceLen = 12288;

		// Token: 0x040049DE RID: 18910
		private Func<StackTrace, string> addStackHash;

		// Token: 0x040049DF RID: 18911
		private ConcurrentDictionary<StackTrace, string> stackHash;
	}
}
