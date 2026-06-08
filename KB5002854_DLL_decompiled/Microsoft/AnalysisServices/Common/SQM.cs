using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.Common;

public class SQM : IDisposable
{
	private string sqmServerName;

	private string sqmSecureServerName;

	private string dataFileExt;

	private string companyName;

	private string productName;

	private string productVersion;

	private string customerFeedbackRegEntry;

	private string microsoftInternalRegEntry;

	private string databaseFileName;

	private readonly DataPoint.SessionName sessionName;

	private CustomOrderedDictionary userPreferenceKeyValues;

	private int delayInitial;

	private int delayBalloonTimeout;

	private int delayAfterUpload;

	private int maxBalloonCaptionLength;

	private string notificationCaption;

	private string notificationText;

	private string sqmSettingTitle;

	private string dataDirectory;

	private uint sessionHandler;

	private uint cFilesRemainingToAttemptUpload;

	private uint maxSessionSizeBytes = 65536u;

	private uint maxFilesToQueue = 10u;

	private System.Windows.Forms.Timer timerPromptSQM;

	private System.Windows.Forms.Timer timerUploadSQM;

	private NotifyIcon notifyIcon;

	private Mutex mutexTrayNotify;

	private NativeMethods.UploadCallBack uploadCallback;

	private bool isMutexCreatedNew;

	private CultureInfo uiCulture;

	private string cepUrl;

	private bool disposed;

	private static SQMSettings sqmDialog;

	public string SQMServerName
	{
		get
		{
			return sqmServerName;
		}
		set
		{
			sqmServerName = value;
		}
	}

	public string SQMSecureServerName
	{
		get
		{
			return sqmSecureServerName;
		}
		set
		{
			sqmSecureServerName = value;
		}
	}

	public string DataFileExtension
	{
		get
		{
			return dataFileExt;
		}
		set
		{
			dataFileExt = value;
		}
	}

	public string CompanyName
	{
		get
		{
			return companyName;
		}
		set
		{
			companyName = value;
			SetDataDirectory();
		}
	}

	public string ProductName
	{
		get
		{
			return productName;
		}
		set
		{
			productName = value;
			SetDataDirectory();
		}
	}

	public string ProductVersion
	{
		get
		{
			return productVersion;
		}
		set
		{
			productVersion = value;
			SetDataDirectory();
		}
	}

	public string CustomerFeedbackRegistryEntry
	{
		get
		{
			return customerFeedbackRegEntry;
		}
		set
		{
			customerFeedbackRegEntry = value;
		}
	}

	public string MSFTInternalRegistryEntry
	{
		get
		{
			return microsoftInternalRegEntry;
		}
		set
		{
			microsoftInternalRegEntry = value;
		}
	}

	public string DatabaseFileName
	{
		get
		{
			return databaseFileName;
		}
		set
		{
			databaseFileName = value;
		}
	}

	public string DataDirectory
	{
		get
		{
			return dataDirectory;
		}
		set
		{
			dataDirectory = value;
		}
	}

	public string TrayNotificationCaption
	{
		get
		{
			return notificationCaption;
		}
		set
		{
			notificationCaption = value;
		}
	}

	public string TrayNotificationText
	{
		get
		{
			return notificationText;
		}
		set
		{
			notificationText = value;
		}
	}

	public string SQMSettingTitle
	{
		get
		{
			return sqmSettingTitle;
		}
		set
		{
			sqmSettingTitle = value;
		}
	}

	public string CEPUrl
	{
		get
		{
			return cepUrl;
		}
		set
		{
			cepUrl = value;
		}
	}

	public CultureInfo UICulture
	{
		get
		{
			return uiCulture;
		}
		set
		{
			uiCulture = value;
			SRCommon.Culture = value;
		}
	}

	public int InitialDelay
	{
		get
		{
			return delayInitial;
		}
		set
		{
			delayInitial = value;
		}
	}

	public int BalloonTimeoutDelay
	{
		get
		{
			return delayBalloonTimeout;
		}
		set
		{
			delayBalloonTimeout = value;
		}
	}

	public int PostUploadDelay
	{
		get
		{
			return delayAfterUpload;
		}
		set
		{
			delayAfterUpload = value;
		}
	}

	public int MaxBalloonCaptionLength
	{
		get
		{
			return maxBalloonCaptionLength;
		}
		set
		{
			maxBalloonCaptionLength = value;
		}
	}

