using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIdentityClaimMapperManager : SPPersistedObject
{
	[Persisted]
	private Type m_MapperType;

	private SPIdentityClaimMapper m_MapperInstance;

	internal static string ObjectName = SPConstants.DefaultLocalObjectName;

	public SPIdentityClaimMapper Mapper
	{
		get
		{
			if (m_MapperInstance == null)
			{
				InitializeMapper();
			}
			return m_MapperInstance;
		}
		set
		{
			m_MapperType = value?.GetType();
			InitializeMapper();
		}
	}

	public static SPIdentityClaimMapperManager Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
			}
			SPSecurityTokenService local2 = SPSecurityTokenService.Local;
			if (null == local2)
			{
				throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject"));
			}
			SPIdentityClaimMapperManager sPIdentityClaimMapperManager = local.GetObject(ObjectName, local2.Id, typeof(SPIdentityClaimMapperManager)) as SPIdentityClaimMapperManager;
			if (null == sPIdentityClaimMapperManager)
			{
				throw new InvalidOperationException(SPResource.GetString("NoIdentityClaimMapperManagerObject"));
			}
			return sPIdentityClaimMapperManager;
		}
	}

	public SPIdentityClaimMapperManager()
	{
	}

	internal SPIdentityClaimMapperManager(SPPersistedObject parent)
		: base(ObjectName, parent)
	{
	}

	private void InitializeMapper()
	{
		if (null != m_MapperType)
		{
			try
			{
				ConstructorInfo constructor = m_MapperType.GetConstructor(new Type[0]);
				m_MapperInstance = (SPIdentityClaimMapper)constructor.Invoke(new object[0]);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1156303u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Failed to create a Mapper Instance from the registered MapperType: {0}. Exception: {1}", m_MapperType.Name, ex);
				throw;
			}
		}
		m_MapperInstance = null;
	}
}
