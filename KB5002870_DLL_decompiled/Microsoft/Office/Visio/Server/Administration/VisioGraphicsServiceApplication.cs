using System;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Health;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;
using Microsoft.Win32;

namespace Microsoft.Office.Visio.Server.Administration;

[Guid("F200D937-B79F-4efe-ADE0-671CCEEA1C0B")]
[IisWebServiceApplicationBackupBehavior]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VisioGraphicsServiceApplication : SPIisWebServiceApplication, IServiceApplicationStaticDeployment
{
	[Persisted]
	private string configurationXml;

	[Persisted]
	private string configurationLastUpdateDateTime;

	private static readonly Guid s_SPEED_ConfigCache_skipReprovisionVisioStaticProxyKillSwitch = new Guid("11889bcf-fe13-4c0d-8ce1-e25a8b73aaf5");

	public override string TypeName => StringResourceManager.GetString("VisioGraphicsServiceApplicationName");

	public override Guid ApplicationClassId => new Guid("ABDAA64B-B1E6-4685-9352-73DEFEB6D662");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override SPAdministrationLink ManageLink => new SPAdministrationLink(string.Format(CultureInfo.InvariantCulture, "/_admin/VisioServiceLanding.aspx?appid={0}", new object[1] { ((SPPersistedObject)this).Id.ToString() }));

	public override SPAdministrationLink PropertiesLink => new SPAdministrationLink(string.Format(CultureInfo.InvariantCulture, "/_admin/VisioServiceApplications.aspx?appid={0}", new object[1] { ((SPPersistedObject)this).Id.ToString() }));

	public override bool Shared
	{
		get
		{
			return false;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	internal string ConfigurationXml
	{
		get
		{
			return configurationXml;
		}
		set
		{
			configurationXml = value;
		}
	}

	internal DateTime ConfigurationLastUpdateDateTime
	{
		get
		{
			if (string.IsNullOrEmpty(configurationLastUpdateDateTime))
			{
				configurationLastUpdateDateTime = DateTime.MinValue.ToString();
			}
			return Convert.ToDateTime(configurationLastUpdateDateTime, CultureInfo.InvariantCulture);
		}
		set
		{
			configurationLastUpdateDateTime = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	internal string IisSiteName => ((SPIisWebServiceApplication)this).IisVirtualDirectoryPath.Split('\\').First();

	protected override string InstallPath
	{
		get
		{
			string text = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0").GetValue("InstallPath").ToString();
			if (text[checked(text.Length - 1)] == '\\')
			{
				return text + "WebServices\\Shared\\VisioGraphicsServer";
			}
			return text + "\\WebServices\\Shared\\VisioGraphicsServer";
		}
	}

	protected override string VirtualPath => "VisioGraphicsService.svc";

	public VisioGraphicsServiceApplication()
	{
	}

	internal VisioGraphicsServiceApplication(string name, VisioGraphicsService service, SPIisWebServiceApplicationPool applicationPool)
		: base(name, (SPIisWebService)(object)service, applicationPool)
	{
	}

	public static VisioGraphicsServiceApplication Create(string name, VisioGraphicsService service, SPIisWebServiceApplicationPool applicationPool)
	{
		ULS.SendTraceTag(2163224u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Create(name={0}) starting.", name);
		VisioGraphicsServiceApplication visioGraphicsServiceApplication;
		try
		{
			if (name == null)
			{
				throw new ArgumentNullException(StringResourceManager.GetString("FarmNotFound"));
			}
			if ((SPPersistedObject)null == (SPPersistedObject)(object)service)
			{
				throw new ArgumentNullException(StringResourceManager.GetString("VisioServiceNotFound"));
			}
			if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationPool)
			{
				throw new ArgumentNullException(StringResourceManager.GetString("ApplicationPoolNotFound"));
			}
			visioGraphicsServiceApplication = new VisioGraphicsServiceApplication(name, service, applicationPool);
			if (string.IsNullOrEmpty(visioGraphicsServiceApplication.configurationXml))
			{
				visioGraphicsServiceApplication.configurationXml = ConfigStore.SetDefaultConfiguration();
			}
			((SPPersistedObject)visioGraphicsServiceApplication).Update();
			((SPIisWebServiceApplication)visioGraphicsServiceApplication).AddServiceEndpoint(string.Empty, (SPIisWebServiceBindingType)1);
			((SPIisWebServiceApplication)visioGraphicsServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, "secure");
			((SPPersistedObject)visioGraphicsServiceApplication).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2163225u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplication.Create failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2163226u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Create complete.");
		return visioGraphicsServiceApplication;
	}

	public override void Update()
	{
		ULS.SendTraceTag(2163227u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Update starting.");
		try
		{
			ConfigurationLastUpdateDateTime = DateTime.UtcNow;
			((SPIisWebServiceApplication)this).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2163228u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplication.Update failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2163229u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Update complete.");
	}

	public override void Provision()
	{
		ULS.SendTraceTag(2163230u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Provision starting.");
		try
		{
			((SPIisWebServiceApplication)this).Provision();
			if (((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPServiceApplication)this).Service.Applications).Count == 1)
			{
				HealthRegister.RegisterHealthRules();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2163231u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplication.Provision failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2163232u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Provision complete.");
	}

	protected override void ProvisionLocal(SPServiceInstance serviceInstance)
	{
		ULS.SendTraceTag(7407499u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplication.ProvisionLocal: Start");
		((SPIisWebServiceApplication)this).ProvisionLocal(serviceInstance);
		try
		{
			if (SPFarm.Local.InitializationSettings.GetValue<bool>("IsSPO"))
			{
				ULS.SendTraceTag(7407500u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplication.ProvisionLocal: Calling RegisterStartupProvider.");
				RegisterStartupProvider();
			}
			else
			{
				ULS.SendTraceTag(7407501u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplication.ProvisionLocal: Running on-premises.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7407502u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Unexpected, "VisioGraphicsServiceApplication.ProvisionLocal: Failed to add Startup provider configuration. Exception: '{0}'", ex);
		}
		ULS.SendTraceTag(7407503u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplication.ProvisionLocal: End");
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(2163233u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Unprovision(deleteData={0}) starting.", deleteData);
		try
		{
			if (((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPServiceApplication)this).Service.Applications).Count == 1)
			{
				HealthRegister.UnRegisterHealthRules();
			}
			((SPIisWebServiceApplication)this).Unprovision(deleteData);
			ConfigurationManagerContainer.Instance.ReInitialize(((SPPersistedObject)this).Id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2163234u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplication.Unprovision failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2163235u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplication.Unprovision complete.");
	}

	public void RegisterStartupProvider()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		string name = typeof(VisioServicesPreload).Name;
		ULS.SendTraceTag(7407504u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. Start", name, IisSiteName, ((SPIisWebServiceApplication)this).IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
		ServerManager val = new ServerManager();
		try
		{
			Site val2 = val.Sites[IisSiteName];
			Application val3 = val2.Applications["/" + ((SPIisWebServiceApplication)this).IisApplicationName];
			((ConfigurationElement)val3).SetAttributeValue("serviceAutoStartEnabled", (object)true);
			((ConfigurationElement)val3).SetAttributeValue("serviceAutoStartProvider", (object)name);
			val.CommitChanges();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(7407507u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplication.RegisterStartupProvider: ProviderName='{0}'; IisSiteName='{1}'; IisApplicationName='{2}'; IisApplicationPool='{3}'. End", name, IisSiteName, ((SPIisWebServiceApplication)this).IisApplicationName, ((SPIisWebServiceApplication)this).ApplicationPool.Name);
	}

	SPServiceApplicationProxy IServiceApplicationStaticDeployment.CreateStaticLocalProxy()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5002460u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Creating visio service proxy in default proxy group.");
		VisioGraphicsServiceProxy visioGraphicsServiceProxy = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<VisioGraphicsServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)visioGraphicsServiceProxy)
		{
			visioGraphicsServiceProxy = new VisioGraphicsServiceProxy(((SPPersistedObject)this).Farm);
			((SPPersistedObject)visioGraphicsServiceProxy).Update(true);
		}
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = null;
		if (!SPKillSwitch.IsActivated(s_SPEED_ConfigCache_skipReprovisionVisioStaticProxyKillSwitch, "2016/08/12", "skipReprovisionVisioStaticProxy"))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				StringResourceManager.GetString("ProxyNameBaseString"),
				((SPPersistedObject)this).Name
			});
			visioGraphicsServiceApplicationProxy = (VisioGraphicsServiceApplicationProxy)(object)((SPPersistedObject)this).Farm.GetObject(text, ((SPPersistedObject)visioGraphicsServiceProxy).Id, typeof(VisioGraphicsServiceApplicationProxy));
			if ((SPPersistedObject)(object)visioGraphicsServiceApplicationProxy == (SPPersistedObject)null)
			{
				visioGraphicsServiceApplicationProxy = new VisioGraphicsServiceApplicationProxy(text, visioGraphicsServiceProxy, ((SPIisWebServiceApplication)this).Uri);
				((SPPersistedObject)visioGraphicsServiceApplicationProxy).Update(true);
			}
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			if (!val.Contains((SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy))
			{
				val.Add((SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy);
				((SPPersistedObject)val).Update();
			}
			if ((int)((SPPersistedObject)visioGraphicsServiceApplicationProxy).Status != 0 || ((SPIisWebServiceApplicationProxy)visioGraphicsServiceApplicationProxy).ServiceEndpointUri != ((SPIisWebServiceApplication)this).Uri)
			{
				((SPPersistedObject)visioGraphicsServiceApplicationProxy).Provision();
			}
		}
		else
		{
			visioGraphicsServiceApplicationProxy = new VisioGraphicsServiceApplicationProxy(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				StringResourceManager.GetString("ProxyNameBaseString"),
				((SPPersistedObject)this).Name
			}), visioGraphicsServiceProxy, ((SPIisWebServiceApplication)this).Uri);
			((SPPersistedObject)visioGraphicsServiceApplicationProxy).Update(true);
			SPServiceApplicationProxyGroup val2 = SPServiceApplicationProxyGroup.Default;
			val2.Add((SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy);
			((SPPersistedObject)val2).Update();
			((SPPersistedObject)visioGraphicsServiceApplicationProxy).Provision();
		}
		return (SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy;
	}
}
