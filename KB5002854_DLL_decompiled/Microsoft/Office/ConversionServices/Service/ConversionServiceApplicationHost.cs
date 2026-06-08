using System;
using System.IO;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class ConversionServiceApplicationHost : ServiceHost, IFormattable, IDisposable
{
	private volatile ConversionServiceApplication m_serviceApp;

	private DirectoryInfo m_serviceTempDir;

	private DirectoryInfo m_serviceAppTempDir;

	private DirectoryInfo m_instanceTempDir;

	private volatile bool initialized;

	private LocalController m_localController;

	private static ConversionServiceApplicationHost s_current;

	internal LocalController LocalController => m_localController;

	internal DirectoryInfo TempDirectory => m_instanceTempDir;

	internal ConversionServiceApplication ServiceApp => m_serviceApp;

	internal static ConversionServiceApplicationHost GetCurrent(ConversionServiceApplication serviceApp)
	{
		if (s_current == null)
		{
			return null;
		}
		s_current.Initialize(serviceApp);
		return s_current;
	}

	internal ConversionServiceApplicationHost(params Uri[] baseAddressess)
		: base(typeof(WordServiceApplication), baseAddressess)
	{
		Log.TraceTag(1832023094u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Starting", this);
		s_current = this;
	}

	~ConversionServiceApplicationHost()
	{
		Dispose(managed: false);
	}

	internal static void DisposeCurrent()
	{
		if (s_current != null)
		{
			s_current.Dispose(managed: true);
		}
	}

	private void InitTempDirectories()
	{
		m_serviceTempDir = EnsureTempDir(Path.GetTempPath(), "wdsrv", inheritPermissions: true, out var created);
		m_serviceAppTempDir = EnsureTempDir(m_serviceTempDir.FullName, ((SPPersistedObject)m_serviceApp).Id.ToString(), inheritPermissions: true, out created);
		if (!created)
		{
			Log.TraceTag(1832023095u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Cleaning up any old temp directories", m_serviceApp);
			DirectoryInfo[] directories = m_serviceAppTempDir.GetDirectories();
			foreach (DirectoryInfo dir in directories)
			{
				SafeDeleteDirectory(dir, recursive: true, noLogging: false);
			}
		}
		m_instanceTempDir = EnsureTempDir(m_serviceAppTempDir.FullName, Path.GetRandomFileName(), inheritPermissions: false, out created);
	}

	private void Initialize(ConversionServiceApplication serviceApp)
	{
		if (initialized)
		{
			return;
		}
		lock (this)
		{
			if (!initialized)
			{
				Log.TraceTag(1832023097u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Initializing {1:T}", serviceApp, this);
				m_serviceApp = serviceApp;
				InitTempDirectories();
				m_localController = new LocalController(this);
				initialized = true;
			}
		}
	}

	internal void RefreshServiceApp()
	{
		ConversionServiceApplication conversionServiceApplication = null;
		Log.TraceTag(1832023137u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Refreshing the potentially stale {1:T}", this, m_serviceApp);
		conversionServiceApplication = (ConversionServiceApplication)(object)SPFarm.Local.GetObject(((SPPersistedObject)m_serviceApp).Id);
		if ((SPPersistedObject)(object)conversionServiceApplication != (SPPersistedObject)null)
		{
			m_serviceApp = conversionServiceApplication;
			return;
		}
		Log.TraceTag(1832023138u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Failed to get the {1:T}", this, m_serviceApp);
	}

	internal bool SafeDeleteDirectory(DirectoryInfo dir, bool recursive, bool noLogging)
	{
		if (!noLogging)
		{
			Log.TraceTag(1832023139u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Deleting temp directory '{1}'", m_serviceApp, dir);
		}
		try
		{
			if (dir.Exists)
			{
				dir.Delete(recursive);
			}
			if (!noLogging)
			{
				Log.TraceTag(1832023140u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Temp directory '{1}' deleted", m_serviceApp, dir);
			}
			return true;
		}
		catch (Exception exc)
		{
			if (!noLogging)
			{
				Log.SendExceptionTag(1832023141u, Log.Category.ServiceInit, exc, "{0:T}: Error deleting temp directory '{1}'", m_serviceApp, dir.FullName);
			}
			return false;
		}
	}

	internal bool SafeDeleteFile(string path, bool noLogging)
	{
		if (!noLogging)
		{
			Log.TraceTag(1832023142u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Deleting temp file '{1}'", m_serviceApp, path);
		}
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
			if (!noLogging)
			{
				Log.TraceTag(1832023143u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Temp file '{1}' deleted", m_serviceApp, path);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal DirectoryInfo EnsureTempDir(string parent, string name, bool inheritPermissions, out bool created)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(parent, name));
		try
		{
			Log.TraceTag(1832023145u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Ensuring temp directory '{1}' exists", m_serviceApp, directoryInfo);
			if (directoryInfo.Exists)
			{
				created = false;
				Log.TraceTag(1832023146u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Existing temp directory '{1}' found", m_serviceApp, directoryInfo);
			}
			else
			{
				Log.TraceTag(1832023147u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Creating non-existing temp directory '{1}'", m_serviceApp, directoryInfo);
				if (inheritPermissions)
				{
					directoryInfo.Create();
				}
				else
				{
					FileUtil.CreateDir(directoryInfo.FullName);
				}
				created = true;
				directoryInfo.Refresh();
				Log.TraceTag(1832023148u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Created temp directory '{1}'", m_serviceApp, directoryInfo);
			}
			return directoryInfo;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832023149u, Log.Category.ServiceInit, exc, "{0:T}: Error finding or creating temp directory '{1}'", m_serviceApp, directoryInfo.FullName);
			throw;
		}
	}

	internal string GetTempFileName(DirectoryInfo tempDir, string extension)
	{
		return Path.Combine(tempDir.FullName, Path.GetRandomFileName() + extension);
	}

	protected override void OnClose(TimeSpan timeout)
	{
		Log.TraceTag(1832023150u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnClose Enter", this);
		base.OnClose(timeout);
		Log.TraceTag(1832023151u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnClose Exit", this);
	}

	protected override void OnClosed()
	{
		Log.TraceTag(1832023152u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnClosed Enter", this);
		base.OnClosed();
		Log.TraceTag(1832023153u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnClosed Exit", this);
	}

	protected override void OnClosing()
	{
		Log.TraceTag(1832023154u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnClosing Enter", this);
		base.OnClosing();
		Log.TraceTag(1832023155u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnClosing Exit", this);
	}

	protected override void OnEndClose(IAsyncResult result)
	{
		Log.TraceTag(1832023156u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnEndClose Enter", this);
		base.OnEndClose(result);
		Log.TraceTag(1832023157u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnEndClose Exit", this);
	}

	protected override void OnFaulted()
	{
		Log.TraceTag(1832023158u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnFaulted Enter", this);
		base.OnFaulted();
		Log.TraceTag(1832023159u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnFaulted Exit", this);
	}

	protected override void OnOpened()
	{
		Log.TraceTag(1832023160u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnOpened Enter", this);
		base.OnOpened();
		Log.TraceTag(1832023161u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnOpened Exit", this);
	}

	protected override void OnOpening()
	{
		Log.TraceTag(1832023162u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnOpening Enter", this);
		base.OnOpening();
		Log.TraceTag(1832023344u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: OnOpening Exit", this);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Service", formatProvider);
	}

	private void Dispose(bool managed)
	{
		if (managed)
		{
			if (m_localController != null)
			{
				((IDisposable)m_localController).Dispose();
				m_localController = null;
			}
			m_serviceApp = null;
			s_current = null;
		}
		if (m_instanceTempDir != null)
		{
			SafeDeleteDirectory(m_instanceTempDir, recursive: true, noLogging: true);
			m_instanceTempDir = null;
		}
		if (m_serviceAppTempDir != null)
		{
			SafeDeleteDirectory(m_serviceAppTempDir, recursive: true, noLogging: true);
			m_serviceAppTempDir = null;
		}
		if (m_serviceTempDir != null)
		{
			SafeDeleteDirectory(m_serviceTempDir, recursive: false, noLogging: true);
			m_serviceTempDir = null;
		}
	}

	void IDisposable.Dispose()
	{
		Dispose(managed: true);
		GC.SuppressFinalize(this);
	}
}
