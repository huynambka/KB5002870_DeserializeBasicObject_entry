using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF2 RID: 7666
	internal class SPResourceTally
	{
		// Token: 0x06012EDF RID: 77535 RVA: 0x00748154 File Offset: 0x00746354
		internal SPResourceTally(SPResourceTallySettings settings, int slots)
		{
			this.m_settings = settings;
			this.m_spinlock = new SpinLock(false);
			this.m_value = 0;
			this.m_nonLocalValue = 0;
			this.m_sumOldValues = 0;
			this.m_oldValues = new int[slots];
			this.m_timerValueAtLastRoll = this.Timer.Value;
			if (this.m_settings.DistributedCache != null)
			{
				this.m_timerValueAtLastRoll -= 1L;
			}
		}

		// Token: 0x06012EE0 RID: 77536 RVA: 0x007481CC File Offset: 0x007463CC
		internal int Charge(int delta)
		{
			int num = Interlocked.Add(ref this.m_value, delta);
			if (delta > 0)
			{
				int num2 = num - delta;
				ULS.SendTraceTag(1394694U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) value is {3} + {4} = {5}, non-local value is {6}", new object[]
				{
					this.ResourceTallyType.ToString(),
					this.ResourceKind.ToString(),
					this.GetHashCode(),
					delta,
					num2,
					num,
					this.NonLocalValue
				});
				this.LogThresholdViolations(num, num2);
			}
			return num;
		}

		// Token: 0x06012EE1 RID: 77537 RVA: 0x00748278 File Offset: 0x00746478
		private void LogThresholdViolations(int newValue, int oldValue)
		{
			if (this.CustomThrottlingLimits != null)
			{
				foreach (string text in this.CustomThrottlingLimits.Keys)
				{
					SPResourceThrottlingThresholds spresourceThrottlingThresholds = this.CustomThrottlingLimits[text];
					int warningThreshold = spresourceThrottlingThresholds.WarningThreshold;
					int throttlingThreshold = spresourceThrottlingThresholds.ThrottlingThreshold;
					this.LogOnExceedingValue(newValue, oldValue, warningThreshold, throttlingThreshold, text);
				}
			}
			this.LogOnExceedingValue(newValue, oldValue, this.LogLimit, this.Limit, null);
		}

		// Token: 0x06012EE2 RID: 77538 RVA: 0x00748310 File Offset: 0x00746510
		private void LogOnExceedingValue(int newValue, int oldValue, int warningLevel, int throttlingLevel, string customThrottleCategory = null)
		{
			int nonLocalValue = this.NonLocalValue;
			if (newValue + nonLocalValue >= warningLevel && warningLevel > oldValue + nonLocalValue)
			{
				SPResourceTallyLog spresourceTallyLog = new SPResourceTallyLog(this.ResourceTallyType.ToString(), this.ResourceTallyType.GetCurrentIdentity(), this.ResourceKind.ToString(), warningLevel, throttlingLevel, newValue, nonLocalValue, newValue + nonLocalValue, "Exceed Log Limit");
				spresourceTallyLog.WriteLog();
				string text = ((customThrottleCategory == null) ? string.Empty : string.Format(" for custom throttling category {0}", customThrottleCategory));
				ULS.SendTraceTag(1394695U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) value of ({3} + {4}) exceeded {5}{6}", new object[]
				{
					this.ResourceTallyType.ToString(),
					this.ResourceKind.ToString(),
					this.GetHashCode(),
					newValue,
					nonLocalValue,
					warningLevel,
					text
				});
			}
		}

		// Token: 0x06012EE3 RID: 77539 RVA: 0x00748404 File Offset: 0x00746604
		internal void Check(int value, string customThrottleCategory = null)
		{
			this.Roll();
			int num;
			int num2;
			this.GetThresholds(customThrottleCategory, out num, out num2);
			int num3 = num - (this.Value + this.NonLocalValue);
			if (value > num3)
			{
				SPResourceTallyLog spresourceTallyLog = new SPResourceTallyLog(this.ResourceTallyType.ToString(), this.ResourceTallyType.GetCurrentIdentity(), this.ResourceKind.ToString(), num2, num, this.Value, this.NonLocalValue, value + (this.Value + this.NonLocalValue), "Request Throttled");
				spresourceTallyLog.WriteLog();
				ULS.SendTraceTag(1394696U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) value {3} + ({4} + {5}) > {6}", new object[]
				{
					this.ResourceTallyType.ToString(),
					this.ResourceKind.ToString(),
					this.GetHashCode(),
					value,
					this.Value,
					this.NonLocalValue,
					num
				});
				throw new SPResourceBudgetExceededException(this.ResourceTallyType, this.ResourceKind, num, this.Value + this.NonLocalValue, this.m_settings.DistributedCache != null);
			}
		}

		// Token: 0x06012EE4 RID: 77540 RVA: 0x0074854C File Offset: 0x0074674C
		internal SPResourceTallySnapshot CheckButDoNotThrow(int value, string customThrottleCategory = null)
		{
			this.Roll();
			int num;
			int num2;
			this.GetThresholds(customThrottleCategory, out num, out num2);
			int num3 = num - (this.Value + this.NonLocalValue);
			if (value > num3)
			{
				SPResourceTallyLog spresourceTallyLog = new SPResourceTallyLog(this.ResourceTallyType.ToString(), this.ResourceTallyType.GetCurrentIdentity(), this.ResourceKind.ToString(), num2, num, this.Value, this.NonLocalValue, value + (this.Value + this.NonLocalValue), "Request Throttled");
				spresourceTallyLog.WriteLog();
				ULS.SendTraceTag(34939616U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) value {3} + ({4} + {5}) > {6}", new object[]
				{
					this.ResourceTallyType.ToString(),
					this.ResourceKind.ToString(),
					this.GetHashCode(),
					value,
					this.Value,
					this.NonLocalValue,
					num
				});
				return new SPResourceTallySnapshot(this.ResourceTallyType, this.ResourceKind, num, this.Value + this.NonLocalValue, this.m_settings.DistributedCache != null);
			}
			return null;
		}

		// Token: 0x06012EE5 RID: 77541 RVA: 0x00748698 File Offset: 0x00746898
		private void GetThresholds(string customThrottleCategory, out int throttleThreshold, out int loggingThreshold)
		{
			throttleThreshold = this.Limit;
			loggingThreshold = this.LogLimit;
			if (this.CustomThrottlingLimits != null && customThrottleCategory != null && this.CustomThrottlingLimits.ContainsKey(customThrottleCategory))
			{
				throttleThreshold = this.CustomThrottlingLimits[customThrottleCategory].WarningThreshold;
				loggingThreshold = this.CustomThrottlingLimits[customThrottleCategory].ThrottlingThreshold;
			}
		}

		// Token: 0x17005B4A RID: 23370
		// (get) Token: 0x06012EE6 RID: 77542 RVA: 0x007486F4 File Offset: 0x007468F4
		internal int Value
		{
			get
			{
				return this.Charge(0);
			}
		}

		// Token: 0x17005B4B RID: 23371
		// (get) Token: 0x06012EE7 RID: 77543 RVA: 0x007486FD File Offset: 0x007468FD
		private int NonLocalValue
		{
			get
			{
				return this.m_nonLocalValue;
			}
		}

		// Token: 0x06012EE8 RID: 77544 RVA: 0x00748708 File Offset: 0x00746908
		internal float AverageValue(long ticks)
		{
			return (float)this.Value * (float)ticks / (float)this.Timer.TicksSinceValue(this.m_timerValueAtLastRoll - (long)this.m_oldValues.Length);
		}

		// Token: 0x17005B4C RID: 23372
		// (get) Token: 0x06012EE9 RID: 77545 RVA: 0x0074873F File Offset: 0x0074693F
		internal int Remaining
		{
			get
			{
				return this.Limit - (this.Value + this.NonLocalValue);
			}
		}

		// Token: 0x17005B4D RID: 23373
		// (get) Token: 0x06012EEA RID: 77546 RVA: 0x00748755 File Offset: 0x00746955
		internal SPLongTickTimer Timer
		{
			get
			{
				return this.m_settings.Timer;
			}
		}

		// Token: 0x17005B4E RID: 23374
		// (get) Token: 0x06012EEB RID: 77547 RVA: 0x00748762 File Offset: 0x00746962
		internal SPResourceKind ResourceKind
		{
			get
			{
				return this.m_settings.ResourceKind;
			}
		}

		// Token: 0x17005B4F RID: 23375
		// (get) Token: 0x06012EEC RID: 77548 RVA: 0x0074876F File Offset: 0x0074696F
		internal int LogLimit
		{
			get
			{
				return this.m_settings.LogLimit;
			}
		}

		// Token: 0x17005B50 RID: 23376
		// (get) Token: 0x06012EED RID: 77549 RVA: 0x0074877C File Offset: 0x0074697C
		internal int Limit
		{
			get
			{
				return this.m_settings.Limit;
			}
		}

		// Token: 0x17005B51 RID: 23377
		// (get) Token: 0x06012EEE RID: 77550 RVA: 0x00748789 File Offset: 0x00746989
		internal SPResourceTallyType ResourceTallyType
		{
			get
			{
				return this.m_settings.ResourceTallyType;
			}
		}

		// Token: 0x17005B52 RID: 23378
		// (get) Token: 0x06012EEF RID: 77551 RVA: 0x00748796 File Offset: 0x00746996
		internal Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits
		{
			get
			{
				return this.m_settings.CustomThrottlingLimits;
			}
		}

		// Token: 0x06012EF0 RID: 77552 RVA: 0x007487A4 File Offset: 0x007469A4
		internal void Roll()
		{
			if (this.Timer.Value > this.m_timerValueAtLastRoll)
			{
				bool flag = false;
				try
				{
					this.m_spinlock.TryEnter(TimeSpan.Zero, ref flag);
					if (flag)
					{
						ULS.SendTraceTag(1394697U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Thread entered spinlock", new object[]
						{
							this.ResourceTallyType.ToString(),
							this.ResourceKind.ToString(),
							this.GetHashCode()
						});
						long value = this.Timer.Value;
						int value2 = this.Value;
						int num = value2 - this.m_sumOldValues;
						int num2 = (int)(this.m_timerValueAtLastRoll % (long)this.m_oldValues.Length);
						int num3 = 0;
						long num4 = this.m_timerValueAtLastRoll + 1L;
						while (this.m_timerValueAtLastRoll < value)
						{
							this.m_timerValueAtLastRoll += 1L;
							ULS.SendTraceTag(1394699U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Zeroing slot {3}; adding back {4}", new object[]
							{
								this.ResourceTallyType.ToString(),
								this.ResourceKind.ToString(),
								this.GetHashCode(),
								this.m_timerValueAtLastRoll - (long)this.m_oldValues.Length,
								this.m_oldValues[num2]
							});
							Interlocked.Add(ref this.m_value, -this.m_oldValues[num2]);
							this.m_sumOldValues -= this.m_oldValues[num2];
							num3 += this.m_oldValues[num2];
							if (this.m_timerValueAtLastRoll == num4)
							{
								this.m_oldValues[num2] = num;
								this.m_sumOldValues += num;
								ULS.SendTraceTag(1394700U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Recording slot {3} with value {4}", new object[]
								{
									this.ResourceTallyType.ToString(),
									this.ResourceKind.ToString(),
									this.GetHashCode(),
									this.m_timerValueAtLastRoll - (long)this.m_oldValues.Length,
									num
								});
							}
							else
							{
								this.m_oldValues[num2] = 0;
							}
							if (num2 < this.m_oldValues.Length - 1)
							{
								num2++;
							}
							else
							{
								num2 = 0;
							}
						}
						if (this.m_settings.DistributedCache != null)
						{
							this.m_settings.DistributedCache.PostLocalTally(this.m_value);
							ULS.SendTraceTag(5904073U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) posted local value {3}", new object[]
							{
								this.ResourceTallyType.ToString(),
								this.ResourceKind.ToString(),
								this.GetHashCode(),
								this.m_value
							});
							this.m_nonLocalValue = this.m_settings.DistributedCache.FetchNonLocalTally();
							ULS.SendTraceTag(5904074U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) fetched non-local value {3}", new object[]
							{
								this.ResourceTallyType.ToString(),
								this.ResourceKind.ToString(),
								this.GetHashCode(),
								this.m_nonLocalValue
							});
						}
						if (value2 + this.m_nonLocalValue - num3 >= this.LogLimit)
						{
							SPResourceTallyLog spresourceTallyLog = new SPResourceTallyLog(this.ResourceTallyType.ToString(), this.ResourceTallyType.GetCurrentIdentity(), this.ResourceKind.ToString(), this.LogLimit, this.Limit, value2 - num3, this.m_nonLocalValue, value2 + this.m_nonLocalValue - num3, "Still Above Log Limit");
							spresourceTallyLog.WriteLog();
							ULS.SendTraceTag(2155205U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) recrediting {3} to original value of ({4} + {5}) still exceeds {6}", new object[]
							{
								this.ResourceTallyType.ToString(),
								this.ResourceKind.ToString(),
								this.GetHashCode(),
								num3,
								value2,
								this.m_nonLocalValue,
								this.LogLimit
							});
						}
					}
					else
					{
						ULS.SendTraceTag(1394701U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Thread failed to enter spinlock", new object[]
						{
							this.ResourceTallyType.ToString(),
							this.ResourceKind.ToString(),
							this.GetHashCode()
						});
					}
				}
				finally
				{
					if (flag)
					{
						this.m_spinlock.Exit();
						ULS.SendTraceTag(1394702U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Thread exited spinlock", new object[]
						{
							this.ResourceTallyType.ToString(),
							this.ResourceKind.ToString(),
							this.GetHashCode()
						});
					}
				}
			}
		}

		// Token: 0x0400C65F RID: 50783
		private SpinLock m_spinlock;

		// Token: 0x0400C660 RID: 50784
		private int m_value;

		// Token: 0x0400C661 RID: 50785
		private int m_nonLocalValue;

		// Token: 0x0400C662 RID: 50786
		private int m_sumOldValues;

		// Token: 0x0400C663 RID: 50787
		private int[] m_oldValues;

		// Token: 0x0400C664 RID: 50788
		private long m_timerValueAtLastRoll;

		// Token: 0x0400C665 RID: 50789
		private SPResourceTallySettings m_settings;
	}
}
