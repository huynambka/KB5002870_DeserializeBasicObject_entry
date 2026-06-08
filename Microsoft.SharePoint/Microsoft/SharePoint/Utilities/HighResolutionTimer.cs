using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F35 RID: 7989
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class HighResolutionTimer
	{
		// Token: 0x17005F7E RID: 24446
		// (get) Token: 0x06013CA1 RID: 81057 RVA: 0x007ADB74 File Offset: 0x007ABD74
		public ulong ElapsedTicks
		{
			get
			{
				ulong currentValue = HighResolutionTimer.CurrentValue;
				ulong num = 0UL;
				if (this.startingValue != 0UL)
				{
					if (currentValue < this.startingValue)
					{
						num = ulong.MaxValue - this.startingValue + currentValue;
					}
					else
					{
						num = currentValue - this.startingValue;
					}
				}
				return this.ticksWhilePreviouslyRunning + num;
			}
		}

		// Token: 0x17005F7F RID: 24447
		// (get) Token: 0x06013CA2 RID: 81058 RVA: 0x007ADBBC File Offset: 0x007ABDBC
		public double ElapsedSeconds
		{
			get
			{
				return this.ElapsedTicks / HighResolutionTimer.frequency;
			}
		}

		// Token: 0x17005F80 RID: 24448
		// (get) Token: 0x06013CA3 RID: 81059 RVA: 0x007ADBCE File Offset: 0x007ABDCE
		public double ElapsedNanoseconds
		{
			get
			{
				return this.ElapsedTicks / HighResolutionTimer.frequencyInNanoseconds;
			}
		}

		// Token: 0x06013CA4 RID: 81060 RVA: 0x007ADBE0 File Offset: 0x007ABDE0
		static HighResolutionTimer()
		{
			if (HighResolutionTimer.NativeMethods.QueryPerformanceFrequency(ref HighResolutionTimer.frequency) == 0)
			{
				HighResolutionTimer.frequency = 1000UL;
				HighResolutionTimer.CounterIsSupported = false;
			}
			else
			{
				HighResolutionTimer.CounterIsSupported = true;
			}
			HighResolutionTimer.frequencyInNanoseconds = HighResolutionTimer.frequency / 1000000000.0;
		}

		// Token: 0x06013CA5 RID: 81061 RVA: 0x007ADC3F File Offset: 0x007ABE3F
		public HighResolutionTimer()
			: this(false)
		{
		}

		// Token: 0x06013CA6 RID: 81062 RVA: 0x007ADC48 File Offset: 0x007ABE48
		public HighResolutionTimer(bool autoStart)
		{
			if (autoStart)
			{
				this.Start();
			}
		}

		// Token: 0x06013CA7 RID: 81063 RVA: 0x007ADC59 File Offset: 0x007ABE59
		public void Start()
		{
			this.startingValue = HighResolutionTimer.CurrentValue;
		}

		// Token: 0x06013CA8 RID: 81064 RVA: 0x007ADC66 File Offset: 0x007ABE66
		public void Pause()
		{
			this.ticksWhilePreviouslyRunning += this.startingValue;
			this.startingValue = 0UL;
		}

		// Token: 0x06013CA9 RID: 81065 RVA: 0x007ADC83 File Offset: 0x007ABE83
		public void Reset()
		{
			this.ticksWhilePreviouslyRunning = 0UL;
			this.startingValue = 0UL;
		}

		// Token: 0x17005F81 RID: 24449
		// (get) Token: 0x06013CAA RID: 81066 RVA: 0x007ADC95 File Offset: 0x007ABE95
		public static ulong Frequency
		{
			get
			{
				return HighResolutionTimer.frequency;
			}
		}

		// Token: 0x17005F82 RID: 24450
		// (get) Token: 0x06013CAB RID: 81067 RVA: 0x007ADC9C File Offset: 0x007ABE9C
		public static ulong CurrentValue
		{
			get
			{
				if (HighResolutionTimer.CounterIsSupported)
				{
					ulong num = 0UL;
					try
					{
						HighResolutionTimer.NativeMethods.QueryPerformanceCounter(ref num);
					}
					catch (Exception)
					{
					}
					return num;
				}
				return (ulong)((long)Environment.TickCount);
			}
		}

		// Token: 0x17005F83 RID: 24451
		// (get) Token: 0x06013CAC RID: 81068 RVA: 0x007ADCD8 File Offset: 0x007ABED8
		public static double CurrentSeconds
		{
			get
			{
				ulong currentValue = HighResolutionTimer.CurrentValue;
				return currentValue / HighResolutionTimer.frequency;
			}
		}

		// Token: 0x17005F84 RID: 24452
		// (get) Token: 0x06013CAD RID: 81069 RVA: 0x007ADCF8 File Offset: 0x007ABEF8
		public static double CurrentNanoseconds
		{
			get
			{
				ulong currentValue = HighResolutionTimer.CurrentValue;
				return currentValue / HighResolutionTimer.frequencyInNanoseconds;
			}
		}

		// Token: 0x0400CF3F RID: 53055
		private static bool CounterIsSupported;

		// Token: 0x0400CF40 RID: 53056
		private ulong ticksWhilePreviouslyRunning;

		// Token: 0x0400CF41 RID: 53057
		private ulong startingValue;

		// Token: 0x0400CF42 RID: 53058
		private static ulong frequency = 0UL;

		// Token: 0x0400CF43 RID: 53059
		private static double frequencyInNanoseconds = 0.0;

		// Token: 0x02001F36 RID: 7990
		[SuppressUnmanagedCodeSecurity]
		private class NativeMethods
		{
			// Token: 0x06013CAE RID: 81070
			[DllImport("kernel32.dll")]
			public static extern int QueryPerformanceCounter(ref ulong count);

			// Token: 0x06013CAF RID: 81071
			[DllImport("kernel32.dll")]
			public static extern int QueryPerformanceFrequency(ref ulong frequency);
		}
	}
}
