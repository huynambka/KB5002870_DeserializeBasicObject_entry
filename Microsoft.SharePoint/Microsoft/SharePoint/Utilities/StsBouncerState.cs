using System;
using System.Collections.Generic;
using System.Globalization;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010E5 RID: 4325
	internal class StsBouncerState
	{
		// Token: 0x0600ADFC RID: 44540 RVA: 0x0045ED50 File Offset: 0x0045CF50
		public StsBouncerState(string key, ulong testOptions)
		{
			try
			{
				this.m_key = key;
				this.m_testOption = testOptions;
				this.m_bouncerSlotList = new List<StsBouncerState.StsBouncerSlot>();
				this.m_bouncerWatchList = new List<StsBouncerState.StsBouncerWatchEntry>();
				this.m_cache = AsyncSingletonWrapper<CobaltVelocityCaches.SPBouncerStateCache>.Singleton;
				if (this.m_cache != null)
				{
					this.GetBouncerStateFromCache(false);
				}
				else
				{
					ULS.SendTraceTag(17363674U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Initial State Read Failed.");
					this.m_TickTimeOfLastBouncableMrt = 0L;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(17363675U, ULSCat.msoulscat_WSS_Cobalt, ex);
				ULS.SendTraceTag(17363676U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Initial State Read Failed.");
				this.m_TickTimeOfLastBouncableMrt = 0L;
			}
		}

		// Token: 0x0600ADFD RID: 44541 RVA: 0x0045EE08 File Offset: 0x0045D008
		public static ulong BouncerTriggerByteCount(ulong testOption)
		{
			if ((testOption & 1UL) != 0UL)
			{
				return 20971520UL;
			}
			return 31457280UL;
		}

		// Token: 0x0600ADFE RID: 44542 RVA: 0x0045EE1F File Offset: 0x0045D01F
		public static long BouncerRefreshTimeInTicks(ulong testOption)
		{
			if ((testOption & 1UL) != 0UL)
			{
				return 450000000L;
			}
			return 27000000000L;
		}

		// Token: 0x17003497 RID: 13463
		// (get) Token: 0x0600ADFF RID: 44543 RVA: 0x0045EE39 File Offset: 0x0045D039
		private long BouncerAuthTimeOutInTicks
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 600000000L;
				}
				return 36000000000L;
			}
		}

		// Token: 0x17003498 RID: 13464
		// (get) Token: 0x0600AE00 RID: 44544 RVA: 0x0045EE58 File Offset: 0x0045D058
		private long BouncerWatchListEntryTimeoutInTicks
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 600000000L;
				}
				return 144000000000L;
			}
		}

		// Token: 0x17003499 RID: 13465
		// (get) Token: 0x0600AE01 RID: 44545 RVA: 0x0045EE77 File Offset: 0x0045D077
		private long BouncerStateTimeoutInTicks
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 600000000L;
				}
				return 36000000000L;
			}
		}

		// Token: 0x1700349A RID: 13466
		// (get) Token: 0x0600AE02 RID: 44546 RVA: 0x0045EE96 File Offset: 0x0045D096
		private long BouncerSlots
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 3L;
				}
				return 5L;
			}
		}

		// Token: 0x0600AE03 RID: 44547 RVA: 0x0045EEAA File Offset: 0x0045D0AA
		public bool BouncingActive()
		{
			return this.m_TickTimeOfLastBouncableMrt != 0L;
		}

		// Token: 0x0600AE04 RID: 44548 RVA: 0x0045EEBC File Offset: 0x0045D0BC
		internal void ActivateBouncing()
		{
			if (this.BouncingActive())
			{
				return;
			}
			this.m_TickTimeOfLastBouncableMrt = DateTime.UtcNow.Ticks;
			this.PushBouncerStateToCache();
		}

		// Token: 0x0600AE05 RID: 44549 RVA: 0x0045EEEC File Offset: 0x0045D0EC
		public bool RegisterMrtStart(ulong mrtId, string userId, UserAgent userAgent, long knowledgeTimestamp, bool isLiveSyncRequest, out ThrottleReason ThrottleReason)
		{
			ThrottleReason = ThrottleReason.None;
			for (int i = 0; i < 2; i++)
			{
				bool flag = false;
				bool flag2 = true;
				if (!isLiveSyncRequest && this.IsSlotAvailable() && !this.UpdateAndCheckWatchList(userId, userAgent, knowledgeTimestamp, out flag))
				{
					flag2 = false;
					ThrottleReason = ((knowledgeTimestamp == 0L) ? ThrottleReason.LSNoK : ThrottleReason.LSOldK);
				}
				else if (!this.TakeSlot(mrtId))
				{
					flag2 = false;
					ThrottleReason = ThrottleReason.NoBSlot;
				}
				if (flag2 && !this.BouncingActive())
				{
					this.m_TickTimeOfLastBouncableMrt = DateTime.UtcNow.Ticks;
				}
				if (!flag2 && !flag)
				{
					return false;
				}
				if (this.PushBouncerStateToCache())
				{
					return flag2;
				}
				if (!this.GetBouncerStateFromCache(true))
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x0600AE06 RID: 44550 RVA: 0x0045EF86 File Offset: 0x0045D186
		public bool RefreshMrtEntry(ulong mrtId)
		{
			return this.TakeSlot(mrtId) && this.PushBouncerStateToCache();
		}

		// Token: 0x0600AE07 RID: 44551 RVA: 0x0045EFA0 File Offset: 0x0045D1A0
		public bool RegisterMrtFinish(ulong mrtId, ulong byteCountDownloaded)
		{
			for (int i = 0; i < 2; i++)
			{
				if (byteCountDownloaded > StsBouncerState.BouncerTriggerByteCount(this.m_testOption))
				{
					this.m_TickTimeOfLastBouncableMrt = DateTime.UtcNow.Ticks;
					ULS.SendTraceTag(17363677U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: life extended due to MrtId {0} Querying {1} total bytes.", new object[] { mrtId, byteCountDownloaded });
				}
				if (!this.ReleaseSlot(mrtId))
				{
					return false;
				}
				if (this.PushBouncerStateToCache())
				{
					return true;
				}
				if (!this.GetBouncerStateFromCache(true))
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x0600AE08 RID: 44552 RVA: 0x0045F02C File Offset: 0x0045D22C
		internal bool GetBouncerStateFromCache(bool isRefetchDueToCoherencyFailure)
		{
			if (this.m_cache == null)
			{
				return false;
			}
			for (int i = 0; i < (isRefetchDueToCoherencyFailure ? 2 : 1); i++)
			{
				this.m_TickTimeOfLastBouncableMrt = 0L;
				this.m_bouncerSlotList.Clear();
				this.m_bouncerWatchList.Clear();
				try
				{
					this.m_oldVersion = null;
					Atom @object = this.m_cache.GetObject<Atom>(this.m_key, out this.m_oldVersion);
					Atom atom = @object;
					if (atom != null)
					{
						this.Deserialize(atom);
						if (this.m_TickTimeOfLastBouncableMrt == 0L)
						{
							ULS.SendTraceTag(17363678U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: state deleted from cache due to timeout.");
							this.m_cache.Remove(this.m_key);
							this.m_oldVersion = null;
							goto IL_01A0;
						}
						ULS.SendTraceTag(17363679U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: GetBouncerStateFromCache Found state with {0} slots of {1} in use. Bouncer Last Bounceable Request {2}", new object[]
						{
							this.m_bouncerSlotList.Count,
							this.BouncerSlots,
							new DateTime(this.m_TickTimeOfLastBouncableMrt).ToLocalTime()
						});
						int num = 1;
						using (List<StsBouncerState.StsBouncerSlot>.Enumerator enumerator = this.m_bouncerSlotList.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								StsBouncerState.StsBouncerSlot stsBouncerSlot = enumerator.Current;
								ULS.SendTraceTag(17363680U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Slot {0} MrtId {1}, Alloc Time {2}", new object[]
								{
									num++,
									stsBouncerSlot.MrtId,
									new DateTime(stsBouncerSlot.SlotAllocationTickTime).ToLocalTime()
								});
							}
							goto IL_01A0;
						}
					}
					ULS.SendTraceTag(17363681U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: GetBouncerStateFromCache found no bouncer state");
					IL_01A0:
					return true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17363682U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: GetBouncerStateFromCache Threw {0} on attempt {1}", new object[]
					{
						ex,
						i + 1
					});
				}
			}
			return false;
		}

		// Token: 0x0600AE09 RID: 44553 RVA: 0x0045F260 File Offset: 0x0045D460
		internal bool PushBouncerStateToCache()
		{
			if (this.m_cache == null)
			{
				return false;
			}
			try
			{
				Atom atom = this.Serialize();
				if (this.m_oldVersion != null)
				{
					if ((this.m_oldVersion = this.m_cache.Put(this.m_key, atom, this.m_oldVersion)) != null)
					{
						ULS.SendTraceTag(17363683U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: PushBouncerStateToCache Updated Bouncer State");
						return true;
					}
				}
				else if ((this.m_oldVersion = this.m_cache.Add(this.m_key, atom)) != null)
				{
					ULS.SendTraceTag(17363712U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: PushBouncerStateToCache Created Bouncer State");
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363713U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: PushBouncerStateToCache Threw {0}", new object[] { ex });
			}
			return false;
		}

		// Token: 0x0600AE0A RID: 44554 RVA: 0x0045F33C File Offset: 0x0045D53C
		internal bool TakeSlot(ulong mrtId)
		{
			this.ReleaseSlot(mrtId);
			if (!this.IsSlotAvailable())
			{
				return false;
			}
			StsBouncerState.StsBouncerSlot stsBouncerSlot = new StsBouncerState.StsBouncerSlot(mrtId);
			this.m_bouncerSlotList.Add(stsBouncerSlot);
			return true;
		}

		// Token: 0x0600AE0B RID: 44555 RVA: 0x0045F36F File Offset: 0x0045D56F
		internal bool IsSlotAvailable()
		{
			return (long)this.m_bouncerSlotList.Count < this.BouncerSlots;
		}

		// Token: 0x0600AE0C RID: 44556 RVA: 0x0045F388 File Offset: 0x0045D588
		internal bool ReleaseSlot(ulong mrtIdRelease)
		{
			StsBouncerState.StsBouncerSlot stsBouncerSlot = new StsBouncerState.StsBouncerSlot(mrtIdRelease);
			bool flag = false;
			while (this.m_bouncerSlotList.Remove(stsBouncerSlot))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x1700349B RID: 13467
		// (get) Token: 0x0600AE0D RID: 44557 RVA: 0x0045F3B1 File Offset: 0x0045D5B1
		private long LoopSyncOldKnowledgeAgeTimeSpanInTicks
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 300000000L;
				}
				return 936000000000L;
			}
		}

		// Token: 0x0600AE0E RID: 44558 RVA: 0x0045F3FC File Offset: 0x0045D5FC
		internal bool UpdateAndCheckWatchList(string userId, UserAgent userAgent, long knowledgeTimestamp, out bool bouncerStateNeedsUpdate)
		{
			long ticks = DateTime.UtcNow.Ticks;
			bouncerStateNeedsUpdate = false;
			if (knowledgeTimestamp + this.LoopSyncOldKnowledgeAgeTimeSpanInTicks > ticks)
			{
				return true;
			}
			this.m_TickTimeOfLastBouncableMrt = ticks;
			bouncerStateNeedsUpdate = true;
			string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[] { userId, userAgent.Client, userAgent.Platform });
			StsBouncerState.StsBouncerWatchEntry stsBouncerWatchEntry2 = this.m_bouncerWatchList.Find((StsBouncerState.StsBouncerWatchEntry stsBouncerWatchEntry) => stsBouncerWatchEntry.KnowledgeTimestamp == knowledgeTimestamp && stsBouncerWatchEntry.Key == key);
			if (stsBouncerWatchEntry2 == null)
			{
				if (this.m_bouncerWatchList.Count < 100)
				{
					this.m_bouncerWatchList.Add(new StsBouncerState.StsBouncerWatchEntry(key, knowledgeTimestamp));
					ULS.SendTraceTag(17363714U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer WatchList: adding tracking for {0} with K timestamp {1}.", new object[]
					{
						key,
						new DateTime(knowledgeTimestamp).ToLocalTime()
					});
				}
				else
				{
					ULS.SendTraceTag(17363715U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer WatchList: list full (100 entries), skipping tracking for {0} with K timestamp {1}.", new object[]
					{
						key,
						new DateTime(knowledgeTimestamp).ToLocalTime()
					});
				}
				return true;
			}
			stsBouncerWatchEntry2.SyncAttemptCount += 1L;
			stsBouncerWatchEntry2.TimeOfLastUpdate = ticks;
			bool flag = this.AllowRequest(stsBouncerWatchEntry2, ticks);
			if (flag)
			{
				stsBouncerWatchEntry2.SyncCount += 1L;
				stsBouncerWatchEntry2.TimeOfLastRequest = ticks;
			}
			else
			{
				ULS.SendTraceTag(17363716U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer WatchList: rejecting request for {0} with K timestamp {1} Attempts:{2} Allowed:{3} StartMon:{4} LastUpdate:{5} LastSync:{6}", new object[]
				{
					stsBouncerWatchEntry2.Key,
					new DateTime(stsBouncerWatchEntry2.KnowledgeTimestamp).ToLocalTime(),
					stsBouncerWatchEntry2.SyncAttemptCount,
					stsBouncerWatchEntry2.SyncCount,
					new DateTime(stsBouncerWatchEntry2.TimeOfWatchStart).ToLocalTime(),
					new DateTime(stsBouncerWatchEntry2.TimeOfLastUpdate).ToLocalTime(),
					new DateTime(stsBouncerWatchEntry2.TimeOfLastRequest).ToLocalTime()
				});
			}
			ULS.SendTraceTag(17363717U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx, "Bouncer WatchList: updating tracking for {0} with K timestamp {1}. Attempts:{2} Allowed:{3} StartMon:{4} LastUpdate:{5} LastSync:{6}", new object[]
			{
				stsBouncerWatchEntry2.Key,
				new DateTime(stsBouncerWatchEntry2.KnowledgeTimestamp).ToLocalTime(),
				stsBouncerWatchEntry2.SyncAttemptCount,
				stsBouncerWatchEntry2.SyncCount,
				new DateTime(stsBouncerWatchEntry2.TimeOfWatchStart).ToLocalTime(),
				new DateTime(stsBouncerWatchEntry2.TimeOfLastUpdate).ToLocalTime(),
				new DateTime(stsBouncerWatchEntry2.TimeOfLastRequest).ToLocalTime()
			});
			return flag;
		}

		// Token: 0x1700349C RID: 13468
		// (get) Token: 0x0600AE0F RID: 44559 RVA: 0x0045F712 File Offset: 0x0045D912
		private long WatchListSyncCountTrigger
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 1L;
				}
				return 2L;
			}
		}

		// Token: 0x1700349D RID: 13469
		// (get) Token: 0x0600AE10 RID: 44560 RVA: 0x0045F726 File Offset: 0x0045D926
		private long WatchListLongIntervalSyncTimeSpanInTicks
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 1800000000L;
				}
				return 864000000000L;
			}
		}

		// Token: 0x1700349E RID: 13470
		// (get) Token: 0x0600AE11 RID: 44561 RVA: 0x0045F745 File Offset: 0x0045D945
		private long WatchListShortIntervalSyncTimeSpanInTicks
		{
			get
			{
				if ((this.m_testOption & 1UL) != 0UL)
				{
					return 600000000L;
				}
				return 144000000000L;
			}
		}

		// Token: 0x0600AE12 RID: 44562 RVA: 0x0045F764 File Offset: 0x0045D964
		private bool AllowRequest(StsBouncerState.StsBouncerWatchEntry watchEntry, long utcNowInTicks)
		{
			if (watchEntry.SyncCount < this.WatchListSyncCountTrigger)
			{
				return true;
			}
			TimeSpan timeSpan = TimeSpan.FromTicks(Math.Max(0L, utcNowInTicks - watchEntry.TimeOfWatchStart));
			TimeSpan timeSpan2 = TimeSpan.FromTicks(Math.Max(0L, utcNowInTicks - watchEntry.TimeOfLastRequest));
			return (timeSpan.Ticks < this.WatchListLongIntervalSyncTimeSpanInTicks && timeSpan2.Ticks >= this.WatchListShortIntervalSyncTimeSpanInTicks) || timeSpan2.Ticks > this.WatchListLongIntervalSyncTimeSpanInTicks;
		}

		// Token: 0x0600AE13 RID: 44563 RVA: 0x0045F7E0 File Offset: 0x0045D9E0
		public Atom Serialize()
		{
			AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
			using (new PushIdNamespace(StsBouncerState.IdNamespace))
			{
				StsBouncerState.StsBouncerStateElement stsBouncerStateElement = new StsBouncerState.StsBouncerStateElement();
				binarySerializationWriter.WriteStart(stsBouncerStateElement, 0);
				StsBouncerState.StsBouncerSlotsElement stsBouncerSlotsElement = new StsBouncerState.StsBouncerSlotsElement();
				binarySerializationWriter.WriteStart(stsBouncerSlotsElement, 0);
				foreach (StsBouncerState.StsBouncerSlot stsBouncerSlot in this.m_bouncerSlotList)
				{
					binarySerializationWriter.Write(new StsBouncerState.StsBouncerSlotElement
					{
						MrtId = stsBouncerSlot.MrtId,
						SlotAllocationTickTime = (ulong)stsBouncerSlot.SlotAllocationTickTime
					}, 0);
				}
				binarySerializationWriter.WriteEnd(stsBouncerSlotsElement);
				if (this.m_bouncerWatchList.Count != 0)
				{
					StsBouncerState.StsBouncerWatchListElement stsBouncerWatchListElement = new StsBouncerState.StsBouncerWatchListElement();
					binarySerializationWriter.WriteStart(stsBouncerWatchListElement, 0);
					foreach (StsBouncerState.StsBouncerWatchEntry stsBouncerWatchEntry in this.m_bouncerWatchList)
					{
						binarySerializationWriter.Write(new StsBouncerState.StsBouncerWatchEntryElement
						{
							TimeOfWatchStart = (ulong)stsBouncerWatchEntry.TimeOfWatchStart,
							TimeOfLastUpdate = (ulong)stsBouncerWatchEntry.TimeOfLastUpdate,
							TimeOfLastRequest = (ulong)stsBouncerWatchEntry.TimeOfLastRequest,
							Key = stsBouncerWatchEntry.Key,
							KnowledgeTimestamp = (ulong)stsBouncerWatchEntry.KnowledgeTimestamp,
							SyncCount = (ulong)stsBouncerWatchEntry.SyncCount,
							SyncAttemptCount = (ulong)stsBouncerWatchEntry.SyncAttemptCount
						}, 0);
					}
					binarySerializationWriter.WriteEnd(stsBouncerWatchListElement);
				}
				binarySerializationWriter.Write(new StsBouncerState.StsBouncerTimeoutElement
				{
					TickTimeOfLastBouncableMrt = (ulong)this.m_TickTimeOfLastBouncableMrt
				}, 0);
				binarySerializationWriter.WriteEnd(stsBouncerStateElement);
				binarySerializationWriter.Flush();
			}
			return atomBuilder.FinishBuild(null);
		}

		// Token: 0x0600AE14 RID: 44564 RVA: 0x0045F9EC File Offset: 0x0045DBEC
		public void Deserialize(Atom data)
		{
			try
			{
				long ticks = DateTime.UtcNow.Ticks;
				using (new PushIdNamespace(StsBouncerState.IdNamespace))
				{
					StsBouncerState.StsBouncerStateElement stsBouncerStateElement = StsBouncerState.StsBouncerStateElement.Read(data, 0UL);
					foreach (SerializationElement serializationElement in stsBouncerStateElement.Children)
					{
						StsBouncerState.StsBouncerSlotsElement stsBouncerSlotsElement = serializationElement as StsBouncerState.StsBouncerSlotsElement;
						if (stsBouncerSlotsElement != null)
						{
							foreach (SerializationElement serializationElement2 in stsBouncerSlotsElement.Children)
							{
								StsBouncerState.StsBouncerSlotElement stsBouncerSlotElement = serializationElement2 as StsBouncerState.StsBouncerSlotElement;
								if (stsBouncerSlotElement != null)
								{
									long slotAllocationTickTime = (long)stsBouncerSlotElement.SlotAllocationTickTime;
									if (slotAllocationTickTime >= DateTime.MinValue.Ticks && slotAllocationTickTime < DateTime.MaxValue.Ticks && slotAllocationTickTime + this.BouncerAuthTimeOutInTicks > ticks)
									{
										this.m_bouncerSlotList.Add(new StsBouncerState.StsBouncerSlot(stsBouncerSlotElement.MrtId, slotAllocationTickTime));
									}
									else
									{
										ULS.SendTraceTag(17363718U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: slot for MrtId {0} ignored due to timeout.", new object[] { stsBouncerSlotElement.MrtId });
									}
								}
							}
						}
						StsBouncerState.StsBouncerWatchListElement stsBouncerWatchListElement = serializationElement as StsBouncerState.StsBouncerWatchListElement;
						if (stsBouncerWatchListElement != null)
						{
							foreach (SerializationElement serializationElement3 in stsBouncerWatchListElement.Children)
							{
								StsBouncerState.StsBouncerWatchEntryElement stsBouncerWatchEntryElement = serializationElement3 as StsBouncerState.StsBouncerWatchEntryElement;
								if (stsBouncerWatchEntryElement != null)
								{
									long timeOfLastUpdate = (long)stsBouncerWatchEntryElement.TimeOfLastUpdate;
									if (timeOfLastUpdate >= DateTime.MinValue.Ticks && timeOfLastUpdate < DateTime.MaxValue.Ticks && timeOfLastUpdate + this.BouncerWatchListEntryTimeoutInTicks > ticks)
									{
										this.m_bouncerWatchList.Add(new StsBouncerState.StsBouncerWatchEntry((long)stsBouncerWatchEntryElement.TimeOfWatchStart, (long)stsBouncerWatchEntryElement.TimeOfLastUpdate, (long)stsBouncerWatchEntryElement.TimeOfLastRequest, stsBouncerWatchEntryElement.Key, (long)stsBouncerWatchEntryElement.KnowledgeTimestamp, (long)stsBouncerWatchEntryElement.SyncCount, (long)stsBouncerWatchEntryElement.SyncAttemptCount));
									}
									else
									{
										ULS.SendTraceTag(17363719U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer Watch List: slot for Key {0} ignored due to timeout.", new object[] { stsBouncerWatchEntryElement.Key });
									}
								}
							}
						}
						StsBouncerState.StsBouncerTimeoutElement stsBouncerTimeoutElement = serializationElement as StsBouncerState.StsBouncerTimeoutElement;
						if (stsBouncerTimeoutElement != null)
						{
							long tickTimeOfLastBouncableMrt = (long)stsBouncerTimeoutElement.TickTimeOfLastBouncableMrt;
							if (tickTimeOfLastBouncableMrt >= DateTime.MinValue.Ticks && tickTimeOfLastBouncableMrt < DateTime.MaxValue.Ticks && tickTimeOfLastBouncableMrt + this.BouncerStateTimeoutInTicks > ticks)
							{
								this.m_TickTimeOfLastBouncableMrt = tickTimeOfLastBouncableMrt;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(17363720U, ULSCat.msoulscat_WSS_Cobalt, ex);
			}
		}

		// Token: 0x0600AE15 RID: 44565 RVA: 0x0045FD14 File Offset: 0x0045DF14
		internal static void CheckBouncer(SPFile spFile, QueryChangesRequest requestAsQuery, QueryTelemetry queryTelemetry, CellRequestConciseLoggingMetrics conciseMetrics, QueryChangesRequest internalQuery, bool wasFFD, string resourceTrackingKey, ulong cbHostBlobReadPreCharge, ulong currentFileSize)
		{
			if (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled())
			{
				return;
			}
			string text = spFile.UniqueId.ToString();
			UserAgent userAgent = requestAsQuery.RequestBatchOptions.Option<CoreRequestBatchOption>().Input.UserAgent;
			ulong dataElementQuotaInBytes = requestAsQuery.Input.DataElementQuotaInBytes;
			if (internalQuery.Output.IsPartialResult)
			{
				if (queryTelemetry.MrtId == 0UL)
				{
					long timeSignatureOfRequest = queryTelemetry.GetTimeSignatureOfRequest();
					queryTelemetry.StartMrtTracking();
					StsBouncerState stsBouncerState = new StsBouncerState(text, requestAsQuery.CoreRequestBatchOption.Input.TestOption);
					if (stsBouncerState.BouncingActive())
					{
						bool flag = conciseMetrics != null && (requestAsQuery.WssCellRequestOption.Input.RequestPriority > 5UL || requestAsQuery.CoreRequestBatchOption.Input.RoundtripClientScenario.RequestSourceProp == RoundtripClientScenario.RequestSource.UserGenerated);
						if (!flag && CobaltThrottlingUtils.IsRequestO14ForegroundRequest(spFile, requestAsQuery) && userAgent.ClientBuildNumber.Build >= 7015 && (userAgent.Client == UserAgentClient.Known.Word || userAgent.Client == UserAgentClient.Known.Excel || userAgent.Client == UserAgentClient.Known.PowerPoint))
						{
							flag = true;
							ULS.SendTraceTag(17363721U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Request overridden as Live Sync Request->O14 Foreground Request detected for MrtId {0}", new object[] { queryTelemetry.MrtId });
						}
						string text2;
						try
						{
							text2 = spFile.Web.CurrentUser.LoginName;
						}
						catch
						{
							text2 = "Unknown";
						}
						ThrottleReason throttleReason;
						if (stsBouncerState.RegisterMrtStart(queryTelemetry.MrtId, text2, userAgent, timeSignatureOfRequest, flag, out throttleReason))
						{
							queryTelemetry.UpdateBouncerAuthTime();
							ULS.SendTraceTag(17363722U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer:  request authorized->slot available for MrtId {0}", new object[] { queryTelemetry.MrtId });
						}
						else if (flag)
						{
							queryTelemetry.UpdateBouncerAuthTime();
							ULS.SendTraceTag(17363723U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: request authorized->live sync detected for MrtId {0}", new object[] { queryTelemetry.MrtId });
						}
						else
						{
							internalQuery.ForceSetCompletedWithError(new Error(ErrorValue.StoreBusyRetryLater, 0U));
							queryTelemetry.EndMrtTracking();
							conciseMetrics.ThrottlingReason = throttleReason;
							ULS.SendTraceTag(17363724U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer:  request rejected");
						}
					}
					else if (dataElementQuotaInBytes > 0UL && cbHostBlobReadPreCharge < dataElementQuotaInBytes && currentFileSize / dataElementQuotaInBytes >= 2UL)
					{
						conciseMetrics.ThrottlingReason = CobaltThrottlingUtils.ThrottleRequestBasedOnSiteAndGlobalResourceTracking(spFile, resourceTrackingKey, requestAsQuery, 0UL, false);
						if (conciseMetrics.ThrottlingReason != ThrottleReason.None)
						{
							internalQuery.ForceSetCompletedWithError(new Error(ErrorValue.StoreBusyRetryLater, 0U));
							queryTelemetry.EndMrtTracking();
							ULS.SendTraceTag(17363725U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Throttler:  Mrt request rejected based on resource tracking:{0}.", new object[] { conciseMetrics.ThrottlingReason });
						}
					}
					if (queryTelemetry.MrtId != 0UL)
					{
						if (conciseMetrics != null)
						{
							conciseMetrics.MrtId = queryTelemetry.MrtId;
						}
						queryTelemetry.UpdateTelemetry(requestAsQuery.CoreRequestBatchOption.Input.TestOption);
						ULS.SendTraceTag(17363726U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx, "Starting Mrt for MrtId {0}", new object[] { queryTelemetry.MrtId });
						return;
					}
				}
				else
				{
					queryTelemetry.UpdateTelemetry(requestAsQuery.CoreRequestBatchOption.Input.TestOption);
					ulong requestCountInCurrentWindow = queryTelemetry.RequestCountInCurrentWindow;
					ulong num = StsBouncerState.BouncerTriggerByteCount(requestAsQuery.CoreRequestBatchOption.Input.TestOption);
					if (queryTelemetry.BouncerAuthTime == 0L && requestCountInCurrentWindow > 0UL && (requestCountInCurrentWindow - 1UL) * requestAsQuery.Input.DataElementQuotaInBytes <= num && requestCountInCurrentWindow * requestAsQuery.Input.DataElementQuotaInBytes > num)
					{
						StsBouncerState stsBouncerState2 = new StsBouncerState(text, requestAsQuery.CoreRequestBatchOption.Input.TestOption);
						if (!stsBouncerState2.BouncingActive())
						{
							ULS.SendTraceTag(17363727U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Activating by MrtId {0} that hit threshold of {1}", new object[] { queryTelemetry.MrtId, num });
							ThrottleReason throttleReason2;
							if (stsBouncerState2.RegisterMrtStart(queryTelemetry.MrtId, spFile.Web.CurrentUser.LoginName, userAgent, queryTelemetry.GetTimeSignatureOfRequest(), true, out throttleReason2))
							{
								queryTelemetry.UpdateBouncerAuthTime();
							}
						}
						else
						{
							ThrottleReason throttleReason3;
							bool flag2 = stsBouncerState2.RegisterMrtStart(queryTelemetry.MrtId, spFile.Web.CurrentUser.LoginName, userAgent, queryTelemetry.GetTimeSignatureOfRequest(), true, out throttleReason3);
							ULS.SendTraceTag(17363728U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Mrt hit threshold but Bouncer already active.  Authorizing MrtId {0} slot taken={1} ", new object[] { queryTelemetry.MrtId, flag2 });
							queryTelemetry.UpdateBouncerAuthTime();
						}
					}
					if (queryTelemetry.BouncerAuthTime != 0L && DateTime.UtcNow.Ticks - queryTelemetry.BouncerAuthTime > StsBouncerState.BouncerRefreshTimeInTicks(requestAsQuery.CoreRequestBatchOption.Input.TestOption))
					{
						StsBouncerState stsBouncerState3 = new StsBouncerState(text, requestAsQuery.CoreRequestBatchOption.Input.TestOption);
						if (stsBouncerState3.RefreshMrtEntry(queryTelemetry.MrtId))
						{
							queryTelemetry.UpdateBouncerAuthTime();
							ULS.SendTraceTag(17363729U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: slot refreshed for MrtId {0}", new object[] { queryTelemetry.MrtId });
							return;
						}
					}
				}
			}
			else
			{
				if (queryTelemetry.MrtId != 0UL)
				{
					StsBouncerState stsBouncerState4 = new StsBouncerState(text, requestAsQuery.CoreRequestBatchOption.Input.TestOption);
					if (stsBouncerState4.BouncingActive())
					{
						ULS.SendTraceTag(17363730U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Mrt Finished processing..");
						if (stsBouncerState4.RegisterMrtFinish(queryTelemetry.MrtId, queryTelemetry.RequestCountInCurrentWindow * requestAsQuery.Input.DataElementQuotaInBytes))
						{
							ULS.SendTraceTag(17363731U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Mrt Finished slot freed for MrtId {0}", new object[] { queryTelemetry.MrtId });
						}
						else
						{
							ULS.SendTraceTag(17363732U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer: Mrt Finished no slot freed for MrtId {0}", new object[] { queryTelemetry.MrtId });
						}
					}
					queryTelemetry.EndMrtTracking();
				}
				if (queryTelemetry.IsTightLoopingClient(requestAsQuery.CoreRequestBatchOption.Input.TestOption))
				{
					internalQuery.ForceSetCompletedWithError(new Error(ErrorValue.BadKnowledge, 0U));
					if (conciseMetrics != null)
					{
						conciseMetrics.ThrottlingReason = ThrottleReason.TLoop;
					}
					ULS.SendTraceTag(22561307U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Tight Loop Client detected against Default Partition, failing request with BadKnowledge");
				}
				conciseMetrics.WasPartialRequest = !wasFFD;
				queryTelemetry.UpdateTelemetry(requestAsQuery.CoreRequestBatchOption.Input.TestOption);
			}
		}

		// Token: 0x040063CF RID: 25551
		private CobaltVelocityCaches.SPBouncerStateCache m_cache;

		// Token: 0x040063D0 RID: 25552
		private static readonly object s_lock = new object();

		// Token: 0x040063D1 RID: 25553
		private string m_key;

		// Token: 0x040063D2 RID: 25554
		private SPDataCacheItemVersion m_oldVersion;

		// Token: 0x040063D3 RID: 25555
		private List<StsBouncerState.StsBouncerSlot> m_bouncerSlotList;

		// Token: 0x040063D4 RID: 25556
		private List<StsBouncerState.StsBouncerWatchEntry> m_bouncerWatchList;

		// Token: 0x040063D5 RID: 25557
		private long m_TickTimeOfLastBouncableMrt;

		// Token: 0x040063D6 RID: 25558
		private ulong m_testOption;

		// Token: 0x040063D7 RID: 25559
		private static readonly IdNamespace IdNamespace = new IdNamespace
		{
			{
				typeof(StsBouncerState.StsBouncerStateElement),
				1
			},
			{
				typeof(StsBouncerState.StsBouncerSlotsElement),
				2
			},
			{
				typeof(StsBouncerState.StsBouncerSlotElement),
				3
			},
			{
				typeof(StsBouncerState.StsBouncerTimeoutElement),
				4
			},
			{
				typeof(StsBouncerState.StsBouncerWatchListElement),
				5
			},
			{
				typeof(StsBouncerState.StsBouncerWatchEntryElement),
				6
			}
		};

		// Token: 0x020010E6 RID: 4326
		internal class StsBouncerSlot : IEquatable<StsBouncerState.StsBouncerSlot>
		{
			// Token: 0x1700349F RID: 13471
			// (get) Token: 0x0600AE17 RID: 44567 RVA: 0x00460409 File Offset: 0x0045E609
			// (set) Token: 0x0600AE18 RID: 44568 RVA: 0x00460411 File Offset: 0x0045E611
			public ulong MrtId { get; set; }

			// Token: 0x170034A0 RID: 13472
			// (get) Token: 0x0600AE19 RID: 44569 RVA: 0x0046041A File Offset: 0x0045E61A
			// (set) Token: 0x0600AE1A RID: 44570 RVA: 0x00460422 File Offset: 0x0045E622
			public long SlotAllocationTickTime { get; set; }

			// Token: 0x0600AE1B RID: 44571 RVA: 0x0046042C File Offset: 0x0045E62C
			public StsBouncerSlot(ulong mrtIdNew)
			{
				this.MrtId = mrtIdNew;
				this.SlotAllocationTickTime = DateTime.UtcNow.Ticks;
			}

			// Token: 0x0600AE1C RID: 44572 RVA: 0x00460459 File Offset: 0x0045E659
			public StsBouncerSlot(ulong mrtIdNew, long slotAllocationTime)
			{
				this.MrtId = mrtIdNew;
				this.SlotAllocationTickTime = slotAllocationTime;
			}

			// Token: 0x0600AE1D RID: 44573 RVA: 0x0046046F File Offset: 0x0045E66F
			public bool Equals(StsBouncerState.StsBouncerSlot bouncerSlotOther)
			{
				return bouncerSlotOther.MrtId == this.MrtId;
			}
		}

		// Token: 0x020010E7 RID: 4327
		internal class StsBouncerWatchEntry : IEquatable<StsBouncerState.StsBouncerWatchEntry>
		{
			// Token: 0x170034A1 RID: 13473
			// (get) Token: 0x0600AE1E RID: 44574 RVA: 0x0046047F File Offset: 0x0045E67F
			// (set) Token: 0x0600AE1F RID: 44575 RVA: 0x00460487 File Offset: 0x0045E687
			public long TimeOfWatchStart { get; set; }

			// Token: 0x170034A2 RID: 13474
			// (get) Token: 0x0600AE20 RID: 44576 RVA: 0x00460490 File Offset: 0x0045E690
			// (set) Token: 0x0600AE21 RID: 44577 RVA: 0x00460498 File Offset: 0x0045E698
			public long TimeOfLastUpdate { get; set; }

			// Token: 0x170034A3 RID: 13475
			// (get) Token: 0x0600AE22 RID: 44578 RVA: 0x004604A1 File Offset: 0x0045E6A1
			// (set) Token: 0x0600AE23 RID: 44579 RVA: 0x004604A9 File Offset: 0x0045E6A9
			public long TimeOfLastRequest { get; set; }

			// Token: 0x170034A4 RID: 13476
			// (get) Token: 0x0600AE24 RID: 44580 RVA: 0x004604B2 File Offset: 0x0045E6B2
			// (set) Token: 0x0600AE25 RID: 44581 RVA: 0x004604BA File Offset: 0x0045E6BA
			public string Key { get; set; }

			// Token: 0x170034A5 RID: 13477
			// (get) Token: 0x0600AE26 RID: 44582 RVA: 0x004604C3 File Offset: 0x0045E6C3
			// (set) Token: 0x0600AE27 RID: 44583 RVA: 0x004604CB File Offset: 0x0045E6CB
			public long KnowledgeTimestamp { get; set; }

			// Token: 0x170034A6 RID: 13478
			// (get) Token: 0x0600AE28 RID: 44584 RVA: 0x004604D4 File Offset: 0x0045E6D4
			// (set) Token: 0x0600AE29 RID: 44585 RVA: 0x004604DC File Offset: 0x0045E6DC
			public long SyncCount { get; set; }

			// Token: 0x170034A7 RID: 13479
			// (get) Token: 0x0600AE2A RID: 44586 RVA: 0x004604E5 File Offset: 0x0045E6E5
			// (set) Token: 0x0600AE2B RID: 44587 RVA: 0x004604ED File Offset: 0x0045E6ED
			public long SyncAttemptCount { get; set; }

			// Token: 0x0600AE2C RID: 44588 RVA: 0x004604F8 File Offset: 0x0045E6F8
			public StsBouncerWatchEntry(string key, long knowledgeTimestamp)
			{
				long ticks = DateTime.UtcNow.Ticks;
				this.InitEntryState(ticks, ticks, ticks, key, knowledgeTimestamp, 1L, 1L);
			}

			// Token: 0x0600AE2D RID: 44589 RVA: 0x00460528 File Offset: 0x0045E728
			private void InitEntryState(long timeOfWatchStart, long timeOfLastUpdate, long timeOfLastRequest, string key, long knowledgeTimestamp, long syncCount, long syncAttemptCount)
			{
				this.TimeOfWatchStart = timeOfWatchStart;
				this.TimeOfLastUpdate = timeOfLastUpdate;
				this.TimeOfLastRequest = timeOfLastRequest;
				this.Key = key;
				this.KnowledgeTimestamp = knowledgeTimestamp;
				this.SyncCount = syncCount;
				this.SyncAttemptCount = syncAttemptCount;
			}

			// Token: 0x0600AE2E RID: 44590 RVA: 0x0046055F File Offset: 0x0045E75F
			public StsBouncerWatchEntry(long timeOfWatchStart, long timeOfLastUpdate, long timeOfLastRequest, string key, long knowledgeTimestamp, long syncCount, long syncAttemptCount)
			{
				this.InitEntryState(timeOfWatchStart, timeOfLastUpdate, timeOfLastRequest, key, knowledgeTimestamp, syncCount, syncAttemptCount);
			}

			// Token: 0x0600AE2F RID: 44591 RVA: 0x00460578 File Offset: 0x0045E778
			public bool Equals(StsBouncerState.StsBouncerWatchEntry bouncerWatchEntryOther)
			{
				return bouncerWatchEntryOther.Key == this.Key && bouncerWatchEntryOther.KnowledgeTimestamp == this.KnowledgeTimestamp;
			}
		}

		// Token: 0x020010E8 RID: 4328
		private class StsBouncerStateElement : SerializationElementManual
		{
			// Token: 0x0600AE30 RID: 44592 RVA: 0x004605A0 File Offset: 0x0045E7A0
			public static StsBouncerState.StsBouncerStateElement Read(Atom atom, ulong offset = 0UL)
			{
				if (atom == null)
				{
					throw new ArgumentNullException();
				}
				CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom, offset, 4096);
				StsBouncerState.StsBouncerStateElement stsBouncerStateElement = new StsBouncerState.StsBouncerStateElement();
				stsBouncerStateElement.ReadFromReader(new BinarySerializationReader(cobaltBinaryReader));
				return stsBouncerStateElement;
			}

			// Token: 0x0600AE31 RID: 44593 RVA: 0x004605DB File Offset: 0x0045E7DB
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
			}

			// Token: 0x0600AE32 RID: 44594 RVA: 0x004605DD File Offset: 0x0045E7DD
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
			}
		}

		// Token: 0x020010E9 RID: 4329
		private class StsBouncerSlotsElement : SerializationElementManual
		{
			// Token: 0x0600AE34 RID: 44596 RVA: 0x004605E7 File Offset: 0x0045E7E7
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
			}

			// Token: 0x0600AE35 RID: 44597 RVA: 0x004605E9 File Offset: 0x0045E7E9
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
			}
		}

		// Token: 0x020010EA RID: 4330
		private class StsBouncerSlotElement : SerializationElementManual
		{
			// Token: 0x170034A8 RID: 13480
			// (get) Token: 0x0600AE37 RID: 44599 RVA: 0x004605F3 File Offset: 0x0045E7F3
			// (set) Token: 0x0600AE38 RID: 44600 RVA: 0x004605FB File Offset: 0x0045E7FB
			public ulong MrtId { get; set; }

			// Token: 0x170034A9 RID: 13481
			// (get) Token: 0x0600AE39 RID: 44601 RVA: 0x00460604 File Offset: 0x0045E804
			// (set) Token: 0x0600AE3A RID: 44602 RVA: 0x0046060C File Offset: 0x0045E80C
			public ulong SlotAllocationTickTime { get; set; }

			// Token: 0x0600AE3B RID: 44603 RVA: 0x00460615 File Offset: 0x0045E815
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.MrtId);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.SlotAllocationTickTime);
			}

			// Token: 0x0600AE3C RID: 44604 RVA: 0x00460648 File Offset: 0x0045E848
			private ulong SizeItemGroup()
			{
				ulong num = 0UL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.MrtId);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(this.SlotAllocationTickTime);
			}

			// Token: 0x0600AE3D RID: 44605 RVA: 0x00460678 File Offset: 0x0045E878
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0)
				{
					return;
				}
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.MrtId = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.SlotAllocationTickTime = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}

		// Token: 0x020010EB RID: 4331
		private class StsBouncerWatchListElement : SerializationElementManual
		{
			// Token: 0x0600AE3F RID: 44607 RVA: 0x004606C0 File Offset: 0x0045E8C0
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
			}

			// Token: 0x0600AE40 RID: 44608 RVA: 0x004606C2 File Offset: 0x0045E8C2
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
			}
		}

		// Token: 0x020010EC RID: 4332
		private class StsBouncerWatchEntryElement : SerializationElementManual
		{
			// Token: 0x170034AA RID: 13482
			// (get) Token: 0x0600AE42 RID: 44610 RVA: 0x004606CC File Offset: 0x0045E8CC
			// (set) Token: 0x0600AE43 RID: 44611 RVA: 0x004606D4 File Offset: 0x0045E8D4
			public ulong TimeOfWatchStart { get; set; }

			// Token: 0x170034AB RID: 13483
			// (get) Token: 0x0600AE44 RID: 44612 RVA: 0x004606DD File Offset: 0x0045E8DD
			// (set) Token: 0x0600AE45 RID: 44613 RVA: 0x004606E5 File Offset: 0x0045E8E5
			public ulong TimeOfLastUpdate { get; set; }

			// Token: 0x170034AC RID: 13484
			// (get) Token: 0x0600AE46 RID: 44614 RVA: 0x004606EE File Offset: 0x0045E8EE
			// (set) Token: 0x0600AE47 RID: 44615 RVA: 0x004606F6 File Offset: 0x0045E8F6
			public ulong TimeOfLastRequest { get; set; }

			// Token: 0x170034AD RID: 13485
			// (get) Token: 0x0600AE48 RID: 44616 RVA: 0x004606FF File Offset: 0x0045E8FF
			// (set) Token: 0x0600AE49 RID: 44617 RVA: 0x00460707 File Offset: 0x0045E907
			public string Key { get; set; }

			// Token: 0x170034AE RID: 13486
			// (get) Token: 0x0600AE4A RID: 44618 RVA: 0x00460710 File Offset: 0x0045E910
			// (set) Token: 0x0600AE4B RID: 44619 RVA: 0x00460718 File Offset: 0x0045E918
			public ulong KnowledgeTimestamp { get; set; }

			// Token: 0x170034AF RID: 13487
			// (get) Token: 0x0600AE4C RID: 44620 RVA: 0x00460721 File Offset: 0x0045E921
			// (set) Token: 0x0600AE4D RID: 44621 RVA: 0x00460729 File Offset: 0x0045E929
			public ulong SyncCount { get; set; }

			// Token: 0x170034B0 RID: 13488
			// (get) Token: 0x0600AE4E RID: 44622 RVA: 0x00460732 File Offset: 0x0045E932
			// (set) Token: 0x0600AE4F RID: 44623 RVA: 0x0046073A File Offset: 0x0045E93A
			public ulong SyncAttemptCount { get; set; }

			// Token: 0x0600AE50 RID: 44624 RVA: 0x00460744 File Offset: 0x0045E944
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.TimeOfWatchStart);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.TimeOfLastUpdate);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.TimeOfLastRequest);
				StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.Key);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.KnowledgeTimestamp);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.SyncCount);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.SyncAttemptCount);
			}

			// Token: 0x0600AE51 RID: 44625 RVA: 0x004607D8 File Offset: 0x0045E9D8
			private ulong SizeItemGroup()
			{
				ulong num = 0UL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.TimeOfWatchStart);
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.TimeOfLastUpdate);
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.TimeOfLastRequest);
				num += StringBinarySerializer.GetBinarySerializedSize(this.Key);
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.KnowledgeTimestamp);
				num += UInt64BinarySerializer.GetBinarySerializedSize(this.SyncCount);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(this.SyncAttemptCount);
			}

			// Token: 0x0600AE52 RID: 44626 RVA: 0x0046084C File Offset: 0x0045EA4C
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0)
				{
					return;
				}
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.TimeOfWatchStart = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.TimeOfLastUpdate = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.TimeOfLastRequest = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.Key = StringBinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.KnowledgeTimestamp = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.SyncCount = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.SyncAttemptCount = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}

		// Token: 0x020010ED RID: 4333
		private class StsBouncerTimeoutElement : SerializationElementManual
		{
			// Token: 0x170034B1 RID: 13489
			// (get) Token: 0x0600AE54 RID: 44628 RVA: 0x00460902 File Offset: 0x0045EB02
			// (set) Token: 0x0600AE55 RID: 44629 RVA: 0x0046090A File Offset: 0x0045EB0A
			public ulong TickTimeOfLastBouncableMrt { get; set; }

			// Token: 0x0600AE56 RID: 44630 RVA: 0x00460913 File Offset: 0x0045EB13
			public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
			{
				binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.TickTimeOfLastBouncableMrt);
			}

			// Token: 0x0600AE57 RID: 44631 RVA: 0x00460934 File Offset: 0x0045EB34
			private ulong SizeItemGroup()
			{
				ulong num = 0UL;
				return num + UInt64BinarySerializer.GetBinarySerializedSize(this.TickTimeOfLastBouncableMrt);
			}

			// Token: 0x0600AE58 RID: 44632 RVA: 0x00460954 File Offset: 0x0045EB54
			protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
			{
				if (groupId != 0)
				{
					return;
				}
				if (reader.LogicalPosition >= positionEndOfAttributeGroup)
				{
					return;
				}
				this.TickTimeOfLastBouncableMrt = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}
}