	internal uint SessionHandle => sessionHandler;

	internal SQM(DataPoint.SessionName sessionName)
		: this(sessionName, showNotifyIcon: false)
	{
	}

	internal SQM(DataPoint.SessionName sessionName, bool showNotifyIcon)
	{
		this.sessionName = sessionName;
		SetDefaultProperties();
		if (showNotifyIcon)
		{
			timerPromptSQM = new System.Windows.Forms.Timer();
			timerPromptSQM.Tick += TimerPromptSQM_Tick;
		}
		timerUploadSQM = new System.Windows.Forms.Timer();
		timerUploadSQM.Tick += TimerUploadSQM_Tick;
	}

	~SQM()
	{
		Dispose(disposing: false);
	}

	private void SetDefaultProperties()
	{
		sqmServerName = "http://sqm.microsoft.com/sqm/SQLServer/sqmserver.dll";
		dataFileExt = "DAT";
		companyName = "Microsoft";
		productName = "Microsoft SQL Server";
		customerFeedbackRegEntry = "CustomerFeedback";
		microsoftInternalRegEntry = "MSFTInternal";
		databaseFileName = "SQL";
		productVersion = "130";
		delayInitial = 45000;
		delayBalloonTimeout = 180000;
		delayAfterUpload = 600000;
		maxBalloonCaptionLength = 63;
		TrayNotificationCaption = SRCommon.SQMTrayNotificationCaption;
		TrayNotificationText = SRCommon.SQMTrayNotificationText;
		sqmSettingTitle = SRCommon.SQMTitle;
		uiCulture = Thread.CurrentThread.CurrentUICulture;
		cepUrl = "http://go.microsoft.com/fwlink/?LinkID=156591";
		try
		{
			dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), companyName + "\\" + productName + "\\" + productVersion + "\\");
		}
		catch (ArgumentException)
		{
		}
	}

	private bool ConfirmUserPreference()
	{
		object userPreferenceKeyValue = GetUserPreferenceKeyValue();
		if (userPreferenceKeyValue != null)
		{
			bool flag = Convert.ToBoolean((int)userPreferenceKeyValue, CultureInfo.InvariantCulture);
			if (flag)
			{
				timerUploadSQM.Interval = delayInitial;
				timerUploadSQM.Start();
			}
			return flag;
		}
		if (timerPromptSQM != null)
		{
			timerPromptSQM.Interval = delayInitial;
			timerPromptSQM.Start();
		}
		return false;
	}

	private static object GetCEIPKeyValue(string keyPath, string valueName)
	{
		RegistryKey registryKey = null;
		try
		{
			registryKey = Registry.CurrentUser.OpenSubKey(keyPath);
			return registryKey?.GetValue(valueName);
		}
		finally
		{
			registryKey?.Close();
		}
	}

	private bool IsUserPreferenceSet()
	{
		return IsUserPreferenceKeyFound();
	}

	private bool IsUserPreferenceKeyFound()
	{
		for (int i = 0; i < userPreferenceKeyValues.Count; i++)
		{
			string key = userPreferenceKeyValues.GetKey(i);
			string valueName = userPreferenceKeyValues[i];
			if (IsUserPreferenceRegKeyValueFound(key, valueName))
			{
				return true;
			}
		}
		return IsUserPreferenceRegKeyValueFound(GetSQLDefaultUserPreferneceRegKey(), customerFeedbackRegEntry);
	}

	private bool IsUserPreferenceRegKeyValueFound(string keyName, string valueName)
	{
		RegistryKey registryKey = null;
		try
		{
			registryKey = Registry.CurrentUser.OpenSubKey(keyName);
			if (registryKey == null)
			{
				return false;
			}
			object value = registryKey.GetValue(valueName);
			if (value == null)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			registryKey?.Close();
		}
	}

	private string GetSQLDefaultUserPreferneceRegKey()
	{
		return "Software\\" + companyName + "\\" + productName + "\\" + productVersion;
	}

	private void SetDataDirectory()
	{
		try
		{
			dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), companyName + "\\" + productName + "\\" + productVersion + "\\");
		}
		catch (Exception)
		{
		}
	}

	internal object GetUserPreferenceKeyValue()
	{
		if (userPreferenceKeyValues != null)
		{
			for (int i = 0; i < userPreferenceKeyValues.Count; i++)
			{
				string key = userPreferenceKeyValues.GetKey(i);
				string valueName = userPreferenceKeyValues[i];
				object cEIPKeyValue = GetCEIPKeyValue(key, valueName);
				if (cEIPKeyValue != null)
				{
					return cEIPKeyValue;
				}
			}
		}
		return GetCEIPKeyValue(GetSQLDefaultUserPreferneceRegKey(), customerFeedbackRegEntry);
	}

	internal void SetUserPreferenceRegKeyValues(CustomOrderedDictionary customCEIPPreferenceRegKeyValues)
	{
		userPreferenceKeyValues = customCEIPPreferenceRegKeyValues;
	}

	internal void InitalizeSQM()
	{
		if (!(SQMAPI.sqmAPIDll == IntPtr.Zero))
		{
			sessionHandler = SQMAPI.GetSession(sessionName.ToString(), maxSessionSizeBytes, 1u);
			SQMAPI.StartSession(sessionHandler);
			SQMAPI.SetSQMSessionPoints(this);
			SQMAPI.SetEnabled(sessionHandler, ConfirmUserPreference());
			Guid pGuid = default(Guid);
			Guid pGuid2 = default(Guid);
			if (!SQMAPI.ReadSharedMachineId(ref pGuid))
			{
				SQMAPI.CreateNewId(ref pGuid);
				SQMAPI.WriteSharedMachineId(ref pGuid);
				SQMAPI.ReadSharedMachineId(ref pGuid);
			}
			SQMAPI.SetMachineId(sessionHandler, ref pGuid);
			if (!SQMAPI.ReadSharedUserId(ref pGuid2))
			{
				SQMAPI.CreateNewId(ref pGuid2);
				SQMAPI.WriteSharedUserId(ref pGuid2);
				SQMAPI.ReadSharedUserId(ref pGuid2);
			}
			SQMAPI.SetUserId(sessionHandler, ref pGuid2);
		}
	}

	internal void CloseSession()
	{
		SQMAPI.WaitForUploadComplete(0u, 6u);
		Dispose();
	}

	internal void SetUserPreference(bool enabled)
	{
		RegistryKey registryKey = null;
		try
		{
			SQMAPI.SetEnabled(sessionHandler, enabled);
			string sQLDefaultUserPreferneceRegKey = GetSQLDefaultUserPreferneceRegKey();
			registryKey = Registry.CurrentUser.OpenSubKey(sQLDefaultUserPreferneceRegKey, writable: true);
			if (registryKey == null)
			{
				registryKey = Registry.CurrentUser.CreateSubKey(sQLDefaultUserPreferneceRegKey);
			}
			registryKey?.SetValue(customerFeedbackRegEntry, Convert.ToInt32(enabled));
		}
		catch (Exception)
		{
		}
		finally
		{
			registryKey?.Close();
		}
		if (enabled)
		{
			timerUploadSQM.Interval = delayInitial;
			timerUploadSQM.Start();
		}
		else
		{
			timerUploadSQM.Stop();
		}
	}

	internal uint IsMicrosoftInternalSession()
	{
		string name = "SOFTWARE\\Policies\\Microsoft\\SQMClient";
		RegistryKey registryKey = null;
		uint result = 0u;
		try
		{
			registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey != null)
			{
				result = Convert.ToUInt32(registryKey.GetValue(microsoftInternalRegEntry), CultureInfo.CurrentCulture);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			registryKey?.Close();
		}
		return result;
	}

	internal uint SqmUploadCallBack(uint hr, string filePath, uint dwHttpResponse)
	{
		lock (this)
		{
			cFilesRemainingToAttemptUpload--;
			if (cFilesRemainingToAttemptUpload < 1)
			{
				timerUploadSQM.Start();
			}
		}
		return 1u;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		try
		{
			if (disposing)
			{
				if (notifyIcon != null)
				{
					notifyIcon.Visible = false;
					notifyIcon.Dispose();
					notifyIcon = null;
				}
				if (mutexTrayNotify != null)
				{
					if (isMutexCreatedNew)
					{
						try
						{
							mutexTrayNotify.Close();
						}
						catch
						{
						}
					}
					mutexTrayNotify = null;
				}
				SQMAPI.RemoveInstance(sessionName);
			}
			CleanUpUnmanagedResource();
			disposed = true;
		}
		catch (Exception)
		{
		}
	}

	private void CleanUpUnmanagedResource()
	{
		if (sessionHandler == 0)
		{
			return;
		}
		if (SQMAPI.EndSession != null)
		{
			string pszDirOrFilePath = null;
			if (ConfirmUserPreference())
			{
				try
				{
					if (!Directory.Exists(dataDirectory))
					{
						Directory.CreateDirectory(dataDirectory);
					}
				}
				catch (Exception)
				{
				}
				pszDirOrFilePath = dataDirectory + databaseFileName + "%02d." + dataFileExt;
			}
			SQMAPI.EndSession(sessionHandler, pszDirOrFilePath, maxFilesToQueue, 2u);
		}
		sessionHandler = 0u;
	}

	private void TimerPromptSQM_Tick(object sender, EventArgs e)
	{
		timerPromptSQM.Stop();
		if (IsUserPreferenceSet())
		{
			return;
		}
		try
		{
			if (mutexTrayNotify != null)
			{
				return;
			}
			try
			{
				mutexTrayNotify = new Mutex(initiallyOwned: false, "Microsoft SQL Server code name \"Katmai\" Tools SQM Tray Notification", out isMutexCreatedNew);
			}
			catch
			{
				return;
			}
			if (!isMutexCreatedNew)
			{
				mutexTrayNotify = null;
				return;
			}
			string text = notificationCaption;
			if (text.Length > maxBalloonCaptionLength)
			{
				text = text.Substring(0, maxBalloonCaptionLength - 3) + "...";
			}
			string tipText = notificationText;
			if (notifyIcon != null)
			{
				notifyIcon.Dispose();
				notifyIcon = null;
			}
			notifyIcon = new NotifyIcon();
			notifyIcon.Text = text;
			notifyIcon.Icon = new Icon(typeof(SQMAPI).Assembly.GetManifestResourceStream("Microsoft.AnalysisServices.Common.Utils.UsageData.ico"));
			notifyIcon.Visible = true;
			notifyIcon.Click += OnUserClick;
			notifyIcon.DoubleClick += OnUserClick;
			notifyIcon.BalloonTipClicked += OnUserClick;
			notifyIcon.ShowBalloonTip(delayBalloonTimeout, text, tipText, ToolTipIcon.Info);
		}
		catch (Exception)
		{
		}
	}

	private void TimerUploadSQM_Tick(object sender, EventArgs e)
	{
		try
		{
			timerUploadSQM.Stop();
			if (uploadCallback == null)
			{
				uploadCallback = SqmUploadCallBack;
			}
			if (uploadCallback != null)
			{
				try
				{
					cFilesRemainingToAttemptUpload = SQMAPI.StartUpload(dataDirectory + databaseFileName + "*." + dataFileExt, sqmServerName, sqmSecureServerName, 6u, uploadCallback);
				}
				catch (AccessViolationException)
				{
					timerUploadSQM.Stop();
					return;
				}
				timerUploadSQM.Interval = delayAfterUpload;
				if (cFilesRemainingToAttemptUpload == 0)
				{
					timerUploadSQM.Start();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnUserClick(object sender, EventArgs e)
	{
		ShowSettingsDialog(null);
	}

	internal void ShowSettingsDialog(IWin32Window ownerWindow, bool isOfficeBasedHost)
	{
		if (timerPromptSQM != null)
		{
			timerPromptSQM.Stop();
		}
		if (sqmDialog != null)
		{
			return;
		}
		string title = (isOfficeBasedHost ? SRCommon.SQMTitle_Excel : SRCommon.SQMTitle);
		using (sqmDialog = new SQMSettings(this, title, cepUrl, uiCulture))
		{
			DialogResult dialogResult = sqmDialog.ShowDialog(ownerWindow);
			if (dialogResult == DialogResult.OK)
			{
				SetUserPreference(sqmDialog.IsUserParticipating);
				if (notifyIcon != null)
				{
					notifyIcon.Dispose();
					notifyIcon = null;
				}
			}
		}
		sqmDialog = null;
	}

	internal void ShowSettingsDialog(IWin32Window ownerWindow)
	{
		ShowSettingsDialog(ownerWindow, isOfficeBasedHost: false);
	}
}
