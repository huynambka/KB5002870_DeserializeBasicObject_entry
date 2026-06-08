using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AbsBlobStore.AllMetrics;
using AbsBlobStore.Migration;
using AzureJobs.Configuration;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.Processor;
using AzureJobs.RemoteFunctions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB4 RID: 8116
	internal sealed class AbsHostServices : HostServices
	{
		// Token: 0x06014044 RID: 81988 RVA: 0x007BF234 File Offset: 0x007BD434
		static AbsHostServices()
		{
			HostServices.Singleton = AbsHostServices.Instance;
		}

		// Token: 0x06014045 RID: 81989 RVA: 0x007BF2B8 File Offset: 0x007BD4B8
		private AbsHostServices()
		{
		}

		// Token: 0x17006063 RID: 24675
		// (get) Token: 0x06014046 RID: 81990 RVA: 0x007BF2C0 File Offset: 0x007BD4C0
		public static AbsHostServices Instance
		{
			get
			{
				return AbsHostServices._lazy.Value;
			}
		}

		// Token: 0x17006064 RID: 24676
		// (get) Token: 0x06014047 RID: 81991 RVA: 0x007BF2CC File Offset: 0x007BD4CC
		public sealed override bool IsAbsBlobCacheEnabled
		{
			get
			{
				return !this.IsKillSwitchActivated(Utils.KillSwitchBlobCacheMetrics, "2/12/2018", "Abs_BlobCacheMetrics") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableAbsBlobCaching);
			}
		}

		// Token: 0x17006065 RID: 24677
		// (get) Token: 0x06014048 RID: 81992 RVA: 0x007BF2F1 File Offset: 0x007BD4F1
		public override bool UseAzureClientSDK
		{
			get
			{
				return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseAzureBlobStoreRESTApi);
			}
		}

		// Token: 0x17006066 RID: 24678
		// (get) Token: 0x06014049 RID: 81993 RVA: 0x007BF300 File Offset: 0x007BD500
		public string CurrentLocatorFilter
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "___{0}{1}%", new object[]
				{
					";",
					AbsHostServices.GetCurrentContentAbsStore().LocatorPrefix
				});
			}
		}

		// Token: 0x0601404A RID: 81994 RVA: 0x007BF339 File Offset: 0x007BD539
		public override bool IsKillSwitchActivated(Guid killSwitchId, string lastModifiedDate, string label)
		{
			return SPKillSwitch.IsActivated(killSwitchId, lastModifiedDate, label);
		}

		// Token: 0x17006067 RID: 24679
		// (get) Token: 0x0601404B RID: 81995 RVA: 0x007BF344 File Offset: 0x007BD544
		public override byte[] HostRuntimeConfigLocatorBytes
		{
			get
			{
				if (this._hostRuntimeConfigBytes != null)
				{
					return this._hostRuntimeConfigBytes;
				}
				byte[] localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<byte[]>(SPAzureBlobRuntimeConfigLocatorBase.RegKeyLocation, "AzureBlobRuntimeConfigLocatorEx", null);
				if (localMachineRegistryValue != null)
				{
					this._hostRuntimeConfigBytes = Utils.GetDecryptedHostRuntimeConfigLocatorBytesForODB(localMachineRegistryValue);
				}
				return this._hostRuntimeConfigBytes;
			}
		}

		// Token: 0x0601404C RID: 81996 RVA: 0x007BF388 File Offset: 0x007BD588
		private ULSTraceLevel UlsFromAbsBlobStoreLevel(Log.Level level)
		{
			switch (level)
			{
			case Log.Level.Critical:
				return ULSTraceLevel.Unexpected;
			case Log.Level.Error:
			case Log.Level.Warning:
				return ULSTraceLevel.Monitorable;
			case Log.Level.Info:
				return ULSTraceLevel.Medium;
			case Log.Level.Verbose:
				return ULSTraceLevel.Verbose;
			case Log.Level.VerboseEx:
				return ULSTraceLevel.VerboseEx;
			case Log.Level.Max:
				return ULSTraceLevel.VerboseEx;
			default:
				return ULSTraceLevel.High;
			}
		}

		// Token: 0x0601404D RID: 81997 RVA: 0x007BF3D5 File Offset: 0x007BD5D5
		public override bool IsLoggingLevelEnabled(Log.Level level)
		{
			return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Abs, this.UlsFromAbsBlobStoreLevel(level));
		}

		// Token: 0x0601404E RID: 81998 RVA: 0x007BF3E8 File Offset: 0x007BD5E8
		public sealed override void WriteToCounter(ErrorCodes counterKey, long increment)
		{
			if (increment <= 0L)
			{
				return;
			}
			switch (counterKey)
			{
			case ErrorCodes.NearBlobRequestThrottle:
				ULS.PerfmonIncrement(PCID.ABSNearBlobRequestThrottle, increment);
				return;
			case ErrorCodes.FarBlobRequestThrottle:
				ULS.PerfmonIncrement(PCID.ABSFarBlobRequestThrottle, increment);
				return;
			case ErrorCodes.AlternateCredentialsMissing:
				break;
			case ErrorCodes.NearAzureStorageServiceGenericError:
			case ErrorCodes.FarAzureStorageServiceGenericError:
				ULS.PerfmonIncrement(PCID.ABSAzStorServiceError, increment);
				break;
			default:
				return;
			}
		}

		// Token: 0x0601404F RID: 81999 RVA: 0x007BF43E File Offset: 0x007BD63E
		public sealed override void WriteToLog(Log.Level level, string message)
		{
			this.WriteToLogTag(5628233U, Log.Tag.BlobStore, level, message);
		}

		// Token: 0x06014050 RID: 82000 RVA: 0x007BF450 File Offset: 0x007BD650
		public sealed override void WriteToLogTag(uint tagId, Log.Tag tag, Log.Level level, string message)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("|");
			stringBuilder.Append(message);
			ULSCat ulscat = ULSCat.msoulscat_WSS_Abs;
			if (tag == Log.Tag.Migration)
			{
				ulscat = ULSCat.msoulscat_WSS_Migration;
			}
			ULS.SendTraceTag(tagId, ulscat, this.UlsFromAbsBlobStoreLevel(level), stringBuilder.ToString());
		}

		// Token: 0x06014051 RID: 82001 RVA: 0x007BF4A0 File Offset: 0x007BD6A0
		public override void WriteConciseLogTag(uint tagId, HostRequestMetrics metrics)
		{
			try
			{
				this.WriteToLogTag(tagId, Log.Level.Info, string.Format(CultureInfo.InvariantCulture, "AbsConcise: {0}", new object[] { metrics }));
				if (metrics.GetBlobsCount != 0 || metrics.WriteBlobsCount != 0 || metrics.DeleteBlobsCount != 0L)
				{
					ABSConciseLog absconciseLog = new ABSConciseLog(metrics.PartitionKey, metrics.GetBlobsElapsedTime, metrics.WriteBlobsElapsedTime, metrics.GetBlobsExecutionTime, metrics.WriteBlobsExecutionTime, metrics.GetBlobsCPUCycles, metrics.WriteBlobsCPUCycles, metrics.EncryptionTime, metrics.EncryptionCycles, metrics.DecryptionTime, metrics.DecryptionCycles, metrics.GetBlobsCount, metrics.GetBlobsSuccessCount, metrics.WriteBlobsCount, metrics.WriteBlobsSuccessCount, metrics.GetBlobsBytesSuccess, metrics.WriteBlobsBytesSuccess, metrics.TotalCancelledReadCount, metrics.CancelledNearReadCount, metrics.DeleteBlobsElapsedTime, metrics.DeleteBlobsCount, metrics.DeleteBlobsSuccessCount, metrics.GetDeletedBlobsCount, metrics.GetBlobGroupsCount, metrics.GetBlobGroupsSuccessCount, metrics.WriteBlobGroupsCount, metrics.WriteBlobGroupsSuccessCount, metrics.ApplySiteKeyForGetBlobExecutionTime, metrics.ApplySiteKeyForWriteBlobExecutionTime, metrics.SiteKeyConfigLoadTimeForGetBlob, metrics.SiteKeyConfigLoadTimeForWriteBlob, metrics.WriteFarBlobsExecutionTime, metrics.GetBlobsAwaitTime, metrics.WriteBlobsAwaitTime, metrics.GetBlobsFirstByteTime, metrics.WriteBlobsFirstByteTime, metrics.ValidateBlobGroupsCount, metrics.ValidateBlobGroupsSuccessCount, metrics.ValidateBlobsElapsedTime, metrics.DeleteBlobScheduledCount);
					absconciseLog.WriteLog();
					if (!this.IsKillSwitchActivated(Utils.KillSwitchBlobCacheMetrics, "2/12/2018", "Abs_BlobCacheMetrics") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableAbsBlobCacheLogging) && metrics.BlobsCacheMetrics != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						int num = 0;
						foreach (KeyValuePair<string, AbsBlobsCacheTimer.AbsBlobsCacheMetrics> keyValuePair in metrics.BlobsCacheMetrics)
						{
							if (num > 3000)
							{
								stringBuilder.Append("Data Logging Limit Reached");
								break;
							}
							stringBuilder.Append(Utils.GetShortIdForLog(keyValuePair.Key));
							stringBuilder.Append(',');
							stringBuilder.Append(keyValuePair.Value.CacheHit);
							stringBuilder.Append(',');
							stringBuilder.Append(keyValuePair.Value.CacheGetRequestCancelled);
							stringBuilder.Append(',');
							stringBuilder.Append(keyValuePair.Value.SizeInBytes);
							stringBuilder.Append(',');
							stringBuilder.Append(keyValuePair.Value.CacheRTT);
							stringBuilder.Append(';');
							num++;
						}
						ULS.SendTraceTag(36542482U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "{0}", new object[] { stringBuilder.ToString() });
					}
					if (metrics.GetBlobsElapsedTime > 0L)
					{
						ULS.PerfmonIncrement(PCID.ABSBlobsReadBytesPerSecond, 1000L * metrics.GetBlobsBytesSuccess / metrics.GetBlobsElapsedTime);
					}
					if (metrics.WriteBlobsElapsedTime > 0L)
					{
						ULS.PerfmonIncrement(PCID.ABSBlobsWriteBytesPerSecond, 1000L * metrics.WriteBlobsBytesSuccess / metrics.WriteBlobsElapsedTime);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5826079U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "There was an exception thrown when trying to log ABS Concise Log, {0}", new object[] { ex });
			}
		}

		// Token: 0x06014052 RID: 82002 RVA: 0x007BF7E0 File Offset: 0x007BD9E0
		public override void WriteMetricDataPerformanceCounter(MetricsType metricType, long value, long threshold)
		{
			if (value > threshold)
			{
				switch (metricType)
				{
				case MetricsType.GetBlobsExecution:
					ULS.PerfmonIncrement(PCID.ABSBlobReadsOverPerfThreshold, 1L);
					return;
				case MetricsType.GetBlobsElapsed:
					break;
				case MetricsType.WriteBlobsExecution:
					ULS.PerfmonIncrement(PCID.ABSBlobWritesOverPerfThreshold, 1L);
					return;
				default:
					return;
				}
			}
			else
			{
				switch (metricType)
				{
				case MetricsType.GetBlobsExecution:
					ULS.PerfmonIncrement(PCID.ABSBlobReadsUnderPerfThreshold, 1L);
					return;
				case MetricsType.GetBlobsElapsed:
					break;
				case MetricsType.WriteBlobsExecution:
					ULS.PerfmonIncrement(PCID.ABSBlobWritesUnderPerfThreshold, 1L);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06014053 RID: 82003 RVA: 0x007BF84E File Offset: 0x007BDA4E
		public override Guid StartLoggingCorrelationId(Guid id)
		{
			if (ULS.CorrelationGetVisibleID() == Guid.Empty)
			{
				ULS.CorrelationStart(id);
				return id;
			}
			return Guid.Empty;
		}

		// Token: 0x06014054 RID: 82004 RVA: 0x007BF86E File Offset: 0x007BDA6E
		public override void EndLoggingCorrelationId()
		{
			ULS.CorrelationEnd();
		}

		// Token: 0x06014055 RID: 82005 RVA: 0x007BF875 File Offset: 0x007BDA75
		public override Stream AllocateTemporaryStream(int initialCapacity)
		{
			return SPUtility.CreateCoordinatedStreamBuffer((long)initialCapacity);
		}

		// Token: 0x06014056 RID: 82006 RVA: 0x007BF880 File Offset: 0x007BDA80
		public override Stream AllocateTemporaryStream(int initialCapacity, DisposalEscrow disposalEscrow)
		{
			Stream stream = this.AllocateTemporaryStream(initialCapacity);
			if (disposalEscrow != null)
			{
				disposalEscrow.Add(stream);
			}
			else if (PushDisposalEscrow.Current != null)
			{
				PushDisposalEscrow.Current.Add(stream);
			}
			return stream;
		}

		// Token: 0x06014057 RID: 82007 RVA: 0x007BF8B4 File Offset: 0x007BDAB4
		internal static BlobStore GetCurrentContentAbsStore()
		{
			try
			{
				using (AbsHostServices.s_AbsStoreLock.AcquireReaderLock())
				{
					if (AbsHostServices.s_AbsStoreIsCurrent)
					{
						return AbsHostServices.s_AbsStore;
					}
					lock (AbsHostServices._syncRoot)
					{
						if (AbsHostServices.s_AbsStoreIsCurrent)
						{
							return AbsHostServices.s_AbsStore;
						}
						AbsHostServices.s_AbsStore = AbsHostServices.CreateAbsStoreUsingRuntimeConfig(ULS.CorrelationGetVisibleID());
						AbsHostServices.s_AbsStoreIsCurrent = true;
						try
						{
							MigrationConfig migrationConfig = AbsHostServices.GetMigrationConfig();
							string poolId = MigProvUtils.GetPoolId(DateTime.UtcNow.Date.AddMonths(1));
							if (!migrationConfig.ProvisioningPools.ContainsKey(poolId))
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Will run out of provisioning pools soon. Should have the next month pool {0}", new object[] { poolId }));
							}
						}
						catch (InvalidOperationException ex)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Error loading migration config : {0}", new object[] { ex });
							ULS.SendTraceTag(18903327U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text);
							HostServices.Singleton.RaiseEscalation("SpoMigrationConfigUnavailable", "MigrationConfigUnavailable", "Migration config is not configured properly for this farm. Make sure Abs runtime config is deployed." + text);
						}
					}
				}
				ULS.SendTraceTag(6608340U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Successfully updated the ABS blob store.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4989889U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Error getting the current ABS blob store. {0}", new object[] { ex2 });
			}
			return AbsHostServices.s_AbsStore;
		}

		// Token: 0x06014058 RID: 82008 RVA: 0x007BFA98 File Offset: 0x007BDC98
		private static BlobStore CreateAbsStoreUsingRuntimeConfig(Guid requestId)
		{
			try
			{
				BlobStore blobStore = BlobStoreUtils.CreateBlobStoreUsingRuntimeConfig(requestId);
				ULS.SendTraceTag(22333460U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Verbose, "Created ABS blob store using runtime config. Verifying pool.");
				AbsContainerPoolPair storagePool = AbsHostServices.Instance.GetAbsRuntimeConfig(requestId).StoragePool;
				if (!AbsHostServices.Instance.ValidatePoolSize(storagePool))
				{
					return null;
				}
				AbsHostServices.Instance.m_HostContainerPools = storagePool;
				AbsHostServices.Instance.UpdateCredentialPerformanceCounter();
				ULS.SendTraceTag(22333461U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Pool verified, using ABS blob store from runtime config");
				return blobStore;
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Could not get ABS blob store from runtime config. Error: {0}", new object[] { ex });
				if (ex is OutOfMemoryException || (ex.InnerException != null && ex.InnerException is OutOfMemoryException))
				{
					ULS.SendTraceTag(22333462U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, text);
				}
				else
				{
					ULS.SendTraceTag(36790538U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
					HostServices.Singleton.RaiseEscalation("AbsStoreUnavailable", "AbsStoreUnavailable", text);
				}
			}
			return null;
		}

		// Token: 0x06014059 RID: 82009 RVA: 0x007BFBA8 File Offset: 0x007BDDA8
		internal RequestConditions GetRequestConditions()
		{
			return null;
		}

		// Token: 0x0601405A RID: 82010 RVA: 0x007BFBB8 File Offset: 0x007BDDB8
		private bool ValidatePoolSize(AbsContainerPoolPair storagePool)
		{
			if (this.m_HostContainerPools == null)
			{
				return true;
			}
			int num = this.m_HostContainerPools.PrimaryPool.Containers.Count<AbsContainer>();
			int num2 = storagePool.PrimaryPool.Containers.Count<AbsContainer>();
			if (num2 >= num)
			{
				return true;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "Invalid cred configuration [NewStoragePoolSize={0}] is less than [CurrentPoolSize={1}]", new object[] { num2, num });
			ULS.SendTraceTag(22333463U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
			base.RaiseEscalation("AbsCredentialsInvalidPoolSize", "AbsCredentialsInvalidPoolSize", text);
			return false;
		}

		// Token: 0x0601405B RID: 82011 RVA: 0x007BFC4A File Offset: 0x007BDE4A
		internal static AbsMetricsProvider CreateAbsMetricsProvider(Guid requestId, string partionKey)
		{
			return new AbsMetricsProvider(requestId, partionKey);
		}

		// Token: 0x0601405C RID: 82012 RVA: 0x007BFC53 File Offset: 0x007BDE53
		public override AbsContainerPoolPair GetHostContainers()
		{
			return this.m_HostContainerPools;
		}

		// Token: 0x0601405D RID: 82013 RVA: 0x007BFC5C File Offset: 0x007BDE5C
		internal void OnCredentialChanged(string name)
		{
			try
			{
				using (AbsHostServices.s_AbsStoreLock.AcquireWriterLock())
				{
					AbsHostServices.s_AbsStoreIsCurrent = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4989890U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An error occured during AbsHostServices::OnCredentialChanged. The following information was provided with this error: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0601405E RID: 82014 RVA: 0x007BFCD0 File Offset: 0x007BDED0
		internal void OnConfigChanged(byte[] locatorBytes)
		{
			this._hostRuntimeConfigBytes = locatorBytes;
			this.OnCredentialChanged(null);
		}

		// Token: 0x0601405F RID: 82015 RVA: 0x007BFCE0 File Offset: 0x007BDEE0
		private void UpdateCredentialPerformanceCounter()
		{
			try
			{
				if (SPSecurity.CurrentProcessIsWebServer())
				{
					double num = Math.Min(this.GetMinHoursUntilExpiration(this.m_HostContainerPools.PrimaryPool), this.GetMinHoursUntilExpiration(this.m_HostContainerPools.DRPool));
					double num2 = 96.0;
					double num3 = 240.0;
					double num4 = 480.0;
					num2 -= (double)(SPServer.Local.EncodedServerId % 24);
					num3 -= (double)(SPServer.Local.EncodedServerId % 24);
					num4 -= (double)(SPServer.Local.EncodedServerId % 24);
					if (num < num2)
					{
						base.RaiseEscalation("AzureBlobSASFourDaysLeft", "There are less than 4 days left on the SAS in a Content Farm.", "You should call Push-AbsRuntimeConfig for this farm, and soon.");
					}
					else if (num < num3)
					{
						base.RaiseEscalation("AzureBlobSASTenDaysLeft", "There are less than 10 days left on the SAS in a Content Farm.", "You should call Push-AbsRuntimeConfig for this farm, and soon.");
					}
					else if (num < num4)
					{
						base.RaiseEscalation("AzureBlobSASTwentyDaysLeft", "There are less than 20 days left on the SAS in a Content Farm.", "You should call Push-AbsRuntimeConfig for this farm, and soon.");
					}
					ULS.PerfmonSet(PCID.ABSBlobTimeUntilExpirationHours, Convert.ToInt64(num));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7484353U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An Exception was thrown when updating the Performance counter on SAS Expiration {0}", new object[] { ex });
			}
		}

		// Token: 0x06014060 RID: 82016 RVA: 0x007C0048 File Offset: 0x007BE248
		public override void RaiseEscalation(string absAlertTypeId, string alertTitle, string alertDescription, string alertSuppressionKey, Dictionary<string, string> alertProperties, bool throwException)
		{
			try
			{
				Guid correlationId = ULS.CorrelationGetVisibleID();
				Task.Run(delegate
				{
					try
					{
						if (this.ShouldAlert(absAlertTypeId))
						{
							if (alertProperties == null)
							{
								alertProperties = new Dictionary<string, string>();
							}
							alertProperties["Escalation_ULSCorrelationId"] = correlationId.ToString();
							string text = null;
							try
							{
								Guid guid;
								if (alertProperties.TryGetValue("SiteId", out text) && Guid.TryParse(text, out guid))
								{
									if (!SPKillSwitch.IsActivated(new Guid("B1459F28-7D50-4503-80E3-DF90C9678539"), "04/10/2018", "SNAP_Add_SiteStateToEscalation"))
									{
										Dictionary<string, string> databaseAlertPropertiesForSiteId = AbsHostServices.GetDatabaseAlertPropertiesForSiteId(guid);
										if (databaseAlertPropertiesForSiteId == null || databaseAlertPropertiesForSiteId.Count <= 0)
										{
											goto IL_013F;
										}
										using (Dictionary<string, string>.Enumerator enumerator = databaseAlertPropertiesForSiteId.GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												KeyValuePair<string, string> keyValuePair = enumerator.Current;
												alertProperties[keyValuePair.Key] = keyValuePair.Value;
											}
											goto IL_013F;
										}
									}
									SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(guid);
									alertProperties["DatabaseName"] = ((spdatabaseFromSiteId == null) ? "Unknown" : spdatabaseFromSiteId.Name);
								}
								IL_013F:;
							}
							finally
							{
								SPOSmartMonitoring.CreateAlert("Microsoft.Online.SharePoint.SmartMonitor.Monitors." + absAlertTypeId, alertTitle, alertDescription, alertSuppressionKey, alertProperties);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(8980626U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An Exception was thrown when raising escalation [AlertTypeId={0}] [AlertTitle={1}] {2}", new object[] { absAlertTypeId, alertTitle, ex2 });
					}
				}).ConfigureAwait(false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8980625U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An Exception was thrown when creating thread for raising escalation [AlertTypeId={0}] [AlertTitle={1}] {2}", new object[] { absAlertTypeId, alertTitle, ex });
			}
		}

		// Token: 0x06014061 RID: 82017 RVA: 0x007C0100 File Offset: 0x007BE300
		private double GetMinHoursUntilExpiration(AbsContainerPool pool)
		{
			double num = double.MaxValue;
			DateTime utcNow = DateTime.UtcNow;
			foreach (AbsContainer absContainer in pool.Containers)
			{
				DateTime readExpiration = absContainer.ReadExpiration;
				DateTime writeExpiration = absContainer.WriteExpiration;
				string text = absContainer.Uri.ForLog();
				ULS.SendTraceTag(7484354U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Currently for the container: {0} , Expiration Dates are Read: {1} and Write: {2}", new object[] { text, readExpiration, writeExpiration });
				if ((readExpiration - utcNow).TotalHours < num)
				{
					num = (readExpiration - utcNow).TotalHours;
				}
				if ((writeExpiration - utcNow).TotalHours < num)
				{
					num = (writeExpiration - utcNow).TotalHours;
				}
			}
			return num;
		}

		// Token: 0x06014062 RID: 82018 RVA: 0x007C0204 File Offset: 0x007BE404
		internal static SPProvisionedMigrationContainersInfo GetContainer(Guid tenantID)
		{
			MigrationConfig migrationConfig = AbsHostServices.GetMigrationConfig();
			MigrationProvisioning migrationProvisioning = new MigrationProvisioning(migrationConfig, tenantID);
			ProvisionedMigrationContainersInfo provisionedMigrationContainersInfo = migrationProvisioning.ProvisionContainer(DateTime.UtcNow, 10);
			if (provisionedMigrationContainersInfo == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not allocate containers after {0} attempts", new object[] { 10 }));
			}
			return new SPProvisionedMigrationContainersInfo
			{
				DataContainerUri = MigProvUtils.GetResourceSasUri(migrationConfig.AzureServiceType, ProvisionedResourceType.MigrationContainers, provisionedMigrationContainersInfo.DataContainer.AccountName, provisionedMigrationContainersInfo.DataContainer.ResourceName, provisionedMigrationContainersInfo.DataContainer.SasToken),
				MetadataContainerUri = MigProvUtils.GetResourceSasUri(migrationConfig.AzureServiceType, ProvisionedResourceType.MigrationContainers, provisionedMigrationContainersInfo.MetadataContainer.AccountName, provisionedMigrationContainersInfo.MetadataContainer.ResourceName, provisionedMigrationContainersInfo.MetadataContainer.SasToken),
				EncryptionKey = provisionedMigrationContainersInfo.EncryptionKey
			};
		}

		// Token: 0x06014063 RID: 82019 RVA: 0x007C02D4 File Offset: 0x007BE4D4
		internal static SPProvisionedMigrationQueueInfo GetQueue(Guid tenantID)
		{
			MigrationConfig migrationConfig = AbsHostServices.GetMigrationConfig();
			MigrationProvisioning migrationProvisioning = new MigrationProvisioning(migrationConfig, tenantID);
			ProvisionedMigrationQueueInfo provisionedMigrationQueueInfo = migrationProvisioning.ProvisionQueue(DateTime.UtcNow, 10);
			if (provisionedMigrationQueueInfo == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not allocate queue after {0} attempts", new object[] { 10 }));
			}
			return new SPProvisionedMigrationQueueInfo
			{
				JobQueueUri = MigProvUtils.GetResourceSasUri(migrationConfig.AzureServiceType, ProvisionedResourceType.JobQueue, provisionedMigrationQueueInfo.JobQueue.AccountName, provisionedMigrationQueueInfo.JobQueue.ResourceName, provisionedMigrationQueueInfo.JobQueue.SasToken)
			};
		}

		// Token: 0x06014064 RID: 82020 RVA: 0x007C0364 File Offset: 0x007BE564
		internal static SPOResourceMetadataResult CheckSPOResourceMetadata(Guid tenantID, Uri contentSas, Uri metadataSas, byte[] key, Uri queueSas, DateTime month)
		{
			SPOResourceMetadataResult sporesourceMetadataResult;
			try
			{
				MigrationConfig migrationConfig = AbsHostServices.GetMigrationConfig();
				sporesourceMetadataResult = MigProvUtils.CheckSPOResourceMetadata(tenantID, contentSas, metadataSas, key, queueSas, migrationConfig, month);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(17962062U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Could not get MigrationConfig to check SPOResource metadata. Error: {0}", new object[] { ex });
				sporesourceMetadataResult = SPOResourceMetadataResult.None;
			}
			return sporesourceMetadataResult;
		}

		// Token: 0x06014065 RID: 82021 RVA: 0x007C03C0 File Offset: 0x007BE5C0
		private static ICredentials GetOAuthCredentialsForKeyVault(Guid siteId)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06014066 RID: 82022 RVA: 0x007C046C File Offset: 0x007BE66C
		internal static SPCustomerKeyStatusInfo InitializeTenantForBringYourOwnKey(Guid siteSubscriptionId, SPCustomerKeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			AbsHostServices.ValidateVaultParams(keyInfo.PrimaryKeyVault, "PrimaryKeyVault");
			AbsHostServices.ValidateVaultParams(keyInfo.SecondaryKeyVault, "SecondaryKeyVault");
			SPCustomerKeyStatusInfo spcustomerKeyStatusInfo2;
			try
			{
				Guid fundamentalSiteId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
				if (AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteId))
				{
					throw new SPException("Customer already onboarded for 'bring your own key' feature.");
				}
				string text = fundamentalSiteId.ToString("D");
				AbsHostServices.GetOAuthCredentialsForKeyVault(fundamentalSiteId);
				TenantKeyOperationErrorCode tenantKeyOperationErrorCode = TenantKeyOperationErrorCode.Unknown;
				TenantKeyOperationErrorCode tenantKeyOperationErrorCode2 = TenantKeyOperationErrorCode.Unknown;
				Guid guid = ULS.CorrelationGetVisibleID();
				Uri azureKeyVaultUri = AbsHostServices.GetAzureKeyVaultUri(keyInfo.PrimaryKeyVault, guid);
				Uri azureKeyVaultUri2 = AbsHostServices.GetAzureKeyVaultUri(keyInfo.SecondaryKeyVault, guid);
				using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
				{
					DecryptionInfo decryptionInfo = new DecryptionInfo(aesCryptoServiceProvider.Key, aesCryptoServiceProvider.IV);
					Tuple<TenantKeyOperationErrorCode, TenantKeyOperationErrorCode> result = SiteKeyStore.VerifyKeyVaultUrisAsync(guid, text, azureKeyVaultUri, azureKeyVaultUri2, decryptionInfo).ConfigureAwait(false).GetAwaiter()
						.GetResult();
					tenantKeyOperationErrorCode = result.Item1;
					tenantKeyOperationErrorCode2 = result.Item2;
				}
				if (tenantKeyOperationErrorCode != TenantKeyOperationErrorCode.Nil || tenantKeyOperationErrorCode2 != TenantKeyOperationErrorCode.Nil)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Could not verify KeyVault Uris for [Tenant={0}] [FundamentalSite={1}] [PrimaryResult={2}] [SecondaryResult={3}]", new object[] { siteSubscriptionId, fundamentalSiteId, tenantKeyOperationErrorCode, tenantKeyOperationErrorCode2 });
					ULS.SendTraceTag(23410755U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
					AbsHostServices.HandleTenantKeyException(tenantKeyOperationErrorCode, keyInfo.PrimaryKeyVault);
					AbsHostServices.HandleTenantKeyException(tenantKeyOperationErrorCode2, keyInfo.SecondaryKeyVault);
					throw new InvalidOperationException(text2);
				}
				ULS.SendTraceTag(21283794U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Verified KeyVault Uris for [Tenant={0}] [FundamentalSite={1}]", new object[] { siteSubscriptionId, fundamentalSiteId });
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				using (SPSite spsite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount))
				{
					if (AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteId))
					{
						throw new SPException("Customer already onboarded for 'bring your own key' feature.");
					}
					TenantKeyInfo tenantKeyInfo = null;
					try
					{
						tenantKeyInfo = currentContentAbsStore.SiteKeyStore.InitializeTenant(text, azureKeyVaultUri, azureKeyVaultUri2, guid);
					}
					catch (TenantKeyOperationException ex)
					{
						AbsHostServices.HandleTenantKeyException(ex.ErrorCode, keyInfo.PrimaryKeyVault);
					}
					SPCustomerKeyStatusInfo spcustomerKeyStatusInfo = new SPCustomerKeyStatusInfo
					{
						PrimaryKeyVaultUri = azureKeyVaultUri,
						SecondaryKeyVaultUri = azureKeyVaultUri2,
						Status = SPCustomerKeyStatus.Registering,
						RecoveryEnabled = tenantKeyInfo.HasRecoveryKey
					};
					if (AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite))
					{
						throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
					}
					Guid workItemId = Guid.Empty;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite2 = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount))
						{
							workItemId = spsite2.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType, SPOnboardTenantForBringYourOwnKeyJobDefinition.OnboardWorkItemSubType, fundamentalSiteId, Guid.Empty, 1, true, Guid.Empty, Guid.Empty, spsite2.RootWeb.CurrentUser.ID, null, null, Guid.Empty, true);
						}
					});
					if (workItemId == Guid.Empty)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK onboarding WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[] { siteSubscriptionId, fundamentalSiteId }));
					}
					ULS.SendTraceTag(22836195U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK onboarding [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", new object[] { workItemId, siteSubscriptionId, fundamentalSiteId });
					spcustomerKeyStatusInfo2 = spcustomerKeyStatusInfo;
				}
			}
			catch (Exception ex2)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Could not initialize BYOK for [Tenant={0}]. [Error={1}]", new object[] { siteSubscriptionId, ex2 });
				ULS.SendTraceTag(21283795U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text3);
				AbsHostServices.Instance.RaiseEscalation("AbsInitializeTenantForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for tenant failed", text3, new Dictionary<string, string> { 
				{
					"SiteSubscriptionId",
					siteSubscriptionId.ToString()
				} });
				if (ex2 is SPException)
				{
					throw ex2;
				}
				throw new SPException("Unknown error during customer controlled key tenant onboarding");
			}
			return spcustomerKeyStatusInfo2;
		}

		// Token: 0x06014067 RID: 82023 RVA: 0x007C08CC File Offset: 0x007BEACC
		private static void HandleTenantKeyException(TenantKeyOperationErrorCode errCode, SPCustomerKeyVaultInfo keyVaultInfo)
		{
			switch (errCode)
			{
			case TenantKeyOperationErrorCode.Forbidden:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "The application 'Office365 SharePoint Online' does not have permissions to wrap, unwrap or get key information from the [Vault={0}] provided. Please contact your KeyVault Administrator to correct this issue.", new object[] { keyVaultInfo.VaultName }));
			case TenantKeyOperationErrorCode.ServiceUnavailable:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}] unavailable, Please try again later", new object[] { keyVaultInfo.VaultName }));
			case TenantKeyOperationErrorCode.NotFound:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] does not exist. Please check the KeyVault information and try again.", new object[] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
			case TenantKeyOperationErrorCode.Incompatible:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] is incompatible, Please make sure the Azure subscription has DoNotCancel enabled and vault has Soft-Delete enabled", new object[] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
			case TenantKeyOperationErrorCode.DuplicatePrimaryUri:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] is already in use as Primary KeyUri", new object[] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
			case TenantKeyOperationErrorCode.DuplicateSecondaryUri:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] is already in use as Secondary KeyUri", new object[] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
			case TenantKeyOperationErrorCode.SamePrimarySecondaryUri:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Using same [Vault={0}] for both Primary and Secondary KeyUri is not allowed", new object[] { keyVaultInfo.VaultName }));
			case TenantKeyOperationErrorCode.NotInRecoveryMode:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Tenant is not in recovery mode, recovering to new KeyVaults is not supported", new object[0]));
			case TenantKeyOperationErrorCode.InRecoveryMode:
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Tenant is in recovery mode, rolling only Primary/Secondary to new KeyVault is not supported. You need to restore Tenant to two new KeyVaults first.", new object[0]));
			default:
				return;
			}
		}

		// Token: 0x06014068 RID: 82024 RVA: 0x007C0AB8 File Offset: 0x007BECB8
		private static void ValidateVaultParams(SPCustomerKeyVaultInfo keyVaultInfo, string vaultParamName)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} parameters are invalid", new object[] { vaultParamName });
			if (keyVaultInfo == null)
			{
				throw new ArgumentNullException("keyVaultInfo", text);
			}
			if (string.IsNullOrWhiteSpace(keyVaultInfo.VaultName) || string.IsNullOrWhiteSpace(keyVaultInfo.KeyName) || Guid.Empty == keyVaultInfo.KeyVersion)
			{
				throw new ArgumentException(text, "keyVaultInfo");
			}
		}

		// Token: 0x06014069 RID: 82025 RVA: 0x007C0B28 File Offset: 0x007BED28
		internal static SPCustomerKeyStatusInfo RollTenantBringYourOwnKey(Guid siteSubscriptionId, SPCustomerKeyVaultInfo keyVaultInfo, SPCustomerKeyVaultKeyType keyType)
		{
			TenantKeyType tenantKeyType = AbsHostServices.GetTenantKeyType(keyType);
			SPCustomerKeyStatusInfo spcustomerKeyStatusInfo;
			try
			{
				Guid fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
				if (!AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
				{
					throw new SPException("Customer is not onboarded for 'bring your own key' feature.");
				}
				string text = fundamentalSiteIdFromSiteSubscriptionId.ToString("D");
				AbsHostServices.GetOAuthCredentialsForKeyVault(fundamentalSiteIdFromSiteSubscriptionId);
				TenantKeyOperationErrorCode tenantKeyOperationErrorCode = TenantKeyOperationErrorCode.Unknown;
				Guid guid = ULS.CorrelationGetVisibleID();
				Uri azureKeyVaultUri = AbsHostServices.GetAzureKeyVaultUri(keyVaultInfo, guid);
				using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
				{
					DecryptionInfo decryptionInfo = new DecryptionInfo(aesCryptoServiceProvider.Key, aesCryptoServiceProvider.IV);
					tenantKeyOperationErrorCode = SiteKeyStore.VerifyKeyVaultUriAsync(guid, text, azureKeyVaultUri, decryptionInfo).ConfigureAwait(false).GetAwaiter()
						.GetResult();
				}
				if (tenantKeyOperationErrorCode != TenantKeyOperationErrorCode.Nil)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Could not verify KeyVault Uri for [Tenant={0}] [FundamentalSite={1}] for roll. [VerificationResult={2}]", new object[] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId, tenantKeyOperationErrorCode });
					ULS.SendTraceTag(23410756U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
					AbsHostServices.HandleTenantKeyException(tenantKeyOperationErrorCode, keyVaultInfo);
					throw new InvalidOperationException(text2);
				}
				ULS.SendTraceTag(22857699U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Verified KeyVault Uri for [Tenant={0}] [FundamentalSite={1}] for roll", new object[] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId });
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				using (SPSite spsite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount))
				{
					if (AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite))
					{
						throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
					}
					TenantKeyInfo tenantKeyInfo = null;
					try
					{
						tenantKeyInfo = currentContentAbsStore.SiteKeyStore.RollTenantKey(text, tenantKeyType, azureKeyVaultUri, guid);
					}
					catch (TenantKeyOperationException ex)
					{
						AbsHostServices.HandleTenantKeyException(ex.ErrorCode, keyVaultInfo);
					}
					AbsHostServices.CreateTenantKeyUpdateWorkItem(spsite.ID);
					spcustomerKeyStatusInfo = new SPCustomerKeyStatusInfo
					{
						PrimaryKeyVaultUri = tenantKeyInfo.CustomerPrimaryKeyUri,
						SecondaryKeyVaultUri = tenantKeyInfo.CustomerSecondaryKeyUri,
						Status = SPCustomerKeyStatus.Rolling,
						RecoveryEnabled = tenantKeyInfo.HasRecoveryKey
					};
				}
			}
			catch (Exception ex2)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Could not roll tenant key for [Tenant={0}]. [Error={1}]", new object[] { siteSubscriptionId, ex2 });
				ULS.SendTraceTag(22857729U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text3);
				AbsHostServices.Instance.RaiseEscalation("AbsRollTenantBringYourOwnKeyFailed", "Rolling BringYourOwnKey for tenant failed", text3, new Dictionary<string, string> { 
				{
					"SiteSubscriptionId",
					siteSubscriptionId.ToString()
				} });
				if (ex2 is SPException)
				{
					throw ex2;
				}
				throw new SPException("Unknown error during customer controlled key roll");
			}
			return spcustomerKeyStatusInfo;
		}

		// Token: 0x0601406A RID: 82026 RVA: 0x007C0E18 File Offset: 0x007BF018
		internal static bool UpdateBringYourOwnKeySitesWithLatestTenantKey(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentException("siteSubscriptionId is empty", "siteSubscriptionId");
			}
			Guid fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			if (!AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
			{
				throw new SPException("Customer is not onboarded for 'bring your own key' feature.");
			}
			bool flag;
			using (SPSite spsite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount))
			{
				if (AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite))
				{
					throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
				}
				Guid guid = AbsHostServices.CreateTenantKeyUpdateWorkItem(spsite.ID);
				flag = guid != Guid.Empty;
			}
			return flag;
		}

		// Token: 0x0601406B RID: 82027 RVA: 0x007C0F58 File Offset: 0x007BF158
		private static Guid CreateTenantKeyUpdateWorkItem(Guid fundamentalSiteId)
		{
			Guid workItemId = Guid.Empty;
			Guid siteSubscriptionId = Guid.Empty;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount))
				{
					siteSubscriptionId = spsite.SafeSubScriptionId;
					workItemId = spsite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType, SPOnboardTenantForBringYourOwnKeyJobDefinition.RollWorkItemSubType, spsite.ID, Guid.Empty, 1, true, Guid.Empty, Guid.Empty, spsite.RootWeb.CurrentUser.ID, null, null, Guid.Empty, true);
				}
			});
			if (workItemId == Guid.Empty)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK tenant key roll WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[] { siteSubscriptionId, fundamentalSiteId }));
			}
			ULS.SendTraceTag(22857728U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK roll tenant key [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", new object[] { workItemId, siteSubscriptionId, fundamentalSiteId });
			return workItemId;
		}

		// Token: 0x0601406C RID: 82028 RVA: 0x007C1034 File Offset: 0x007BF234
		internal static string GetTenantKeyInfoForRecovery(Guid siteSubscriptionId)
		{
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				throw new InvalidOperationException("Abs store not available");
			}
			Guid fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			if (!AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SpSiteSubscription={0}] is not BYOK enabled", new object[] { siteSubscriptionId }));
			}
			return currentContentAbsStore.SiteKeyStore.GetTenantKeyInfoForRecovery(fundamentalSiteIdFromSiteSubscriptionId.ToString("D"), ULS.CorrelationGetVisibleID());
		}

		// Token: 0x0601406D RID: 82029 RVA: 0x007C10AC File Offset: 0x007BF2AC
		internal static SPCustomerKeyStatusInfo RecoverTenantToNewKeyVaults(Guid siteSubscriptionId, SPCustomerKeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			AbsHostServices.ValidateVaultParams(keyInfo.PrimaryKeyVault, "NewPrimaryKeyVault");
			AbsHostServices.ValidateVaultParams(keyInfo.SecondaryKeyVault, "NewSecondaryKeyVault");
			SPCustomerKeyStatusInfo spcustomerKeyStatusInfo;
			try
			{
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				Guid fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
				if (!AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SpSiteSubscription={0}] is not BYOK enabled", new object[] { siteSubscriptionId }));
				}
				string text = fundamentalSiteIdFromSiteSubscriptionId.ToString("D");
				AbsHostServices.GetOAuthCredentialsForKeyVault(fundamentalSiteIdFromSiteSubscriptionId);
				TenantKeyOperationErrorCode tenantKeyOperationErrorCode = TenantKeyOperationErrorCode.Unknown;
				TenantKeyOperationErrorCode tenantKeyOperationErrorCode2 = TenantKeyOperationErrorCode.Unknown;
				Guid guid = ULS.CorrelationGetVisibleID();
				Uri azureKeyVaultUri = AbsHostServices.GetAzureKeyVaultUri(keyInfo.PrimaryKeyVault, guid);
				Uri azureKeyVaultUri2 = AbsHostServices.GetAzureKeyVaultUri(keyInfo.SecondaryKeyVault, guid);
				using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
				{
					DecryptionInfo decryptionInfo = new DecryptionInfo(aesCryptoServiceProvider.Key, aesCryptoServiceProvider.IV);
					Tuple<TenantKeyOperationErrorCode, TenantKeyOperationErrorCode> result = SiteKeyStore.VerifyKeyVaultUrisAsync(guid, text, azureKeyVaultUri, azureKeyVaultUri2, decryptionInfo).ConfigureAwait(false).GetAwaiter()
						.GetResult();
					tenantKeyOperationErrorCode = result.Item1;
					tenantKeyOperationErrorCode2 = result.Item2;
				}
				if (tenantKeyOperationErrorCode != TenantKeyOperationErrorCode.Nil || tenantKeyOperationErrorCode2 != TenantKeyOperationErrorCode.Nil)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Could not verify New KeyVault Uris for [Tenant={0}] [FundamentalSite={1}] [PrimaryResult={2}] [SecondaryResult={3}] for recovery", new object[] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId, tenantKeyOperationErrorCode, tenantKeyOperationErrorCode2 });
					ULS.SendTraceTag(24786520U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
					AbsHostServices.HandleTenantKeyException(tenantKeyOperationErrorCode, keyInfo.PrimaryKeyVault);
					AbsHostServices.HandleTenantKeyException(tenantKeyOperationErrorCode2, keyInfo.SecondaryKeyVault);
					throw new InvalidOperationException(text2);
				}
				ULS.SendTraceTag(24786519U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Verified new KeyVault Uris for [Tenant={0}] [FundamentalSite={1}] for recovery", new object[] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId });
				using (SPSite spsite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount))
				{
					if (AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite))
					{
						throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
					}
					TenantKeyInfo tenantKeyInfo = null;
					try
					{
						tenantKeyInfo = currentContentAbsStore.SiteKeyStore.RecoverTenantToNewKeyVaults(text, azureKeyVaultUri, azureKeyVaultUri2, guid);
					}
					catch (TenantKeyOperationException ex)
					{
						AbsHostServices.HandleTenantKeyException(ex.ErrorCode, keyInfo.PrimaryKeyVault);
						AbsHostServices.HandleTenantKeyException(ex.ErrorCode, keyInfo.SecondaryKeyVault);
					}
					Guid guid2 = AbsHostServices.CreateTenantKeyUpdateWorkItem(fundamentalSiteIdFromSiteSubscriptionId);
					if (guid2 == Guid.Empty)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK tenant key recovery-roll WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId }));
					}
					ULS.SendTraceTag(24786521U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK recovery onboard tenant key [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", new object[] { guid2, siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId });
					spcustomerKeyStatusInfo = new SPCustomerKeyStatusInfo
					{
						PrimaryKeyVaultUri = tenantKeyInfo.CustomerPrimaryKeyUri,
						SecondaryKeyVaultUri = tenantKeyInfo.CustomerSecondaryKeyUri,
						Status = SPCustomerKeyStatus.Recovering,
						RecoveryEnabled = tenantKeyInfo.HasRecoveryKey
					};
				}
			}
			catch (Exception ex2)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Could not onboard recovered BYOK tenant key to new vaults for [Tenant={0}]. [Error={1}]", new object[] { siteSubscriptionId, ex2 });
				ULS.SendTraceTag(24786522U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text3);
				AbsHostServices.Instance.RaiseEscalation("AbsOnboardRecoveredTenantBringYourOwnKeyFailed", "Onboarding recovered BringYourOwnKey for tenant failed", text3, new Dictionary<string, string> { 
				{
					"SiteSubscriptionId",
					siteSubscriptionId.ToString()
				} });
				if (ex2 is SPException)
				{
					throw ex2;
				}
				throw new SPException("Unknown error during customer controlled key onboarding after tenant key recovery");
			}
			return spcustomerKeyStatusInfo;
		}

		// Token: 0x0601406E RID: 82030 RVA: 0x007C14C0 File Offset: 0x007BF6C0
		internal static SPCustomerKeyStatusInfo RecoverTenantToOldTenantKey(Guid siteSubscriptionId, string serializedRecoveredOldTenantKeyInfo)
		{
			if (string.IsNullOrWhiteSpace(serializedRecoveredOldTenantKeyInfo))
			{
				throw new ArgumentNullException("serializedRecoveredOldTenantKeyInfo");
			}
			SPCustomerKeyStatusInfo spcustomerKeyStatusInfo;
			try
			{
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				Guid fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
				if (!AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SpSiteSubscription={0}] is not BYOK enabled", new object[] { siteSubscriptionId }));
				}
				using (SPSite spsite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount))
				{
					if (AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite))
					{
						throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
					}
					TenantKeyInfo tenantKeyInfo = currentContentAbsStore.SiteKeyStore.RecoverTenantToOldTenantKey(fundamentalSiteIdFromSiteSubscriptionId.ToString("D"), serializedRecoveredOldTenantKeyInfo, ULS.CorrelationGetVisibleID());
					Guid guid = AbsHostServices.CreateTenantKeyUpdateWorkItem(fundamentalSiteIdFromSiteSubscriptionId);
					if (guid == Guid.Empty)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK tenant key RecoveryToOld WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId }));
					}
					ULS.SendTraceTag(24786523U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK RecoveryToOld tenant key [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", new object[] { guid, siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId });
					spcustomerKeyStatusInfo = new SPCustomerKeyStatusInfo
					{
						PrimaryKeyVaultUri = tenantKeyInfo.CustomerPrimaryKeyUri,
						SecondaryKeyVaultUri = tenantKeyInfo.CustomerSecondaryKeyUri,
						Status = SPCustomerKeyStatus.Recovering,
						RecoveryEnabled = tenantKeyInfo.HasRecoveryKey
					};
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Could not recover BYOK tenant key for [Tenant={0}]. [Error={1}]", new object[] { siteSubscriptionId, ex });
				ULS.SendTraceTag(24786524U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
				AbsHostServices.Instance.RaiseEscalation("AbsRecoverTenantBringYourOwnKeyFailed", "Recovering BringYourOwnKey for tenant failed", text, new Dictionary<string, string> { 
				{
					"SiteSubscriptionId",
					siteSubscriptionId.ToString()
				} });
				if (ex is SPException)
				{
					throw;
				}
				throw new SPException("Unknown error during customer controlled key tenant key recovery");
			}
			return spcustomerKeyStatusInfo;
		}

		// Token: 0x0601406F RID: 82031 RVA: 0x007C1704 File Offset: 0x007BF904
		internal static SPCustomerKeyStatusInfo GetBringYourOwnKeyTenantStatus(Guid siteSubscriptionId)
		{
			SPCustomerKeyStatusInfo bringYourOwnKeySiteStatus;
			try
			{
				Guid fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
				bringYourOwnKeySiteStatus = AbsHostServices.GetBringYourOwnKeySiteStatus(fundamentalSiteIdFromSiteSubscriptionId);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Could not get key status for [Tenant={0}]. [Error={1}]", new object[] { siteSubscriptionId, ex });
				ULS.SendTraceTag(23410757U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
				AbsHostServices.Instance.RaiseEscalation("AbsTenantBringYourOwnKeyStatusFailed", "BringYourOwnKey status retrieval for tenant failed", text, new Dictionary<string, string> { 
				{
					"SiteSubscriptionId",
					siteSubscriptionId.ToString()
				} });
				if (ex is SPException)
				{
					throw ex;
				}
				throw new SPException("Unknown error during customer controlled key status retrieval");
			}
			return bringYourOwnKeySiteStatus;
		}

		// Token: 0x06014070 RID: 82032 RVA: 0x007C17BC File Offset: 0x007BF9BC
		internal static SPCustomerKeyStatusInfo GetBringYourOwnKeySiteStatus(Guid siteId)
		{
			SPCustomerKeyStatusInfo bringYourOwnKeyStatus;
			try
			{
				bringYourOwnKeyStatus = AbsHostServices.GetBringYourOwnKeyStatus(siteId);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Could not get key status for [Site={0}]. [Error={1}]", new object[] { siteId, ex });
				ULS.SendTraceTag(23410758U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
				AbsHostServices.Instance.RaiseEscalation("AbsTenantBringYourOwnKeyStatusFailed", "BringYourOwnKey status retrieval for site failed", text, new Dictionary<string, string> { 
				{
					"SiteId",
					siteId.ToString()
				} });
				if (ex is SPException)
				{
					throw ex;
				}
				throw new SPException("Unknown error during customer controlled key status retrieval");
			}
			return bringYourOwnKeyStatus;
		}

		// Token: 0x06014071 RID: 82033 RVA: 0x007C186C File Offset: 0x007BFA6C
		private static SPCustomerKeyStatusInfo GetBringYourOwnKeyStatus(Guid siteId)
		{
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				throw new InvalidOperationException("Abs store not available");
			}
			if (!AbsHostServices.Instance.IsSiteBYOKEnabled(siteId))
			{
				return new SPCustomerKeyStatusInfo
				{
					PrimaryKeyVaultUri = null,
					SecondaryKeyVaultUri = null,
					Status = SPCustomerKeyStatus.Unregistered,
					RecoveryEnabled = false
				};
			}
			TenantKeyInfo tenantKeyStatus = currentContentAbsStore.SiteKeyStore.GetTenantKeyStatus(siteId.ToString("D"), ULS.CorrelationGetVisibleID());
			SPCustomerKeyStatusInfo spcustomerKeyStatusInfo;
			using (SPSite spsite = new SPSite(siteId, SPUserToken.SystemAccount))
			{
				bool flag = false;
				SPCustomerKeyStatus spcustomerKeyStatus;
				if (tenantKeyStatus.IsInRecovery)
				{
					spcustomerKeyStatus = SPCustomerKeyStatus.Recovering;
				}
				else if (!AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite))
				{
					spcustomerKeyStatus = SPCustomerKeyStatus.Registered;
					flag = true;
				}
				else if (tenantKeyStatus.IsInOnboardingAfterRecovery)
				{
					spcustomerKeyStatus = SPCustomerKeyStatus.Recovering;
					flag = true;
				}
				else
				{
					spcustomerKeyStatus = SPCustomerKeyStatus.Registering;
					flag = true;
				}
				Uri uri = null;
				Uri uri2 = null;
				if (flag)
				{
					uri = tenantKeyStatus.CustomerPrimaryKeyUri;
					uri2 = tenantKeyStatus.CustomerSecondaryKeyUri;
				}
				spcustomerKeyStatusInfo = new SPCustomerKeyStatusInfo
				{
					PrimaryKeyVaultUri = uri,
					SecondaryKeyVaultUri = uri2,
					Status = spcustomerKeyStatus,
					RecoveryEnabled = tenantKeyStatus.HasRecoveryKey
				};
			}
			return spcustomerKeyStatusInfo;
		}

		// Token: 0x06014072 RID: 82034 RVA: 0x007C1988 File Offset: 0x007BFB88
		private static TenantKeyType GetTenantKeyType(SPCustomerKeyVaultKeyType keyType)
		{
			switch (keyType)
			{
			case SPCustomerKeyVaultKeyType.Primary:
				return TenantKeyType.Primary;
			case SPCustomerKeyVaultKeyType.Secondary:
				return TenantKeyType.Secondary;
			default:
				throw new ArgumentException("Unsupported keyType", "keyType");
			}
		}

		// Token: 0x06014073 RID: 82035 RVA: 0x007C19BC File Offset: 0x007BFBBC
		private static bool IsCustomerKeyEncryptionInProgress(SPSite funSite)
		{
			return SPWorkItemCollection.DoesUserHaveWorkItems(funSite.RootWeb.CurrentUser.ID, funSite.ID, funSite.ContentDatabase, new Guid[]
			{
				SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType,
				SPOnboardSiteForBringYourOwnKeyJobDefinition.JobWorkItemType
			});
		}

		// Token: 0x06014074 RID: 82036 RVA: 0x007C1A14 File Offset: 0x007BFC14
		private static Uri GetAzureKeyVaultUri(SPCustomerKeyVaultInfo keyVaultInfo, Guid requestId)
		{
			if (keyVaultInfo == null)
			{
				throw new ArgumentNullException("keyVaultInfo");
			}
			AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(requestId);
			if (absRuntimeConfig == null)
			{
				throw new InvalidOperationException("AbsServiceType not available, no runtime config found");
			}
			AbsServiceType serviceType = absRuntimeConfig.GeoAndManagementInfo.ServiceType;
			return Utils.GetAzureKeyVaultUri(serviceType, keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion);
		}

		// Token: 0x06014075 RID: 82037 RVA: 0x007C1A70 File Offset: 0x007BFC70
		internal static void InitializeSiteForBringYourOwnKey(Guid siteSubscriptionId, Guid siteId)
		{
			try
			{
				Guid fundamentalSiteIdFromSiteSubscriptionId;
				try
				{
					fundamentalSiteIdFromSiteSubscriptionId = AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
				}
				catch (Exception ex)
				{
					if (!SPKillSwitch.IsActivated(AbsHostServices.s_IgnoreFunSiteFetchIssueKillSwitch, "01/08/2018", "SNAP_Abs_IgnoreFunSiteFetchIssue"))
					{
						ULS.SendTraceTag(34632414U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "New site creation: Could not get fundamental site for Tenant [SiteSubscription={0}]. Error {1}", new object[] { siteSubscriptionId, ex });
						return;
					}
					throw;
				}
				if (!AbsHostServices.Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
				{
					ULS.SendTraceTag(22930972U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "New site creation: BringYourOwnKey is not enabled for Tenant [FunSiteId={0}] [SiteSubscription={1}]", new object[] { fundamentalSiteIdFromSiteSubscriptionId, siteSubscriptionId });
				}
				else if (AbsHostServices.GetCurrentContentAbsStore() == null)
				{
					ULS.SendTraceTag(22930971U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "New site creation: [SiteId={0}] [SiteSubscription={1}] can not be onboarded for BringYourOwnKey feature without Abs store", new object[] { siteId, siteSubscriptionId });
				}
				else
				{
					using (SPSite spsite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount))
					{
						SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteOnboardingWorkItem(spsite, siteId);
					}
				}
			}
			catch (Exception ex2)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Could not schedule onboarding workitem for [SiteId={0}] [SiteSubscription={1}]. Error {2}", new object[] { siteId, siteSubscriptionId, ex2 });
				ULS.SendTraceTag(22930973U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
				AbsHostServices.Instance.RaiseEscalation("AbsInitializeSiteForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for site failed", text, new Dictionary<string, string>
				{
					{
						"SiteSubscriptionId",
						siteSubscriptionId.ToString()
					},
					{
						"SiteId",
						siteId.ToString()
					}
				});
			}
		}

		// Token: 0x06014076 RID: 82038 RVA: 0x007C1C68 File Offset: 0x007BFE68
		internal static SPCustomerKeyStatusInfo OnboardSiteForBringYourOwnKey(Guid siteId)
		{
			SPCustomerKeyStatusInfo spcustomerKeyStatusInfo;
			try
			{
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				Guid fundamentalSiteId = AbsHostServices.GetFundamentalSiteId(siteId);
				if (fundamentalSiteId == Guid.Empty)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteId for [SiteId={0}]", new object[] { siteId }));
				}
				string text = fundamentalSiteId.ToString("D");
				Guid guid = ULS.CorrelationGetVisibleID();
				if (AbsHostServices.Instance.IsSiteBYOKEnabled(siteId))
				{
					throw new SPException("Site already onboarded for 'bring your own key' feature.");
				}
				currentContentAbsStore.SiteKeyStore.InitializeSite(text, siteId.ToString("D"), guid);
				TenantKeyInfo tenantKeyStatus = currentContentAbsStore.SiteKeyStore.GetTenantKeyStatus(text, guid);
				using (SPSite spsite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount))
				{
					spcustomerKeyStatusInfo = new SPCustomerKeyStatusInfo
					{
						PrimaryKeyVaultUri = tenantKeyStatus.CustomerPrimaryKeyUri,
						SecondaryKeyVaultUri = tenantKeyStatus.CustomerSecondaryKeyUri,
						Status = (AbsHostServices.IsCustomerKeyEncryptionInProgress(spsite) ? SPCustomerKeyStatus.Registering : SPCustomerKeyStatus.Registered),
						RecoveryEnabled = tenantKeyStatus.HasRecoveryKey
					};
				}
			}
			catch (Exception ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Could not initialize BYOK for [SiteId={0}]. [Error={1}]", new object[] { siteId, ex });
				ULS.SendTraceTag(21803530U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
				AbsHostServices.Instance.RaiseEscalation("AbsInitializeSiteForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for site failed", text2, new Dictionary<string, string> { 
				{
					"SiteId",
					siteId.ToString()
				} });
				if (ex is SPException)
				{
					throw;
				}
				throw new SPException("Unknown error during customer controlled key site onboarding");
			}
			return spcustomerKeyStatusInfo;
		}

		// Token: 0x06014077 RID: 82039 RVA: 0x007C1E48 File Offset: 0x007C0048
		internal static Guid GetFundamentalSiteId(Guid siteId)
		{
			Tuple<Guid, Guid> databaseSpSiteSubscriptionForSiteId = AbsHostServices.GetDatabaseSpSiteSubscriptionForSiteId(siteId);
			if (databaseSpSiteSubscriptionForSiteId == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteId for [SiteId={0}]", new object[] { siteId }));
			}
			return AbsHostServices.GetFundamentalSiteIdFromSiteSubscriptionId(databaseSpSiteSubscriptionForSiteId.Item2);
		}

		// Token: 0x06014078 RID: 82040 RVA: 0x007C1E90 File Offset: 0x007C0090
		internal static bool IsSiteSubscriptionReadyForBringYourOwnKey(Guid siteSubscriptionId)
		{
			bool flag = false;
			SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, true);
			if (sptenantStore == null || sptenantStore.SiteSubscription == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get SiteSubscription for [SiteSubscriptionId={0}]", new object[] { siteSubscriptionId }));
			}
			if (!SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(sptenantStore.SiteSubscription, "ReadyForBringYourOwnKey", out flag, new bool?(true)))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014079 RID: 82041 RVA: 0x007C1EF8 File Offset: 0x007C00F8
		internal static void SetSiteSubscriptionReadyForBringYourOwnKey(Guid siteSubscriptionId, bool enabled)
		{
			SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, true);
			if (sptenantStore == null || sptenantStore.SiteSubscription == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get SiteSubscription for [SiteSubscriptionId={0}]", new object[] { siteSubscriptionId }));
			}
			SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(sptenantStore.SiteSubscription, "ReadyForBringYourOwnKey", enabled);
		}

		// Token: 0x0601407A RID: 82042 RVA: 0x007C1F50 File Offset: 0x007C0150
		private static Guid GetFundamentalSiteIdFromSiteSubscriptionId(Guid siteSubscriptionId)
		{
			SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, true);
			if (sptenantStore == null || sptenantStore.FundamentalSite == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSite from tenant store for [SiteSubscriptionId={0}]", new object[] { siteSubscriptionId }));
			}
			return sptenantStore.FundamentalSite.ID;
		}

		// Token: 0x0601407B RID: 82043 RVA: 0x007C2028 File Offset: 0x007C0228
		private static MigrationConfig GetMigrationConfig()
		{
			AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(ULS.CorrelationGetVisibleID());
			string text = null;
			if (absRuntimeConfig == null)
			{
				text = "Could not get runtime config";
			}
			else if (absRuntimeConfig.MigrationConfig == null)
			{
				text = "Could not get migration config";
			}
			else if (absRuntimeConfig.MigrationConfig.ProvisioningPools == null || absRuntimeConfig.MigrationConfig.ProvisioningPools.Count == 0)
			{
				text = "Could not get provisioning pools";
			}
			else if (!absRuntimeConfig.MigrationConfig.ProvisioningPools.ContainsKey(MigProvUtils.GetPoolId(DateTime.UtcNow.Date)))
			{
				text = "Current month provisioning pool is unavailable";
			}
			else if (absRuntimeConfig.MigrationConfig.ProvisioningPools.Any<KeyValuePair<string, MigrationProvisioningPool>>(delegate(KeyValuePair<string, MigrationProvisioningPool> p)
			{
				if (p.Value.ResourcePools != null && p.Value.ResourcePools.Count != 0)
				{
					return p.Value.ResourcePools.Any<KeyValuePair<ProvisionedResourceType, ProvisioningResourcePool>>((KeyValuePair<ProvisionedResourceType, ProvisioningResourcePool> rp) => rp.Value.ContainerPairs == null || rp.Value.ContainerPairs.Count == 0);
				}
				return true;
			}))
			{
				text = "Could not get resource pools";
			}
			if (text != null)
			{
				throw new InvalidOperationException(text);
			}
			return absRuntimeConfig.MigrationConfig;
		}

		// Token: 0x0601407C RID: 82044 RVA: 0x007C2100 File Offset: 0x007C0300
		public static Tuple<List<Uri>, List<Uri>> GetTemporaryReadCredentialsFromDatabase(string partitionId, string locatorId)
		{
			SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(Guid.Parse(partitionId));
			if (spdatabaseFromSiteId == null)
			{
				ULS.SendTraceTag(24487179U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not find database for [SiteId={0}]", new object[] { partitionId });
				return null;
			}
			return AbsHostServices.GetTemporaryReadCredentialsFromDatabase(spdatabaseFromSiteId, partitionId, locatorId);
		}

		// Token: 0x0601407D RID: 82045 RVA: 0x007C2150 File Offset: 0x007C0350
		public static Tuple<List<Uri>, List<Uri>> GetTemporaryReadCredentialsFromDatabase(SPContentDatabase database, string partitionId, string locatorId)
		{
			try
			{
				List<List<Uri>> absAlternateCredentialsUris = database.GetAbsAlternateCredentialsUris(locatorId);
				if (absAlternateCredentialsUris != null && absAlternateCredentialsUris.Count > 0)
				{
					List<Uri> list = absAlternateCredentialsUris[0];
					List<Uri> list2 = ((absAlternateCredentialsUris.Count >= 2) ? absAlternateCredentialsUris[1] : null);
					return new Tuple<List<Uri>, List<Uri>>(list, list2);
				}
				List<Uri> list3 = database.ReadAbsCredentialsUrisBySiteId(partitionId);
				if (list3 != null && list3.Count > 0)
				{
					return new Tuple<List<Uri>, List<Uri>>(list3, null);
				}
				ULS.SendTraceTag(24687234U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not find any matching locator-based or site-based creds for [SiteId={0}] [AbsLocator={1}]. Returning null", new object[] { partitionId, locatorId });
				return new Tuple<List<Uri>, List<Uri>>(null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18617435U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to get the read credentials from database {0}", new object[] { ex });
			}
			return new Tuple<List<Uri>, List<Uri>>(null, null);
		}

		// Token: 0x0601407E RID: 82046 RVA: 0x007C2234 File Offset: 0x007C0434
		internal static SPContentDatabase GetSPDatabaseFromSiteId(Guid siteId)
		{
			return AbsHostServices.GetSPDatabaseFromSiteId(siteId, null);
		}

		// Token: 0x0601407F RID: 82047 RVA: 0x007C2240 File Offset: 0x007C0440
		internal static SPContentDatabase GetSPDatabaseFromSiteId(Guid siteId, SPContentDatabase hintDb)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			Tuple<Guid, Guid> databaseSpSiteSubscriptionForSiteId = AbsHostServices.GetDatabaseSpSiteSubscriptionForSiteId(siteId);
			if (databaseSpSiteSubscriptionForSiteId == null)
			{
				return null;
			}
			Guid item = databaseSpSiteSubscriptionForSiteId.Item1;
			if (hintDb != null && hintDb.Id == item)
			{
				return hintDb;
			}
			SPContentDatabase spcontentDatabase = localOrThrow.GetObject(item) as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				ULS.SendTraceTag(18617434U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Unable to find a content database with [DatabaseId={0}] for [SiteId={1}]", new object[] { item, siteId });
				return null;
			}
			return spcontentDatabase;
		}

		// Token: 0x06014080 RID: 82048 RVA: 0x007C22CC File Offset: 0x007C04CC
		private static Tuple<Guid, Guid> GetDatabaseSpSiteSubscriptionForSiteId(Guid siteId)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, localOrThrow);
			if (spsiteLookupInfo != null)
			{
				return new Tuple<Guid, Guid>(spsiteLookupInfo.DatabaseId, spsiteLookupInfo.SiteSubscriptionId);
			}
			ULS.SendTraceTag(22836224U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Could not get [SiteId={0}] from SPSiteCache lookup. Attempting to get it from DeletedSites", new object[] { siteId });
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = SPConfigurationDatabase.Local.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin == null)
			{
				ULS.SendTraceTag(22836225U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "ISPSiteLookupProviderRecycleBin is not available in the current farm.");
				return null;
			}
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				ArrayList arrayList = ispsiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(spwebApplication, siteId, 1);
				if (arrayList != null && arrayList.Count == 1)
				{
					SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = arrayList[0] as SPDeletedSiteLookupInfo;
					return new Tuple<Guid, Guid>(spdeletedSiteLookupInfo.DatabaseId, spdeletedSiteLookupInfo.SiteSubscriptionId);
				}
			}
			ULS.SendTraceTag(22836226U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not find [SiteId={0}] in deleted sites", new object[] { siteId });
			return null;
		}

		// Token: 0x06014081 RID: 82049 RVA: 0x007C2400 File Offset: 0x007C0600
		private static Dictionary<string, string> GetDatabaseAlertPropertiesForSiteId(Guid siteId)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["DatabaseName"] = "Unknown";
			bool flag = false;
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
			if (spsiteLookupInfo != null)
			{
				Guid databaseId = spsiteLookupInfo.DatabaseId;
				SPContentDatabase spcontentDatabase = SPFarm.Local.GetObject(databaseId) as SPContentDatabase;
				if (spcontentDatabase != null)
				{
					dictionary["DatabaseName"] = spcontentDatabase.Name;
					dictionary["SiteState"] = "ContentDB";
					dictionary["SiteSubscriptionId"] = spsiteLookupInfo.SiteSubscriptionId.ToString();
					return dictionary;
				}
			}
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = SPConfigurationDatabase.Local.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null)
			{
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					ArrayList arrayList = ispsiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(spwebApplication, siteId, 1);
					if (arrayList != null && arrayList.Count > 0)
					{
						SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = arrayList[0] as SPDeletedSiteLookupInfo;
						if (spdeletedSiteLookupInfo != null)
						{
							if (flag)
							{
								dictionary["SiteState"] = "Moved/Deleted";
							}
							else
							{
								dictionary["SiteState"] = "Deleted";
							}
							dictionary["DeletionDate"] = spdeletedSiteLookupInfo.DeletionTime.ToString();
							dictionary["SiteSubscriptionId"] = spdeletedSiteLookupInfo.SiteSubscriptionId.ToString();
							break;
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06014082 RID: 82050 RVA: 0x007C2598 File Offset: 0x007C0798
		internal bool IsSiteBYOKEnabled(Guid siteId)
		{
			return null != this.GetAbsSiteKeyConfigLocator(siteId.ToString());
		}

		// Token: 0x06014083 RID: 82051 RVA: 0x007C25B4 File Offset: 0x007C07B4
		public override AbsConfigBlobLocator<SiteKeyConfig> GetAbsSiteKeyConfigLocator(string partitionId)
		{
			try
			{
				ULS.SendTraceTag(21803531U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Trying to get SiteKeyConfigLocator for [Partition={0}]", new object[] { partitionId });
				SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(Guid.Parse(partitionId));
				if (spdatabaseFromSiteId == null)
				{
					ULS.SendTraceTag(20834189U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Unable to get database for [SiteId={0}]", new object[] { partitionId });
					return null;
				}
				using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyConfigLocator(new Guid?(Guid.Parse(partitionId))))
				{
					using (SqlDataReader sqlDataReader = spdatabaseFromSiteId.SqlSession.ExecuteReader(sqlCommand))
					{
						if (!sqlDataReader.Read())
						{
							ULS.SendTraceTag(25274017U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Unable to read site key config row for [Site={0}] in [Database={1}]", new object[] { partitionId, spdatabaseFromSiteId.Name });
							return null;
						}
						if (sqlDataReader["AbsSiteKeyConfigLocator"] == DBNull.Value)
						{
							ULS.SendTraceTag(20834188U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "'AbsSiteKeyConfigLocator' is NULL for [Site={0}] in [Database={1}]", new object[] { partitionId, spdatabaseFromSiteId.Name });
							return null;
						}
						byte[] array = (byte[])sqlDataReader["AbsSiteKeyConfigLocator"];
						if (!spdatabaseFromSiteId.SupportsNewSiteKeyLocatorSprocs)
						{
							ULS.SendTraceTag(25274018U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Database doesn't support AbsSiteKeyLocatorLocationId field. Returning SiteKeyConfigLocator based on ONLY locatorBytes for [Site={0}] in [Database={1}]", new object[] { partitionId, spdatabaseFromSiteId.Name });
							return AbsConfigBlobLocator<SiteKeyConfig>.Deserialize(array);
						}
						if (sqlDataReader["AbsSiteKeyLocatorLocationId"] == DBNull.Value)
						{
							ULS.SendTraceTag(25274019U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "'AbsSiteKeyLocatorLocationId' field is NULL for SiteKeyConfigLocator for [Site={0}] in [Database={1}], returning SiteKeyConfigLocator based on ONLY locatorBytes", new object[] { partitionId, spdatabaseFromSiteId.Name });
							return AbsConfigBlobLocator<SiteKeyConfig>.Deserialize(array);
						}
						string text = (string)sqlDataReader["AbsSiteKeyLocatorLocationId"];
						List<Uri> list = null;
						List<Uri> list2 = null;
						BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
						if (!string.IsNullOrWhiteSpace(text) && !currentContentAbsStore.IsLocatorInStore(text))
						{
							Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(spdatabaseFromSiteId, partitionId, text);
							list = temporaryReadCredentialsFromDatabase.Item1;
							list2 = temporaryReadCredentialsFromDatabase.Item2;
						}
						return AbsConfigBlobLocator<SiteKeyConfig>.Deserialize(array, text, list, list2);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21803532U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Could not load SiteKeyConfigLocator for [SiteId={0}]. Exception : {1}", new object[] { partitionId, ex });
			}
			return null;
		}

		// Token: 0x06014084 RID: 82052 RVA: 0x007C286C File Offset: 0x007C0A6C
		public override bool PutAbsSiteKeyConfigLocator(string partitionId, AbsConfigBlobLocator<SiteKeyConfig> newAbsSiteKeyConfigLocator, AbsConfigBlobLocator<SiteKeyConfig> oldAbsSiteKeyConfigLocator, Guid newTenantKeyId, Guid? oldTenantKeyId)
		{
			SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(Guid.Parse(partitionId));
			if (spdatabaseFromSiteId == null)
			{
				return false;
			}
			byte[] array = ((oldAbsSiteKeyConfigLocator == null) ? null : oldAbsSiteKeyConfigLocator.SerializeToByteArray());
			if (spdatabaseFromSiteId.SupportsNewSiteKeyLocatorSprocs)
			{
				ULS.SendTraceTag(25274048U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Database supports TenantKeyAndLocatorId , so using the new sproc. On database [{0}]", new object[] { spdatabaseFromSiteId.Name });
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_PutAbsSiteKeyConfigLocatorWithTenantKeyAndLocatorId(new Guid?(Guid.Parse(partitionId)), newAbsSiteKeyConfigLocator.SerializeToByteArray(), array, new Guid?(newTenantKeyId), oldTenantKeyId, newAbsSiteKeyConfigLocator.AbsLocatorId))
				{
					spdatabaseFromSiteId.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 0)
					{
						ULS.SendTraceTag(25274049U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Successfully updated the AbsSiteKeyConfigLocator using proc_PutAbsSiteKeyConfigLocatorWithTenantKeyAndLocatorId for [SiteId={0}] in [Database={1}]. [OldTenantKeyId={2}] [NewTenantKeyId={3}]", new object[] { partitionId, spdatabaseFromSiteId.Name, oldTenantKeyId, newTenantKeyId });
						return true;
					}
					ULS.SendTraceTag(20834190U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to update the AbsSiteKeyConfigLocator for [SiteId={0}] in [Database={1}] with [ReturnValue={2}]. [OldTenantKeyId={3}] [NewTenantKeyId={4}]", new object[] { partitionId, spdatabaseFromSiteId.Name, spsqlCommand.ReturnValue, oldTenantKeyId, newTenantKeyId });
					return false;
				}
			}
			if (spdatabaseFromSiteId.SupportsTenantKeyId)
			{
				ULS.SendTraceTag(22344395U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Database supports only TenantKeyId, so using the old sproc. On database [{0}]", new object[] { spdatabaseFromSiteId.Name });
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_PutAbsSiteKeyConfigLocatorWithTenantKey(new Guid?(Guid.Parse(partitionId)), newAbsSiteKeyConfigLocator.SerializeToByteArray(), array, new Guid?(newTenantKeyId), oldTenantKeyId))
				{
					spdatabaseFromSiteId.SqlSession.ExecuteNonQuery(spsqlCommand2);
					if (spsqlCommand2.ReturnValue == 0)
					{
						ULS.SendTraceTag(25274050U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Successfully updated the AbsSiteKeyConfigLocator using proc_PutAbsSiteKeyConfigLocatorWithTenantKey for [SiteId={0}] in [Database={1}]. [OldTenantKeyId={2}] [NewTenantKeyId={3}]", new object[] { partitionId, spdatabaseFromSiteId.Name, oldTenantKeyId, newTenantKeyId });
						return true;
					}
					ULS.SendTraceTag(25274051U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to update the AbsSiteKeyConfigLocator for [SiteId={0}] in [Database={1}] with [ReturnValue={2}]. [OldTenantKeyId={3}] [NewTenantKeyId={4}]", new object[] { partitionId, spdatabaseFromSiteId.Name, spsqlCommand2.ReturnValue, oldTenantKeyId, newTenantKeyId });
					return false;
				}
			}
			ULS.SendTraceTag(22344396U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "[Database={0}] doesn't support TenantKeyId, can't update AbsSiteKeyConfigLocator for [SiteId={1}]", new object[] { spdatabaseFromSiteId.Name, partitionId });
			return false;
		}

		// Token: 0x06014085 RID: 82053 RVA: 0x007C2C74 File Offset: 0x007C0E74
		public override async Task VerifyKeyAttributesAsync(string siteId, Uri customerKeyUri, Guid requestId)
		{
			using (Log.LogContext.Create(requestId))
			{
				ICredentials credentials = AbsHostServices.GetOAuthCredentialsForKeyVault(Guid.Parse(siteId));
				await SiteKeyStore.VerifyKeyAttributesAsync(customerKeyUri, credentials, CancellationToken.None, requestId).ConfigureAwait(false);
			}
		}

		// Token: 0x06014086 RID: 82054 RVA: 0x007C2F5C File Offset: 0x007C115C
		public override async Task<TenantKeyData> EncryptTenantKeyAsync(Guid requestId, string siteId, Uri customerKeyUri, TenantKeyData unencryptedTenantKey, CancellationToken cancellationToken)
		{
			TenantKeyData tenantKeyData;
			using (Log.LogContext.Create(requestId))
			{
				ICredentials credentials = AbsHostServices.GetOAuthCredentialsForKeyVault(Guid.Parse(siteId));
				string key = SPHttpUtility.Base64UrlEncode(unencryptedTenantKey.KeyValue.KEY);
				string encryptedTenantKey = await SiteKeyStore.EncryptKeyUsingVaultAsync(customerKeyUri, credentials, key, cancellationToken, requestId).ConfigureAwait(false);
				HostServices.Singleton.StartLoggingCorrelationId(requestId);
				if (string.IsNullOrWhiteSpace(encryptedTenantKey))
				{
					ULS.SendTraceTag(21803533U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not encrypt [TenantKeyId={0}] using [CustomerKeyUri={1}]", new object[] { unencryptedTenantKey.KeyId, customerKeyUri });
					tenantKeyData = null;
				}
				else
				{
					try
					{
						byte[] array = SPHttpUtility.FromBase64UrlEncodeString(encryptedTenantKey);
						tenantKeyData = new TenantKeyData(unencryptedTenantKey.KeyId, new DecryptionInfo(array, unencryptedTenantKey.KeyValue.IV));
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(21803534U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Invalid encrypted key returned for [TenantKeyId={0}] using [CustomerKeyUri={1}]. Error: {2}", new object[] { unencryptedTenantKey.KeyId, customerKeyUri, ex });
						tenantKeyData = null;
					}
				}
			}
			return tenantKeyData;
		}

		// Token: 0x06014087 RID: 82055 RVA: 0x007C3254 File Offset: 0x007C1454
		public override async Task<TenantKeyData> DecryptTenantKeyAsync(Guid requestId, string siteId, Uri customerKeyUri, TenantKeyData encryptedTenantKey, CancellationToken cancellationToken)
		{
			TenantKeyData tenantKeyData;
			using (Log.LogContext.Create(requestId))
			{
				ICredentials credentials = AbsHostServices.GetOAuthCredentialsForKeyVault(Guid.Parse(siteId));
				string key = SPHttpUtility.Base64UrlEncode(encryptedTenantKey.KeyValue.KEY);
				string decryptedTenantKey = await SiteKeyStore.DecryptKeyUsingVaultAsync(customerKeyUri, credentials, key, cancellationToken, requestId).ConfigureAwait(false);
				HostServices.Singleton.StartLoggingCorrelationId(requestId);
				if (string.IsNullOrWhiteSpace(decryptedTenantKey))
				{
					ULS.SendTraceTag(21803535U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not decrypt [TenantKeyId={0}] using [CustomerKeyUri={1}]", new object[] { encryptedTenantKey.KeyId, customerKeyUri });
					tenantKeyData = null;
				}
				else
				{
					try
					{
						byte[] array = SPHttpUtility.FromBase64UrlEncodeString(decryptedTenantKey);
						tenantKeyData = new TenantKeyData(encryptedTenantKey.KeyId, new DecryptionInfo(array, encryptedTenantKey.KeyValue.IV));
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(21803536U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Invalid decrypted key returned for [TenantKeyId={0}] using [CustomerKeyUri={1}]. Error: {2}", new object[] { encryptedTenantKey.KeyId, customerKeyUri, ex });
						tenantKeyData = null;
					}
				}
			}
			return tenantKeyData;
		}

		// Token: 0x06014088 RID: 82056 RVA: 0x007C32C4 File Offset: 0x007C14C4
		public override void ScheduleBlobsForDeletion(List<AbsBlobInfo> blobsToDelete)
		{
			if (this.IsKillSwitchActivated(BlobStore.DeleteFailedBlobsKillSwitch, "12/12/2017", "Abs_DeleteFailedBlobWrites"))
			{
				return;
			}
			using (new SPMonitoredScope("AbsHostServices.ScheduleBlobsForDeletion", 500U, new ISPScopedPerformanceMonitor[0]))
			{
				if (blobsToDelete == null)
				{
					throw new ArgumentNullException("blobsToDelete");
				}
				if (blobsToDelete.Count != 0)
				{
					AbsBlobInfo absBlobInfo = blobsToDelete[0];
					if (absBlobInfo != null)
					{
						string partition = absBlobInfo.Partition;
						SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(Guid.Parse(partition));
						if (!(spdatabaseFromSiteId == null) && spdatabaseFromSiteId.SupportsAddOrphanDeletedAbsBlobs)
						{
							SPStoredProceduresContent.tvpDeletedDocStreamsInfo tvpDeletedDocStreamsInfo;
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddOrphanAbsBlobsToDeletedAbsBlobs(out tvpDeletedDocStreamsInfo))
							{
								foreach (AbsBlobInfo absBlobInfo2 in blobsToDelete)
								{
									if (!string.Equals(partition, absBlobInfo2.Partition, StringComparison.InvariantCultureIgnoreCase))
									{
										string text = "Blobs to delete must be from the same partition";
										ULS.SendTraceTag(34710720U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
										throw new ArgumentException(text);
									}
									tvpDeletedDocStreamsInfo.Add(null, Guid.Parse(absBlobInfo2.Partition), Guid.Empty, Guid.Parse(absBlobInfo2.AbsId), new byte[0], 0L, PartitionDefinition.PreviewAlloc.SqlId, (int)((absBlobInfo2.CompressionType == null) ? CompressionInfo.CompressionType.None : absBlobInfo2.CompressionType.Value), absBlobInfo2.AbsLocatorId);
								}
								try
								{
									spdatabaseFromSiteId.SqlSession.ExecuteNonQuery(spsqlCommand);
								}
								catch (InvalidOperationException ex)
								{
									ULS.SendTraceTag(34710721U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to add orphan ABS blobs to the deleted blobs table with exception message: '{0}'", new object[] { ex.Message });
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06014089 RID: 82057 RVA: 0x007C34F0 File Offset: 0x007C16F0
		internal static bool AddAzureJobFunctions(string contentDBName, Guid correlationId, AzureJobsConfig azureJobsConfig, int batchSize, List<RemoteFunction> remoteFunctions)
		{
			return AbsHostServices.AddAzureJobFunctions(contentDBName, correlationId, azureJobsConfig, batchSize, remoteFunctions, null);
		}

		// Token: 0x0601408A RID: 82058 RVA: 0x007C3524 File Offset: 0x007C1724
		internal static bool AddAzureJobFunctions(string contentDBName, Guid correlationId, AzureJobsConfig azureJobsConfig, int batchSize, List<RemoteFunction> remoteFunctions, TimeSpan? initialVisibilityDelay)
		{
			if (azureJobsConfig == null)
			{
				throw new ArgumentNullException("azureJobsConfig");
			}
			if (remoteFunctions.Count == 0)
			{
				return true;
			}
			if (AzureJobsLog.Log == null)
			{
				AzureJobsLog.Log = new ABSBlobStoreLog();
			}
			BatchConfiguration batchConfiguration = new BatchConfiguration();
			batchConfiguration.MaximumRemoteFunctionExecutionTime = TimeSpan.FromHours(0.75);
			batchConfiguration.MaximumRemoteFunctionsPerBatch = batchSize;
			batchConfiguration.ClientSettings = new Dictionary<string, string>();
			batchConfiguration.ClientSettings["MachineName"] = Environment.MachineName;
			batchConfiguration.ClientSettings["ProcessName"] = Process.GetCurrentProcess().ProcessName;
			batchConfiguration.ClientSettings["ULSCorrelationId"] = correlationId.ToString("D");
			batchConfiguration.ClientSettings["DatabaseName"] = contentDBName;
			batchConfiguration.ClientSettings["Timestamp"] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
			IAzureJobsProcessor azureJobsProcessor = new DefaultAzureJobsProcessor(azureJobsConfig.Providers.Select<AzureMessageProviderConfig, IMessageProvider>((AzureMessageProviderConfig c) => c.Provider), azureJobsConfig.Providers.Select<AzureMessageProviderConfig, IMessageProvider>((AzureMessageProviderConfig c) => c.PoisonProvider), 3, TimeSpan.FromSeconds(30.0), null);
			bool result = azureJobsProcessor.AddFunctionsAsync(correlationId.ToString("D"), remoteFunctions, batchConfiguration, new AzureJobsRequestInfo(CancellationToken.None, correlationId, initialVisibilityDelay)).Result;
			ULS.SendTraceTag(36471705U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "AzureJob invoked with result = {0}", new object[] { result });
			return result;
		}

		// Token: 0x0400D1AA RID: 53674
		private const int MaxProvisioningAttempts = 10;

		// Token: 0x0400D1AB RID: 53675
		internal const string SiteSubscriptionReadyForBringYourOwnKeyPropertyName = "ReadyForBringYourOwnKey";

		// Token: 0x0400D1AC RID: 53676
		private static readonly Lazy<AbsHostServices> _lazy = new Lazy<AbsHostServices>(() => new AbsHostServices());

		// Token: 0x0400D1AD RID: 53677
		private byte[] _hostRuntimeConfigBytes;

		// Token: 0x0400D1AE RID: 53678
		private static bool s_AbsStoreIsCurrent;

		// Token: 0x0400D1AF RID: 53679
		private static readonly SPReaderWriterLock s_AbsStoreLock = new SPReaderWriterLock("AbsHostServices");

		// Token: 0x0400D1B0 RID: 53680
		private static volatile BlobStore s_AbsStore;

		// Token: 0x0400D1B1 RID: 53681
		private static readonly Guid s_useFunSiteOAuthKillSwitch = new Guid("012dbe21-a3fb-46b6-8306-0e8cda7e8676");

		// Token: 0x0400D1B2 RID: 53682
		private static readonly Guid s_IgnoreFunSiteFetchIssueKillSwitch = new Guid("cade2c6b-318c-4bfc-b581-8c3ab0e8fd7e");

		// Token: 0x0400D1B3 RID: 53683
		private static object _syncRoot = new object();

		// Token: 0x0400D1B4 RID: 53684
		private AbsContainerPoolPair m_HostContainerPools;

		// Token: 0x0400D1B5 RID: 53685
		public static readonly Regex RegexAccountNameParser = new Regex("([a-z]+)(\\d+)([a-z]+)");
	}
}
