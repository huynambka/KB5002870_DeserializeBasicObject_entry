using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("New", "SPSecureStoreServiceApplicationProxy", SupportsShouldProcess = true, DefaultParameterSetName = "Uri")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPNewSecureStoreServiceApplicationProxy : SPNewCmdletBase<SPServiceApplicationProxy>
{
	private bool defaultProxyGroupIsPresent;

	private SwitchParameter defaultProxyGroupProperty;

	private string nameProperty;

	private SPServiceApplicationPipeBind serviceApplicationProperty;

	private Uri uriProperty;

	[Parameter(Mandatory = false, HelpMessageResourceId = "DefaultProxyGroupHelpMessage")]
	public SwitchParameter DefaultProxyGroup
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return defaultProxyGroupProperty;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			defaultProxyGroupProperty = value;
			defaultProxyGroupIsPresent = true;
		}
	}

	[Parameter(Mandatory = false, HelpMessageResourceId = "ServiceApplicationProxyNameHelpMessage")]
	public string Name
	{
		get
		{
			return nameProperty;
		}
		set
		{
			nameProperty = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, HelpMessageResourceId = "ServiceApplicationPipeBindHelpMessage", ParameterSetName = "PipeBind")]
	public SPServiceApplicationPipeBind ServiceApplication
	{
		get
		{
			return serviceApplicationProperty;
		}
		set
		{
			serviceApplicationProperty = value;
		}
	}

	[Parameter(Mandatory = true, HelpMessageResourceId = "UriHelpMessage", ParameterSetName = "Uri")]
	[ValidateNotNull]
	public Uri Uri
	{
		get
		{
			return uriProperty;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			uriProperty = new Uri(value.ToString());
		}
	}

	protected override SPServiceApplicationProxy CreateDataObject()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(Name))
		{
			Name = "SecureStoreServiceApplicationProxy_" + Guid.NewGuid().ToString();
		}
		if (((Cmdlet)this).ShouldProcess(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("CreatingSSSApplicationProxy"), new object[1] { Name })))
		{
			SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = null;
			return (SPServiceApplicationProxy)(((PSCmdlet)this).ParameterSetName switch
			{
				"Uri" => CreateSecureStoreServiceApplicationProxy(Name, Uri, DefaultProxyGroup), 
				"PipeBind" => CreateSecureStoreServiceApplicationProxy(Name, (SecureStoreServiceApplication)(object)ServiceApplication.Read(), DefaultProxyGroup), 
				_ => throw new ArgumentException(Resources.ResourceManager.GetString("UnrecognizedParameterSetName")), 
			});
		}
		return null;
	}

	private SecureStoreServiceApplicationProxy CreateSecureStoreServiceApplicationProxy(string proxyName, Uri uri, SwitchParameter defaultProxyGroup)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateSecureStoreServiceApplicationProxy(proxyName, uri, SPPartitionOptions.UnPartitioned, defaultProxyGroup);
	}

	private SecureStoreServiceApplicationProxy CreateSecureStoreServiceApplicationProxy(string proxyName, SecureStoreServiceApplication application, SwitchParameter defaultProxyGroup)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return CreateSecureStoreServiceApplicationProxy(proxyName, ((SPIisWebServiceApplication)application).Uri, SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)application), defaultProxyGroup);
	}

	private SecureStoreServiceApplicationProxy CreateSecureStoreServiceApplicationProxy(string proxyName, Uri uri, SPPartitionOptions partitionOptions, SwitchParameter defaultProxyGroup)
	{
		SecureStoreServiceProxy secureStoreServiceProxy = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<SecureStoreServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)secureStoreServiceProxy)
		{
			ULS.SendTraceTag(1701602102u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, Resources.ResourceManager.GetString("ServiceProxyDoesntExistInvokeFirst"));
			secureStoreServiceProxy = new SecureStoreServiceProxy(SPFarm.Local);
			((SPPersistedObject)secureStoreServiceProxy).Update(true);
		}
		ULS.SendTraceTag(1701602103u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Creating default application proxy");
		SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = null;
		SecureStoreServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)secureStoreServiceProxy).ApplicationProxies).GetValue<SecureStoreServiceApplicationProxy>(proxyName);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("SecureStoreServiceApplicationProxyAlreadyExists"), new object[1] { proxyName }));
		}
		secureStoreServiceApplicationProxy = new SecureStoreServiceApplicationProxy(proxyName, secureStoreServiceProxy, uri, partitionOptions);
		((SPPersistedObject)secureStoreServiceApplicationProxy).Update(true);
		ULS.SendTraceTag(1701602104u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Application proxy created.");
		if (!defaultProxyGroupIsPresent || ((SwitchParameter)(ref defaultProxyGroup)).ToBool())
		{
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy);
			((SPPersistedObject)val).Update();
		}
		((SPPersistedObject)secureStoreServiceApplicationProxy).Provision();
		((Cmdlet)this).WriteVerbose(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProxyAdded"), new object[1] { proxyName }));
		return secureStoreServiceApplicationProxy;
	}
}
