using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("0a1ef126-9303-43ff-9c0a-cd777610b47c")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppDomainCollection : SPAutoSerializingObject, ICollection<SPAppDomain>, IEnumerable<SPAppDomain>, IEnumerable
{
	[Persisted]
	private List<SPAppDomain> m_AppDomains;

	[Persisted]
	private Dictionary<SPUrlZone, SPAppDomain> m_AppDomainForZone;

	private SPWebApplication m_WebApplication;

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_AppDomains.Count;
		}
	}

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public SPAppDomain this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			SPAppDomain sPAppDomain = m_AppDomains[index];
			sPAppDomain.SetCollection(this);
			return sPAppDomain;
		}
	}

	internal SPWebApplication WebApplication => m_WebApplication;

	public SPAppDomainCollection()
	{
	}

	public SPAppDomainCollection(SPWebApplication webApplication)
	{
		m_AppDomains = new List<SPAppDomain>();
		m_AppDomainForZone = new Dictionary<SPUrlZone, SPAppDomain>();
		m_WebApplication = webApplication;
	}

	public void Delete(string appDomain)
	{
		Delete(appDomain, throwIfNotFound: true);
	}

	public string GetAppDomain(SPUrlZone zone)
	{
		return GetAppDomain(zone, withFallback: true);
	}

	public string GetAppDomain(SPUrlZone zone, bool withFallback)
	{
		string result = string.Empty;
		SPAppDomain value = null;
		if (!m_AppDomainForZone.TryGetValue(zone, out value) && withFallback && !m_AppDomainForZone.TryGetValue(SPUrlZone.Default, out value) && withFallback)
		{
			AppManagementService local = AppManagementService.Local;
			if (null != local && !string.IsNullOrEmpty(local.AppDomain))
			{
				result = local.AppDomain;
			}
		}
		if (value != null)
		{
			result = value.AppDomain;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPAppDomain> GetEnumerator()
	{
		return m_AppDomains.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_AppDomains.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Clear()
	{
		m_AppDomains.Clear();
		m_AppDomainForZone.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(SPAppDomain appDomain)
	{
		return m_AppDomains.Contains(appDomain);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(SPAppDomain[] array, int count)
	{
		int num = count;
		using IEnumerator<SPAppDomain> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPAppDomain current = enumerator.Current;
			array[num++] = current;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(SPAppDomain appDomain)
	{
		if (Contains(appDomain))
		{
			Delete(appDomain.AppDomain);
			return true;
		}
		return false;
	}

	public void Add(SPAppDomain appDomain)
	{
		try
		{
			bool flag = true;
			if (!WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (WebApplication.AlternateUrls.GetResponseUrl(appDomain.UrlZone, withFallback: false) == null)
			{
				throw new ArgumentException(SPResource.GetString("AppDomainAddError_NotExtended"));
			}
			if (m_AppDomainForZone.ContainsKey(appDomain.UrlZone))
			{
				throw new ArgumentException(SPResource.GetString("AppDomainAddError_AppDomainExists"));
			}
			SPAppDomain sPAppDomain = WebApplication.Farm.AppDomainCollections.LookupAppDomain(appDomain.AppDomain);
			if (sPAppDomain != null)
			{
				if (sPAppDomain.Port != appDomain.Port || sPAppDomain.UrlZone != appDomain.UrlZone || sPAppDomain.IsSchemeSSL != appDomain.IsSchemeSSL || !(sPAppDomain.Collection.WebApplication.ApplicationPool.Username == WebApplication.ApplicationPool.Username) || sPAppDomain.Collection.WebApplication.GetResponseUri(appDomain.UrlZone).Port != WebApplication.GetResponseUri(appDomain.UrlZone).Port || !SPUtility.HaveMatchingAuthSchemes(sPAppDomain.Collection.WebApplication.IisSettings[appDomain.UrlZone], WebApplication.IisSettings[appDomain.UrlZone]))
				{
					ULS.SendTraceTag(2885700u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed when trying to add app domain because one of the properties did not match where the app domain is shared. Port - Existing: {0}, New: {1}; Zone - Existing: {2}, New: {3}; SchemeIsSSL - Existing: {4}, New: {5}; AppPool User - Existing: {6}, New: {7}; WebApp Public Url Port - Existing: {8}, New: {9}", sPAppDomain.Port, appDomain.Port, sPAppDomain.UrlZone, appDomain.UrlZone, sPAppDomain.IsSchemeSSL, appDomain.IsSchemeSSL, sPAppDomain.Collection.WebApplication.ApplicationPool.Username, WebApplication.ApplicationPool.Username, sPAppDomain.Collection.WebApplication.GetResponseUri(appDomain.UrlZone).Port, WebApplication.GetResponseUri(appDomain.UrlZone).Port);
					throw new ArgumentException(SPResource.GetString("AppDomainAddError_AppDomainInUse"));
				}
				flag = false;
			}
			appDomain.SetCollection(this);
			if (appDomain.Port == 0)
			{
				SPIisSettings sPIisSettings = WebApplication.IisSettings[appDomain.UrlZone];
				bool flag2 = false;
				if (appDomain.IsSchemeSSL)
				{
					foreach (SPSecureBinding secureBinding in sPIisSettings.SecureBindings)
					{
						if (string.IsNullOrEmpty(secureBinding.HostHeader))
						{
							flag2 = true;
						}
					}
				}
				else
				{
					foreach (SPServerBinding serverBinding in sPIisSettings.ServerBindings)
					{
						if (string.IsNullOrEmpty(serverBinding.HostHeader))
						{
							flag2 = true;
						}
					}
				}
				if (!flag2)
				{
					throw new ArgumentException(SPResource.GetString("AppDomainAddError_NoWildcardBinding"));
				}
			}
			else if (flag)
			{
				appDomain.CreatedBindingInIIS = AddPortBindingIfNecessary(appDomain);
			}
			m_AppDomains.Add(appDomain);
			m_AppDomainForZone[appDomain.UrlZone] = appDomain;
			WebApplication.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2885701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed when trying to add app domain for Web Application {0}. Exception: {1}", WebApplication.GetResponseUri(SPUrlZone.Default), ex.ToString());
			throw;
		}
		finally
		{
			WebApplication.Farm.AppDomainCollections.FlushCaches();
		}
	}

	private bool AddPortBindingIfNecessary(SPAppDomain appDomain)
	{
		bool flag = true;
		SPIisSettings sPIisSettings = WebApplication.IisSettings[appDomain.UrlZone];
		if (appDomain.IsSchemeSSL)
		{
			foreach (SPSecureBinding secureBinding in sPIisSettings.SecureBindings)
			{
				if (secureBinding.Port == appDomain.Port && string.IsNullOrEmpty(secureBinding.HostHeader))
				{
					flag = false;
					break;
				}
			}
		}
		else
		{
			foreach (SPServerBinding serverBinding in sPIisSettings.ServerBindings)
			{
				if (serverBinding.Port == appDomain.Port && string.IsNullOrEmpty(serverBinding.HostHeader))
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(WebApplication.Farm);
			foreach (SPWebService item in sPWebServiceCollection)
			{
				foreach (SPWebApplication webApplication in item.WebApplications)
				{
					foreach (SPIisSettings value in webApplication.IisSettings.Values)
					{
						foreach (SPServerBinding serverBinding2 in value.ServerBindings)
						{
							if (serverBinding2.Port == appDomain.Port)
							{
								if (appDomain.IsSchemeSSL)
								{
									throw new ArgumentException(SPResource.GetString("IisBindingInUse"));
								}
								if (string.IsNullOrEmpty(serverBinding2.HostHeader))
								{
									throw new ArgumentException(SPResource.GetString("IisBindingInUse"));
								}
							}
						}
						foreach (SPSecureBinding secureBinding2 in value.SecureBindings)
						{
							if (secureBinding2.Port == appDomain.Port)
							{
								if (!appDomain.IsSchemeSSL)
								{
									throw new ArgumentException(SPResource.GetString("IisBindingInUse"));
								}
								if (string.IsNullOrEmpty(secureBinding2.HostHeader))
								{
									throw new ArgumentException(SPResource.GetString("IisBindingInUse"));
								}
							}
						}
					}
				}
			}
			AddNewBinding(sPIisSettings, appDomain.Port, appDomain.IsSchemeSSL);
		}
		return flag;
	}

	private void AddNewBinding(SPIisSettings iisSettings, int port, bool isSSL)
	{
		if (isSSL)
		{
			SPSecureBinding sPSecureBinding = new SPSecureBinding();
			sPSecureBinding.Port = port;
			iisSettings.SecureBindings.Add(sPSecureBinding);
		}
		else
		{
			SPServerBinding sPServerBinding = new SPServerBinding();
			sPServerBinding.Port = port;
			iisSettings.ServerBindings.Add(sPServerBinding);
		}
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdministrationServiceUtilities.AddBindingInIIS(iisSettings.ServerComment, port, isSSL);
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoAddBindingInIIS(iisSettings.ServerComment, port, isSSL);
		}
		if (SPFarm.Local.TimerService.Instances.Count > 1)
		{
			SPAppDomainBindingCreationJobDefinition sPAppDomainBindingCreationJobDefinition = new SPAppDomainBindingCreationJobDefinition(iisSettings.ServerComment, port, isSSL);
			sPAppDomainBindingCreationJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPAppDomainBindingCreationJobDefinition.Update();
		}
	}

	internal void Delete(string strAppDomain, bool throwIfNotFound)
	{
		for (int i = 0; i < Count; i++)
		{
			SPAppDomain sPAppDomain = m_AppDomains[i];
			if (sPAppDomain.AppDomain == strAppDomain)
			{
				Delete(i);
				return;
			}
		}
		if (throwIfNotFound)
		{
			throw new ArgumentException(SPResource.GetString("InvalidValueForAppDomainDelete"), strAppDomain);
		}
	}

	internal void Delete(int index)
	{
		try
		{
			if (!WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			SPAppDomain sPAppDomain = m_AppDomains[index];
			if (sPAppDomain.Port != 0 && sPAppDomain.CreatedBindingInIIS)
			{
				SPAppDomain sPAppDomain2 = null;
				List<SPAppDomain> list = WebApplication.Farm.AppDomainCollections.LookupAppDomainList(sPAppDomain.AppDomain);
				if (list.Count > 1)
				{
					foreach (SPAppDomain item in list)
					{
						if (item.Collection.WebApplication.Id != WebApplication.Id)
						{
							sPAppDomain2 = item;
							break;
						}
					}
				}
				SPIisSettings sPIisSettings;
				try
				{
					sPIisSettings = WebApplication.IisSettings[sPAppDomain.UrlZone];
				}
				catch (KeyNotFoundException)
				{
					ULS.SendTraceTag(2885702u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing App Domain: Could not find the IIS site corresponding to the zone. Most likely the web app has been unextended from this zone. Skipping the binding removal. Zone: {0}.", sPAppDomain.UrlZone);
					sPIisSettings = null;
				}
				if (sPIisSettings != null)
				{
					if (sPAppDomain.IsSchemeSSL)
					{
						for (int i = 0; i < sPIisSettings.SecureBindings.Count; i++)
						{
							SPSecureBinding sPSecureBinding = sPIisSettings.SecureBindings[i];
							if (sPSecureBinding.Port == sPAppDomain.Port)
							{
								sPIisSettings.SecureBindings.RemoveAt(i);
								break;
							}
						}
					}
					else
					{
						for (int j = 0; j < sPIisSettings.SecureBindings.Count; j++)
						{
							SPServerBinding sPServerBinding = sPIisSettings.ServerBindings[j];
							if (sPServerBinding.Port == sPAppDomain.Port)
							{
								sPIisSettings.ServerBindings.RemoveAt(j);
								break;
							}
						}
					}
					if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
					{
						SPAdministrationServiceUtilities.RemoveBindingFromIIS(sPIisSettings.ServerComment, sPAppDomain.Port, sPAppDomain.IsSchemeSSL);
					}
					else
					{
						SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
						administrationOperation.DoRemoveBindingFromIIS(sPIisSettings.ServerComment, sPAppDomain.Port, sPAppDomain.IsSchemeSSL);
					}
					if (SPFarm.Local.TimerService.Instances.Count > 1)
					{
						SPAppDomainBindingRemovalJobDefinition sPAppDomainBindingRemovalJobDefinition = new SPAppDomainBindingRemovalJobDefinition(sPIisSettings.ServerComment, sPAppDomain.Port, sPAppDomain.IsSchemeSSL);
						sPAppDomainBindingRemovalJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
						sPAppDomainBindingRemovalJobDefinition.Update();
					}
				}
				if (sPAppDomain2 != null)
				{
					SPWebApplication webApplication = sPAppDomain2.Collection.WebApplication;
					AddNewBinding(webApplication.IisSettings[sPAppDomain2.UrlZone], sPAppDomain2.Port, sPAppDomain2.IsSchemeSSL);
					sPAppDomain2.CreatedBindingInIIS = true;
					webApplication.Update();
				}
			}
			m_AppDomains.RemoveAt(index);
			m_AppDomainForZone.Remove(sPAppDomain.UrlZone);
			WebApplication.Update();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2885703u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed when trying to delete app domain for Web Application {0}. Exception: {1}", WebApplication.GetResponseUri(SPUrlZone.Default), ex2.ToString());
			throw;
		}
		finally
		{
			WebApplication.Farm.AppDomainCollections.FlushCaches();
		}
	}

	internal void Initialize(SPWebApplication webApplication)
	{
		m_WebApplication = webApplication;
	}
}
