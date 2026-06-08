using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B69 RID: 2921
	internal static class SPServiceBackupRestoreUtilities
	{
		// Token: 0x06007C6D RID: 31853 RVA: 0x003912C8 File Offset: 0x0038F4C8
		internal static void StoreObjectParentInformation(SPBackupInformation info, SPPersistedObject obj)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == obj)
			{
				throw new ArgumentNullException("obj");
			}
			info.SetParameter("Microsoft.SharePoint.Administration.ServiceObjectParent", obj.GetType().FullName);
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRObjectParentTypeStored", new object[] { obj.GetType().FullName }));
		}

		// Token: 0x06007C6E RID: 31854 RVA: 0x00391334 File Offset: 0x0038F534
		internal static SPService RetrieveApplicationParent(SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPService spservice = null;
			string parameter = info.GetParameter("Microsoft.SharePoint.Administration.ServiceObjectParent");
			if (!string.IsNullOrEmpty(parameter))
			{
				foreach (SPService spservice2 in SPFarm.LocalOrThrow.Services)
				{
					if (string.Equals(parameter, spservice2.GetType().FullName, StringComparison.OrdinalIgnoreCase))
					{
						spservice = spservice2;
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRObjectParentTypeFound", new object[] { spservice.GetType().FullName }));
						break;
					}
				}
			}
			return spservice;
		}

		// Token: 0x06007C6F RID: 31855 RVA: 0x003913E8 File Offset: 0x0038F5E8
		internal static SPServiceProxy RetrieveApplicationProxyParent(SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPServiceProxy spserviceProxy = null;
			string parameter = info.GetParameter("Microsoft.SharePoint.Administration.ServiceObjectParent");
			if (!string.IsNullOrEmpty(parameter))
			{
				foreach (SPServiceProxy spserviceProxy2 in SPFarm.LocalOrThrow.ServiceProxies)
				{
					if (string.Equals(parameter, spserviceProxy2.GetType().FullName, StringComparison.OrdinalIgnoreCase))
					{
						spserviceProxy = spserviceProxy2;
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRObjectParentTypeFound", new object[] { spserviceProxy.GetType().FullName }));
						break;
					}
				}
			}
			return spserviceProxy;
		}

		// Token: 0x06007C70 RID: 31856 RVA: 0x0039149C File Offset: 0x0038F69C
		internal static void StoreApplicationPoolInformation(SPBackupInformation info, SPIisWebServiceApplicationPool applicationPool)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == applicationPool)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SSVCBRNoApplicationPool", new object[0]));
				return;
			}
			info.SetParameter("ApplicationPoolId", applicationPool.Name);
			info.SetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolName", applicationPool.Name);
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRStoredApplicationPoolName", new object[] { applicationPool.Name }));
			SecurityIdentifier securityIdentifier = applicationPool.ProcessAccount.SecurityIdentifier;
			NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
			info.SetParameter("SPUserName", ntaccount.ToString());
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRProcessAccountUserNameStored", new object[] { ntaccount.ToString() }));
		}

		// Token: 0x06007C71 RID: 31857 RVA: 0x00391574 File Offset: 0x0038F774
		internal static SPIisWebServiceApplicationPool RetrieveOrCreateApplicationPool(SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			string parameter = info.GetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolName");
			if (parameter == null)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SSVCBRNoApplicationPoolToRestore", new object[0]));
				return null;
			}
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRRetrievedApplicationPoolName", new object[] { parameter }));
			SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(SPFarm.LocalOrThrow, parameter);
			SPProcessAccount spprocessAccount = null;
			SecurityIdentifier securityIdentifier = null;
			string text = null;
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPUserName");
			if (parameterObject != null)
			{
				if (parameterObject.HasInputValue)
				{
					text = parameterObject.InputValue;
				}
				else
				{
					text = parameterObject.Value;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRLookupProcessAccount", new object[] { text }));
				NTAccount ntaccount = new NTAccount(text);
				securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				spprocessAccount = SPProcessAccount.LookupManagedAccount(securityIdentifier);
			}
			if (null == spiisWebServiceApplicationPool)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRApplicationPoolDoesNotExist", new object[0]));
				if (spprocessAccount != null)
				{
					spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.LocalOrThrow, parameter, spprocessAccount);
					spiisWebServiceApplicationPool.Update();
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedApplicationPool", new object[] { parameter }));
				}
				else
				{
					if (!(null != securityIdentifier))
					{
						throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", new object[] { parameter }));
					}
					SecureString secureString = null;
					SPBackupRestoreParameter parameterObject2 = info.GetParameterObject("SPNewPassword");
					if (parameterObject2 != null)
					{
						if (parameterObject2.HasInputValue)
						{
							secureString = SPSecureString.FromString(parameterObject2.InputValue);
						}
						else
						{
							secureString = SPSecureString.FromString(parameterObject2.Value);
						}
					}
					if (secureString == null)
					{
						throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", new object[] { parameter }));
					}
					spprocessAccount = new SPProcessAccount(securityIdentifier, secureString);
					spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.LocalOrThrow, parameter, spprocessAccount);
					spiisWebServiceApplicationPool.Update();
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedApplicationPool", new object[] { parameter }));
				}
			}
			else if (spprocessAccount == null || !spprocessAccount.SecurityIdentifier.Equals(spiisWebServiceApplicationPool.ProcessAccount.SecurityIdentifier))
			{
				spiisWebServiceApplicationPool = null;
				SPBackupRestoreParameter parameterObject3 = info.Parent.Information.GetParameterObject(SPServiceBackupRestoreUtilities.GetReplacementApplicationPoolLookupKey(parameter));
				if (parameterObject3 != null)
				{
					string text2 = parameterObject3.Value;
					if (text2 != null)
					{
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAttemptRetrieveReplacementApplicationPool", new object[] { text2 }));
						spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(SPFarm.LocalOrThrow, text2);
					}
				}
				if (null == spiisWebServiceApplicationPool)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRReplacementApplicationPoolMustBeCreated", new object[0]));
					string text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
					{
						parameter,
						Guid.NewGuid().ToString("N")
					});
					if (null == securityIdentifier)
					{
						throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", new object[] { parameter }));
					}
					SecureString secureString2 = null;
					SPBackupRestoreParameter parameterObject4 = info.GetParameterObject("SPNewPassword");
					if (parameterObject4 != null)
					{
						if (parameterObject4.HasInputValue)
						{
							secureString2 = SPSecureString.FromString(parameterObject4.InputValue);
						}
						else
						{
							secureString2 = SPSecureString.FromString(parameterObject4.Value);
						}
					}
					if (secureString2 == null)
					{
						throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", new object[] { parameter }));
					}
					spprocessAccount = new SPProcessAccount(securityIdentifier, secureString2);
					spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.LocalOrThrow, text2, spprocessAccount);
					spiisWebServiceApplicationPool.Update();
					info.Parent.Information.SetParameter(SPServiceBackupRestoreUtilities.GetReplacementApplicationPoolLookupKey(parameter), text2);
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedApplicationPool", new object[] { text2 }));
				}
			}
			else
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRFoundUsableApplicationPool", new object[0]));
			}
			return spiisWebServiceApplicationPool;
		}

		// Token: 0x06007C72 RID: 31858 RVA: 0x0039195C File Offset: 0x0038FB5C
		private static string GetReplacementApplicationPoolLookupKey(string applicationPoolName)
		{
			if (applicationPoolName == null)
			{
				throw new ArgumentNullException();
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[] { "Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolReplacementName", applicationPoolName });
		}

		// Token: 0x06007C73 RID: 31859 RVA: 0x00391998 File Offset: 0x0038FB98
		internal static void StoreDefaultEndpointName(SPBackupInformation info, SPIisWebServiceApplication application)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			SPIisWebServiceEndpoint defaultEndpoint = application.DefaultEndpoint;
			if (null != defaultEndpoint)
			{
				info.SetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplication.DefaultEndpointNameKey", defaultEndpoint.Name);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRStoredDefaultEndpointName", new object[] { defaultEndpoint.Name }));
			}
		}

		// Token: 0x06007C74 RID: 31860 RVA: 0x00391A0A File Offset: 0x0038FC0A
		internal static string RetrieveDefaultEndpointName(SPBackupRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return info.GetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplication.DefaultEndpointNameKey");
		}

		// Token: 0x06007C75 RID: 31861 RVA: 0x00391A28 File Offset: 0x0038FC28
		internal static bool ShouldSuppressEventsForRestore()
		{
			bool flag = false;
			SPRestoreContext sprestoreContext = SPRestoreContext.Current;
			if (sprestoreContext != null)
			{
				flag = sprestoreContext.IsRunning;
			}
			return flag;
		}

		// Token: 0x06007C76 RID: 31862 RVA: 0x00391A48 File Offset: 0x0038FC48
		internal static void RenameApplication(SPRestoreInformation info, SPService service)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == service)
			{
				throw new ArgumentNullException("service");
			}
			Guid id = info.Self.IBackupRestore.Id;
			info.Rename();
			info.Self.IBackupRestore.Id = id;
			string name = info.Self.IBackupRestore.Name;
			foreach (SPServiceApplication spserviceApplication in service.Applications)
			{
				if (string.Equals(spserviceApplication.Name, name, StringComparison.Ordinal))
				{
					throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite", new object[0]));
				}
			}
			SPPersistedObject @object = service.Farm.GetObject(id);
			if (null != @object)
			{
				throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite", new object[0]));
			}
		}

		// Token: 0x06007C77 RID: 31863 RVA: 0x00391B40 File Offset: 0x0038FD40
		internal static void RenameApplicationProxy(SPRestoreInformation info, SPServiceProxy proxy)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == proxy)
			{
				throw new ArgumentNullException("proxy");
			}
			Guid id = info.Self.IBackupRestore.Id;
			info.Rename();
			info.Self.IBackupRestore.Id = id;
			string name = info.Self.IBackupRestore.Name;
			foreach (SPServiceApplicationProxy spserviceApplicationProxy in proxy.ApplicationProxies)
			{
				if (string.Equals(spserviceApplicationProxy.Name, name, StringComparison.Ordinal))
				{
					throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite", new object[0]));
				}
			}
			SPPersistedObject @object = proxy.Farm.GetObject(id);
			if (null != @object)
			{
				throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite", new object[0]));
			}
		}

		// Token: 0x06007C78 RID: 31864 RVA: 0x00391C38 File Offset: 0x0038FE38
		internal static void AddEndpointsToBackupTree(SPBackupRestoreObject parent, SPIisWebServiceApplication application)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			foreach (IServiceEndpoint serviceEndpoint in application.Endpoints)
			{
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = (SPIisWebServiceEndpoint)serviceEndpoint;
				IBackupRestore backupRestore = spiisWebServiceEndpoint;
				if (backupRestore != null)
				{
					backupRestore.AddBackupObjects(parent);
					parent.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAddedServiceEndpointToBackupTree", new object[] { spiisWebServiceEndpoint.ToString() }));
				}
			}
		}

		// Token: 0x06007C79 RID: 31865 RVA: 0x00391CD8 File Offset: 0x0038FED8
		internal static void AddDatabasesToBackupTree(SPBackupRestoreObject parent, SPServiceApplication application)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			Dictionary<FieldInfo, SPDatabase> databases = SPServiceBackupRestoreUtilities.GetDatabases(parent.Information, application);
			foreach (KeyValuePair<FieldInfo, SPDatabase> keyValuePair in databases)
			{
				Attribute customAttribute = Attribute.GetCustomAttribute(keyValuePair.Key, typeof(PersistedAttribute), true);
				PersistedAttribute persistedAttribute = customAttribute as PersistedAttribute;
				if (persistedAttribute != null && persistedAttribute.MergeType != PersistedAttributeMergeType.NonMerge)
				{
					IBackupRestore value = keyValuePair.Value;
					if (value != null)
					{
						value.AddBackupObjects(parent);
						parent.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAddedDatabaseToBackupTree", new object[] { keyValuePair.Value.ToString() }));
						SPBackupRestoreObject spbackupRestoreObject = parent.FindObject(value.Id);
						if (spbackupRestoreObject != null)
						{
							spbackupRestoreObject.IBackupRestore.CanSelectForBackup = false;
							spbackupRestoreObject.IBackupRestore.CanSelectForRestore = false;
							SPBackupRestoreInformation information = spbackupRestoreObject.Information;
							bool isReadOnly = information.IsReadOnly;
							try
							{
								information.IsReadOnly = false;
								information.SetParameter("Microsoft.SharePoint.Administration.PersistedFieldName", keyValuePair.Key.Name);
								information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRUpdatedMetadataForDatabase", new object[] { keyValuePair.Value.ToString() }));
							}
							finally
							{
								information.IsReadOnly = isReadOnly;
							}
						}
					}
				}
			}
		}

		// Token: 0x06007C7A RID: 31866 RVA: 0x00391E8C File Offset: 0x0039008C
		private static Dictionary<FieldInfo, SPDatabase> GetDatabases(SPBackupRestoreInformation info, SPServiceApplication application)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			Dictionary<FieldInfo, SPDatabase> dictionary = new Dictionary<FieldInfo, SPDatabase>();
			Type type = application.GetType();
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			List<FieldInfo> list = new List<FieldInfo>();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (typeof(SPDatabase) == fieldInfo.FieldType || fieldInfo.FieldType.IsSubclassOf(typeof(SPDatabase)))
				{
					list.Add(fieldInfo);
				}
			}
			foreach (FieldInfo fieldInfo2 in list)
			{
				SPDatabase spdatabase = fieldInfo2.GetValue(application) as SPDatabase;
				if (null != spdatabase)
				{
					dictionary.Add(fieldInfo2, spdatabase);
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDatabaseEligibleForBackupRestore", new object[] { spdatabase.ToString() }));
				}
			}
			return dictionary;
		}

		// Token: 0x06007C7B RID: 31867 RVA: 0x00391FB4 File Offset: 0x003901B4
		internal static void AttachDatabases(SPRestoreInformation info, SPServiceApplication application)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			foreach (object obj in info.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				SPDatabase spdatabase = spbackupRestoreObject.IBackupRestore as SPDatabase;
				if (null != spdatabase)
				{
					string parameter = spbackupRestoreObject.Information.GetParameter("Microsoft.SharePoint.Administration.PersistedFieldName");
					if (parameter != null)
					{
						Type type = application.GetType();
						FieldInfo field = type.GetField(parameter, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (null != field)
						{
							field.SetValue(application, spdatabase);
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAttachedDatabaseOnRestore", new object[]
							{
								spdatabase.ToString(),
								field.Name
							}));
						}
					}
					else
					{
						info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SSVCBRUnableToFindMatchingDatabaseAttachField", new object[] { spdatabase.ToString() }));
					}
				}
			}
		}

		// Token: 0x06007C7C RID: 31868 RVA: 0x003920E0 File Offset: 0x003902E0
		internal static Uri RetrieveServiceEndpointUri(SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			string text = null;
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("Microsoft.SharePoint.Administration.ServiceEndpointUriKey");
			if (parameterObject != null)
			{
				if (parameterObject.HasInputValue)
				{
					text = parameterObject.InputValue;
				}
				else
				{
					text = parameterObject.Value;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRRetrievedServiceEndpointUri", new object[] { text }));
				try
				{
					return new Uri(text);
				}
				catch (UriFormatException)
				{
					throw new SPException(SPResource.GetString("SSVCBRInvalidServiceEndpointUri", new object[0]));
				}
			}
			throw new SPException(SPResource.GetString("SSVCBRUnableToGetServiceEndpointUri", new object[0]));
		}

		// Token: 0x06007C7D RID: 31869 RVA: 0x00392194 File Offset: 0x00390394
		internal static void AttachServiceEndpoints(SPRestoreInformation info, SPIisWebServiceApplication application)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			Guid empty = Guid.Empty;
			string parameter = info.GetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceEndpoint.DefaultEndPointIdKey");
			if (SPUtility.IsGuid(parameter))
			{
				empty = new Guid(parameter);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultEndpointIdFound", new object[] { empty.ToString() }));
			}
			else
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultEndpointIdNotFound", new object[0]));
			}
			foreach (object obj in info.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = spbackupRestoreObject.IBackupRestore as SPIisWebServiceEndpoint;
				if (null != spiisWebServiceEndpoint)
				{
					SPRestoreInformation sprestoreInformation = spbackupRestoreObject.Information as SPRestoreInformation;
					if (sprestoreInformation != null)
					{
						sprestoreInformation.ChangePersistedObjectParentId(application.Id);
						spiisWebServiceEndpoint.Update(true);
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRReparentedEndpoint", new object[] { spiisWebServiceEndpoint.Id }));
						if (empty == spiisWebServiceEndpoint.Id)
						{
							application.DefaultEndpoint = spiisWebServiceEndpoint;
							application.Update();
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultEndpointSet", new object[0]));
						}
					}
				}
			}
		}

		// Token: 0x06007C7E RID: 31870 RVA: 0x00392318 File Offset: 0x00390518
		internal static void RestoreAdministrationAcl(SPBackupRestoreInformation info, SPIisWebServiceApplication application)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			SPCentralAdministrationSecurity administrationAccessControl = application.GetAdministrationAccessControl();
			SPCentralAdministrationAcl spcentralAdministrationAcl = (SPCentralAdministrationAcl)administrationAccessControl.ToAcl();
			spcentralAdministrationAcl.OnUpdate();
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRRestoredAdministrationAcl", new object[0]));
		}

		// Token: 0x06007C7F RID: 31871 RVA: 0x00392378 File Offset: 0x00390578
		internal static void RestorePermissionsAcl(SPBackupRestoreInformation info, SPIisWebServiceApplication application)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			SPIisWebServiceApplicationSecurity accessControl = application.GetAccessControl();
			string parameter = info.GetParameter("Microsoft.SharePoint.Administration.FarmIdentifierClaim");
			SPAclAccessRule<SPIisWebServiceApplicationRights> spaclAccessRule = null;
			foreach (SPAclAccessRule<SPIisWebServiceApplicationRights> spaclAccessRule2 in accessControl.GetAccessRules())
			{
				if (string.Equals(parameter, spaclAccessRule2.PrincipalName, StringComparison.OrdinalIgnoreCase))
				{
					spaclAccessRule = spaclAccessRule2;
					break;
				}
			}
			if (spaclAccessRule != null)
			{
				SPIisWebServiceApplicationRights allowedRights = spaclAccessRule.AllowedRights;
				accessControl.RemoveAccessRule(spaclAccessRule);
				SPClaim spclaim = SPSystemClaimProvider.CreateFarmClaim(application.Farm.Id);
				SPAclAccessRule<SPIisWebServiceApplicationRights> spaclAccessRule3 = new SPAclAccessRule<SPIisWebServiceApplicationRights>(spclaim, allowedRights);
				accessControl.AddAccessRule(spaclAccessRule3);
				application.SetAccessControl(accessControl);
			}
		}

		// Token: 0x06007C80 RID: 31872 RVA: 0x0039244C File Offset: 0x0039064C
		internal static void StoreFarmIdentifierClaim(SPBackupInformation info, SPFarm farm)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			SPClaim spclaim = SPSystemClaimProvider.CreateFarmClaim(farm.Id);
			string text = SPClaimEncodingManager.EncodeClaim(spclaim);
			info.SetParameter("Microsoft.SharePoint.Administration.FarmIdentifierClaim", text);
		}

		// Token: 0x06007C81 RID: 31873 RVA: 0x0039249C File Offset: 0x0039069C
		internal static Uri RefreshServiceEndpointUri(SPRestoreInformation info, SPIisWebServiceApplicationProxy applicationProxy)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			Uri uri = null;
			Uri serviceEndpointUri = applicationProxy.ServiceEndpointUri;
			if (null == serviceEndpointUri)
			{
				return serviceEndpointUri;
			}
			foreach (SPService spservice in applicationProxy.Farm.Services)
			{
				foreach (SPServiceApplication spserviceApplication in spservice.Applications)
				{
					SPIisWebServiceApplication spiisWebServiceApplication = spserviceApplication as SPIisWebServiceApplication;
					if (null != spiisWebServiceApplication && serviceEndpointUri.Equals(spiisWebServiceApplication.Uri))
					{
						uri = spiisWebServiceApplication.Uri;
						break;
					}
				}
				if (null != uri)
				{
					break;
				}
			}
			if (null == uri)
			{
				uri = serviceEndpointUri;
			}
			return uri;
		}

		// Token: 0x06007C82 RID: 31874 RVA: 0x0039259C File Offset: 0x0039079C
		internal static void BackupRoundRobinLoadBalancers(SPBackupInformation info, SPIisWebServiceApplicationProxy applicationProxy)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			Type type = applicationProxy.GetType();
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (typeof(SPRoundRobinServiceLoadBalancer) == fieldInfo.FieldType || typeof(SPServiceLoadBalancer) == fieldInfo.FieldType)
				{
					Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), true);
					PersistedAttribute persistedAttribute = customAttribute as PersistedAttribute;
					if (persistedAttribute != null && persistedAttribute.MergeType != PersistedAttributeMergeType.NonMerge)
					{
						SPRoundRobinServiceLoadBalancer sproundRobinServiceLoadBalancer = fieldInfo.GetValue(applicationProxy) as SPRoundRobinServiceLoadBalancer;
						if (sproundRobinServiceLoadBalancer != null)
						{
							info.SetParameter(SPServiceBackupRestoreUtilities.GetLoadBalancerPropertyKey(fieldInfo.Name), true);
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAddingRoundRobinLoadBalancerToBackup", new object[] { fieldInfo.Name }));
						}
					}
				}
			}
		}

		// Token: 0x06007C83 RID: 31875 RVA: 0x003926A4 File Offset: 0x003908A4
		internal static void CreateRoundRobinLoadBalancers(SPRestoreInformation info, SPIisWebServiceApplicationProxy applicationProxy)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			Type type = applicationProxy.GetType();
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (typeof(SPRoundRobinServiceLoadBalancer) == fieldInfo.FieldType || typeof(SPServiceLoadBalancer) == fieldInfo.FieldType)
				{
					Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), true);
					PersistedAttribute persistedAttribute = customAttribute as PersistedAttribute;
					if (persistedAttribute != null && persistedAttribute.MergeType != PersistedAttributeMergeType.NonMerge && info.GetParameterAsBool(SPServiceBackupRestoreUtilities.GetLoadBalancerPropertyKey(fieldInfo.Name), false))
					{
						fieldInfo.SetValue(applicationProxy, new SPRoundRobinServiceLoadBalancer(applicationProxy.ServiceEndpointUri));
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedRoundRobinLoadBalancerOnRestore", new object[] { fieldInfo.Name }));
					}
				}
			}
		}

		// Token: 0x06007C84 RID: 31876 RVA: 0x003927A8 File Offset: 0x003909A8
		private static string GetLoadBalancerPropertyKey(string fieldName)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[] { "Microsoft.SharePoint.Administration.SPServiceLoadBalancer", fieldName });
		}

		// Token: 0x04004611 RID: 17937
		internal const string ApplicationPoolNameKey = "Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolName";

		// Token: 0x04004612 RID: 17938
		internal const string DefaultEndpointIdKey = "Microsoft.SharePoint.Administration.SPIisWebServiceEndpoint.DefaultEndPointIdKey";

		// Token: 0x04004613 RID: 17939
		internal const string DefaultEndpointNameKey = "Microsoft.SharePoint.Administration.SPIisWebServiceApplication.DefaultEndpointNameKey";

		// Token: 0x04004614 RID: 17940
		internal const string FarmIdentifierClaimKey = "Microsoft.SharePoint.Administration.FarmIdentifierClaim";

		// Token: 0x04004615 RID: 17941
		internal const string LoadBalancerFieldKey = "Microsoft.SharePoint.Administration.SPServiceLoadBalancer";

		// Token: 0x04004616 RID: 17942
		internal const string ObjectParentKey = "Microsoft.SharePoint.Administration.ServiceObjectParent";

		// Token: 0x04004617 RID: 17943
		internal const string PersistedFieldNameKey = "Microsoft.SharePoint.Administration.PersistedFieldName";

		// Token: 0x04004618 RID: 17944
		internal const string ReplacementApplicationPoolNameKey = "Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolReplacementName";

		// Token: 0x04004619 RID: 17945
		internal const string ServiceEndpointUriKey = "Microsoft.SharePoint.Administration.ServiceEndpointUriKey";

		// Token: 0x0400461A RID: 17946
		private const BindingFlags BindFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
	}
}
