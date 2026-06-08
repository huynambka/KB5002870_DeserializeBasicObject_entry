using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000712 RID: 1810
	[Guid("F9A107F6-A786-4C85-ACC2-EF22DFFEF197")]
	internal sealed class SPAdminConfigServicesJob : SPAdministrationServiceJobDefinition
	{
		// Token: 0x0600467E RID: 18046 RVA: 0x0022D66F File Offset: 0x0022B86F
		public SPAdminConfigServicesJob()
		{
		}

		// Token: 0x0600467F RID: 18047 RVA: 0x0022D677 File Offset: 0x0022B877
		public SPAdminConfigServicesJob(string name, SPService service, SPServer server, SPJobLockType locktype)
			: base(name, service, server, locktype)
		{
		}

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x06004680 RID: 18048 RVA: 0x0022D684 File Offset: 0x0022B884
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("AdminConfigServicesJob_DisplayName", new object[0]);
			}
		}

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x0022D696 File Offset: 0x0022B896
		public override string Description
		{
			get
			{
				return SPResource.GetString("AdminConfigServicesJob_Description", new object[0]);
			}
		}

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x06004682 RID: 18050 RVA: 0x0022D6A8 File Offset: 0x0022B8A8
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("AdminConfigServicesJob_TypeName", new object[0]);
			}
		}

		// Token: 0x06004683 RID: 18051 RVA: 0x0022D6BC File Offset: 0x0022B8BC
		public override void Execute(Guid targetInstanceId)
		{
			bool flag = false;
			string text = string.Empty;
			List<SPServiceApplication> list = new List<SPServiceApplication>();
			List<SPServiceApplicationProxy> list2 = new List<SPServiceApplicationProxy>();
			if (SPServer.Local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminConfigServicesJob_LocalSPServerNotFound", new object[0]));
			}
			if (SPServer.Local.ServiceInstances == null)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminConfigServicesJob_ServiceInstancesCollectionNull", new object[0]));
			}
			ULS.SendTraceTag(8254668U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Beginning service instance configuring according to MinRole", null);
			foreach (SPServiceInstance spserviceInstance in SPServer.Local.ServiceInstances)
			{
				if (this.ServiceInstances.Contains(spserviceInstance.GetType()))
				{
					try
					{
						ULS.SendTraceTag(8254669U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Configuring service instance: {0}", new object[] { spserviceInstance.ToString() });
						if (SPServerRoleManager.IsMinRoleFeatureEnabled())
						{
							SPService spservice = (SPService)SPConfigurationDatabase.Local.GetObject(spserviceInstance.Service.Id, false, false);
							if (spservice.AutoProvision)
							{
								SPServerRoleManager.LocalOrThrow.ProvisionServiceInstance(spserviceInstance);
							}
							else
							{
								SPServerRoleManager.LocalOrThrow.UnprovisionServiceInstance(spserviceInstance);
							}
						}
						else
						{
							spserviceInstance.Provision();
						}
						ULS.SendTraceTag(8254670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Configuring service instance complete: {0}", new object[] { spserviceInstance.ToString() });
					}
					catch (Exception ex)
					{
						flag = true;
						ULS.SendExceptionTag(8254671U, ULSCat.msoulscat_WSS_General, ex, "Configuring service instance failed: {0}", new object[] { spserviceInstance.ToString() });
						text += "<strong>";
						text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_InstanceProvisioningFailure", new object[0]), new object[]
						{
							spserviceInstance.DisplayName ?? spserviceInstance.TypeName,
							ex.Message
						});
						text = text + "</strong>\n" + ex.Message + "<br /><br />\n";
					}
				}
			}
			ULS.SendTraceTag(8254672U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Completed service instance configuring", null);
			if (this.bProvisionServiceApplications)
			{
				ULS.SendTraceTag(8254673U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Preparing to provision service applications", null);
				SPServiceProvisioningContext spserviceProvisioningContext = null;
				if (this.ServiceAccount != null)
				{
					SPProcessAccount spprocessAccount = new SPProcessAccount(this.ServiceAccount);
					spserviceProvisioningContext = SPServiceProvisioningContext.EnsureContext(spprocessAccount, this);
					if (spserviceProvisioningContext == null)
					{
						throw new SPException(SPResource.GetString("AdminConfigServicesJob_FailedToCreateProvisioningContext", new object[0]));
					}
				}
				else
				{
					spserviceProvisioningContext = SPServiceProvisioningContext.EnsureDefault();
					if (spserviceProvisioningContext == null)
					{
						throw new SPException(SPResource.GetString("AdminConfigServicesJob_DefaultProvisioningContextIsNull", new object[0]));
					}
				}
				ULS.SendTraceTag(8254674U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Beginning service application provisioning", null);
				foreach (SPService spservice2 in SPFarm.LocalOrThrow.Services)
				{
					try
					{
						if (spservice2 is IServiceAdministration)
						{
							IServiceAdministration serviceAdministration = (IServiceAdministration)spservice2;
							Type[] applicationTypes = serviceAdministration.GetApplicationTypes();
							foreach (Type type in applicationTypes)
							{
								if (this.ServiceApplications.Contains(type))
								{
									string text2 = string.Empty;
									try
									{
										SPPersistedTypeDescription applicationTypeDescription = serviceAdministration.GetApplicationTypeDescription(type);
										text2 = applicationTypeDescription.Name;
										ULS.SendTraceTag(8254675U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application: {0}", new object[] { applicationTypeDescription.Name });
										SPServiceApplication spserviceApplication = serviceAdministration.CreateApplication(applicationTypeDescription.Name, type, spserviceProvisioningContext);
										ULS.SendTraceTag(8254676U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application completed: {0}", new object[] { applicationTypeDescription.Name });
										if (spserviceApplication != null)
										{
											spserviceApplication.Update();
											list.Add(spserviceApplication);
											ULS.SendTraceTag(8254677U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application proxy: {0}", new object[] { applicationTypeDescription.Name });
											SPServiceApplicationProxy spserviceApplicationProxy = serviceAdministration.CreateProxy(applicationTypeDescription.Name, spserviceApplication, spserviceProvisioningContext);
											if (spserviceApplicationProxy != null)
											{
												spserviceApplicationProxy.Update();
												list2.Add(spserviceApplicationProxy);
											}
											ULS.SendTraceTag(8254678U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Creating service application proxy completed: {0}", new object[] { applicationTypeDescription.Name });
										}
									}
									catch (Exception ex2)
									{
										flag = true;
										text += "<strong>";
										text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationCreationFailure", new object[0]), new object[] { text2, ex2.Message });
										text = text + "</strong>\n" + ex2.Message + "<br /><br />\n";
										ULS.SendExceptionTag(8254679U, ULSCat.msoulscat_WSS_General, ex2, "Creating service application FAILED: {0}", new object[] { type.FullName });
									}
								}
							}
						}
					}
					catch (Exception ex3)
					{
						flag = true;
						text += "<strong>";
						text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationProvisioningFailure", new object[0]), new object[]
						{
							spservice2.ToString(),
							ex3.Message
						});
						text = text + "</strong>\n" + ex3.Message + "<br /><br />\n";
						ULS.SendExceptionTag(8254680U, ULSCat.msoulscat_WSS_General, ex3, "Provisioning service applications FAILED: {0}", new object[] { spservice2.ToString() });
					}
				}
				foreach (SPServiceApplication spserviceApplication2 in list)
				{
					try
					{
						ULS.SendTraceTag(8254681U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Provisioning service application {0}", new object[] { spserviceApplication2.Name });
						SPServiceApplication spserviceApplication3 = base.Farm.GetObject(spserviceApplication2.Id) as SPServiceApplication;
						if (!(null != spserviceApplication3))
						{
							throw new InvalidOperationException();
						}
						spserviceApplication3.Provision();
						ULS.SendTraceTag(8254682U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully provisioned application {0}", new object[] { spserviceApplication2.Name });
					}
					catch (Exception ex4)
					{
						flag = true;
						ULS.SendExceptionTag(8254683U, ULSCat.msoulscat_WSS_General, ex4, "Failed to provision service application {0}", new object[] { spserviceApplication2.Name });
						text += "<strong>";
						text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationProvisioningFailure", new object[0]), new object[] { spserviceApplication2.Name, ex4.Message });
						text = text + "</strong>\n" + ex4.Message + "<br /><br />\n";
					}
				}
				SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
				foreach (SPServiceApplicationProxy spserviceApplicationProxy2 in list2)
				{
					try
					{
						ULS.SendTraceTag(8254684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Provisioning service application proxy {0}", new object[] { spserviceApplicationProxy2.Name });
						SPServiceApplicationProxy spserviceApplicationProxy3 = base.Farm.GetObject(spserviceApplicationProxy2.Id) as SPServiceApplicationProxy;
						if (!(null != spserviceApplicationProxy3))
						{
							throw new InvalidOperationException();
						}
						spserviceApplicationProxy3.Provision();
						ULS.SendTraceTag(8254685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully provisioned service application proxy {0}", new object[] { spserviceApplicationProxy3.Name });
						ULS.SendTraceTag(8254686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Adding service proxy to default service application proxy group {0}", new object[] { spserviceApplicationProxy3.Name });
						@default.Add(spserviceApplicationProxy3);
						@default.Update();
						ULS.SendTraceTag(8254687U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Succesfully added service proxy to default service application proxy group {0}", new object[] { spserviceApplicationProxy3.Name });
					}
					catch (Exception ex5)
					{
						flag = true;
						ULS.SendExceptionTag(8254688U, ULSCat.msoulscat_WSS_General, ex5, "Failed to provision service application proxy {0}", new object[] { spserviceApplicationProxy2.Name });
						text += "<strong>";
						text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AdminConfigServicesJob_ServiceApplicationProxyProvisioningFailure", new object[0]), new object[] { spserviceApplicationProxy2.DisplayName, ex5.Message });
						text = text + "</strong>\n" + ex5.Message + "<br /><br />\n";
					}
				}
			}
			ULS.SendTraceTag(8254689U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Completed service application provisioning", null);
			if (flag)
			{
				string text3 = text;
				text = string.Concat(new string[]
				{
					text3,
					"<strong>",
					SPResource.GetString("ErrorPageRequestGuid", new object[0]),
					"</strong> ",
					ULS.CorrelationGet().ToString(),
					"<br /><br />\n"
				});
				this.Update();
				if (this.ResultObectId != Guid.Empty)
				{
					SPAdminConfigData spadminConfigData = SPFarm.LocalOrThrow.GetObject(this.ResultObectId) as SPAdminConfigData;
					if (spadminConfigData != null)
					{
						spadminConfigData.Results = text;
						spadminConfigData.Update();
					}
				}
				ULS.SendTraceTag(8254690U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FAILED service application provisioning. There was at least one error while creating and provisioning service instances, service applications, and service proxies.", null);
				throw new SPException(SPResource.GetString("AdminConfigServicesJob_ErrorsInJob", new object[0]));
			}
		}

		// Token: 0x04002CA1 RID: 11425
		[Persisted]
		public bool bProvisionServiceApplications;

		// Token: 0x04002CA2 RID: 11426
		[Persisted]
		public SPManagedAccount ServiceAccount;

		// Token: 0x04002CA3 RID: 11427
		[Persisted]
		public ArrayList ServiceApplications;

		// Token: 0x04002CA4 RID: 11428
		[Persisted]
		public ArrayList ServiceInstances;

		// Token: 0x04002CA5 RID: 11429
		[Persisted]
		public Guid ResultObectId;
	}
}
