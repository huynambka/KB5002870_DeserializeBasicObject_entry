using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[DataContract]
[Guid("3B60B328-F4D6-4902-BEC6-E904179FA246")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
public class SPPersistedObject : SPAutoSerializingObject, ICloneable
{
	public delegate void CodeToRunWithRetries();

	private long m_Version = SPConstants.InvalidRowVersion;

	private bool m_WasDeleted;

	private Guid m_Id = Guid.Empty;

	private bool m_WasIdUserSet;

	private SPObjectStatus m_Status;

	private string m_Name;

	internal Guid m_ParentId = Guid.Empty;

	private string m_ToString;

	private bool m_EnsureOnUpdate;

	private bool m_InCoreUpdate;

	internal bool m_SkipCanaryValidation;

	private bool m_SkipPersistedStoreWriteCheck;

	internal bool m_SkipObjectCallbackCheck;

	private ISPPersistedStoreProvider m_PersistedStoreProvider;

	[Persisted]
	private bool m_DeploymentLocked;

	[Persisted]
	internal Hashtable m_UpgradedPersistedFields = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));

	[Persisted]
	private Hashtable m_Properties;

	internal List<Guid> m_Dependencies;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_LastUpdatedUser;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_LastUpdatedProcess;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_LastUpdatedMachine;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private DateTime m_LastUpdatedTime;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_LastUpdatedStackTrace;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private int m_LastUpdatedThreadId;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private Guid m_LastUpdatedCorrelationId = Guid.Empty;

	internal static readonly Guid s_SPEED_ConfigCache_traceSPPersistedObjectOnDeserializationKillSwitch = new Guid("328535a1-63a5-4920-99b4-75d1876850f5");

	public virtual string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			if (PersistedStoreProvider != null && !PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Name = value.Trim();
		}
	}

	public virtual string TypeName => GetType().ToString();

	public virtual string DisplayName => Name;

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			if (PersistedStoreProvider != null && !PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (DependencyIds != null && DependencyIds.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Guid dependencyId in DependencyIds)
				{
					stringBuilder.AppendLine();
					stringBuilder.Append(dependencyId);
				}
				throw new InvalidOperationException(SPResource.GetString("CannotChangeDependencyParentObjectId", m_Id, stringBuilder.ToString()));
			}
			m_Id = value;
			m_WasIdUserSet = true;
		}
	}

	internal bool WasIdUserSet => m_WasIdUserSet;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public virtual SPObjectStatus Status
	{
		get
		{
			return m_Status;
		}
		set
		{
			if (PersistedStoreProvider != null && !PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_Status = value;
		}
	}

	public SPPersistedObject Parent
	{
		get
		{
			if (PersistedStoreProvider == null)
			{
				return null;
			}
			return PersistedStoreProvider.GetParent(this);
		}
	}

	public long Version => m_Version;

	public bool DeploymentLocked
	{
		get
		{
			return m_DeploymentLocked;
		}
		set
		{
			ULS.SendTraceTag(4469763u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting DeploymentLockState to {0} for {1}", value, this);
			m_DeploymentLocked = value;
		}
	}

	public Hashtable Properties
	{
		get
		{
			Hashtable hashtable = m_Properties;
			if (hashtable == null)
			{
				hashtable = (m_Properties = new Hashtable(StringComparer.InvariantCultureIgnoreCase));
			}
			return hashtable;
		}
	}

	internal Guid ParentId
	{
		get
		{
			return m_ParentId;
		}
		set
		{
			m_ParentId = value;
		}
	}

	protected internal bool WasCreated => m_Version != SPConstants.InvalidRowVersion;

	internal bool WasDeleted => m_WasDeleted;

	internal bool InCoreUpdate => m_InCoreUpdate;

	internal List<Guid> DependencyIds => m_Dependencies;

	internal SPConfigurationDatabase ConfigurationDatabase
	{
		get
		{
			if (PersistedStoreProvider == null)
			{
				ULS.SendTraceTag(8226464u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "PersistedStoreProvider is null,stacktrace is {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium));
			}
			if (PersistedStoreProvider != null)
			{
				return PersistedStoreProvider.ConfigurationDatabase;
			}
			return null;
		}
	}

	internal ISPPersistedStoreProvider PersistedStoreProvider
	{
		get
		{
			return m_PersistedStoreProvider;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(8226465u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "m_PersistedStoreProvider is being set to null. Call stack: {0}", Environment.StackTrace);
			}
			m_PersistedStoreProvider = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPFarm Farm
	{
		get
		{
			if (GetType() == typeof(SPFarm))
			{
				return (SPFarm)this;
			}
			if (PersistedStoreProvider != null)
			{
				return PersistedStoreProvider.Farm;
			}
			return null;
		}
	}

	internal LastUpdateInfo LastUpdateInfo
	{
		get
		{
			return new LastUpdateInfo
			{
				User = m_LastUpdatedUser,
				Process = m_LastUpdatedProcess,
				Machine = m_LastUpdatedMachine,
				Time = m_LastUpdatedTime,
				ThreadId = m_LastUpdatedThreadId,
				StackTrace = m_LastUpdatedStackTrace,
				CorrelationId = m_LastUpdatedCorrelationId
			};
		}
		set
		{
			m_LastUpdatedUser = value.User;
			m_LastUpdatedProcess = value.Process;
			m_LastUpdatedMachine = value.Machine;
			m_LastUpdatedTime = value.Time;
			m_LastUpdatedThreadId = value.ThreadId;
			m_LastUpdatedStackTrace = value.StackTrace;
			m_LastUpdatedCorrelationId = value.CorrelationId;
		}
	}

	internal void RenameWithoutValidation(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		m_Name = value.Trim();
		try
		{
			m_SkipPersistedStoreWriteCheck = true;
			Update();
		}
		finally
		{
			m_SkipPersistedStoreWriteCheck = false;
		}
	}

	internal void InvalidateRowVersion()
	{
		m_Version = SPConstants.InvalidRowVersion;
	}

	internal void SetVersion(long version)
	{
		m_Version = version;
	}

	public SPPersistedObject()
	{
	}

	public static bool operator ==(SPPersistedObject a, SPPersistedObject b)
	{
		if (!object.ReferenceEquals(a, b))
		{
			if ((object)a != null && (object)b != null)
			{
				return a.Id == b.Id;
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(SPPersistedObject a, SPPersistedObject b)
	{
		return !(a == b);
	}

	public override bool Equals(object obj)
	{
		return this == obj as SPPersistedObject;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Update()
	{
		BaseUpdate();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual bool HasAdditionalUpdateAccess()
	{
		return false;
	}

	public void LegacyUpdate()
	{
		ULS.SendTraceTag(4469764u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Bypassing deployment-time only update lock.  Performing legacy update of the high-level SPPersistedObject {0}.  System performance may be impacted by a configuration cache refresh.  Stack: {1}", this, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium));
		BaseUpdateCore(legacyUpdate: true);
	}

	internal void BaseUpdate()
	{
		BaseUpdateCore(legacyUpdate: false);
	}

	private void BaseUpdateCore(bool legacyUpdate)
	{
		ULS.SendTraceTag(947417466u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Updating SPPersistedObject {0}. Version: {1} Ensure: {2}, SkipObjectCallbackCheck: {3}, HashCode: {4}, Id: {5}, Stack: {6}", ToString(), m_Version, m_EnsureOnUpdate, m_SkipObjectCallbackCheck, base.GetHashCode(), Id.ToString(), SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium));
		ValidateUpdatePermission(legacyUpdate);
		m_InCoreUpdate = true;
		SPPersistedObjectChangeEvent changeType = SPPersistedObjectChangeEvent.Change;
		bool wasCreated = WasCreated;
		if (!WasCreated)
		{
			ULS.SendTraceTag(946108791u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Creating the SPPersistedObject. Updating object for the first time. {0}", this);
			changeType = SPPersistedObjectChangeEvent.Create;
			OnPreCreate();
			if (m_SkipObjectCallbackCheck)
			{
				SPPersistedUpgradableObject sPPersistedUpgradableObject = this as SPPersistedUpgradableObject;
				if (sPPersistedUpgradableObject != null)
				{
					sPPersistedUpgradableObject.InvalidateCompatibility();
				}
			}
			else if (this is IUpgradable { NeedsUpgrade: false } upgradable)
			{
				upgradable.NeedsUpgrade = false;
			}
		}
		long version = PersistedStoreProvider.PutObject(this, m_EnsureOnUpdate);
		m_Version = version;
		PersistedStoreProvider.InvalidateCollectionCache(Id, GetType(), changeType);
		if (!wasCreated)
		{
			CallOnPostCreateWithRetries();
		}
		m_EnsureOnUpdate = false;
		m_InCoreUpdate = false;
		ULS.SendTraceTag(943219560u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Exiting SPPersistedObject.Update() for {0}", new object[1] { ToString() }));
	}

	private void CallOnPostCreateWithRetries()
	{
		ULS.SendTraceTag(21778965u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling OnPostCreate() for {0}", ToString());
		try
		{
			RunWithRetries<Exception>(5, delegate
			{
				OnPostCreate();
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21778966u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "OnPostCreate() failed for {0}! This function will  never be set again. {1}", ToString(), ex.ToString());
			throw;
		}
		ULS.SendTraceTag(21778967u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "OnPostCreate() succeeded for {0}", ToString());
	}

	private void ValidateUpdatePermission(bool legacyUpdate)
	{
		if (!legacyUpdate && WasCreated && DeploymentLocked)
		{
			throw new InvalidOperationException(SPResource.GetString("PostSetupConfigUpdatesDisallowed", this));
		}
		if (!m_SkipPersistedStoreWriteCheck && !PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this) && !HasAdditionalUpdateAccess())
		{
			ULS.SendTraceTag(946108789u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SPPersistedObject, {0}, could not be updated because the current user is not a Farm Administrator.", ToString());
			PersistedStoreProvider.InvalidateCache(this);
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (m_SkipCanaryValidation)
		{
			m_SkipCanaryValidation = false;
		}
		else if (HttpContext.Current != null && HttpContext.Current.Items["FormDigestValidated"] == null)
		{
			ULS.SendTraceTag(943219558u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Validating canary.");
			if (!SPUtility.ValidateFormDigest())
			{
				PersistedStoreProvider.InvalidateCache(this);
				throw new SecurityException();
			}
		}
		try
		{
			Validate();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946108790u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SPPersistedObject, {0}, could not be updated because validation failed. {1}", ToString(), ex.Message);
			PersistedStoreProvider.InvalidateCache(this);
			throw;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Delete()
	{
		ULS.SendTraceTag(946108792u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Deleting the SPPersistedObject, {0}.", ToString());
		PersistedStoreProvider.DeleteObject(this);
		m_WasDeleted = true;
		PersistedStoreProvider.InvalidateCollectionCache(Id, GetType(), SPPersistedObjectChangeEvent.Delete);
		ULS.SendTraceTag(943219562u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Exiting SPPersistedObject.Delete() for {0}", new object[1] { ToString() }));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Provision()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Unprovision()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		if (m_ToString == null)
		{
			m_ToString = CreateDiagnosticString();
		}
		return m_ToString;
	}

	internal string CreateDiagnosticString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetType().Name);
		if (!string.IsNullOrEmpty(Name))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " Name={0}", new object[1] { Name });
		}
		return stringBuilder.ToString();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Uncache()
	{
		PersistedStoreProvider.InvalidateCache(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public object Clone()
	{
		return PersistedStoreProvider.CloneObject(this);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	public T GetChild<T>(string name) where T : SPPersistedObject, new()
	{
		return (T)PersistedStoreProvider.GetObject(name, Id, typeof(T));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	public T GetChild<T>() where T : SPPersistedObject, new()
	{
		return GetChild<T>(string.Empty);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void RunWithConcurrencyRetries(CodeToRunWithRetries codeToRunWithConcurrencyRetries)
	{
		RunWithConcurrencyRetries(5, codeToRunWithConcurrencyRetries);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPPersistedObject(string name, SPPersistedObject parent)
		: this(name, parent, Guid.NewGuid())
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPPersistedObject(string name, SPPersistedObject parent, Guid id)
	{
		InitializeCore(parent.PersistedStoreProvider, id, parent.Id, name);
	}

	internal SPPersistedObject(ISPPersistedStoreProvider persistedStoreProvider)
	{
		if (persistedStoreProvider == null)
		{
			persistedStoreProvider = this as ISPPersistedStoreProvider;
		}
		Guid guid = Guid.NewGuid();
		string name = persistedStoreProvider.Name;
		InitializeCore(persistedStoreProvider, guid, guid, name);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void Validate()
	{
		if (m_WasDeleted)
		{
			throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject"));
		}
	}

	private void RunWithConcurrencyRetries(int maxAttempts, CodeToRunWithRetries codeToRunWithRetries)
	{
		RunWithRetries<SPConcurrencyException>(maxAttempts, codeToRunWithRetries);
	}

	private void RunWithRetries<T>(int maxAttempts, CodeToRunWithRetries codeToRunWithRetries)
	{
		//IL_001d: Expected O, but got Unknown
		if (maxAttempts < 2)
		{
			throw new ArgumentOutOfRangeException("maxAttempts");
		}
		int num = 1;
		while (true)
		{
			try
			{
				codeToRunWithRetries();
				break;
			}
			catch (RuntimeException ex)
			{
				RuntimeException ex2 = ex;
				if (((Exception)(object)ex2).InnerException is T && num++ < maxAttempts)
				{
					Uncache();
					SPPersistedObject clone = Farm.GetObject(Id);
					Initialize(clone);
					Thread.Sleep(5000);
					continue;
				}
				throw;
			}
			catch (Exception ex3)
			{
				if (ex3 is T && num++ < maxAttempts)
				{
					Uncache();
					SPPersistedObject clone2 = Farm.GetObject(Id);
					Initialize(clone2);
					Thread.Sleep(5000);
					continue;
				}
				throw;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void Update(bool ensure)
	{
		m_EnsureOnUpdate = ensure;
		Update();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public virtual void UpdateWithNoObjectCallbackCheck()
	{
		m_SkipObjectCallbackCheck = true;
		try
		{
			Update();
		}
		finally
		{
			m_SkipObjectCallbackCheck = false;
		}
	}

	internal static SPAutoSerializingObject GetInstance(XmlNode xml, Guid classId, bool bResolveMissingTypes)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		XmlAttribute xmlAttribute = xml.Attributes[SPConstants.SerializedFaultyTypeElement];
		if (xmlAttribute != null && xmlAttribute.Value != null)
		{
			string value = xmlAttribute.Value;
			if (string.CompareOrdinal(value, "True") == 0)
			{
				ULS.SendTraceTag(17342984u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Object of Type:{0} will not be loaded as the type is not known in this machine.", classId);
				return null;
			}
		}
		XmlAttribute xmlAttribute2 = xml.Attributes[SPConstants.SerializedFieldType];
		if (xmlAttribute2 == null)
		{
			throw new ArgumentNullException("attr");
		}
		string value2 = xmlAttribute2.Value;
		Type type = SPTypeSerializer.DeserializeType(value2, classId, bResolveMissingTypes);
		if (type != null)
		{
			return SPAutoSerializingObject.GetInstanceFromType(type, value2);
		}
		return null;
	}

	internal static SPAutoSerializingObject GetInstance(XElement xml, Guid classId, bool bResolveMissingTypes)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		XAttribute xAttribute = xml.Attribute(SPConstants.SerializedFaultyTypeElement);
		if (xAttribute != null && xAttribute.Value != null)
		{
			string value = xAttribute.Value;
			if (string.CompareOrdinal(value, "True") == 0)
			{
				ULS.SendTraceTag(17342985u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Object of Type:{0} will not be loaded as the type is not known in this machine.", classId);
				return null;
			}
		}
		XAttribute xAttribute2 = xml.Attribute(SPConstants.SerializedFieldType);
		if (xAttribute2 == null)
		{
			throw new ArgumentNullException("attr");
		}
		string value2 = xAttribute2.Value;
		Type type = SPTypeSerializer.DeserializeType(value2, classId, bResolveMissingTypes);
		if (type != null)
		{
			return SPAutoSerializingObject.GetInstanceFromType(type, value2);
		}
		return null;
	}

	internal void Initialize(SPPersistedObject clone)
	{
		Initialize(clone.PersistedStoreProvider, clone.Id, clone.ParentId, clone.Name, clone.Status, clone.Version, clone.GetStateXml());
	}

	internal static SPPersistedObject CreateFromFile(FileInfo fi, SPPersistedObject parent)
	{
		SPPersistedObject sPPersistedObject = null;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				if (!fi.Exists)
				{
					return null;
				}
				using FileStream fileStream = SPServer.OpenFile(fi, forWriting: false);
				if (fileStream == null)
				{
					return null;
				}
				using XmlTextReader xmlTextReader = new XmlTextReader(fileStream);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				Guid id = Guid.NewGuid();
				Guid id2 = parent.Id;
				Guid classId = new Guid(xmlTextReader.GetAttribute("classId"));
				string name = XmlConvert.DecodeName(xmlTextReader.GetAttribute("name"));
				SPObjectStatus status = (SPObjectStatus)int.Parse(xmlTextReader.GetAttribute("status"), NumberFormatInfo.InvariantInfo);
				XmlDocument xmlDocument = new XmlDocument();
				xmlTextReader.Read();
				xmlDocument.Load(xmlTextReader);
				sPPersistedObject = (SPPersistedObject)GetInstance(xmlDocument.DocumentElement, classId, parent.ConfigurationDatabase.AutoResolveMissingTypes);
				if (sPPersistedObject != null)
				{
					sPPersistedObject.Initialize(parent.ConfigurationDatabase, id, id2, name, status, SPConstants.InvalidRowVersion, xmlDocument);
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(4286153u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex.ToString());
			sPPersistedObject = null;
		}
		catch (XmlException ex2)
		{
			ULS.SendTraceTag(4286154u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex2.ToString());
			sPPersistedObject = null;
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(4286155u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex3.ToString());
			sPPersistedObject = null;
		}
		catch (DirectoryNotFoundException ex4)
		{
			ULS.SendTraceTag(4286156u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex4.ToString());
			sPPersistedObject = null;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(4286157u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, ex5.ToString());
			sPPersistedObject = null;
			throw;
		}
		return sPPersistedObject;
	}

	private static Guid GetImportParentId(string scope, SPConfigurationDatabase configDb)
	{
		switch (scope)
		{
		case "Farm":
			return configDb.Farm.Id;
		case "WebService":
			return SPWebService.ContentService.Id;
		case "WebApplication":
		{
			using (IEnumerator<SPWebApplication> enumerator = SPWebService.ContentService.WebApplications.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					SPWebApplication current = enumerator.Current;
					return current.Id;
				}
			}
			throw new InvalidOperationException("Web Application scoped features cannot be imported.  No web applications have been created.");
		}
		default:
			throw new InvalidOperationException("Unsupported SPPersistedObject Import Scope: " + scope);
		}
	}

	internal void Initialize(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name, SPObjectStatus status, long version, XmlDocument state)
	{
		try
		{
			InitializeCore(persistedStoreProvider, id, parentId, name);
			m_Status = status;
			m_Version = version;
			m_ContainingObject = this;
			SPConfigurationDatabase sPConfigurationDatabase = persistedStoreProvider as SPConfigurationDatabase;
			SetStateXml(state, sPConfigurationDatabase != null && sPConfigurationDatabase.AutoResolveMissingTypes);
			if (sPConfigurationDatabase != null)
			{
				sPConfigurationDatabase.InvalidateNameCache(this);
			}
			try
			{
				OnDeserializationWithTrace();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3249866u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} OnDeserialization method failed with the following error.  The method will be called again during the next cache refresh or process restart.:\n{3}", name, id, parentId, ex.ToString()));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(926246010u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} failed to initialize with the following error:\n{3}", name, id, parentId, ex2.ToString()));
			throw;
		}
		TraceInitialize(persistedStoreProvider, id, parentId, name, status, version);
	}

	private void TraceInitialize(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name, SPObjectStatus status, long version)
	{
		try
		{
			ULS.SendTraceTag(6848668u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Refreshed SPPersistedObject with Name {0}, Id {1}, Parent {2}, Version {3}. Last update info: [{4}]", name, id, parentId, version, LastUpdateInfo));
			ULSTraceLevel level = ULSTraceLevel.Verbose;
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, level);
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(6848669u, ULSCat.msoulscat_WSS_ConfigCache, level, "SPPersistedObject refresh stack trace: {0}", text);
			}
		}
		catch
		{
		}
	}

	internal void Initialize(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name, SPObjectStatus status, long version, XElement state)
	{
		try
		{
			InitializeCore(persistedStoreProvider, id, parentId, name);
			m_Status = status;
			m_Version = version;
			m_ContainingObject = this;
			SPConfigurationDatabase sPConfigurationDatabase = persistedStoreProvider as SPConfigurationDatabase;
			SetStateXmlNew(state.Elements(), isMerge: false, sPConfigurationDatabase != null && sPConfigurationDatabase.AutoResolveMissingTypes);
			if (sPConfigurationDatabase != null)
			{
				sPConfigurationDatabase.InvalidateNameCache(this);
			}
			try
			{
				OnDeserializationWithTrace();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8128290u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} OnDeserialization method failed with the following error.  The method will be called again during the next cache refresh or process restart.:\n{3}", name, id, parentId, ex.ToString()));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8128291u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The SPPersistedObject with Name {0}, Id {1}, Parent {2} failed to initialize with the following error:\n{3}", name, id, parentId, ex2.ToString()));
			throw;
		}
		TraceInitialize(persistedStoreProvider, id, parentId, name, status, version);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void OnPreCreate()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void OnPostCreate()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected override void OnDeserialization()
	{
		if (m_Properties != null)
		{
			Hashtable properties = new Hashtable(m_Properties, StringComparer.InvariantCultureIgnoreCase);
			m_Properties = properties;
		}
		base.OnDeserialization();
	}

	internal new void OnDeserializationWithTrace()
	{
		if (!SPKillSwitch.IsActivated(s_SPEED_ConfigCache_traceSPPersistedObjectOnDeserializationKillSwitch, "08/06/2016", "traceSPPersistedObjectOnDeserialization"))
		{
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(19769372u), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "SPPersistedObject.OnDeserialization: [{0}][{1}]", new object[2]
			{
				GetType().FullName,
				Id
			})))
			{
				OnDeserialization();
				return;
			}
		}
		OnDeserialization();
	}

	private void InitializeCore(ISPPersistedStoreProvider persistedStoreProvider, Guid id, Guid parentId, string name)
	{
		m_PersistedStoreProvider = persistedStoreProvider;
		m_Id = id;
		m_ParentId = parentId;
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		m_Name = name.Trim();
	}
}
