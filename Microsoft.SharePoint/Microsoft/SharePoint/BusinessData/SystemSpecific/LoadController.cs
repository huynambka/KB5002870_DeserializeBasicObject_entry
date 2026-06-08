using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x02003758 RID: 14168
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class LoadController : MarshalByRefObject, ILoadController, IDisposable
	{
		// Token: 0x06020CFE RID: 134398 RVA: 0x00B5CFAC File Offset: 0x00B5B1AC
		internal LoadController(BdcServiceApplicationProxy proxy)
		{
			if (proxy == null)
			{
				throw new ArgumentException("proxy");
			}
			ULS.SendTraceTag(1651651699U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting BdcServiceApplicationProxy for SafetyNet : {0}", new object[] { proxy.Name });
			this.id = proxy.Id;
			this.Initialize(new SharePointThrottlingRulesProvider(proxy));
		}

		// Token: 0x06020CFF RID: 134399 RVA: 0x00B5D020 File Offset: 0x00B5B220
		internal LoadController(PersistedLoadControllerThrottleData throttleData)
		{
			if (throttleData == null)
			{
				throw new ArgumentException("throttleData");
			}
			ULS.SendTraceTag(1668952121U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting PersistedLoadControllerThrottleData for SafetyNet");
			this.id = throttleData.Id;
			this.Initialize(throttleData);
		}

		// Token: 0x06020D00 RID: 134400 RVA: 0x00B5D07C File Offset: 0x00B5B27C
		~LoadController()
		{
			this.Dispose(false);
		}

		// Token: 0x1700A70D RID: 42765
		// (get) Token: 0x06020D01 RID: 134401 RVA: 0x00B5D0AC File Offset: 0x00B5B2AC
		internal Guid Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700A70E RID: 42766
		// (get) Token: 0x06020D02 RID: 134402 RVA: 0x00B5D0B4 File Offset: 0x00B5B2B4
		internal int ConnectionCount
		{
			get
			{
				return this.connections;
			}
		}

		// Token: 0x06020D03 RID: 134403 RVA: 0x00B5D0BC File Offset: 0x00B5B2BC
		public bool ContainsThrottleRule(ThrottleScope throttleScope, ThrottleType throttleType)
		{
			this.rwLock.AcquireReaderLock(300000);
			bool flag;
			try
			{
				flag = this.throttlingRules.ContainsKey(throttleScope) && this.throttlingRules[throttleScope].ThrottleTypes.Contains(throttleType);
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return flag;
		}

		// Token: 0x06020D04 RID: 134404 RVA: 0x00B5D124 File Offset: 0x00B5B324
		public bool IsThrottleRuleEnabled(ThrottleScope throttleScope, ThrottleType throttleType)
		{
			this.rwLock.AcquireReaderLock(300000);
			bool flag;
			try
			{
				if (!this.throttlingRules.ContainsKey(throttleScope))
				{
					flag = false;
				}
				else
				{
					flag = this.throttlingRules[throttleScope].IsEnabled(this.Id, throttleType);
				}
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return flag;
		}

		// Token: 0x06020D05 RID: 134405 RVA: 0x00B5D18C File Offset: 0x00B5B38C
		public int GetThrottleRuleDefault(ThrottleScope throttleScope, ThrottleType throttleType)
		{
			this.rwLock.AcquireReaderLock(300000);
			int @default;
			try
			{
				if (!this.throttlingRules.ContainsKey(throttleScope) || !this.throttlingRules[throttleScope].ThrottleTypes.Contains(throttleType))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SafetyNet_ThrottleRuleDoesNotExist"), new object[] { throttleScope, throttleType }));
				}
				ThrottleScopeRule throttleScopeRule = this.throttlingRules[throttleScope];
				@default = throttleScopeRule.GetConfigValues(this.Id, throttleType).Default;
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return @default;
		}

		// Token: 0x06020D06 RID: 134406 RVA: 0x00B5D248 File Offset: 0x00B5B448
		public int GetThrottleRuleMax(ThrottleScope throttleScope, ThrottleType throttleType)
		{
			this.rwLock.AcquireReaderLock(300000);
			int max;
			try
			{
				if (!this.throttlingRules.ContainsKey(throttleScope) || !this.throttlingRules[throttleScope].ThrottleTypes.Contains(throttleType))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SafetyNet_ThrottleRuleDoesNotExist"), new object[] { throttleScope, throttleType }));
				}
				ThrottleScopeRule throttleScopeRule = this.throttlingRules[throttleScope];
				max = throttleScopeRule.GetConfigValues(this.Id, throttleType).Max;
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return max;
		}

		// Token: 0x06020D07 RID: 134407 RVA: 0x00B5D304 File Offset: 0x00B5B504
		public void OverrideThrottleRuleDefault(ThrottleScope throttleScope, ThrottleType throttleType, int defaultValue)
		{
			if (defaultValue < 0)
			{
				throw new ArgumentException("defaultValue");
			}
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				if (!this.throttlingRules.ContainsKey(throttleScope) || !this.throttlingRules[throttleScope].ThrottleTypes.Contains(throttleType))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SafetyNet_ThrottleRuleDoesNotExist"), new object[] { throttleScope, throttleType }));
				}
				LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(300000);
				try
				{
					ThrottleScopeRule throttleScopeRule = this.throttlingRules[throttleScope];
					if (defaultValue > throttleScopeRule.GetConfigValues(this.Id, throttleType).Max)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SafetyNet_ThrottleRuleOverrideValueNotAllowed"), new object[]
						{
							throttleScope,
							throttleType,
							throttleScopeRule.GetConfigValues(this.Id, throttleType).Max
						}));
					}
					ULS.SendTraceTag(1651651700U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Overriding throttle level for SystemType : {0}, ThrottleLevel : {1}, Override default : {2}", new object[] { throttleScope, throttleType, defaultValue });
					throttleScopeRule.SetDefaultLimit(this.Id, throttleType, defaultValue);
				}
				finally
				{
					this.rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
		}

		// Token: 0x06020D08 RID: 134408 RVA: 0x00B5D4B4 File Offset: 0x00B5B6B4
		public void Stop()
		{
			if (this.rulesFreshnessTimer != null)
			{
				ULS.SendTraceTag(1701142841U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Disposing throttling rules freshness timer.");
				this.rulesFreshnessTimer.Dispose();
			}
		}

		// Token: 0x06020D09 RID: 134409 RVA: 0x00B5D4DF File Offset: 0x00B5B6DF
		internal static ILoadController GetLoadController(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			return lobSystemInstance.GetLobSystem().Catalog.GetLoadController();
		}

		// Token: 0x06020D0A RID: 134410 RVA: 0x00B5D500 File Offset: 0x00B5B700
		internal void DeleteThrottleRule(ThrottleScope throttleScope, ThrottleType throttleType)
		{
			if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.Local, false))
			{
				throw new AccessDeniedException(ExceptionHelper.Instance.GetLocalizedMessage(StandardExceptionMessageTags.AccessDeniedException));
			}
			if (this.throttlingRules.ContainsKey(throttleScope))
			{
				ThrottleScopeRule throttleScopeRule = this.throttlingRules[throttleScope];
				throttleScopeRule.RemoveRule(this.Id, throttleType);
				if (throttleScopeRule.ThrottleTypes.Count == 0)
				{
					this.throttlingRules.Remove(throttleScope);
				}
			}
			ULS.SendTraceTag(1651651703U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Removing Throttle rule for ThrottleScope : {0}, ThrottleType : {1}.", new object[] { throttleScope, throttleType });
			SafetyNetStruct safetyNetStruct = new SafetyNetStruct(throttleScope, throttleType, 0, 0, false, this.Id);
			this.provider.RemoveThrottlingRule(safetyNetStruct);
		}

		// Token: 0x06020D0B RID: 134411 RVA: 0x00B5D5BC File Offset: 0x00B5B7BC
		internal void SetThrottleRuleConfigValues(ThrottleScope throttleScope, ThrottleType throttleType, ThrottleConfigValues configValues)
		{
			if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.Local, false))
			{
				throw new AccessDeniedException(ExceptionHelper.Instance.GetLocalizedMessage(StandardExceptionMessageTags.AccessDeniedException));
			}
			if (configValues.Max < 0 || configValues.Default < 0 || configValues.Max < configValues.Default)
			{
				throw new ArgumentException("configValues");
			}
			ThrottleScopeRule throttleScopeRule;
			if (!this.throttlingRules.ContainsKey(throttleScope))
			{
				throttleScopeRule = new ThrottleScopeRule();
				this.throttlingRules[throttleScope] = throttleScopeRule;
			}
			else
			{
				throttleScopeRule = this.throttlingRules[throttleScope];
			}
			throttleScopeRule.AddRule(this.Id, throttleType, configValues);
			ULS.SendTraceTag(1651651704U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting Throttle Limit, ThrottleScope : {0}, ThrottleType : {1}, MaxLimit : {2}, DefaultLimit : {3}, Enabled : {4}", new object[] { throttleScope, throttleType, configValues.Max, configValues.Default, configValues.Enabled });
			SafetyNetStruct safetyNetStruct = new SafetyNetStruct(throttleScope, throttleType, configValues.Max, configValues.Default, configValues.Enabled, this.Id);
			this.provider.AddThrottlingRule(safetyNetStruct);
		}

		// Token: 0x06020D0C RID: 134412 RVA: 0x00B5D6E4 File Offset: 0x00B5B8E4
		internal ThrottleConfigValues GetThrottleRuleConfigValues(ThrottleScope throttleScope, ThrottleType throttleType)
		{
			if (!this.throttlingRules.ContainsKey(throttleScope))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SafetyNet_ThrottleRuleDoesNotExist"), new object[] { throttleScope, throttleType }));
			}
			ThrottleScopeRule throttleScopeRule = this.throttlingRules[throttleScope];
			if (!throttleScopeRule.ThrottleTypes.Contains(throttleType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SafetyNet_ThrottleRuleDoesNotExist"), new object[] { throttleScope, throttleType }));
			}
			return throttleScopeRule.GetConfigValues(this.Id, throttleType);
		}

		// Token: 0x06020D0D RID: 134413 RVA: 0x00B5D79C File Offset: 0x00B5B99C
		internal void IncrementConnectionCounter()
		{
			if (this.IsThrottleRuleEnabled(ThrottleScope.Global, ThrottleType.Connections))
			{
				int throttleRuleDefault = this.GetThrottleRuleDefault(ThrottleScope.Global, ThrottleType.Connections);
				if (this.connections >= throttleRuleDefault)
				{
					ULS.SendTraceTag(1651651705U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Throttling, maximum allowed connections {0} has been reached.", new object[] { throttleRuleDefault });
					throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingConnections"), new object[] { throttleRuleDefault }));
				}
				Interlocked.Increment(ref this.connections);
			}
		}

		// Token: 0x06020D0E RID: 134414 RVA: 0x00B5D828 File Offset: 0x00B5BA28
		internal void DecrementConnectionCounter()
		{
			if (this.IsThrottleRuleEnabled(ThrottleScope.Global, ThrottleType.Connections))
			{
				Interlocked.Decrement(ref this.connections);
			}
		}

		// Token: 0x06020D0F RID: 134415 RVA: 0x00B5D840 File Offset: 0x00B5BA40
		private void Initialize(IThrottlingRulesProvider rulesProvider)
		{
			this.provider = rulesProvider;
			this.throttlingRules = new Dictionary<ThrottleScope, ThrottleScopeRule>(5);
			ULS.SendTraceTag(1651651701U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Initializing ThrottlingRules for SafetyNet.");
			this.RefreshThrottlingRules(null);
			this.rulesFreshnessTimer = new Timer(new TimerCallback(this.RefreshThrottlingRules), null, 60000, 60000);
		}

		// Token: 0x06020D10 RID: 134416 RVA: 0x00B5D8A0 File Offset: 0x00B5BAA0
		private void RefreshThrottlingRules(object stateInfo)
		{
			SPObjectStatus status = SPFarm.Local.Status;
			if (status != SPObjectStatus.Online && status != SPObjectStatus.Upgrading)
			{
				return;
			}
			SafetyNetStruct[] array = null;
			try
			{
				ULS.SendTraceTag(1701143088U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Refreshing ThrottlingRules for SafetyNet.");
				array = this.provider.GetThrottlingRules();
				ULS.SendTraceTag(1701143089U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Fetched ThrottlingRules from provider.");
				if (!this.HasThrottlingRulesChanged(array))
				{
					return;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1714840676U, ULSCat.msoulscat_SPS_BusinessData, ex, "LoadController::RefreshThrottlingRules failed: {0}", new object[] { ex });
			}
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(300000);
				try
				{
					if (array != null && array.Length > 0)
					{
						foreach (SafetyNetStruct safetyNetStruct in array)
						{
							ThrottleScopeRule throttleScopeRule;
							if (this.throttlingRules.ContainsKey(safetyNetStruct.ThrottleScope))
							{
								throttleScopeRule = this.throttlingRules[safetyNetStruct.ThrottleScope];
							}
							else
							{
								throttleScopeRule = new ThrottleScopeRule();
								this.throttlingRules[safetyNetStruct.ThrottleScope] = throttleScopeRule;
							}
							throttleScopeRule.AddRule(this.Id, safetyNetStruct.ThrottleType, new ThrottleConfigValues(safetyNetStruct.MaxLimit, safetyNetStruct.DefaultLimit, safetyNetStruct.Enabled, safetyNetStruct.ProxyId));
							ULS.SendTraceTag(1651651702U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting Rule, ThrottleScope : {0}, ThrottleType : {1}, MaxLimit : {2}, DefaultLimit : {3}", new object[] { safetyNetStruct.ThrottleScope, safetyNetStruct.ThrottleType, safetyNetStruct.MaxLimit, safetyNetStruct.DefaultLimit });
						}
					}
					else
					{
						ULS.SendTraceTag(1701143090U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "No ThrottlingRules found.");
					}
					this.lastRefresh = array;
				}
				finally
				{
					this.rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(1701143091U, ULSCat.msoulscat_SPS_BusinessData, ex2, "LoadController::RefreshThrottlingRules failed: {0}", new object[] { ex2 });
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			ULS.SendTraceTag(1701143092U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Done refreshing ThrottlingRules for SafetyNet.");
		}

		// Token: 0x06020D11 RID: 134417 RVA: 0x00B5DB44 File Offset: 0x00B5BD44
		private bool HasThrottlingRulesChanged(SafetyNetStruct[] safetyNetStructs)
		{
			if (this.lastRefresh == null && safetyNetStructs != null)
			{
				return true;
			}
			if (this.lastRefresh != null && safetyNetStructs == null)
			{
				return true;
			}
			if (this.lastRefresh.Length != safetyNetStructs.Length)
			{
				return true;
			}
			for (int i = 0; i < this.lastRefresh.Length; i++)
			{
				if (!this.lastRefresh[i].Equals(safetyNetStructs[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06020D12 RID: 134418 RVA: 0x00B5DBA2 File Offset: 0x00B5BDA2
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020D13 RID: 134419 RVA: 0x00B5DBB1 File Offset: 0x00B5BDB1
		private void Dispose(bool disposing)
		{
			if (!this.disposed && disposing)
			{
				this.Stop();
			}
		}

		// Token: 0x0401AACF RID: 109263
		private const int LockTimeout = 300000;

		// Token: 0x0401AAD0 RID: 109264
		private IDictionary<ThrottleScope, ThrottleScopeRule> throttlingRules;

		// Token: 0x0401AAD1 RID: 109265
		private Guid id;

		// Token: 0x0401AAD2 RID: 109266
		private int connections;

		// Token: 0x0401AAD3 RID: 109267
		private ReaderWriterLock rwLock = new ReaderWriterLock();

		// Token: 0x0401AAD4 RID: 109268
		private IThrottlingRulesProvider provider;

		// Token: 0x0401AAD5 RID: 109269
		private Timer rulesFreshnessTimer;

		// Token: 0x0401AAD6 RID: 109270
		private bool disposed;

		// Token: 0x0401AAD7 RID: 109271
		private SafetyNetStruct[] lastRefresh;
	}
}
