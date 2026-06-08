using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F9E RID: 8094
	internal class SPReaderWriterLock : ISPReaderWriterLock, IDisposable
	{
		// Token: 0x17006050 RID: 24656
		// (get) Token: 0x06013F5B RID: 81755 RVA: 0x007BA0D3 File Offset: 0x007B82D3
		// (set) Token: 0x06013F5C RID: 81756 RVA: 0x007BA0DB File Offset: 0x007B82DB
		internal int TimeOut { get; set; }

		// Token: 0x17006051 RID: 24657
		// (get) Token: 0x06013F5D RID: 81757 RVA: 0x007BA0E4 File Offset: 0x007B82E4
		// (set) Token: 0x06013F5E RID: 81758 RVA: 0x007BA0EC File Offset: 0x007B82EC
		internal int LogDuration { get; set; }

		// Token: 0x17006052 RID: 24658
		// (get) Token: 0x06013F5F RID: 81759 RVA: 0x007BA0F5 File Offset: 0x007B82F5
		// (set) Token: 0x06013F60 RID: 81760 RVA: 0x007BA0FD File Offset: 0x007B82FD
		internal bool SendUlsLog { get; set; }

		// Token: 0x17006053 RID: 24659
		// (get) Token: 0x06013F61 RID: 81761 RVA: 0x007BA106 File Offset: 0x007B8306
		// (set) Token: 0x06013F62 RID: 81762 RVA: 0x007BA10E File Offset: 0x007B830E
		internal ULSCat UlsCategory { get; set; }

		// Token: 0x06013F63 RID: 81763 RVA: 0x007BA117 File Offset: 0x007B8317
		internal SPReaderWriterLock(string lockName)
			: this(lockName, SPReaderWriterLock.DefaultUlsCategory, 300000, LockRecursionPolicy.NoRecursion, 5000)
		{
		}

		// Token: 0x06013F64 RID: 81764 RVA: 0x007BA130 File Offset: 0x007B8330
		internal SPReaderWriterLock(string lockName, LockRecursionPolicy recursionPolicy, int LogDuration)
			: this(lockName, SPReaderWriterLock.DefaultUlsCategory, 300000, recursionPolicy, LogDuration)
		{
		}

		// Token: 0x06013F65 RID: 81765 RVA: 0x007BA145 File Offset: 0x007B8345
		internal SPReaderWriterLock(string lockName, LockRecursionPolicy recursionPolicy, int timeout, int LogDuration)
			: this(lockName, SPReaderWriterLock.DefaultUlsCategory, timeout, recursionPolicy, LogDuration)
		{
		}

		// Token: 0x06013F66 RID: 81766 RVA: 0x007BA157 File Offset: 0x007B8357
		internal SPReaderWriterLock(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy)
			: this(lockName, ulsCategory, timeOut, recursionPolicy, 5000)
		{
		}

		// Token: 0x06013F67 RID: 81767 RVA: 0x007BA169 File Offset: 0x007B8369
		internal SPReaderWriterLock(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration)
			: this(lockName, ulsCategory, timeOut, recursionPolicy, logDuration, null)
		{
		}

		// Token: 0x06013F68 RID: 81768 RVA: 0x007BA17C File Offset: 0x007B837C
		internal SPReaderWriterLock(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration, Action ulsSendTraceTagAction)
		{
			this.m_LockName = lockName;
			this.UlsCategory = ulsCategory;
			this.SendUlsLog = true;
			this.LogDuration = logDuration;
			this.m_Lock = new ReaderWriterLockSlim(recursionPolicy);
			this.TimeOut = timeOut;
			this.UlsSendTraceTagAction = ulsSendTraceTagAction;
		}

		// Token: 0x06013F69 RID: 81769 RVA: 0x007BA1C8 File Offset: 0x007B83C8
		public static ISPReaderWriterLock Create(string lockName)
		{
			return new SPReaderWriterLock(lockName);
		}

		// Token: 0x06013F6A RID: 81770 RVA: 0x007BA1D0 File Offset: 0x007B83D0
		public static ISPReaderWriterLock Create(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy)
		{
			return new SPReaderWriterLock(lockName, ulsCategory, timeOut, recursionPolicy);
		}

		// Token: 0x06013F6B RID: 81771 RVA: 0x007BA1DB File Offset: 0x007B83DB
		public static ISPReaderWriterLock Create(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration)
		{
			return new SPReaderWriterLock(lockName, ulsCategory, timeOut, recursionPolicy, logDuration);
		}

		// Token: 0x06013F6C RID: 81772 RVA: 0x007BA1E8 File Offset: 0x007B83E8
		public static ISPReaderWriterLock Create(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration, Action ulsSendTraceTagAction)
		{
			return new SPReaderWriterLock(lockName, ulsCategory, timeOut, recursionPolicy, logDuration, ulsSendTraceTagAction);
		}

		// Token: 0x06013F6D RID: 81773 RVA: 0x007BA1F7 File Offset: 0x007B83F7
		public IDisposable AcquireReaderLock()
		{
			return this.AcquireLock(true, false);
		}

		// Token: 0x06013F6E RID: 81774 RVA: 0x007BA201 File Offset: 0x007B8401
		public IDisposable AcquireUpgradableReaderLock()
		{
			return this.AcquireLock(true, true);
		}

		// Token: 0x06013F6F RID: 81775 RVA: 0x007BA20B File Offset: 0x007B840B
		public IDisposable AcquireWriterLock()
		{
			return this.AcquireLock(false, false);
		}

		// Token: 0x06013F70 RID: 81776 RVA: 0x007BA215 File Offset: 0x007B8415
		public IDisposable TryAcquireWriterLock()
		{
			return this.AcquireLock(false, false, false);
		}

		// Token: 0x06013F71 RID: 81777 RVA: 0x007BA220 File Offset: 0x007B8420
		public void Dispose()
		{
			if (this.m_Lock != null)
			{
				this.m_Lock.Dispose();
				this.m_Lock = null;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x17006054 RID: 24660
		// (get) Token: 0x06013F72 RID: 81778 RVA: 0x007BA242 File Offset: 0x007B8442
		public bool IsReaderLockHeld
		{
			get
			{
				return this.m_Lock.IsReadLockHeld;
			}
		}

		// Token: 0x17006055 RID: 24661
		// (get) Token: 0x06013F73 RID: 81779 RVA: 0x007BA24F File Offset: 0x007B844F
		public bool IsWriterLockHeld
		{
			get
			{
				return this.m_Lock.IsWriteLockHeld;
			}
		}

		// Token: 0x17006056 RID: 24662
		// (get) Token: 0x06013F74 RID: 81780 RVA: 0x007BA25C File Offset: 0x007B845C
		internal string Name
		{
			get
			{
				return this.m_LockName;
			}
		}

		// Token: 0x06013F75 RID: 81781 RVA: 0x007BA264 File Offset: 0x007B8464
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		internal IDisposable AcquireLock(bool readerLock, bool upgradable)
		{
			return this.AcquireLock(readerLock, upgradable, true);
		}

		// Token: 0x06013F76 RID: 81782 RVA: 0x007BA270 File Offset: 0x007B8470
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		internal IDisposable AcquireLock(bool readerLock, bool upgradable, bool throwException)
		{
			int num = Environment.TickCount & int.MaxValue;
			bool flag = false;
			SPReaderWriterLock.SPReaderWriterLockScope spreaderWriterLockScope = null;
			try
			{
				if (readerLock)
				{
					if (upgradable)
					{
						flag = this.m_Lock.TryEnterUpgradeableReadLock(this.TimeOut);
					}
					else
					{
						flag = this.m_Lock.TryEnterReadLock(this.TimeOut);
					}
				}
				else
				{
					flag = this.m_Lock.TryEnterWriteLock(this.TimeOut);
				}
				if (!flag && throwException)
				{
					throw new SPException(SPResource.GetString("LockTimeout", new object[0]));
				}
			}
			catch (ThreadAbortException)
			{
				if (throwException)
				{
					throw;
				}
			}
			catch (Exception ex)
			{
				if (this.SendUlsLog)
				{
					ULS.SendTraceTag(1872673U, this.UlsCategory, ULSTraceLevel.Monitorable, "Possible deadlock detected while acquiring a {0} SPReaderWriterLock named {1}: {2}", new object[]
					{
						readerLock ? "reader" : "writer",
						this.m_LockName,
						ex.Message
					});
					ULS.SendExceptionTag(1872674U, this.UlsCategory, ex, "Acquiring an SPReaderWriterLock", new object[0]);
				}
				if (throwException)
				{
					throw;
				}
			}
			finally
			{
				if (flag)
				{
					spreaderWriterLockScope = new SPReaderWriterLock.SPReaderWriterLockScope(this, readerLock, upgradable);
				}
				if (this.LogDuration >= 0)
				{
					int num2 = (Environment.TickCount & int.MaxValue) - num;
					if (num2 > 0 && !string.Equals(this.Name, "SPInitializeOnceLock"))
					{
						SPLockWaitCounter.IncrementValue((double)num2, this.Name);
					}
					if (num2 > this.LogDuration)
					{
						if (this.UlsSendTraceTagAction != null)
						{
							this.UlsSendTraceTagAction();
						}
						else if (this.Name == "CoauthTransitionTableLock" || this.Name == "CoauthTransitionTableUpdateFromCacheLock" || this.Name == "FileLockThrottler")
						{
							ULS.SendTraceTag(6379419U, this.UlsCategory, ULSTraceLevel.Unexpected, "SPReaderWriterLock named [{0}] waited {1} milliseconds to acquire lock. Call stack: {2}", new object[]
							{
								this.Name,
								num2,
								(ULS.ShouldTrace(this.UlsCategory, ULSTraceLevel.Verbose) || num2 > 250) ? new StackTrace(true).ToString() : "(enable Verbose for stack trace)"
							});
						}
						else
						{
							ULS.SendTraceTag(1872675U, this.UlsCategory, ULSTraceLevel.Unexpected, "SPReaderWriterLock named [{0}] waited {1} milliseconds to acquire lock. Call stack: {2}", new object[]
							{
								this.Name,
								num2,
								(ULS.ShouldTrace(this.UlsCategory, ULSTraceLevel.Verbose) || num2 > 250) ? new StackTrace(true).ToString() : "(enable Verbose for stack trace)"
							});
						}
					}
				}
			}
			return spreaderWriterLockScope;
		}

		// Token: 0x0400D150 RID: 53584
		private const int DefaultTimeOut = 300000;

		// Token: 0x0400D151 RID: 53585
		private const int DefaultLoggingThreshold = 5000;

		// Token: 0x0400D152 RID: 53586
		private const int ForceCallStackLogging = 250;

		// Token: 0x0400D153 RID: 53587
		internal static readonly ULSCat DefaultUlsCategory = ULSCat.msoulscat_WSS_General;

		// Token: 0x0400D154 RID: 53588
		private ReaderWriterLockSlim m_Lock;

		// Token: 0x0400D155 RID: 53589
		private string m_LockName;

		// Token: 0x0400D156 RID: 53590
		private Action UlsSendTraceTagAction;

		// Token: 0x02001F9F RID: 8095
		private class SPReaderWriterLockScope : IDisposable
		{
			// Token: 0x06013F78 RID: 81784 RVA: 0x007BA538 File Offset: 0x007B8738
			public SPReaderWriterLockScope(SPReaderWriterLock myLock, bool isReaderLock, bool isUpgradable)
			{
				this.m_IsReaderLock = isReaderLock;
				this.m_IsUpgradable = isUpgradable;
				this.m_Lock = myLock;
				this.m_TickStart = Environment.TickCount & int.MaxValue;
			}

			// Token: 0x06013F79 RID: 81785 RVA: 0x007BA568 File Offset: 0x007B8768
			public void Dispose()
			{
				if (!this.m_Disposed)
				{
					if (this.m_IsReaderLock)
					{
						if (this.m_IsUpgradable)
						{
							this.m_Lock.m_Lock.ExitUpgradeableReadLock();
						}
						else
						{
							this.m_Lock.m_Lock.ExitReadLock();
						}
					}
					else
					{
						this.m_Lock.m_Lock.ExitWriteLock();
					}
					if (this.m_Lock.LogDuration >= 0)
					{
						int num = (Environment.TickCount & int.MaxValue) - this.m_TickStart;
						if (num > this.m_Lock.LogDuration)
						{
							ULS.SendTraceTag(1872706U, this.m_Lock.UlsCategory, ULSTraceLevel.Unexpected, "SPReaderWriterLock named [{0}] held for {1} milliseconds. Call stack: {2}", new object[]
							{
								this.m_Lock.Name,
								num,
								(ULS.ShouldTrace(this.m_Lock.UlsCategory, ULSTraceLevel.Verbose) || num > 250) ? new StackTrace(true).ToString() : "(enable Verbose for stack trace)"
							});
						}
					}
					this.m_Disposed = true;
					GC.SuppressFinalize(this);
				}
			}

			// Token: 0x0400D15B RID: 53595
			private SPReaderWriterLock m_Lock;

			// Token: 0x0400D15C RID: 53596
			private bool m_IsReaderLock;

			// Token: 0x0400D15D RID: 53597
			private bool m_IsUpgradable;

			// Token: 0x0400D15E RID: 53598
			private bool m_Disposed;

			// Token: 0x0400D15F RID: 53599
			private int m_TickStart;
		}
	}
}
