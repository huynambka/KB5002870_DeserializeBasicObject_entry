using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.WorkflowServices;

namespace Microsoft.ProjectServer;

internal class AppPermissionCollection : PJClientCallable, IEnumerable<AppPermission>, IEnumerable
{
	private Lazy<string> _workFlowAppId;

	private bool _usingTestDataSet;

	private SPAppRequestContext _appRequestContext;

	internal static AppPermissionCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new AppPermissionCollection()).Value;

	private Lazy<Dictionary<Guid, AppPermission>> _permissions { get; set; }

	internal Dictionary<Guid, AppPermission> TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _permissions.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_permissions = new Lazy<Dictionary<Guid, AppPermission>>(() => value);
			ULS.SendTraceTag(2482948u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "AppPermissionCollection is using Dummy Test Data");
		}
	}

	internal string WorkFlowAppId => _workFlowAppId.Value;

	private AppPermissionCollection()
	{
		string appPrincipalName = null;
		if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.AppIdentifier != null)
		{
			appPrincipalName = SPAppRequestContext.Current.AppIdentifier;
			_appRequestContext = SPAppRequestContext.Current;
		}
		_permissions = new Lazy<Dictionary<Guid, AppPermission>>(() => GetAppPermissions(appPrincipalName));
		_workFlowAppId = new Lazy<string>(() => GetWorkflowAppId(base.Context.Web));
	}

	private AppPermission CreateAppPermission(Guid Id, string appPrincipalName, AppPermissions.Right perm, Guid projectUid, string scope)
	{
		AppPermission appPermission = new AppPermission();
		appPermission.ClientId = Id;
		appPermission.AppPrincipalName = appPrincipalName;
		appPermission.Perm = perm;
		appPermission.ProjectUID = projectUid;
		appPermission.Scope = scope;
		return appPermission;
	}

	private string GetWorkflowAppId(SPWeb appWeb)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ULS.SendTraceTag(2488483u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Getting the Workflow AppId.");
		string workFlowAppId = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			SPSite val = new SPSite(appWeb.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(appWeb.ID);
				try
				{
					WorkflowServicesManager val3 = new WorkflowServicesManager(val2, (ICredentials)null);
					if (val3 != null && val3.IsConnected)
					{
						workFlowAppId = val3.AppId;
						if (string.IsNullOrEmpty(workFlowAppId))
						{
							string text = val2.AllProperties["Microsoft.SharePoint.WorkflowServices.SPWebApplicationIdentifier"] as string;
							if (!string.IsNullOrEmpty(text))
							{
								SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(val2);
								SPAppPrincipal val4 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromNameIdentifier(text));
								workFlowAppId = val4.EncodedNameIdentifier;
							}
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		ULS.SendTraceTag(2488512u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, string.IsNullOrWhiteSpace(workFlowAppId) ? "Workflow AppId returned is null." : "workflow AppId returned successfully.");
		return workFlowAppId;
	}

	public AppPermission GetByAppIdScope(string appId, AppPermissions.Scope scopeType)
	{
		if (string.IsNullOrEmpty(appId))
		{
			return null;
		}
		return _permissions.Value.Values.FirstOrDefault((AppPermission appPerm) => string.Equals(appPerm.AppPrincipalName, appId, StringComparison.OrdinalIgnoreCase) && string.Equals(scopeType.ToString(), appPerm.Scope, StringComparison.OrdinalIgnoreCase));
	}

	public AppPermission[] GetByAppId(string appId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			return null;
		}
		return _permissions.Value.Values.Where((AppPermission appPerm) => string.Equals(appPerm.AppPrincipalName, appId, StringComparison.OrdinalIgnoreCase)).ToArray();
	}

	public IEnumerator<AppPermission> GetEnumerator()
	{
		return _permissions.Value.Values.OrderBy((AppPermission p) => p.AppPrincipalName, StringComparer.OrdinalIgnoreCase).ThenBy((AppPermission p) => p.Scope, StringComparer.OrdinalIgnoreCase).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Update(SPAppPermissionRequestContext context)
	{
		if (_permissions.IsValueCreated)
		{
			AddAppPermissions(context);
		}
	}

	private Dictionary<Guid, AppPermission> GetAppPermissions(string appPrincipalName)
	{
		Dictionary<Guid, AppPermission> result = new Dictionary<Guid, AppPermission>();
		if (_appRequestContext == null || string.IsNullOrWhiteSpace(appPrincipalName))
		{
			ULS.SendTraceTag(2482950u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "No apppermissions returned as the apprincipal name is null or empty.");
			return result;
		}
		SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = _appRequestContext.GetTenantPermissionInfo(SPServiceContext.Current, new Guid("99dce5f7-7743-4b6d-89d4-5bfbbbc2ef63"));
		if (tenantPermissionInfo == null)
		{
			ULS.SendTraceTag(2482951u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "No apppermissions returned as the app request context did not have any permissions.");
			return result;
		}
		byte[] permBinary = tenantPermissionInfo.GetPermBinary();
		AppPermission[] array = AppPermission.DeserializeProjectPerms(permBinary);
		if (array == null)
		{
			return result;
		}
		if (!_permissions.IsValueCreated)
		{
			_permissions = new Lazy<Dictionary<Guid, AppPermission>>(() => GetAppPermissions(null));
		}
		array.Apply(delegate(AppPermission appPerm)
		{
			Add(appPerm);
		});
		return _permissions.Value;
	}

	private void AddAppPermissions(SPAppPermissionRequestContext context)
	{
		_permissions.Value.Select((KeyValuePair<Guid, AppPermission> row) => row.Value.AppPrincipalName).Distinct().Apply(delegate(string appName)
		{
			UpdateAppPermissions(appName, context);
		});
	}

	private void UpdateAppPermissions(string appName, SPAppPermissionRequestContext context)
	{
		AppPermission[] byAppId = GetByAppId(appName);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, byAppId);
		context.SetTenantScopedPermissions(memoryStream.ToArray());
	}

	public AppPermission Add(Guid Id, string appPrincipalName, AppPermissions.Right rights, Guid projectId, AppPermissions.Scope scope)
	{
		if (_permissions.Value.ContainsKey(Id))
		{
			throw new PJClientCallableException(PSErrorID.AppPermissionInvalidAppPermissionId);
		}
		if (Id == default(Guid))
		{
			Id = PSUtility.NewSequentialUid();
		}
		_permissions.Value.Add(Id, CreateAppPermission(Id, appPrincipalName, rights, projectId, scope.ToString()));
		return _permissions.Value[Id];
	}

	private AppPermission Add(AppPermission appPerm)
	{
		return _permissions.Value[appPerm.ClientId] = appPerm;
	}

	public bool Remove(AppPermission appPermission)
	{
		if (_permissions.Value.ContainsKey(appPermission.ClientId))
		{
			ULS.SendTraceTag(2482953u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Removing apppermissions from collection for key {0}.", appPermission.ClientId);
			return _permissions.Value.Remove(appPermission.ClientId);
		}
		ULS.SendTraceTag(2482954u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Cannot remove appermission from collection as it does not exist for key {0}.", appPermission.ClientId);
		return true;
	}
}
