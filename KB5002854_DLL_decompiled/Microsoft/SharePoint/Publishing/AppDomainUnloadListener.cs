using System;
using System.Globalization;
using System.Threading;
using System.Web.Hosting;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal class AppDomainUnloadListener : IRegisteredObject
{
	private const int DefaultCountdownSeconds = 120;

	private static AppDomainUnloadListener singleton = new AppDomainUnloadListener();

	private ReaderWriterLock runningLROCount = new ReaderWriterLock();

	private bool isRegistered;

	private int countdownSeconds = 120;

	private object countLock = new object();

	public static AppDomainUnloadListener Singleton => singleton;

	private AppDomainUnloadListener()
	{
	}

	private void RegisterSelf()
	{
		lock (this)
		{
			ULS.SendTraceTag(947400801u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.RegisterSelf() entered lock(this={0})", GetHashCode().ToString(CultureInfo.InvariantCulture));
			if (!isRegistered)
			{
				ULS.SendTraceTag(947400802u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.RegisterSelf() about to call HostingEnvironment.RegisterObject(this={0})", GetHashCode().ToString(CultureInfo.InvariantCulture));
				HostingEnvironment.RegisterObject(this);
				isRegistered = true;
			}
		}
	}

	public static void Register()
	{
		Singleton.RegisterSelf();
	}

	public static ReaderWriterLock GetRunningLROCount()
	{
		return Singleton.runningLROCount;
	}

	public int ResetCountDownSeconds()
	{
		ULS.SendTraceTag(947400803u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.ResetCountDownSeconds(), this={0}", GetHashCode().ToString(CultureInfo.InvariantCulture));
		lock (countLock)
		{
			ULS.SendTraceTag(947400804u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.ResetCountDownSeconds() entered lock (this.countLock). Resetting countdownSeconds to {0}", 120);
			countdownSeconds = 120;
			return countdownSeconds;
		}
	}

	public void Stop(bool immediate)
	{
		ULS.SendTraceTag(946236008u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "AppDomainUnloadListener.Stop({0}) called. ShutdownReason={1}, this={2}", immediate.ToString(), HostingEnvironment.ShutdownReason.ToString(), GetHashCode().ToString(CultureInfo.InvariantCulture));
		checked
		{
			lock (this)
			{
				ULS.SendTraceTag(947400805u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.Stop() entered lock(this={0})", GetHashCode().ToString(CultureInfo.InvariantCulture));
				int num = 10;
				bool flag = true;
				try
				{
					while (countdownSeconds > 0)
					{
						try
						{
							ULS.SendTraceTag(947400806u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.Stop() about to AcquireWriterLock(), this.countdownSeconds={0}", countdownSeconds);
							runningLROCount.AcquireWriterLock(1000 * num);
							flag = false;
						}
						catch (ApplicationException)
						{
							ULS.SendTraceTag(947400807u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AppDomainUnloadListener.Stop() caught ApplicationException, this={0}", GetHashCode().ToString(CultureInfo.InvariantCulture));
							lock (countLock)
							{
								countdownSeconds -= num;
								ULS.SendTraceTag(947400808u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AppDomainUnloadListener.Stop(): {0} seconds until Stop exits", countdownSeconds);
							}
							continue;
						}
						break;
					}
				}
				finally
				{
					if (!flag)
					{
						ULS.SendTraceTag(947400809u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "AppDomainUnloadListener.Stop() finally{{}} block with (timedOut == false), ensured that all LRO thread finished");
						runningLROCount.ReleaseWriterLock();
					}
					else
					{
						ULS.SendTraceTag(947400810u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "AppDomainUnloadListener.Stop() finally{{}} block with (timedOut == true), one or more LRO threads is still running and may be aborted by force");
					}
				}
				HostingEnvironment.UnregisterObject(this);
			}
		}
	}
}
