using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.Remoting;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Events;

internal class ServerEventRemote : IServerEventRemote
{
	internal class ServerEventDomain
	{
		public AppDomain AppDomain;

		public ServerEventProxy Proxy;

		public ReaderWriterLock Lock;
	}

	private const int LockTimeout = 18000;

	public const string RemotePortPrefix = "ProjectServerEventRemotePort";

	public const string RemoteNamePrefix = "ProjectServerEventRemote";

	private const string DomainName = "ProjectServerEventProxyDomain";

	private const string AssemblyName = "Microsoft.Office.Project.Server.Events.Remote, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, Custom=null";

	private const string ProxyClassName = "Microsoft.Office.Project.Server.Events.ServerEventProxy";

	private Dictionary<Guid, ServerEventDomain> _domains;

	private static ReaderWriterLock _setupLock = new ReaderWriterLock();

	private bool _usingTestData;

	internal Dictionary<Guid, ServerEventDomain> DummyTestDomains
	{
		get
		{
			if (_usingTestData)
			{
				ULS.SendTraceTag(3027295u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "ServerEventRemote is using Dummy Test Domains");
				return _domains;
			}
			return null;
		}
		set
		{
			_domains = value;
			_usingTestData = true;
			ULS.SendTraceTag(3027294u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "ServerEventRemote is using Dummy Test Domains");
		}
	}

	public ServerEventRemote()
	{
		_domains = new Dictionary<Guid, ServerEventDomain>();
	}

	private void UnloadDomain(ServerEventDomain domain)
	{
		if (domain.AppDomain != null)
		{
			ULS.SendTraceTag(947481969u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote] Unloading app domain: {0}", domain.AppDomain.FriendlyName);
			AppDomain.Unload(domain.AppDomain);
		}
		domain.AppDomain = null;
		domain.Proxy = null;
	}

	private void ReleaseDomain(ServerEventDomain domain)
	{
		domain?.Lock.ReleaseReaderLock();
	}

	private ServerEventDomain GetDomain(Guid siteUid, bool acquireLock)
	{
		ServerEventDomain serverEventDomain = null;
		try
		{
			_setupLock.AcquireReaderLock(18000);
		}
		catch (ApplicationException)
		{
			ULSEvent.eventULS5658.Send();
			throw;
		}
		try
		{
			if (_domains.ContainsKey(siteUid))
			{
				serverEventDomain = _domains[siteUid];
				if (acquireLock)
				{
					try
					{
						serverEventDomain.Lock.AcquireReaderLock(18000);
					}
					catch (ApplicationException)
					{
						ULSEvent.eventULS5658.Send();
						throw;
					}
				}
			}
		}
		finally
		{
			_setupLock.ReleaseReaderLock();
		}
		return serverEventDomain;
	}

