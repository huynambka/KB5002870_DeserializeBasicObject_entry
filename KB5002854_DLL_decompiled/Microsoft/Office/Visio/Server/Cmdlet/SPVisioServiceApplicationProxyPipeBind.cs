using System;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

internal class SPVisioServiceApplicationProxyPipeBind : SPCmdletPipeBind<VisioGraphicsServiceApplicationProxy>
{
	private Guid serviceApplicationProxyId;

	private string serviceApplicationProxyName;

	private VisioGraphicsServiceApplicationProxy proxy;

	public VisioGraphicsServiceApplicationProxy Proxy
	{
		get
		{
			return proxy;
		}
		set
		{
			proxy = value;
		}
	}

	public Guid ServiceApplicationProxyId => serviceApplicationProxyId;

	public string ServiceApplicationProxyName => serviceApplicationProxyName;

	public SPVisioServiceApplicationProxyPipeBind(string applicationProxyName)
	{
		if (!string.IsNullOrEmpty(applicationProxyName))
		{
			applicationProxyName = applicationProxyName.Trim();
			try
			{
				serviceApplicationProxyId = new Guid(applicationProxyName);
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		if (serviceApplicationProxyId == Guid.Empty)
		{
			serviceApplicationProxyName = applicationProxyName;
		}
	}

	public SPVisioServiceApplicationProxyPipeBind(Guid applicationProxyId)
	{
		serviceApplicationProxyId = applicationProxyId;
	}

	public SPVisioServiceApplicationProxyPipeBind(VisioGraphicsServiceApplicationProxy instance)
		: base(instance)
	{
	}

	public override VisioGraphicsServiceApplicationProxy Read()
	{
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = null;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("FarmNotFound"));
		}
		if (serviceApplicationProxyId != Guid.Empty)
		{
			visioGraphicsServiceApplicationProxy = local.GetObject(serviceApplicationProxyId) as VisioGraphicsServiceApplicationProxy;
		}
		else if (!string.IsNullOrEmpty(serviceApplicationProxyName))
		{
			VisioGraphicsServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsServiceProxy>();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("VisioServiceProxyNotFound"));
			}
			visioGraphicsServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<VisioGraphicsServiceApplicationProxy>(serviceApplicationProxyName);
		}
		proxy = visioGraphicsServiceApplicationProxy;
		return proxy;
	}

	protected override void Discover(VisioGraphicsServiceApplicationProxy instance)
	{
		if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
		{
			serviceApplicationProxyId = ((SPPersistedObject)instance).Id;
		}
	}
}
