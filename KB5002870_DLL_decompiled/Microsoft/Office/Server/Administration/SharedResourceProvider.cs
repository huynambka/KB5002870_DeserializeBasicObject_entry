using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Administration;

[Guid("9D95E78B-FA6F-4349-AD9A-43BD3EF44E99")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
[Obsolete("Deprecated object. Do not use except for upgrade scenarios.", false)]
[Upgradable]
internal sealed class SharedResourceProvider : SPPersistedObject
{
	[Persisted]
	private string m_ApplicationName;

	[Persisted]
	private SharedDatabase m_SharedServiceDatabase;

	[Persisted]
	private Guid m_AdministrationSiteId;

	[Persisted]
	private bool m_UseHttpsForWebServices;

	[Persisted]
	private string m_SecurityXml;

	[Persisted]
	private Guid m_AdministrationWebApplicationId;

	[Persisted]
	private Guid m_SharedServiceDatabaseId;

	[Persisted]
	private bool m_NeedsRestore;

	[Persisted]
	private byte[] m_TripleDESKey;

	[Persisted]
	private string m_LastProvisioningExceptionMessage;

	[Persisted]
	private string m_LastProvisioningExceptionDetail;

	private SPProcessIdentity m_ProcessIdentity;

	public Guid ApplicationId => new Guid(m_ApplicationName);

	internal string ApplicationName
	{
		get
		{
			return m_ApplicationName;
		}
		set
		{
			m_ApplicationName = value;
		}
	}

	public override string TypeName => StringResourceManager.GetString("SharedResourceProviderTypeName");

	public SharedDatabase ServiceDatabase
	{
		get
		{
			return m_SharedServiceDatabase;
		}
		set
		{
			m_SharedServiceDatabase = value;
		}
	}

	public Guid AdministrationSiteId => m_AdministrationSiteId;

	internal bool NeedsRestore
	{
		get
		{
			return m_NeedsRestore;
		}
		set
		{
			m_NeedsRestore = value;
		}
	}

	internal byte[] TripleDESKey => m_TripleDESKey;

	public string UserName
	{
		get
		{
			SPProcessIdentity processIdentity = GetProcessIdentity();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)processIdentity)
			{
				return null;
			}
			return processIdentity.Username;
		}
		set
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Invalid comparison between I4 and Unknown
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(value).Translate(typeof(SecurityIdentifier));
			IdentityType val = (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid) ? ((IdentityType)0) : (securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid) ? ((IdentityType)1) : ((!securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid)) ? ((IdentityType)3) : ((IdentityType)2))));
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_ProcessIdentity)
			{
				m_ProcessIdentity = EnsureProcessIdentity();
			}
			m_ProcessIdentity.CurrentIdentityType = val;
			if (3 == (int)val)
			{
				m_ProcessIdentity.Username = value;
			}
		}
	}

	public string Password
	{
		internal get
		{
			SPProcessIdentity processIdentity = GetProcessIdentity();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)processIdentity)
			{
				return null;
			}
			return SPSecureString.ToString(processIdentity.SecurePassword);
		}
		set
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_ProcessIdentity)
			{
				m_ProcessIdentity = EnsureProcessIdentity();
			}
			m_ProcessIdentity.SecurePassword = SPSecureString.FromString(value);
		}
	}

	public SecureString SecurePassword
	{
		get
		{
			SPProcessIdentity processIdentity = GetProcessIdentity();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)processIdentity)
			{
				return null;
			}
			return processIdentity.SecurePassword;
		}
	}

	private IdentityType IdentityType
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			SPProcessIdentity processIdentity = GetProcessIdentity();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)processIdentity)
			{
				return (IdentityType)3;
			}
			return processIdentity.CurrentIdentityType;
		}
	}

	public bool UseHttpsForWebServices
	{
		get
		{
			return m_UseHttpsForWebServices;
		}
		set
		{
			m_UseHttpsForWebServices = value;
		}
	}

	public IEnumerable WebApplications => GetWebApplications(AssociationType.Explicit | AssociationType.ImplicitDefault);

	public SharedResourceProvider()
	{
	}

	internal SharedResourceProvider(string name, SPFarm farm, string userName, string password, SPWebApplication administrationWebApplication, SharedDatabase sharedServiceDatabase)
		: base(name, (SPPersistedObject)(object)farm)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			throw new ArgumentNullException("farm");
		}
		if (userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)administrationWebApplication)
		{
			throw new ArgumentNullException("administrationWebApplication");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)sharedServiceDatabase)
		{
			throw new ArgumentNullException("sharedServiceDatabase");
		}
		m_ApplicationName = Guid.NewGuid().ToString("D");
		m_AdministrationWebApplicationId = ((SPPersistedObject)administrationWebApplication).Id;
		m_SharedServiceDatabase = sharedServiceDatabase;
		UserName = userName;
		Password = password;
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
	}

	private SPProcessIdentity GetProcessIdentity()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPProcessIdentity val = m_ProcessIdentity;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
		{
			SPProcessIdentityCollection val2 = new SPProcessIdentityCollection((SPPersistedObject)(object)this);
			val = ((SPPersistedObjectCollection<SPProcessIdentity>)(object)val2).GetValue<SPProcessIdentity>();
		}
		return val;
	}

	private SPProcessIdentity EnsureProcessIdentity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPProcessIdentityCollection val = new SPProcessIdentityCollection((SPPersistedObject)(object)this);
		SPProcessIdentity val2 = ((SPPersistedObjectCollection<SPProcessIdentity>)(object)val).GetValue<SPProcessIdentity>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val2)
		{
			val2 = new SPProcessIdentity(string.Empty, (SPPersistedObject)(object)this);
			val2.CurrentIdentityType = (IdentityType)3;
		}
		return val2;
	}

	public override void Update()
	{
		((SPPersistedObject)this).Update();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)m_ProcessIdentity)
		{
			((SPPersistedObject)m_ProcessIdentity).Update();
			m_ProcessIdentity = null;
		}
	}

	internal void BaseDelete()
	{
		((SPPersistedObject)this).Delete();
	}

	internal IEnumerable GetWebApplications(AssociationType association)
	{
		ServerFarm serverFarm = ServerFarm.Open(((SPPersistedObject)this).Farm);
		SharedResourceProviderCollection srpCollection = serverFarm.SharedResourceProviders;
		SharedResourceProvider defaultSrp = serverFarm.DefaultSharedResourceProvider;
		SharedResourceProvider childSrp = serverFarm.ChildSharedResourceProvider;
		bool isDefaultSrp = (SPPersistedObject)null != (SPPersistedObject)(object)defaultSrp && ((SPPersistedObject)this).Id == ((SPPersistedObject)defaultSrp).Id;
		bool isChildSrp = (SPPersistedObject)null != (SPPersistedObject)(object)childSrp && ((SPPersistedObject)this).Id == ((SPPersistedObject)childSrp).Id;
		SPWebService wssService = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<SPWebService>();
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)wssService))
		{
			yield break;
		}
		SPWebApplicationCollection webApplications = new SPWebApplicationCollection(wssService);
		foreach (SPWebApplication webApplication in (SPPersistedObjectCollection<SPWebApplication>)(object)webApplications)
		{
			if ((int)((SPPersistedObject)webApplication).Status == 0)
			{
				SharedResourceProvider srp = srpCollection[webApplication];
				if ((AssociationType.Explicit == (association & AssociationType.Explicit) && (SPPersistedObject)null != (SPPersistedObject)(object)srp && ((SPPersistedObject)srp).Id == ((SPPersistedObject)this).Id) || (AssociationType.ImplicitDefault == (association & AssociationType.ImplicitDefault) && (SPPersistedObject)null == (SPPersistedObject)(object)srp && isDefaultSrp) || (AssociationType.ImplicitChild == (association & AssociationType.ImplicitChild) && isChildSrp && serverFarm.IsChildWebApplication(webApplication)))
				{
					yield return webApplication;
				}
			}
		}
	}
}
