using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.Caching;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal sealed class SecurityAuthorization : ISecurityAuthorization
{
	private const string CacheName = "Security Authorization";

	private IAuthenticator _authenticator;

	private ISecurityAuthorizationDataProvider _dataProvider;

	private Guid _userId;

	private static ISet<string> s_elevatedClaims = new HashSet<string> { "Running elevated" };

	internal static ISet<string> ElevatedClaims => s_elevatedClaims;

	private string UserAccount => _authenticator.UserAccount;

	private Guid UserId
	{
		get
		{
			if (_userId == Guid.Empty)
			{
				_userId = Authenticate().UserUid;
			}
			return _userId;
		}
	}

	public Microsoft.Office.Project.Server.Library.Security.PermissionMode PermissionMode => GetPermissionMode();

	public bool IsRunningWithElevatedProjectServerPermissions { get; private set; }

	private string DataProviderType
	{
		get
		{
			if (!(_dataProvider is IPlatformContext))
			{
				return "PJContext";
			}
			return "PlatformContext";
		}
	}

	internal SecurityAuthorization(ISecurityAuthorizationDataProvider dataProvider, IAuthenticator authenticator)
	{
		_dataProvider = dataProvider;
		_authenticator = authenticator;
	}

	public IPSAuthentication Authenticate()
	{
		if (_authenticator.IsCheapToAuthenticate)
		{
			return _authenticator.AuthenticateUser();
		}
		string authenticationCacheKey = GetAuthenticationCacheKey();
		PSAuthentication pSAuthentication = GetCacheEntry(authenticationCacheKey) as PSAuthentication;
		if (pSAuthentication == null)
		{
			pSAuthentication = _authenticator.AuthenticateUser();
			ULS.ShipAssertTag(2171034u, ULSCat.msoulscat_PS_ProjectSecurity, pSAuthentication != null);
			SetCacheEntry(authenticationCacheKey, pSAuthentication);
			if (pSAuthentication.GlobalPermissions != null)
			{
				_userId = pSAuthentication.UserUid;
				CacheGlobalPermissions(pSAuthentication.GlobalPermissions);
			}
		}
		return pSAuthentication;
	}

	public bool AccessCheckGlobal(Guid globalPermissionUid)
	{
		bool flag = IsRunningWithElevatedProjectServerPermissions || GetAllGlobalPermissions()[globalPermissionUid];
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(655512u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have global permission '{1}'.", PIIUtility.FormatForPIIScrub(UserAccount), PermissionMetadata.GetPermissionName(globalPermissionUid));
		}
		return flag;
	}

	public bool AccessCheckProject(Guid categoryPermissionUid, Guid projUid)
	{
		bool flag = IsRunningWithElevatedProjectServerPermissions || GetAllCategoryPermissions(projUid, PSSecurityObjectType.Project)[categoryPermissionUid];
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(655513u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have category permission '{1}' on project {2}.", PIIUtility.FormatForPIIScrub(UserAccount), PermissionMetadata.GetPermissionName(categoryPermissionUid), projUid);
		}
		return flag;
	}

	public bool AccessCheckResource(Guid categoryPermissionUid, Guid resUid)
	{
		bool flag = IsRunningWithElevatedProjectServerPermissions || GetAllCategoryPermissions(resUid, PSSecurityObjectType.Resource)[categoryPermissionUid];
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(655514u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have category permission '{1}' on resource {2}.", PIIUtility.FormatForPIIScrub(UserAccount), PermissionMetadata.GetPermissionName(categoryPermissionUid), resUid);
		}
		return flag;
	}

	public bool AccessCheckGlobalAnyOf(IEnumerable<Guid> globalPermissionUids)
	{
		if (IsRunningWithElevatedProjectServerPermissions)
		{
			return true;
		}
		PermissionBitmask permissionBitmask = GetAllGlobalPermissions();
		bool flag = globalPermissionUids.Any((Guid p) => permissionBitmask[p]);
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(655515u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have one of the global permissions '{1}'.", PIIUtility.FormatForPIIScrub(UserAccount), PermissionMetadata.GetPermissionNames(globalPermissionUids));
		}
		return flag;
	}

	public bool AccessCheckProjectAnyOf(IEnumerable<Guid> categoryPermissionUids, Guid projUid)
	{
		if (IsRunningWithElevatedProjectServerPermissions)
		{
			return true;
		}
		PermissionBitmask permissionBitmask = GetAllCategoryPermissions(projUid, PSSecurityObjectType.Project);
		bool flag = categoryPermissionUids.Any((Guid p) => permissionBitmask[p]);
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(655516u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have one of the category permissions '{1}' on project {2}.", PIIUtility.FormatForPIIScrub(UserAccount), PermissionMetadata.GetPermissionNames(categoryPermissionUids), projUid);
		}
		return flag;
	}

	public bool AccessCheckResourceAnyOf(IEnumerable<Guid> categoryPermissionUids, Guid resUid)
	{
		if (IsRunningWithElevatedProjectServerPermissions)
		{
			return true;
		}
		PermissionBitmask permissionBitmask = GetAllCategoryPermissions(resUid, PSSecurityObjectType.Resource);
		bool flag = categoryPermissionUids.Any((Guid p) => permissionBitmask[p]);
		if (!flag)
		{
			ULS.SendTraceWithCallStackTag(655517u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Permission denied: User {0} does not have one of the category permissions '{1}' on resource {2}.", PIIUtility.FormatForPIIScrub(UserAccount), PermissionMetadata.GetPermissionNames(categoryPermissionUids), resUid);
		}
		return flag;
	}

	public PermissionBitmask GetGlobalPermissions()
	{
		return GetAllGlobalPermissions();
	}

	public PermissionBitmask GetProjectPermissions(Guid projUid)
	{
		return GetAllCategoryPermissions(projUid, PSSecurityObjectType.Project);
	}

	public PermissionBitmask GetResourcePermissions(Guid resUid)
	{
		return GetAllCategoryPermissions(resUid, PSSecurityObjectType.Resource);
	}

	public IDictionary<Guid, PermissionBitmask> GetProjectPermissions(ISet<Guid> projUids)
	{
		return GetAllCategoryPermissions(projUids, PSSecurityObjectType.Project);
	}

	public IDictionary<Guid, PermissionBitmask> GetResourcePermissions(ISet<Guid> resUids)
	{
		return GetAllCategoryPermissions(resUids, PSSecurityObjectType.Resource);
	}

	public void RunWithElevatedProjectServerPermissions(Action action)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (!(_dataProvider is SecurityAuthorizationFactory.PlatformContextSecurityAuthorizationDataProvider))
		{
			throw new InvalidOperationException("Elevation is only supported with PlatformContext, and not with PJContext");
		}
		if (IsRunningWithElevatedProjectServerPermissions)
		{
			action();
			return;
		}
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("Running with elevated Project Server permissions for " + UserId);
			try
			{
				IsRunningWithElevatedProjectServerPermissions = true;
				action();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			IsRunningWithElevatedProjectServerPermissions = false;
		}
	}

	public T RunWithElevatedProjectServerPermissions<T>(Func<T> func)
	{
		if (func == null)
		{
			throw new ArgumentNullException("func");
		}
		T ret = default(T);
		RunWithElevatedProjectServerPermissions(delegate
		{
			ret = func();
		});
		return ret;
	}

	private Microsoft.Office.Project.Server.Library.Security.PermissionMode GetPermissionMode()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetPermissionMode");
		try
		{
			string permissionModeKey = GetPermissionModeKey();
			Microsoft.Office.Project.Server.Library.Security.PermissionMode? permissionMode = GetCacheEntry(permissionModeKey) as Microsoft.Office.Project.Server.Library.Security.PermissionMode?;
			if (!permissionMode.HasValue)
			{
				permissionMode = _dataProvider.ReadPermissionMode();
				SetCacheEntry(permissionModeKey, permissionMode);
			}
			return permissionMode.Value;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private PermissionBitmask GetAllGlobalPermissions()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetAllGlobalPermissions");
		try
		{
			string globalPermissionsCacheKey = GetGlobalPermissionsCacheKey();
			PermissionBitmask permissionBitmask = GetCacheEntry(globalPermissionsCacheKey) as PermissionBitmask;
			if (permissionBitmask == null)
			{
				IEnumerable<Guid> permissionGuidEnum = from dr in _dataProvider.ReadEffectiveGlobalPermissions().Tables["Permissions"].Rows.OfType<DataRow>()
					select dr.Field<Guid>("GRANTED_PERMISSIONS");
				permissionBitmask = CacheGlobalPermissions(permissionGuidEnum);
			}
			return permissionBitmask;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private PermissionBitmask CacheGlobalPermissions(IEnumerable<Guid> permissionGuidEnum)
	{
		string globalPermissionsCacheKey = GetGlobalPermissionsCacheKey();
		permissionGuidEnum = TrimPermissionsByPermissionType(permissionGuidEnum, PermissionMetadata.PermissionType.Global);
		PermissionBitmask permissionBitmask = new PermissionBitmask(PermissionMetadata.PermissionType.Global, permissionGuidEnum);
		SetCacheEntry(globalPermissionsCacheKey, permissionBitmask);
		return permissionBitmask;
	}

	private PermissionBitmask GetAllCategoryPermissions(Guid objUid, Guid objTypeUid)
	{
		IDictionary<Guid, PermissionBitmask> allCategoryPermissions = GetAllCategoryPermissions(new HashSet<Guid> { objUid }, objTypeUid);
		return allCategoryPermissions[objUid];
	}

	private IDictionary<Guid, PermissionBitmask> GetAllCategoryPermissions(ISet<Guid> objUids, Guid objTypeUid)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetAllCategryPermissions");
		try
		{
			Dictionary<Guid, string> cacheKeys = objUids.ToDictionary((Guid id) => id, (Guid id) => GetCategoryPermissionsCacheKey(id, objTypeUid));
			Dictionary<Guid, PermissionBitmask> dictionary = objUids.ToDictionary((Guid id) => id, (Guid id) => GetCacheEntry(cacheKeys[id]) as PermissionBitmask);
			HashSet<Guid> hashSet = (from kvp in dictionary
				where kvp.Value == null
				select kvp.Key).ToSet();
			if (hashSet.Any())
			{
				PermissionMetadata.PermissionType permType = ((objTypeUid == PSSecurityObjectType.Project) ? PermissionMetadata.PermissionType.ProjectCategory : PermissionMetadata.PermissionType.ResourceCategory);
				Dictionary<Guid, PermissionBitmask> dictionary2 = (from dr in _dataProvider.ReadEffectiveCategoryPermissions(hashSet, objTypeUid).Tables[0].Rows.OfType<DataRow>()
					group dr.Field<Guid>("WSEC_FEA_ACT_UID") by dr.Field<Guid>("OBJ_UID")).ToDictionary((IGrouping<Guid, Guid> g) => g.Key, (IGrouping<Guid, Guid> g) => new PermissionBitmask(permType, TrimPermissionsByPermissionType(g, permType)));
				foreach (Guid item in hashSet)
				{
					if (!dictionary2.TryGetValue(item, out var value))
					{
						value = new PermissionBitmask(permType, Enumerable.Empty<Guid>());
					}
					else
					{
						SetCacheEntry(cacheKeys[item], value);
					}
					dictionary[item] = value;
				}
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private IEnumerable<Guid> TrimPermissionsByPermissionType(IEnumerable<Guid> permissionGuidEnum, PermissionMetadata.PermissionType permType)
	{
		return permissionGuidEnum.Intersect(permType switch
		{
			PermissionMetadata.PermissionType.Global => SecurityMetadata.GlobalSecurityActionGuids, 
			PermissionMetadata.PermissionType.ProjectCategory => SecurityMetadata.ProjectCategorySecurityActionGuids, 
			PermissionMetadata.PermissionType.ResourceCategory => SecurityMetadata.ResourceCategorySecurityActionGuids, 
			_ => new HashSet<Guid>(), 
		}).ToArray();
	}

	private string GetPermissionModeKey()
	{
		return string.Format(CultureInfo.InvariantCulture, "PJAUTH:permissionmode:{0}:{1}", new object[2] { _dataProvider.CorrelationUid, _dataProvider.SiteId });
	}

	private string GetAuthenticationCacheKey()
	{
		ULS.ShipAssertTag(2171035u, ULSCat.msoulscat_PS_ProjectSecurity, !string.IsNullOrWhiteSpace(UserAccount));
		return string.Format(CultureInfo.InvariantCulture, "PJAUTHN:{0}:{1}:{2}", new object[3] { _dataProvider.CorrelationUid, _dataProvider.SiteId, UserAccount });
	}

	private string GetGlobalPermissionsCacheKey()
	{
		ULS.ShipAssertTag(2171036u, ULSCat.msoulscat_PS_ProjectSecurity, UserId != Guid.Empty);
		return string.Format(CultureInfo.InvariantCulture, "PJAUTHZ:g:{0}:{1}:{2}", new object[3] { _dataProvider.CorrelationUid, _dataProvider.SiteId, UserId });
	}

	private string GetCategoryPermissionsCacheKey(Guid objUid, Guid objTypeUid)
	{
		ULS.ShipAssertTag(2171037u, ULSCat.msoulscat_PS_ProjectSecurity, UserId != Guid.Empty);
		string text = ((objTypeUid == PSSecurityObjectType.Project) ? "p" : "r");
		return string.Format(CultureInfo.InvariantCulture, "PJAUTHZ:{0}:{1}:{2}:{3}:{4}", text, _dataProvider.CorrelationUid, _dataProvider.SiteId, UserId, objUid);
	}

	private object GetCacheEntry(string cacheKey)
	{
		object obj = PSMemoryCache.Default.Get(cacheKey);
		ULS.SendTraceTag(655519u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.VerboseEx, "Security cache {0}. location={1}, key={2}", (obj != null) ? "HIT" : "MISS", DataProviderType, cacheKey);
		return obj;
	}

	private void SetCacheEntry(string cacheKey, object value)
	{
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddSeconds(30.0);
		CacheItemPolicy policy = cacheItemPolicy;
		PSMemoryCache.Default.Set(cacheKey, value, policy);
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose) && PSMemoryCache.Default.Get(cacheKey) == null)
		{
			ULS.SendTraceTag(655520u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Security cache SET FAILURE. location={0}, key={1}", DataProviderType, cacheKey);
		}
	}
}
