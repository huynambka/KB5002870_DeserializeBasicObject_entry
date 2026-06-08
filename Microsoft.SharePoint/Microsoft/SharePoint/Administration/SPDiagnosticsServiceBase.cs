using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000865 RID: 2149
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPDiagnosticsServiceBase : SPService, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x0600580B RID: 22539
		protected abstract IEnumerable<SPDiagnosticsArea> ProvideAreas();

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x0600580C RID: 22540 RVA: 0x002A5BCA File Offset: 0x002A3DCA
		protected virtual string ResourceDll
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600580D RID: 22541 RVA: 0x002A5BCD File Offset: 0x002A3DCD
		protected SPDiagnosticsServiceBase()
		{
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x002A5BE0 File Offset: 0x002A3DE0
		protected SPDiagnosticsServiceBase(string name, SPFarm parent)
			: base(name, parent)
		{
		}

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x0600580F RID: 22543 RVA: 0x002A5BF5 File Offset: 0x002A3DF5
		public SPDiagnosticsCollection<SPDiagnosticsArea> Areas
		{
			get
			{
				this.EnsureAreas();
				return this.m_areas;
			}
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x002A5C04 File Offset: 0x002A3E04
		private void EnsureAreas()
		{
			if (this.m_areas == null)
			{
				SPDiagnosticsCollection<SPDiagnosticsArea> spdiagnosticsCollection = new SPDiagnosticsCollection<SPDiagnosticsArea>(this.ProvideAreas());
				uint num = 1U;
				foreach (SPDiagnosticsArea spdiagnosticsArea in spdiagnosticsCollection)
				{
					spdiagnosticsArea.DiagnosticsService = this;
					if (spdiagnosticsArea.Id == 0U)
					{
						spdiagnosticsArea.Id = num << 16;
						num += 1U;
					}
				}
				this.GetLocalizedNames<SPDiagnosticsArea>(spdiagnosticsCollection);
				this.m_areas = spdiagnosticsCollection;
			}
		}

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x06005811 RID: 22545 RVA: 0x002A5C88 File Offset: 0x002A3E88
		public Guid CorrelationVisibleID
		{
			get
			{
				return ULS.CorrelationGetVisibleID();
			}
		}

		// Token: 0x06005812 RID: 22546 RVA: 0x002A5C8F File Offset: 0x002A3E8F
		protected static T GetLocal<T>() where T : SPDiagnosticsServiceBase, new()
		{
			return SPDiagnosticsServiceBase.GetLocalToFarm<T>(SPFarm.Local);
		}

		// Token: 0x06005813 RID: 22547 RVA: 0x002A5C9C File Offset: 0x002A3E9C
		protected static T GetLocalToFarm<T>(SPFarm farm) where T : SPDiagnosticsServiceBase, new()
		{
			if (farm == null)
			{
				return default(T);
			}
			T t = farm.Services.GetValue<T>();
			if (t == null)
			{
				lock (SPDiagnosticsServiceBase.s_syncRoot)
				{
					t = farm.Services.GetValue<T>();
					if (t == null)
					{
						t = (T)((object)Activator.CreateInstance(typeof(T), new object[]
						{
							"",
							SPFarm.Local
						}));
						t.Update();
					}
				}
			}
			return t;
		}

		// Token: 0x06005814 RID: 22548 RVA: 0x002A5D5C File Offset: 0x002A3F5C
		public void SetAll(TraceSeverity traceSeverity, EventSeverity eventSeverity)
		{
			foreach (SPDiagnosticsArea spdiagnosticsArea in this.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					spdiagnosticsCategory.TraceSeverity = traceSeverity;
					spdiagnosticsCategory.EventSeverity = eventSeverity;
				}
			}
		}

		// Token: 0x06005815 RID: 22549 RVA: 0x002A5DE8 File Offset: 0x002A3FE8
		public void SetAll(TraceSeverity traceSeverity)
		{
			foreach (SPDiagnosticsArea spdiagnosticsArea in this.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					spdiagnosticsCategory.TraceSeverity = traceSeverity;
				}
			}
		}

		// Token: 0x06005816 RID: 22550 RVA: 0x002A5E6C File Offset: 0x002A406C
		public void SetAll(EventSeverity eventSeverity)
		{
			foreach (SPDiagnosticsArea spdiagnosticsArea in this.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					spdiagnosticsCategory.EventSeverity = eventSeverity;
				}
			}
		}

		// Token: 0x06005817 RID: 22551 RVA: 0x002A5EF0 File Offset: 0x002A40F0
		public void ResetAll()
		{
			foreach (SPDiagnosticsArea spdiagnosticsArea in this.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					spdiagnosticsCategory.EventSeverity = spdiagnosticsCategory.DefaultEventSeverity;
					spdiagnosticsCategory.TraceSeverity = spdiagnosticsCategory.DefaultTraceSeverity;
				}
			}
		}

		// Token: 0x06005818 RID: 22552 RVA: 0x002A5F84 File Offset: 0x002A4184
		public override void Update()
		{
			Dictionary<string, SPDiagnosticsServiceBase.ThrottleLevels> dictionary = new Dictionary<string, SPDiagnosticsServiceBase.ThrottleLevels>();
			if (this.m_areas != null || !base.WasCreated)
			{
				Hashtable hashtable = new Hashtable();
				foreach (SPDiagnosticsArea spdiagnosticsArea in this.Areas)
				{
					foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
					{
						SPDiagnosticsServiceBase.ThrottleLevels throttleLevels = this.m_Throttles[spdiagnosticsCategory.Id] as SPDiagnosticsServiceBase.ThrottleLevels;
						if (throttleLevels == null)
						{
							throttleLevels = new SPDiagnosticsServiceBase.ThrottleLevels(spdiagnosticsCategory.DefaultEventSeverity, spdiagnosticsCategory.DefaultTraceSeverity);
						}
						SPDiagnosticsServiceBase.ThrottleLevels throttleLevels2 = new SPDiagnosticsServiceBase.ThrottleLevels(spdiagnosticsCategory.EventSeverity, spdiagnosticsCategory.TraceSeverity);
						if (spdiagnosticsCategory.EventSeverity != spdiagnosticsCategory.DefaultEventSeverity || spdiagnosticsCategory.TraceSeverity != spdiagnosticsCategory.DefaultTraceSeverity)
						{
							hashtable[spdiagnosticsCategory.Id] = throttleLevels2;
						}
						if (spdiagnosticsCategory.Shadow && (!base.WasCreated || throttleLevels.EventSeverity != throttleLevels2.EventSeverity || throttleLevels.TraceSeverity != throttleLevels2.TraceSeverity))
						{
							dictionary[spdiagnosticsCategory.Name] = throttleLevels2;
						}
					}
				}
				this.m_Throttles = hashtable;
			}
			base.Update();
			if (dictionary.Count > 0)
			{
				this.UpdateShadowCategories(dictionary);
			}
		}

		// Token: 0x06005819 RID: 22553 RVA: 0x002A6120 File Offset: 0x002A4320
		private void UpdateShadowCategories(Dictionary<string, SPDiagnosticsServiceBase.ThrottleLevels> shadowThrottles)
		{
			foreach (SPService spservice in SPFarm.Local.Services)
			{
				SPDiagnosticsServiceBase spdiagnosticsServiceBase = spservice as SPDiagnosticsServiceBase;
				if (spdiagnosticsServiceBase != null && spdiagnosticsServiceBase.Id != base.Id)
				{
					bool flag = false;
					foreach (string text in shadowThrottles.Keys)
					{
						foreach (SPDiagnosticsArea spdiagnosticsArea in spdiagnosticsServiceBase.Areas)
						{
							SPDiagnosticsCategory spdiagnosticsCategory = spdiagnosticsArea.Categories[text];
							if (spdiagnosticsCategory != null && (spdiagnosticsCategory.Shadow || spdiagnosticsServiceBase is SPDiagnosticsService))
							{
								SPDiagnosticsServiceBase.ThrottleLevels throttleLevels = shadowThrottles[text];
								if (spdiagnosticsCategory.EventSeverity != throttleLevels.EventSeverity)
								{
									spdiagnosticsCategory.EventSeverity = throttleLevels.EventSeverity;
									flag = true;
								}
								if (spdiagnosticsCategory.TraceSeverity != throttleLevels.TraceSeverity)
								{
									spdiagnosticsCategory.TraceSeverity = throttleLevels.TraceSeverity;
									flag = true;
								}
							}
						}
					}
					if (flag)
					{
						spdiagnosticsServiceBase.Update();
					}
				}
			}
		}

		// Token: 0x0600581A RID: 22554 RVA: 0x002A62BC File Offset: 0x002A44BC
		internal void GetCategoryThrottles(IEnumerable<SPDiagnosticsCategory> items)
		{
			foreach (SPDiagnosticsCategory spdiagnosticsCategory in items)
			{
				SPDiagnosticsServiceBase.ThrottleLevels throttleLevels = this.m_Throttles[spdiagnosticsCategory.Id] as SPDiagnosticsServiceBase.ThrottleLevels;
				if (throttleLevels != null)
				{
					spdiagnosticsCategory.TraceSeverity = throttleLevels.TraceSeverity;
					spdiagnosticsCategory.EventSeverity = throttleLevels.EventSeverity;
				}
			}
		}

		// Token: 0x0600581B RID: 22555 RVA: 0x002A6334 File Offset: 0x002A4534
		internal void GetLocalizedNames<T>(IEnumerable<T> items) where T : SPDiagnosticsItem
		{
			if (this.ResourceDll == null)
			{
				return;
			}
			IntPtr intPtr = SPDiagnosticsServiceBase.NativeMethods.LoadLibraryEx(this.ResourceDll, IntPtr.Zero, 2U);
			if (intPtr == IntPtr.Zero)
			{
				return;
			}
			try
			{
				foreach (T t in items)
				{
					SPDiagnosticsItem spdiagnosticsItem = t;
					StringBuilder stringBuilder = new StringBuilder(512);
					uint num = SPDiagnosticsServiceBase.NativeMethods.FormatMessage(2303U, intPtr, spdiagnosticsItem.MessageId, 0, stringBuilder, stringBuilder.Capacity, IntPtr.Zero);
					if (num > 0U && stringBuilder.Length > 0)
					{
						string text = stringBuilder.ToString().Trim();
						if (spdiagnosticsItem is SPDiagnosticsArea)
						{
							string[] array = text.Split(new char[] { '-' });
							text = array[array.Length - 1];
						}
						spdiagnosticsItem.LocalizedName = text;
					}
				}
			}
			finally
			{
				SPDiagnosticsServiceBase.NativeMethods.FreeLibrary(intPtr);
			}
		}

		// Token: 0x0600581C RID: 22556 RVA: 0x002A643C File Offset: 0x002A463C
		private static string FormatStringForLog(string unformatted, params object[] data)
		{
			if (string.IsNullOrEmpty(unformatted))
			{
				return string.Empty;
			}
			try
			{
				if (data != null && data.Length > 0)
				{
					return string.Format(CultureInfo.InvariantCulture, unformatted, data);
				}
			}
			catch (FormatException ex)
			{
				ULS.ShipAssertTag(1701405752U, ULSCat.msoulscat_ULS, false, "Warning: string \"{0}\" could not be formatted properly, as it raised the following exception: {1}", new object[]
				{
					unformatted,
					ex.ToString()
				});
			}
			return unformatted;
		}

		// Token: 0x0600581D RID: 22557 RVA: 0x002A64B4 File Offset: 0x002A46B4
		public void WriteTrace(uint id, SPDiagnosticsCategory category, TraceSeverity severity, string output, params object[] data)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			if (!Enum.IsDefined(typeof(TraceSeverity), (int)severity) || severity == TraceSeverity.None)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText", new object[0]), new object[] { "severity" }));
			}
			if (SPDiagnosticsServiceBase.GetThrottleLevels(category).TraceSeverity < severity)
			{
				return;
			}
			string text = SPDiagnosticsServiceBase.FormatStringForLog(output, data);
			string text2 = ((category.Area == null || string.IsNullOrEmpty(category.Area.Name)) ? "Unknown" : category.Area.Name);
			ULS.__ULSSendCustomTrace(id, category.Name, text2, (ULSTraceLevel)severity, text, new object[0]);
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x002A65D8 File Offset: 0x002A47D8
		public void WriteEvent(ushort id, SPDiagnosticsCategory category, EventSeverity severity, string output, params object[] data)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			if (!Enum.IsDefined(typeof(EventSeverity), (int)severity) || severity == EventSeverity.None)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText", new object[0]), new object[] { "severity" }));
			}
			EventLogEntryType eventType;
			ULSTraceLevel ulstraceLevel;
			if (severity <= EventSeverity.Warning)
			{
				if (severity <= EventSeverity.ErrorSecurityBreach)
				{
					if (severity != EventSeverity.ErrorServiceUnavailable && severity != EventSeverity.ErrorSecurityBreach)
					{
						goto IL_00F1;
					}
				}
				else if (severity != EventSeverity.ErrorCritical && severity != EventSeverity.Error)
				{
					if (severity != EventSeverity.Warning)
					{
						goto IL_00F1;
					}
					goto IL_00DA;
				}
				eventType = EventLogEntryType.Error;
				ulstraceLevel = (ULSTraceLevel)1;
				goto IL_00FB;
			}
			if (severity <= EventSeverity.SuccessAudit)
			{
				if (severity == EventSeverity.FailureAudit)
				{
					goto IL_00DA;
				}
				if (severity != EventSeverity.SuccessAudit)
				{
					goto IL_00F1;
				}
			}
			else if (severity != EventSeverity.Information && severity != EventSeverity.Success && severity != EventSeverity.Verbose)
			{
				goto IL_00F1;
			}
			eventType = EventLogEntryType.Information;
			ulstraceLevel = (ULSTraceLevel)18;
			goto IL_00FB;
			IL_00DA:
			eventType = EventLogEntryType.Warning;
			ulstraceLevel = (ULSTraceLevel)8;
			goto IL_00FB;
			IL_00F1:
			eventType = EventLogEntryType.Information;
			ulstraceLevel = (ULSTraceLevel)18;
			IL_00FB:
			SPDiagnosticsServiceBase.ThrottleLevels throttleLevels = SPDiagnosticsServiceBase.GetThrottleLevels(category);
			if (throttleLevels.EventSeverity < severity && throttleLevels.TraceSeverity < (TraceSeverity)ulstraceLevel)
			{
				return;
			}
			string formatted = SPDiagnosticsServiceBase.FormatStringForLog(output, data);
			string area = ((category.Area == null || string.IsNullOrEmpty(category.Area.Name)) ? SPResource.GetString("Unknown", new object[0]) : category.Area.Name);
			if (throttleLevels.EventSeverity >= severity)
			{
				SecurityContext.RunAsProcess(delegate
				{
					EventLog.WriteEntry(area, (formatted.Length <= 31000) ? formatted : formatted.Substring(0, 31000), eventType, (int)id, (short)category.MessageId);
				});
			}
			if (throttleLevels.TraceSeverity >= (TraceSeverity)ulstraceLevel)
			{
				ULS.__ULSSendCustomTrace((uint)id, category.Name, area, ulstraceLevel, formatted, new object[0]);
			}
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x002A67AC File Offset: 0x002A49AC
		private static SPDiagnosticsServiceBase.ThrottleLevels GetThrottleLevels(SPDiagnosticsCategory level)
		{
			SPDiagnosticsArea area = level.Area;
			SPDiagnosticsServiceBase spdiagnosticsServiceBase = ((area == null) ? null : area.DiagnosticsService);
			if (spdiagnosticsServiceBase == null)
			{
				return new SPDiagnosticsServiceBase.ThrottleLevels(level.EventSeverity, level.TraceSeverity);
			}
			Dictionary<uint, SPDiagnosticsServiceBase.ThrottleLevels> dictionary;
			if (!SPDiagnosticsServiceBase.s_throttleCache.TryGetValue(spdiagnosticsServiceBase.Id, out dictionary) || dictionary == null)
			{
				dictionary = SPDiagnosticsServiceBase.RefreshThrottleLevels(spdiagnosticsServiceBase.Id);
			}
			SPDiagnosticsServiceBase.ThrottleLevels throttleLevels;
			if (dictionary != null && dictionary.TryGetValue(level.Id, out throttleLevels))
			{
				return throttleLevels;
			}
			return new SPDiagnosticsServiceBase.ThrottleLevels(level.EventSeverity, level.TraceSeverity);
		}

		// Token: 0x06005820 RID: 22560 RVA: 0x002A6834 File Offset: 0x002A4A34
		private static Dictionary<uint, SPDiagnosticsServiceBase.ThrottleLevels> RefreshThrottleLevels(Guid objectId)
		{
			Dictionary<uint, SPDiagnosticsServiceBase.ThrottleLevels> dictionary = null;
			SPDiagnosticsServiceBase spdiagnosticsServiceBase = SPFarm.Local.GetObject(objectId) as SPDiagnosticsServiceBase;
			if (spdiagnosticsServiceBase == null)
			{
				return null;
			}
			ULS.SendTraceTag(943010924U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "refreshing throttle cache for {0}, {1}", new object[]
			{
				spdiagnosticsServiceBase.GetType().Name,
				objectId
			});
			dictionary = new Dictionary<uint, SPDiagnosticsServiceBase.ThrottleLevels>();
			foreach (SPDiagnosticsArea spdiagnosticsArea in spdiagnosticsServiceBase.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					dictionary[spdiagnosticsCategory.Id] = new SPDiagnosticsServiceBase.ThrottleLevels(spdiagnosticsCategory.EventSeverity, spdiagnosticsCategory.TraceSeverity);
				}
			}
			SPDiagnosticsServiceBase.s_throttleCache[objectId] = dictionary;
			return dictionary;
		}

		// Token: 0x06005821 RID: 22561 RVA: 0x002A6940 File Offset: 0x002A4B40
		static SPDiagnosticsServiceBase()
		{
			SPFarm.ObjectChanged += SPDiagnosticsServiceBase.SPFarm_ObjectChanged;
		}

		// Token: 0x06005822 RID: 22562 RVA: 0x002A6968 File Offset: 0x002A4B68
		private static void SPFarm_ObjectChanged(object sender, SPConfigurationChangeEventArgs e)
		{
			if (SPDiagnosticsServiceBase.s_throttleCache.ContainsKey(e.ObjectId))
			{
				ULS.SendTraceTag(943010925U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "clearing throttle cache for {0}", new object[] { e.ObjectId });
				SPDiagnosticsServiceBase.s_throttleCache.Invalidate(e.ObjectId);
			}
		}

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x06005823 RID: 22563 RVA: 0x002A69C4 File Offset: 0x002A4BC4
		// (set) Token: 0x06005824 RID: 22564 RVA: 0x002A69CC File Offset: 0x002A4BCC
		string IBackupRestore.Name
		{
			get
			{
				return this.TypeName;
			}
			set
			{
			}
		}

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x06005825 RID: 22565 RVA: 0x002A69CE File Offset: 0x002A4BCE
		public virtual ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x06005826 RID: 22566 RVA: 0x002A69D2 File Offset: 0x002A4BD2
		// (set) Token: 0x06005827 RID: 22567 RVA: 0x002A69D5 File Offset: 0x002A4BD5
		public virtual bool CanSelectForBackup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x06005828 RID: 22568 RVA: 0x002A69D7 File Offset: 0x002A4BD7
		public virtual bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x06005829 RID: 22569 RVA: 0x002A69DA File Offset: 0x002A4BDA
		// (set) Token: 0x0600582A RID: 22570 RVA: 0x002A69DD File Offset: 0x002A4BDD
		public virtual bool CanSelectForRestore
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x0600582B RID: 22571 RVA: 0x002A69DF File Offset: 0x002A4BDF
		public virtual bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x0600582C RID: 22572 RVA: 0x002A69E2 File Offset: 0x002A4BE2
		public virtual bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x0600582D RID: 22573 RVA: 0x002A69F3 File Offset: 0x002A4BF3
		public virtual bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x0600582E RID: 22574 RVA: 0x002A6A0C File Offset: 0x002A4C0C
		public virtual bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x0600582F RID: 22575 RVA: 0x002A6A25 File Offset: 0x002A4C25
		public virtual bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06005830 RID: 22576 RVA: 0x002A6A28 File Offset: 0x002A4C28
		public virtual bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPDiagnosticsServiceBase spdiagnosticsServiceBase = null;
			Type type = base.GetType();
			foreach (SPDiagnosticsServiceBase spdiagnosticsServiceBase2 in SPDiagnosticsService.GetAllDiagnosticsServices(SPFarm.Local))
			{
				if (spdiagnosticsServiceBase2.GetType() == type)
				{
					spdiagnosticsServiceBase = spdiagnosticsServiceBase2;
					break;
				}
			}
			if (spdiagnosticsServiceBase != null)
			{
				if (spdiagnosticsServiceBase.m_Throttles != null)
				{
					spdiagnosticsServiceBase.m_Throttles.Clear();
				}
				spdiagnosticsServiceBase.m_areas = null;
				info.MergeSPPersistedObjectState(spdiagnosticsServiceBase);
				spdiagnosticsServiceBase.Update();
			}
			else
			{
				SPDiagnosticsServiceBase spdiagnosticsServiceBase3 = info.Self.IBackupRestore as SPDiagnosticsServiceBase;
				if (spdiagnosticsServiceBase3 != null)
				{
					info.ChangePersistedObjectParentId(SPFarm.Local.Id);
					spdiagnosticsServiceBase3.Update();
				}
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06005831 RID: 22577 RVA: 0x002A6B0C File Offset: 0x002A4D0C
		public virtual bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x06005832 RID: 22578 RVA: 0x002A6B25 File Offset: 0x002A4D25
		public virtual bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005833 RID: 22579 RVA: 0x002A6B28 File Offset: 0x002A4D28
		public virtual void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupDiagnosticsServiceDescription", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPTypeName", this.TypeName);
		}

		// Token: 0x04003589 RID: 13705
		[Persisted]
		private Hashtable m_Throttles = new Hashtable();

		// Token: 0x0400358A RID: 13706
		private SPDiagnosticsCollection<SPDiagnosticsArea> m_areas;

		// Token: 0x0400358B RID: 13707
		private static readonly object s_syncRoot = new object();

		// Token: 0x0400358C RID: 13708
		private static SPVolatileCache<Guid, Dictionary<uint, SPDiagnosticsServiceBase.ThrottleLevels>> s_throttleCache = new SPVolatileCache<Guid, Dictionary<uint, SPDiagnosticsServiceBase.ThrottleLevels>>();

		// Token: 0x02000866 RID: 2150
		private class ThrottleLevels : SPAutoSerializingObject
		{
			// Token: 0x06005834 RID: 22580 RVA: 0x002A6B81 File Offset: 0x002A4D81
			public ThrottleLevels()
			{
				this.EventSeverity = EventSeverity.Information;
				this.TraceSeverity = TraceSeverity.Medium;
			}

			// Token: 0x06005835 RID: 22581 RVA: 0x002A6B99 File Offset: 0x002A4D99
			public ThrottleLevels(EventSeverity eventSeverity, TraceSeverity traceSeverity)
			{
				this.EventSeverity = eventSeverity;
				this.TraceSeverity = traceSeverity;
			}

			// Token: 0x0400358D RID: 13709
			[Persisted]
			public EventSeverity EventSeverity;

			// Token: 0x0400358E RID: 13710
			[Persisted]
			public TraceSeverity TraceSeverity;
		}

		// Token: 0x02000867 RID: 2151
		private static class NativeMethods
		{
			// Token: 0x06005836 RID: 22582
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
			public static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

			// Token: 0x06005837 RID: 22583
			[DllImport("kernel32.dll")]
			public static extern bool FreeLibrary(IntPtr hModule);

			// Token: 0x06005838 RID: 22584
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
			public static extern uint FormatMessage(uint dwFlags, IntPtr lpSource, uint dwMessageId, int dwLanguageId, [Out] StringBuilder lpBuffer, int nSize, IntPtr Arguments);

			// Token: 0x0400358F RID: 13711
			public const int FORMAT_MESSAGE_MAX_WIDTH_MASK = 255;

			// Token: 0x04003590 RID: 13712
			public const int FORMAT_MESSAGE_FROM_HMODULE = 2048;

			// Token: 0x04003591 RID: 13713
			public const int LOAD_LIBRARY_AS_DATAFILE = 2;
		}
	}
}