	public void Setup(Guid siteUid, EventHandlersDataSet handlers)
	{
		string piiValue = ((handlers == null) ? "NULL" : handlers.GetXml());
		ULS.SendTraceTag(959805494u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote] Entered Setup with handlers as " + PIIUtility.FormatForPIIScrub(piiValue));
		try
		{
			_setupLock.AcquireWriterLock(18000);
		}
		catch (ApplicationException)
		{
			ULSEvent.eventULS5658.Send();
			return;
		}
		try
		{
			ServerEventDomain serverEventDomain = null;
			try
			{
				if (_domains.ContainsKey(siteUid))
				{
					serverEventDomain = _domains[siteUid];
				}
				else
				{
					serverEventDomain = new ServerEventDomain();
					serverEventDomain.Lock = new ReaderWriterLock();
					_domains[siteUid] = serverEventDomain;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(947481970u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote] {0}", ex2);
				throw;
			}
			try
			{
				serverEventDomain.Lock.AcquireWriterLock(18000);
			}
			catch (ApplicationException)
			{
				ULSEvent.eventULS5658.Send();
				return;
			}
			try
			{
				UnloadDomain(serverEventDomain);
				ULS.SendTraceTag(959656815u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Creating Domain");
				serverEventDomain.AppDomain = AppDomain.CreateDomain("ProjectServerEventProxyDomain");
				ObjectHandle objectHandle = serverEventDomain.AppDomain.CreateInstance("Microsoft.Office.Project.Server.Events.Remote, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, Custom=null", "Microsoft.Office.Project.Server.Events.ServerEventProxy");
				object obj = objectHandle.Unwrap();
				if (!(obj is ServerEventProxy proxy))
				{
					ULSEvent.eventULS7642.Send();
					throw new InvalidOperationException("Proxy class 'Microsoft.Office.Project.Server.Events.ServerEventProxy' does not derive from ServerEventProxy");
				}
				ULS.SendTraceTag(959656816u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Created SeverEventProxy");
				serverEventDomain.Proxy = proxy;
				ULS.SendTraceTag(959656817u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Reading configuration");
				DataRow[] array = handlers.EventHandlers.Select("", "Order ASC");
				for (int i = 0; i < array.Length; i++)
				{
					EventHandlersDataSet.EventHandlersRow eventHandlersRow = (EventHandlersDataSet.EventHandlersRow)array[i];
					string assemblyLocation = null;
					string receiverClassName = null;
					if (!eventHandlersRow.IsAssemblyNameNull())
					{
						AssemblyName assemblyName = new AssemblyName(eventHandlersRow.AssemblyName);
						byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
						if (publicKeyToken == null || publicKeyToken.Length == 0)
						{
							ULSEvent.eventULS7643.Send(assemblyName.FullName, (publicKeyToken == null).ToString());
							if (publicKeyToken == null)
							{
								ULSEvent.eventULS7644.Send();
							}
							else
							{
								ULSEvent.eventULS7645.Send();
							}
							continue;
						}
						assemblyLocation = assemblyName.FullName;
						receiverClassName = (eventHandlersRow.IsClassNameNull() ? null : eventHandlersRow.ClassName);
					}
					string sourceName = PSEventNameMap.GetSourceName((PSEventID)eventHandlersRow.EventId);
					string eventName = PSEventNameMap.GetEventName((PSEventID)eventHandlersRow.EventId);
					serverEventDomain.Proxy.AddDelegate(assemblyLocation, receiverClassName, sourceName + eventName, "Microsoft.Office.Project.Server.Events." + sourceName + eventName + "Handler", "On" + eventName, sourceName, eventHandlersRow.IsEndpointUrlNull() ? null : eventHandlersRow.EndpointUrl, eventHandlersRow.EventHandlerUid, eventHandlersRow.IsAppIdNull() ? null : eventHandlersRow.AppId);
				}
			}
			catch (Exception ex4)
			{
				ULS.SendExceptionTag(959656818u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ex4, "[ServerEventRemote] An exception occured during the Project Server Event Service initialization process. {0}", ex4);
			}
			finally
			{
				serverEventDomain.Lock.ReleaseWriterLock();
			}
		}
		finally
		{
			_setupLock.ReleaseWriterLock();
		}
	}

	public IPreEventArgs FirePreDelegate(PSContextInfo contextInfo, string name, IPreEventArgs args)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		Guid ulsCorrelationUid = contextInfo.UlsCorrelationUid;
		using (new SetCorrelationUidMonitor(ulsCorrelationUid))
		{
			ULS.SendTraceTag(959656821u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Attempting to fire " + name);
			ServerEventDomain domain = GetDomain(contextInfo.SiteGuid, acquireLock: true);
			try
			{
				if (domain == null || domain.Proxy == null)
				{
					ULSEvent.eventULS7646.Send(name);
					return args;
				}
				ULS.SendTraceTag(959656822u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Firing " + name);
				SPMonitoredScope val = new SPMonitoredScope("firing pre-delegate " + name);
				try
				{
					return domain.Proxy.FirePreDelegate(contextInfo, name, args);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventPsServerEventRemoteCouldNotReachProxy.Send(ex.ToString());
				ULS.SendTraceTag(959656823u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote] {0}", ex);
				args.Cancel = true;
				return args;
			}
			finally
			{
				ReleaseDomain(domain);
				ULS.SendTraceTag(959656825u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Done firing " + name);
			}
		}
	}

	public void FirePostDelegate(PSContextInfo contextInfo, string name, IPostEventArgs args)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		Guid ulsCorrelationUid = contextInfo.UlsCorrelationUid;
		using (new SetCorrelationUidMonitor(ulsCorrelationUid))
		{
			ULS.SendTraceTag(959656826u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Attempting to fire " + name);
			ServerEventDomain domain = GetDomain(contextInfo.SiteGuid, acquireLock: true);
			try
			{
				if (domain == null || domain.Proxy == null)
				{
					ULSEvent.eventULS7646.Send(name);
					return;
				}
				ULS.SendTraceTag(959657057u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Firing " + name);
				SPMonitoredScope val = new SPMonitoredScope("firing post-delegate " + name);
				try
				{
					domain.Proxy.FirePostDelegate(contextInfo, name, args);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventPsServerEventRemoteCouldNotReachProxy.Send(null);
				ULS.SendTraceTag(959657058u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote] {0}", ex);
			}
			finally
			{
				ReleaseDomain(domain);
				ULS.SendTraceTag(959657060u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "[ServerEventRemote]  Done firing " + name);
			}
		}
	}
}
