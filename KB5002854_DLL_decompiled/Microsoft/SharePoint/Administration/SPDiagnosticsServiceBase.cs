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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticsServiceBase : SPService, IBackupRestoreConfiguration, IBackupRestore
{
	private class ThrottleLevels : SPAutoSerializingObject
	{
		[Persisted]
		public EventSeverity EventSeverity;

		[Persisted]
		public TraceSeverity TraceSeverity;

		public ThrottleLevels()
		{
			EventSeverity = EventSeverity.Information;
			TraceSeverity = TraceSeverity.Medium;
		}

		public ThrottleLevels(EventSeverity eventSeverity, TraceSeverity traceSeverity)
		{
			EventSeverity = eventSeverity;
			TraceSeverity = traceSeverity;
		}
	}

	private static class NativeMethods
	{
		public const int FORMAT_MESSAGE_MAX_WIDTH_MASK = 255;

		public const int FORMAT_MESSAGE_FROM_HMODULE = 2048;

		public const int LOAD_LIBRARY_AS_DATAFILE = 2;

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

		[DllImport("kernel32.dll")]
		public static extern bool FreeLibrary(IntPtr hModule);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern uint FormatMessage(uint dwFlags, IntPtr lpSource, uint dwMessageId, int dwLanguageId, [Out] StringBuilder lpBuffer, int nSize, IntPtr Arguments);
	}

	[Persisted]
	private Hashtable m_Throttles = new Hashtable();

	private SPDiagnosticsCollection<SPDiagnosticsArea> m_areas;

	private static readonly object s_syncRoot;

	private static SPVolatileCache<Guid, Dictionary<uint, ThrottleLevels>> s_throttleCache;

	protected virtual string ResourceDll => null;

	public SPDiagnosticsCollection<SPDiagnosticsArea> Areas
	{
		get
		{
			EnsureAreas();
			return m_areas;
		}
	}

	public Guid CorrelationVisibleID => ULS.CorrelationGetVisibleID();

	string IBackupRestore.Name
	{
		get
		{
			return TypeName;
		}
		set
		{
		}
	}

	public virtual ulong DiskSizeRequired => 0uL;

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

	public virtual bool CanRenameOnRestore => false;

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

	public virtual bool CanBackupRestoreAsConfiguration => true;

	protected abstract IEnumerable<SPDiagnosticsArea> ProvideAreas();

	protected SPDiagnosticsServiceBase()
	{
	}

	protected SPDiagnosticsServiceBase(string name, SPFarm parent)
		: base(name, parent)
	{
	}

	private void EnsureAreas()
	{
		if (m_areas != null)
		{
			return;
		}
		SPDiagnosticsCollection<SPDiagnosticsArea> sPDiagnosticsCollection = new SPDiagnosticsCollection<SPDiagnosticsArea>(ProvideAreas());
		uint num = 1u;
		foreach (SPDiagnosticsArea item in sPDiagnosticsCollection)
		{
			item.DiagnosticsService = this;
			if (item.Id == 0)
			{
				item.Id = num << 16;
				num++;
			}
		}
		GetLocalizedNames(sPDiagnosticsCollection);
		m_areas = sPDiagnosticsCollection;
	}

	protected static T GetLocal<T>() where T : SPDiagnosticsServiceBase, new()
	{
		return GetLocalToFarm<T>(SPFarm.Local);
	}

	protected static T GetLocalToFarm<T>(SPFarm farm) where T : SPDiagnosticsServiceBase, new()
	{
		if (farm == null)
		{
			return null;
		}
		T val = farm.Services.GetValue<T>();
		if (val == null)
		{
			lock (s_syncRoot)
			{
				val = farm.Services.GetValue<T>();
				if (val == null)
				{
					val = (T)Activator.CreateInstance(typeof(T), "", SPFarm.Local);
					val.Update();
				}
			}
		}
		return val;
	}

	public void SetAll(TraceSeverity traceSeverity, EventSeverity eventSeverity)
	{
		foreach (SPDiagnosticsArea area in Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				category.TraceSeverity = traceSeverity;
				category.EventSeverity = eventSeverity;
			}
		}
	}

	public void SetAll(TraceSeverity traceSeverity)
	{
		foreach (SPDiagnosticsArea area in Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				category.TraceSeverity = traceSeverity;
			}
		}
	}

	public void SetAll(EventSeverity eventSeverity)
	{
		foreach (SPDiagnosticsArea area in Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				category.EventSeverity = eventSeverity;
			}
		}
	}

	public void ResetAll()
	{
		foreach (SPDiagnosticsArea area in Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				category.EventSeverity = category.DefaultEventSeverity;
				category.TraceSeverity = category.DefaultTraceSeverity;
			}
		}
	}

	public override void Update()
	{
		Dictionary<string, ThrottleLevels> dictionary = new Dictionary<string, ThrottleLevels>();
		if (m_areas != null || !base.WasCreated)
		{
			Hashtable hashtable = new Hashtable();
			foreach (SPDiagnosticsArea area in Areas)
			{
				foreach (SPDiagnosticsCategory category in area.Categories)
				{
					ThrottleLevels throttleLevels = m_Throttles[category.Id] as ThrottleLevels;
					if (throttleLevels == null)
					{
						throttleLevels = new ThrottleLevels(category.DefaultEventSeverity, category.DefaultTraceSeverity);
					}
					ThrottleLevels throttleLevels2 = new ThrottleLevels(category.EventSeverity, category.TraceSeverity);
					if (category.EventSeverity != category.DefaultEventSeverity || category.TraceSeverity != category.DefaultTraceSeverity)
					{
						hashtable[category.Id] = throttleLevels2;
					}
					if (category.Shadow && (!base.WasCreated || throttleLevels.EventSeverity != throttleLevels2.EventSeverity || throttleLevels.TraceSeverity != throttleLevels2.TraceSeverity))
					{
						dictionary[category.Name] = throttleLevels2;
					}
				}
			}
			m_Throttles = hashtable;
		}
		base.Update();
		if (dictionary.Count > 0)
		{
			UpdateShadowCategories(dictionary);
		}
	}

	private void UpdateShadowCategories(Dictionary<string, ThrottleLevels> shadowThrottles)
	{
		foreach (SPService service in SPFarm.Local.Services)
		{
			SPDiagnosticsServiceBase sPDiagnosticsServiceBase = service as SPDiagnosticsServiceBase;
			if (!(sPDiagnosticsServiceBase != null) || !(sPDiagnosticsServiceBase.Id != base.Id))
			{
				continue;
			}
			bool flag = false;
			foreach (string key in shadowThrottles.Keys)
			{
				SPDiagnosticsCategory sPDiagnosticsCategory = null;
				foreach (SPDiagnosticsArea area in sPDiagnosticsServiceBase.Areas)
				{
					sPDiagnosticsCategory = area.Categories[key];
					if (sPDiagnosticsCategory != null && (sPDiagnosticsCategory.Shadow || sPDiagnosticsServiceBase is SPDiagnosticsService))
					{
						ThrottleLevels throttleLevels = shadowThrottles[key];
						if (sPDiagnosticsCategory.EventSeverity != throttleLevels.EventSeverity)
						{
							sPDiagnosticsCategory.EventSeverity = throttleLevels.EventSeverity;
							flag = true;
						}
						if (sPDiagnosticsCategory.TraceSeverity != throttleLevels.TraceSeverity)
						{
							sPDiagnosticsCategory.TraceSeverity = throttleLevels.TraceSeverity;
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				sPDiagnosticsServiceBase.Update();
			}
		}
	}

	internal void GetCategoryThrottles(IEnumerable<SPDiagnosticsCategory> items)
	{
		foreach (SPDiagnosticsCategory item in items)
		{
			if (m_Throttles[item.Id] is ThrottleLevels throttleLevels)
			{
				item.TraceSeverity = throttleLevels.TraceSeverity;
				item.EventSeverity = throttleLevels.EventSeverity;
			}
		}
	}

	internal void GetLocalizedNames<T>(IEnumerable<T> items) where T : SPDiagnosticsItem
	{
		if (ResourceDll == null)
		{
			return;
		}
		IntPtr intPtr = NativeMethods.LoadLibraryEx(ResourceDll, IntPtr.Zero, 2u);
		if (intPtr == IntPtr.Zero)
		{
			return;
		}
		try
		{
			foreach (T item in items)
			{
				StringBuilder stringBuilder = new StringBuilder(512);
				uint num = NativeMethods.FormatMessage(2303u, intPtr, item.MessageId, 0, stringBuilder, stringBuilder.Capacity, IntPtr.Zero);
				if (num != 0 && stringBuilder.Length > 0)
				{
					string text = stringBuilder.ToString().Trim();
					if (item is SPDiagnosticsArea)
					{
						string[] array = text.Split('-');
						text = array[array.Length - 1];
					}
					item.LocalizedName = text;
				}
			}
		}
		finally
		{
			NativeMethods.FreeLibrary(intPtr);
		}
	}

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
			ULS.ShipAssertTag(1701405752u, ULSCat.msoulscat_ULS, false, "Warning: string \"{0}\" could not be formatted properly, as it raised the following exception: {1}", unformatted, ex.ToString());
		}
		return unformatted;
	}

	public void WriteTrace(uint id, SPDiagnosticsCategory category, TraceSeverity severity, string output, params object[] data)
	{
		if (category == null)
		{
			throw new ArgumentNullException("category");
		}
		if (!Enum.IsDefined(typeof(TraceSeverity), (int)severity) || severity == TraceSeverity.None)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText"), new object[1] { "severity" }));
		}
		if (GetThrottleLevels(category).TraceSeverity >= severity)
		{
			string formatString = FormatStringForLog(output, data);
			string areaName = ((category.Area == null || string.IsNullOrEmpty(category.Area.Name)) ? "Unknown" : category.Area.Name);
			ULS.__ULSSendCustomTrace(id, category.Name, areaName, (ULSTraceLevel)severity, formatString);
		}
	}

	public void WriteEvent(ushort id, SPDiagnosticsCategory category, EventSeverity severity, string output, params object[] data)
	{
		if (category == null)
		{
			throw new ArgumentNullException("category");
		}
		if (!Enum.IsDefined(typeof(EventSeverity), (int)severity) || severity == EventSeverity.None)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText"), new object[1] { "severity" }));
		}
		EventLogEntryType eventType;
		ULSTraceLevel uLSTraceLevel;
		switch (severity)
		{
		case EventSeverity.ErrorServiceUnavailable:
		case EventSeverity.ErrorSecurityBreach:
		case EventSeverity.ErrorCritical:
		case EventSeverity.Error:
			eventType = EventLogEntryType.Error;
			uLSTraceLevel = (ULSTraceLevel)1;
			break;
		case EventSeverity.Warning:
		case EventSeverity.FailureAudit:
			eventType = EventLogEntryType.Warning;
			uLSTraceLevel = (ULSTraceLevel)8;
			break;
		case EventSeverity.SuccessAudit:
		case EventSeverity.Information:
		case EventSeverity.Success:
		case EventSeverity.Verbose:
			eventType = EventLogEntryType.Information;
			uLSTraceLevel = (ULSTraceLevel)18;
			break;
		default:
			eventType = EventLogEntryType.Information;
			uLSTraceLevel = (ULSTraceLevel)18;
			break;
		}
		ThrottleLevels throttleLevels = GetThrottleLevels(category);
		if (throttleLevels.EventSeverity < severity && (int)throttleLevels.TraceSeverity < (int)uLSTraceLevel)
		{
			return;
		}
		string formatted = FormatStringForLog(output, data);
		string area = ((category.Area == null || string.IsNullOrEmpty(category.Area.Name)) ? SPResource.GetString("Unknown") : category.Area.Name);
		if (throttleLevels.EventSeverity >= severity)
		{
			SecurityContext.RunAsProcess(delegate
			{
				EventLog.WriteEntry(area, (formatted.Length <= 31000) ? formatted : formatted.Substring(0, 31000), eventType, id, (short)category.MessageId);
			});
		}
		if ((int)throttleLevels.TraceSeverity >= (int)uLSTraceLevel)
		{
			ULS.__ULSSendCustomTrace(id, category.Name, area, uLSTraceLevel, formatted);
		}
	}

	private static ThrottleLevels GetThrottleLevels(SPDiagnosticsCategory level)
	{
		SPDiagnosticsServiceBase sPDiagnosticsServiceBase = level.Area?.DiagnosticsService;
		if (sPDiagnosticsServiceBase == null)
		{
			return new ThrottleLevels(level.EventSeverity, level.TraceSeverity);
		}
		if (!s_throttleCache.TryGetValue(sPDiagnosticsServiceBase.Id, out var retval) || retval == null)
		{
			retval = RefreshThrottleLevels(sPDiagnosticsServiceBase.Id);
		}
		if (retval != null && retval.TryGetValue(level.Id, out var value))
		{
			return value;
		}
		return new ThrottleLevels(level.EventSeverity, level.TraceSeverity);
	}

	private static Dictionary<uint, ThrottleLevels> RefreshThrottleLevels(Guid objectId)
	{
		Dictionary<uint, ThrottleLevels> dictionary = null;
		SPDiagnosticsServiceBase sPDiagnosticsServiceBase = SPFarm.Local.GetObject(objectId) as SPDiagnosticsServiceBase;
		if (sPDiagnosticsServiceBase == null)
		{
			return null;
		}
		ULS.SendTraceTag(943010924u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "refreshing throttle cache for {0}, {1}", sPDiagnosticsServiceBase.GetType().Name, objectId);
		dictionary = new Dictionary<uint, ThrottleLevels>();
		foreach (SPDiagnosticsArea area in sPDiagnosticsServiceBase.Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				dictionary[category.Id] = new ThrottleLevels(category.EventSeverity, category.TraceSeverity);
			}
		}
		s_throttleCache[objectId] = dictionary;
		return dictionary;
	}

	static SPDiagnosticsServiceBase()
	{
		s_syncRoot = new object();
		s_throttleCache = new SPVolatileCache<Guid, Dictionary<uint, ThrottleLevels>>();
		SPFarm.ObjectChanged += SPFarm_ObjectChanged;
	}

	private static void SPFarm_ObjectChanged(object sender, SPConfigurationChangeEventArgs e)
	{
		if (s_throttleCache.ContainsKey(e.ObjectId))
		{
			ULS.SendTraceTag(943010925u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "clearing throttle cache for {0}", e.ObjectId);
			s_throttleCache.Invalidate(e.ObjectId);
		}
	}

	public virtual bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public virtual bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return true;
	}

	public virtual bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		return true;
	}

	public virtual bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	public virtual bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPDiagnosticsServiceBase sPDiagnosticsServiceBase = null;
		Type type = GetType();
		foreach (SPDiagnosticsServiceBase allDiagnosticsService in SPDiagnosticsService.GetAllDiagnosticsServices(SPFarm.Local))
		{
			if (allDiagnosticsService.GetType() == type)
			{
				sPDiagnosticsServiceBase = allDiagnosticsService;
				break;
			}
		}
		if (sPDiagnosticsServiceBase != null)
		{
			if (sPDiagnosticsServiceBase.m_Throttles != null)
			{
				sPDiagnosticsServiceBase.m_Throttles.Clear();
			}
			sPDiagnosticsServiceBase.m_areas = null;
			info.MergeSPPersistedObjectState(sPDiagnosticsServiceBase);
			sPDiagnosticsServiceBase.Update();
		}
		else
		{
			SPDiagnosticsServiceBase sPDiagnosticsServiceBase2 = info.Self.IBackupRestore as SPDiagnosticsServiceBase;
			if (sPDiagnosticsServiceBase2 != null)
			{
				info.ChangePersistedObjectParentId(SPFarm.Local.Id);
				sPDiagnosticsServiceBase2.Update();
			}
		}
		info.CurrentProgress = 50;
		return true;
	}

	public virtual bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	public virtual void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupDiagnosticsServiceDescription"));
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", TypeName);
	}
}
