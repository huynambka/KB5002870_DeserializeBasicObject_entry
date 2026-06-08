using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.ResourceManagement.WebServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileConfigManager
{
	internal const int DefaultSyncWebClientTimeout = 300000;

	internal const string LDAP_EDIRECTORY_CUSTOMDATA_PREFIX = "edma-partition-data";

	internal const string LDAP_IBMDIRECTORY_CUSTOMDATA_PREFIX = "dsma-partition-data";

	internal const string LDAP_IPLANET_CUSTOMDATA_PREFIX = "ipma-partition-data";

	internal const string MAPREFIX_AD = "MOSSAD-";

	internal const string MAPREFIX_ADImport = "MOSSADIMPORT-";

	internal const string MAPREFIX_AD_LOGON = "MOSSADL-";

	internal const string MAPREFIX_AD_RESOURCE = "MOSSADR-";

	internal const string MAPREFIX_BASEPREFIX = "MOSS";

	internal const string MAPREFIX_BDC = "MOSSBDC-";

	internal const string MAPREFIX_LDAP = "MOSSLDAP-";

	internal const string MAPREFIX_MOSS = "MOSS-";

	internal static bool PermissionUpdateInProgress;

	internal static bool PostProcessingRunning;

	internal const string RUNPROFILEPREFIX_DS_DELTAIMPORT = "DS_DELTAIMPORT";

	internal const string RUNPROFILEPREFIX_DS_DELTASYNC = "DS_DELTASYNC";

	internal const string RUNPROFILEPREFIX_DS_EXPORT = "DS_EXPORT";

	internal const string RUNPROFILEPREFIX_DS_FULLIMPORT = "DS_FULLIMPORT";

	internal const string RUNPROFILEPREFIX_DS_FULLSYNC = "DS_FULLSYNC";

	internal const string RUNPROFILEPREFIX_MOSS_DELTAIMPORT = "MOSS_DELTAIMPORT";

	internal const string RUNPROFILEPREFIX_MOSS_DELTASYNC = "MOSS_DELTASYNC";

	internal const string RUNPROFILEPREFIX_MOSS_EXPORT = "MOSS_EXPORT";

	internal const string RUNPROFILEPREFIX_MOSS_FULLIMPORT = "MOSS_FULLIMPORT";

	internal const string RUNPROFILEPREFIX_MOSS_FULLSYNC = "MOSS_FULLSYNC";

	internal const string USER_PROFILE_NAME = "UserProfile";

	public ConnectionManager ConnectionManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfilePropertyManager ProfilePropertyManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string GetObjectClassFromProfileType(ProfileType type, bool inMetaverse, MAConfiguration maConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static ProfileType? GetProfileTypeFromObjectClass(string objectClass)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetSynchronizationStageString(SynchronizationStage stage)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void EnsureResourceManagementClientAvailable(string ILMMachineName, int FIMWebClientTimeOut)
	{
	}

	public UserProfileConfigManager()
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public UserProfileConfigManager(ServerContext serverContext)
	{
	}

	public UserProfileConfigManager(SPServiceContext serviceContext)
	{
	}

	internal UserProfileConfigManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	[Obsolete("Please use ProfileSubtypeManager to retrieve PropertyCollection for a subtype.")]
	public PropertyCollection GetProperties()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("Please use ProfileSubtypeManager to retrieve PropertyCollection for a subtype.")]
	public PropertyCollection GetPropertiesWithSection()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PropertyDataTypeCollection GetPropertyDataTypes()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int CountProfilesWithProperty(string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SynchronizationStatus GetSynchronizationStatus()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsSynchronizationRunning()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsSynchronizationRunning(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void StartSynchronization()
	{
	}

	public void StartSynchronization(bool fullSynchronization)
	{
	}

	internal static void StartSynchronization(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, bool fullSynchronization)
	{
	}

	public void StopSynchronization()
	{
	}

	internal static bool IsMossMaConfigured(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void CreateInitialManagementAgents(string username, SecureString password, bool bForceCreate)
	{
	}

	internal static void UpdateILMMA()
	{
	}

	internal static void UpdateStoreAndCredentialsForInitialManagementAgents(Microsoft.Office.Server.Administration.UserProfileApplication application, string domainUser, SecureString password)
	{
	}

	internal static string CreateMossMAName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void EnsureAttributesInDSML(MAConfiguration maConfiguration, bool fIsAD)
	{
	}

	internal static string CreateImportExportServiceUri(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void UpgradeEnsureAttributeInMASchema(DSML dsml, DSMLObject dsmlObject, string strAttributeName, DSMLSyntax dsmlSyntax)
	{
	}

	internal static void UpgradeMetaverseAndManagementAgents(UserProfileConfigManager userProfileConfigManager)
	{
	}

	internal static void AddMOSSMAGroupPropertyMappingsAndJoinProfile(UniqueIdentifier uid)
	{
	}

	internal static void RemoveMOSSMAGroupPropertyMappingsAndJoinProfile(UniqueIdentifier uid)
	{
	}

	internal static bool RemoveMOSSMAGroupPropertyMappingsAndJoinProfile(MAConfiguration maConfiguration)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void EnsureAttributeInMAConfiguration(DSML dsml, LDIFXMAPrivateConfiguration privateConfig, ProfileTypeProperty property)
	{
	}

	internal static void EnsureAttributeInMAConfiguration(DSML dsml, LDIFXMAPrivateConfiguration privateConfig, ObjectClassDefinition ocdToMap, string propertyName, DSMLSyntax dsmlSyntax, bool isRequired, bool isIndexable, bool isMultiValue)
	{
	}

	public static string EnsureHashPrefix(string str)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static DSMLSyntax GetDsmlSyntaxFromProfileProperty(ProfileTypeProperty property)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static DSMLSyntax GetDsmlSyntaxFromProfilePropertyDataType(PropertyDataType pdt, string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static List<DSMLSyntax> GetSupportedDsmlSyntaxesFromProfilePropertyDataType(PropertyDataType pdt, string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void EnsureAttributesInInclusionList(MAConfiguration maConfiguration, List<string> attributes)
	{
	}

	internal static bool CreateAttributeMapping(MVConfiguration mvConfiguration, MAConfiguration maConfiguration, List<string> attributeInclusion, ProfileTypeProperty property, string attributeName, bool usePropertyNameAsCDAttributeName, bool import, bool export, bool isLDAP, DSML maDSML)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CreateAttributeMapping(MVConfiguration mvConfiguration, MAConfiguration maConfiguration, List<string> attributeInclusion, ProfileTypeProperty property, string attributeName, bool usePropertyNameAsCDAttributeName, bool import, bool export, bool isLDAP, bool isOOB, DSML maDSML)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CreateAttributeMapping(MVConfiguration mvConfiguration, MAConfiguration maConfiguration, List<string> attributeInclusion, ProfileTypeProperty property, string attributeName, string cdAttributeName, bool usePropertyNameAsCDAttributeName, bool import, bool export, bool isLDAP, DSML maDSML)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CreateAttributeMapping(MVConfiguration mvConfiguration, MAConfiguration maConfiguration, List<string> attributeInclusion, ProfileTypeProperty property, string attributeName, string cdAttributeName, bool usePropertyNameAsCDAttributeName, bool import, bool export, bool isLDAP, bool isOOB, DSML maDSML)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void CreateConstantValueAttributeMapping(MVConfiguration mvConfiguration, MAConfiguration maConfiguration, List<string> attributeInclusion, ProfileTypeProperty property, string attributeName, string constantValue)
	{
	}

	internal static void CreateInternalStringConstantAttributeMapping(MVConfiguration mvConfiguration, MAConfiguration maConfiguration, ProfileType profileType, string attributeName, string constantValue)
	{
	}

	internal static void CreateCrossRefMVObjectType(MVConfiguration mvConfiguration)
	{
	}

	internal static void CreateRunProfiles(MAConfiguration maConfiguration, List<Guid> partitionList, Guid partitionsPartitionID, ConnectionType connectionType)
	{
	}

	internal static void EditRunProfiles(MAConfiguration maConfiguration, List<Guid> partitionList, List<Guid> removePartitionList, ConnectionType connectionType)
	{
	}

	internal static void CreateMossRunProfiles(MAConfiguration maConfiguration, Guid partitionID)
	{
	}

	internal static void CreateBDCRunProfiles(MAConfiguration maConfiguration, Guid partitionID)
	{
	}

	internal static void UpdateBDCRunProfiles(MAConfiguration maConfiguration, Guid partitionID)
	{
	}
}
