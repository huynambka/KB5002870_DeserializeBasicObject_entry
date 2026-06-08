using System;
using System.ComponentModel;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("e2fb2962-9264-41d9-a97e-c923d8e431a5")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class NotesWebApplicationProxy : SPIisWebServiceApplicationProxy, IDisposable
{
	[Persisted]
	private SPServiceLoadBalancer m_LoadBalancer;

	private ChannelFactory<INotesWebServiceApplication> _ChannelFactory;

	private object _ChannelFactoryLock = new object();

	private string _EndpointConfigurationName;

	public override string DisplayName => ((SPPersistedObject)this).TypeName;

	public override string TypeName => StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceProxyName);

	public NotesWebApplicationProxy()
	{
	}

	internal NotesWebApplicationProxy(string name, NotesWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		m_LoadBalancer = (SPServiceLoadBalancer)new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
	}

	public override void Provision()
	{
		m_LoadBalancer.Provision();
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Update();
	}

	public override void Unprovision(bool deleteData)
	{
		m_LoadBalancer.Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Update();
	}

	[Browsable(true)]
	public SERVERITEM[] EnumerateServers()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("EnumerateServers");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.EnumerateServers();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198639u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in EnumerateServers : ", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	[Browsable(true)]
	public SERVERITEM GetServer(string serverName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("GetServer");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.GetServer(serverName);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198640u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in GetServer : ", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	[Browsable(true)]
	public DATABASEITEMID[] EnumerateDatabases(string serverName, string lastSeenDatabase)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("EnumerateDatabases");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.EnumerateDatabases(serverName, lastSeenDatabase);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198641u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in EnumerateDatabases : ", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	[Browsable(true)]
	public DATABASEITEM GetDatabase(string databaseName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("GetDatabase");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.GetDatabase(databaseName);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198642u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in GetDatabase : {0}", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	[Browsable(true)]
	public NOTESITEM[] EnumerateItems(string databasePath, string lastSeenItem)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("EnumerateItems");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.EnumerateItems(databasePath, lastSeenItem);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198643u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in EnumerateItems : ", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	[Browsable(true)]
	public NOTESITEM FetchItem(string itemId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("FetchItem");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.FetchItem(itemId);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198644u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in FetchItem : ", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	[Browsable(true)]
	public NOTESATTACHMENT FetchAttachment(string itemId, string attachmentName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPServiceLoadBalancerContext val = m_LoadBalancer.BeginOperation();
		try
		{
			INotesWebServiceApplication channel = GetChannel(val.EndpointAddress);
			SPMonitoredScope val2 = new SPMonitoredScope("FetchAttachment");
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return channel.FetchAttachment(itemId, attachmentName);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698198645u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception in FetchAttachment : ", ex.ToString());
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	private INotesWebServiceApplication GetChannel(Uri address)
	{
		EndpointAddress endpointAddress = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (_ChannelFactory == null || endpointConfigurationName != _EndpointConfigurationName)
		{
			lock (_ChannelFactoryLock)
			{
				if (_ChannelFactory == null || endpointConfigurationName != _EndpointConfigurationName)
				{
					Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(SPUtility.GetCurrentGenericSetupPath("WebClients\\LotusNotes"));
					using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
					{
						_ChannelFactory = new ConfigurationChannelFactory<INotesWebServiceApplication>(endpointConfigurationName, configuration, null);
					}
					SPChannelFactoryOperations.ConfigureCredentials<INotesWebServiceApplication>(_ChannelFactory, (SPServiceAuthenticationMode)0);
					_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		return SPChannelFactoryOperations.CreateChannelAsProcess<INotesWebServiceApplication>(_ChannelFactory, endpointAddress);
	}

	private static string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		return "http";
	}

	public void Dispose()
	{
		if (_ChannelFactory != null)
		{
			((IDisposable)_ChannelFactory).Dispose();
			_ChannelFactory = null;
		}
	}
}
