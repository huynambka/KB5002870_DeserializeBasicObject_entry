using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("F9A107F6-A786-4C85-ACC2-EF22DFFEF197")]
internal sealed class SPAdminConfigServicesJob : SPAdministrationServiceJobDefinition
{
	[Persisted]
	public bool bProvisionServiceApplications;

	[Persisted]
	public SPManagedAccount ServiceAccount;

	[Persisted]
	public ArrayList ServiceApplications;

	[Persisted]
	public ArrayList ServiceInstances;

	[Persisted]
	public Guid ResultObectId;

	public override string DisplayName => SPResource.GetString("AdminConfigServicesJob_DisplayName");

	public override string Description => SPResource.GetString("AdminConfigServicesJob_Description");

	public override string TypeName => SPResource.GetString("AdminConfigServicesJob_TypeName");

	public SPAdminConfigServicesJob()
	{
	}

	public SPAdminConfigServicesJob(string name, SPService service, SPServer server, SPJobLockType locktype)
		: base(name, service, server, locktype)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		bool flag = false;
		string text = string.Empty;
		List<SPServiceApplication> list = new List<SPServiceApplication>();
		List<SPServiceApplicationProxy> list2 = new List<SPServiceApplicationProxy>();
		if (SPServer.Local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminConfigServicesJob_LocalSPServerNotFound"));
		}
		if (SPServer.Local.ServiceInstances == null)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminConfigServicesJob_ServiceInstancesCollectionNull"));
		}
		ULS.SendTraceTag(8254668u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Beginning service instance configuring according to MinRole", null);
		foreach (SPServiceInstance serviceInstance in SPServer.Local.ServiceInstances)
		{
			if (!ServiceInstances.Contains(serviceInstance.GetType()))
			{
				continue;
			}
			try
			{
				ULS.SendTraceTag(8254669u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Configuring service instance: {0}", serviceInstance.ToString());
				if (SPServerRoleManager.IsMinRoleFeatureEnabled())
				{
					SPService sPService = (SPService)SPConfigurationDatabase.Local.GetObject(serviceInstance.Service.Id, checkInMemoryCache: false, checkFileSystemCache: false);
					if (sPService.AutoProvision)
					{
						SPServerRoleManager.LocalOrThrow.ProvisionServiceInstance(serviceInstance);
					}
					else
					{
						SPServerRoleManager.LocalOrThrow.UnprovisionServiceInstance(serviceInstance);
					}
				}
				else
				{
					serviceInstance.Provision();
				}
				ULS.SendTraceTag(8254670u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Configuring service instance complete: {0}", serviceInstance.ToString());
			}
			catch (Exception ex)
			{
				flag = true;
				ULS.SendExceptionTag(8254671u, ULSCat.msoulscat_WSS_General, ex, "Configuring service instance failed: {0}", serviceInstance.ToString());
				text += "<strong>";
				text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_InstanceProvisioningFailure"), new object[2]
				{
					serviceInstance.DisplayName ?? serviceInstance.TypeName,
					ex.Message
				});
				text = text + "</strong>\n" + ex.Message + "<br /><br />\n";
			}
		}
		ULS.SendTraceTag(8254672u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Completed service instance configuring", null);
		if (bProvisionServiceApplications)
		{
			ULS.SendTraceTag(8254673u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Preparing to provision service applications", null);
			SPServiceProvisioningContext sPServiceProvisioningContext = null;
			if (ServiceAccount != null)
			{
				SPProcessAccount applicationProcessAccount = new SPProcessAccount(ServiceAccount);
				sPServiceProvisioningContext = SPServiceProvisioningContext.EnsureContext(applicationProcessAccount, this);
				if (sPServiceProvisioningContext == null)
				{
					throw new SPException(SPResource.GetString("AdminConfigServicesJob_FailedToCreateProvisioningContext"));
				}
			}
			else
			{
				sPServiceProvisioningContext = SPServiceProvisioningContext.EnsureDefault();
				if (sPServiceProvisioningContext == null)
				{
					throw new SPException(SPResource.GetString("AdminConfigServicesJob_DefaultProvisioningContextIsNull"));
				}
			}
			ULS.SendTraceTag(8254674u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Beginning service application provisioning", null);
			foreach (SPService service in SPFarm.LocalOrThrow.Services)
			{
				try
				{
					if (!(service is IServiceAdministration))
					{
						continue;
					}
					IServiceAdministration serviceAdministration = (IServiceAdministration)service;
					Type[] applicationTypes = serviceAdministration.GetApplicationTypes();
					Type[] array = applicationTypes;
					foreach (Type type in array)
					{
						if (!ServiceApplications.Contains(type))
						{
							continue;
						}
						string text2 = string.Empty;
						try
						{
							SPPersistedTypeDescription applicationTypeDescription = serviceAdministration.GetApplicationTypeDescription(type);
							text2 = applicationTypeDescription.Name;
							ULS.SendTraceTag(8254675u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application: {0}", applicationTypeDescription.Name);
							SPServiceApplication sPServiceApplication = serviceAdministration.CreateApplication(applicationTypeDescription.Name, type, sPServiceProvisioningContext);
							ULS.SendTraceTag(8254676u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application completed: {0}", applicationTypeDescription.Name);
							if (sPServiceApplication != null)
							{
								sPServiceApplication.Update();
								list.Add(sPServiceApplication);
								ULS.SendTraceTag(8254677u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application proxy: {0}", applicationTypeDescription.Name);
								SPServiceApplicationProxy sPServiceApplicationProxy = serviceAdministration.CreateProxy(applicationTypeDescription.Name, sPServiceApplication, sPServiceProvisioningContext);
								if (sPServiceApplicationProxy != null)
								{
									sPServiceApplicationProxy.Update();
									list2.Add(sPServiceApplicationProxy);
								}
								ULS.SendTraceTag(8254678u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application proxy completed: {0}", applicationTypeDescription.Name);
							}
						}
						catch (Exception ex2)
						{
							flag = true;
							text += "<strong>";
							text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationCreationFailure"), new object[2] { text2, ex2.Message });
							text = text + "</strong>\n" + ex2.Message + "<br /><br />\n";
							ULS.SendExceptionTag(8254679u, ULSCat.msoulscat_WSS_General, ex2, "Creating service application FAILED: {0}", type.FullName);
						}
					}
				}
				catch (Exception ex3)
				{
					flag = true;
					text += "<strong>";
					text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationProvisioningFailure"), new object[2]
					{
						service.ToString(),
						ex3.Message
					});
					text = text + "</strong>\n" + ex3.Message + "<br /><br />\n";
					ULS.SendExceptionTag(8254680u, ULSCat.msoulscat_WSS_General, ex3, "Provisioning service applications FAILED: {0}", service.ToString());
				}
			}
			foreach (SPServiceApplication item in list)
			{
				try
				{
					ULS.SendTraceTag(8254681u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Provisioning service application {0}", item.Name);
					SPServiceApplication sPServiceApplication2 = base.Farm.GetObject(item.Id) as SPServiceApplication;
					if (null != sPServiceApplication2)
					{
						sPServiceApplication2.Provision();
						ULS.SendTraceTag(8254682u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully provisioned application {0}", item.Name);
						continue;
					}
					throw new InvalidOperationException();
				}
				catch (Exception ex4)
				{
					flag = true;
					ULS.SendExceptionTag(8254683u, ULSCat.msoulscat_WSS_General, ex4, "Failed to provision service application {0}", item.Name);
					text += "<strong>";
					text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationProvisioningFailure"), new object[2] { item.Name, ex4.Message });
					text = text + "</strong>\n" + ex4.Message + "<br /><br />\n";
				}
			}
			SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
			foreach (SPServiceApplicationProxy item2 in list2)
			{
				try
				{
					ULS.SendTraceTag(8254684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Provisioning service application proxy {0}", item2.Name);
					SPServiceApplicationProxy sPServiceApplicationProxy2 = base.Farm.GetObject(item2.Id) as SPServiceApplicationProxy;
					if (null != sPServiceApplicationProxy2)
					{
						sPServiceApplicationProxy2.Provision();
						ULS.SendTraceTag(8254685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully provisioned service application proxy {0}", sPServiceApplicationProxy2.Name);
						ULS.SendTraceTag(8254686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Adding service proxy to default service application proxy group {0}", sPServiceApplicationProxy2.Name);
						sPServiceApplicationProxyGroup.Add(sPServiceApplicationProxy2);
						sPServiceApplicationProxyGroup.Update();
						ULS.SendTraceTag(8254687u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Succesfully added service proxy to default service application proxy group {0}", sPServiceApplicationProxy2.Name);
						continue;
					}
					throw new InvalidOperationException();
				}
				catch (Exception ex5)
				{
					flag = true;
					ULS.SendExceptionTag(8254688u, ULSCat.msoulscat_WSS_General, ex5, "Failed to provision service application proxy {0}", item2.Name);
					text += "<strong>";
					text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationProxyProvisioningFailure"), new object[2] { item2.DisplayName, ex5.Message });
					text = text + "</strong>\n" + ex5.Message + "<br /><br />\n";
				}
			}
		}
		ULS.SendTraceTag(8254689u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Completed service application provisioning", null);
		if (!flag)
		{
			return;
		}
		string text3 = text;
		text = text3 + "<strong>" + SPResource.GetString("ErrorPageRequestGuid") + "</strong> " + ULS.CorrelationGet().ToString() + "<br /><br />\n";
		Update();
		if (ResultObectId != Guid.Empty)
		{
			SPAdminConfigData sPAdminConfigData = SPFarm.LocalOrThrow.GetObject(ResultObectId) as SPAdminConfigData;
			if (sPAdminConfigData != null)
			{
				sPAdminConfigData.Results = text;
				sPAdminConfigData.Update();
			}
		}
		ULS.SendTraceTag(8254690u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FAILED service application provisioning. There was at least one error while creating and provisioning service instances, service applications, and service proxies.", null);
		throw new SPException(SPResource.GetString("AdminConfigServicesJob_ErrorsInJob"));
	}
}
