using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("AD5AAE5C-B187-4EBE-82A6-E54AC1047044")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
[Obsolete("O12 deprecated object. Do not use outside the upgrade scenarios.", false)]
internal sealed class ServerFarm : SPPersistedObject
{
	internal const string ExcelServerSharedWebServiceId = "8FA5DB53-5AFB-4447-B2F7-81F7C90013C5";

	internal const string ProjectApplicationServiceId = "BB9F51C6-9DF9-475b-B2EE-1E8CB35B6758";

	private const string s_SharedResourceProviderPropertyId = "Microsoft.Office.Server.SharedResourceProvider";

	private const string s_IsParentSharedResourceProviderPropertyId = "Microsoft.Office.Server.IsParentSharedResourceProvider";

	private static readonly Guid ExcelServerSharedWebServiceGuid = new Guid("8FA5DB53-5AFB-4447-B2F7-81F7C90013C5");

	private static readonly Guid ProjectApplicationServiceGuid = new Guid("BB9F51C6-9DF9-475b-B2EE-1E8CB35B6758");

	[Persisted]
	private SharedResourceProvider m_DefaultSharedResourceProvider;

	[Persisted]
	private bool m_IsParentFarm;

	[Persisted]
	private string m_ParentFarmConnectionString;

	[Persisted]
	private SharedResourceProvider m_ParentSharedResourceProvider;

	[Persisted]
	private SharedResourceProvider m_ChildSharedResourceProvider;

	[Persisted]
	private WebServerBinding m_SharedWebServiceBinding;

	[Persisted]
	private WebServerBinding m_SharedWebServiceSecureBinding;

	[Persisted]
	private string m_AuthenticationProvider;

	private static SPFarm s_ParentSPFarm;

	private static object s_InitLock = new object();

	public static ServerFarm Local => Open(SPFarm.Local);

	private SPFarm ParentSPFarm
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)s_ParentSPFarm)
			{
				lock (s_InitLock)
				{
					if ((SPPersistedObject)null == (SPPersistedObject)(object)s_ParentSPFarm)
					{
						s_ParentSPFarm = OpenParentSPFarm();
					}
				}
			}
			return s_ParentSPFarm;
		}
	}

	internal ServerFarm ParentServerFarm => Open(ParentSPFarm);

	public SharedResourceProviderCollection SharedResourceProviders => new SharedResourceProviderCollection(((SPPersistedObject)this).Farm);

	public SharedResourceProvider DefaultSharedResourceProvider => m_DefaultSharedResourceProvider;

	public SharedResourceProvider ParentSharedResourceProvider
	{
		get
		{
			SharedResourceProvider result = null;
			if (IsChildFarm)
			{
				ServerFarm parentServerFarm = ParentServerFarm;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)parentServerFarm)
				{
					result = parentServerFarm.m_ParentSharedResourceProvider;
				}
			}
			else
			{
				result = m_ParentSharedResourceProvider;
			}
			return result;
		}
		set
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
			{
				throw new ArgumentNullException("value");
			}
			if (!m_IsParentFarm)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("ServerFarmNotParent"));
			}
			ULS.SendTraceTag(913337187u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Setting parent shared services provider to '{0}'.", ((SPPersistedObject)null == (SPPersistedObject)(object)value) ? "(null)" : ((SPPersistedObject)value).Name);
			m_ParentSharedResourceProvider = value;
		}
	}

	public SharedResourceProvider ChildSharedResourceProvider
	{
		get
		{
			return m_ChildSharedResourceProvider;
		}
		set
		{
			if (!IsChildFarm && (SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("ServerFarmNotChild"));
			}
			m_ChildSharedResourceProvider = value;
		}
	}

	public string ParentFarmConnectionString
	{
		get
		{
			return m_ParentFarmConnectionString;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			if (!IsChildFarm)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("ServerFarmNotChild"));
			}
			ULS.SendTraceTag(913337188u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Setting parent farm connection string to '{0}'.", SqlSession.GetConnectionStringForLogging(value));
			m_ParentFarmConnectionString = value;
		}
	}

	public bool IsParentFarm => m_IsParentFarm;

	public bool IsChildFarm => !string.IsNullOrEmpty(m_ParentFarmConnectionString);

	public ServerFarm()
	{
	}

	private ServerFarm(SPFarm farm)
		: base(string.Empty, (SPPersistedObject)(object)farm)
	{
	}

	public static ServerFarm Open(SPFarm farm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			return null;
		}
		ServerFarm serverFarm = (ServerFarm)(object)farm.GetObject(string.Empty, ((SPPersistedObject)farm).Id, typeof(ServerFarm));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serverFarm)
		{
			serverFarm = new ServerFarm(farm);
		}
		return serverFarm;
	}

	private SPFarm OpenParentSPFarm()
	{
		SPFarm result = null;
		if (!m_IsParentFarm && !string.IsNullOrEmpty(m_ParentFarmConnectionString))
		{
			try
			{
				result = SPFarm.Open(m_ParentFarmConnectionString);
			}
			catch (Exception ex)
			{
				ULSEvent.eventOSrvParentFarmConnectionFailure_sss.Send(SqlSession.GetConnectionStringForLogging(m_ParentFarmConnectionString), ex.Message, ex.ToString());
				throw;
			}
		}
		return result;
	}

	private bool IsRemoteParentSharedResourceProvider(SharedResourceProvider srp)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)srp)
		{
			return false;
		}
		bool result = false;
		if (IsChildFarm && ((SPPersistedObject)((SPPersistedObject)srp).Farm).Id != ((SPPersistedObject)((SPPersistedObject)this).Farm).Id)
		{
			SharedResourceProvider parentSharedResourceProvider = ParentSharedResourceProvider;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)parentSharedResourceProvider && ((SPPersistedObject)srp).Id == ((SPPersistedObject)parentSharedResourceProvider).Id)
			{
				result = true;
			}
		}
		return result;
	}

	internal SharedResourceProvider GetSharedResourceProvider(SPWebApplication webApplication)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)webApplication)
		{
			return null;
		}
		return ((SPPersistedObject)webApplication).Properties["Microsoft.Office.Server.SharedResourceProvider"] as SharedResourceProvider;
	}

	internal bool IsChildWebApplication(SPWebApplication webApplication)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)webApplication || !IsChildFarm)
		{
			return false;
		}
		bool result = false;
		object obj = ((SPPersistedObject)webApplication).Properties["Microsoft.Office.Server.IsParentSharedResourceProvider"];
		if (obj != null && obj is bool && (bool)obj)
		{
			result = true;
		}
		return result;
	}
}
