using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Services;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/ProfileImportExportService")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class ProfileImportExportService : GenericService
{
	private const string strMultiValueSuffix = "(M)";

	private const string strReferenceSuffix = "(R)";

	private IMetadataCatalog metadataCatalog;

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			if (metadataCatalog != null)
			{
				OverrideThrottleRuleToMax(metadataCatalog);
			}
			return metadataCatalog;
		}
	}

	[WebMethod]
	public long InitializeProfileImportExportProcess()
	{
		try
		{
			UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@correlationId", ULS.CorrelationGet()));
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ImportExportId", SqlDbType.BigInt);
			sqlParameter.Direction = ParameterDirection.Output;
			string dbSchema;
			SqlSession profileDatabaseSqlSession = applicationProxy.GetProfileDatabaseSqlSession(out dbSchema);
			sqlCommand.SetCommandText(dbSchema, "ImportExport_ImportStart");
			profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
			return (long)sqlParameter.Value;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(963010915u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error finalizing profile import: {0}.", ex);
			throw;
		}
	}

	[WebMethod]
	public void FinalizeProfileImportExportProcess(long importExportId)
	{
		try
		{
			UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@correlationId", ULS.CorrelationGet()));
				sqlCommand.Parameters.Add(new SqlParameter("@importExportId", importExportId));
				string dbSchema;
				SqlSession profileDatabaseSqlSession = applicationProxy.GetProfileDatabaseSqlSession(out dbSchema);
				sqlCommand.SetCommandText(dbSchema, "ImportExport_ImportEnd");
				profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
			}
			int num = 0;
			while (true)
			{
				try
				{
					UserProfileApplication userProfileApplication = applicationProxy.UserProfileApplication;
					userProfileApplication.isInitialDataPopulated = true;
					userProfileApplication.StartPostImportProcessing = 1;
					((SPPersistedObject)userProfileApplication).Update();
					break;
				}
				catch (SPUpdatedConcurrencyException)
				{
					if (num >= 3)
					{
						throw;
					}
				}
				num = checked(num + 1);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1668179765u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error finalizing profile import: {0}.", ex2);
			throw;
		}
	}

	[WebMethod]
	public string GetProfileImportClientMode()
	{
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		UserProfileApplication userProfileApplication = applicationProxy.UserProfileApplication;
		if ((SPPersistedObject)(object)userProfileApplication != (SPPersistedObject)null)
		{
			return userProfileApplication.GetProfileImportClientMode();
		}
		return string.Empty;
	}

	[WebMethod]
	public Guid[] GetPartitionIds()
	{
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		return applicationProxy.PartitionIDs.ToArray();
	}

	[WebMethod]
	public ImportExportProperties[] GetImportProperties()
	{
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		Hashtable hashtable = new Hashtable();
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(applicationProxy, SPServiceApplicationUtilities.DefaultPartitionId);
			Connection mossConnection = userProfileConfigManager.ConnectionManager.MossConnection;
			if (mossConnection == null)
			{
				return null;
			}
			List<ExportFlow> mAExportAttributeFlow = mossConnection.MAExportAttributeFlow;
			foreach (ExportFlow item in mAExportAttributeFlow)
			{
				string cDObjectType = item.CDObjectType;
				Hashtable hashtable2 = (Hashtable)hashtable[cDObjectType];
				if (hashtable2 == null)
				{
					hashtable2 = (Hashtable)(hashtable[cDObjectType] = new Hashtable());
					hashtable2.Add("domain", null);
				}
				foreach (ExportFlowAttributeMapping item2 in item.AttributeFlow)
				{
					string cDAttribute = item2.CDAttribute;
					hashtable2[cDAttribute] = null;
				}
			}
		}
		ImportExportProperties[] array = new ImportExportProperties[hashtable.Count];
		int num = 0;
		checked
		{
			foreach (DictionaryEntry item3 in hashtable)
			{
				ImportExportProperties importExportProperties = new ImportExportProperties();
				importExportProperties.TypeName = (string)item3.Key;
				Hashtable hashtable4 = (Hashtable)item3.Value;
				importExportProperties.Properties = new string[hashtable4.Count];
				int num2 = 0;
				foreach (string key in hashtable4.Keys)
				{
					importExportProperties.Properties[num2++] = key;
				}
				array[num++] = importExportProperties;
			}
			return array;
		}
	}

	[WebMethod]
	public ProfileChangeDataContainer RetrieveProfileChangeDataFull(long importExportId, string objectClass, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
		List<ProfileChangeData> list = new List<ProfileChangeData>();
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		ProfileManagerBase profileManager = ProfileManagerInstance.GetProfileManager(applicationProxy, objectClass, partitionId);
		string lastChangeToken = string.Empty;
		switch (objectClass)
		{
		case "organization":
		case "user":
			if (recordId == 0)
			{
				UserProfileChangeToken userProfileChangeToken = new UserProfileChangeToken(profileManager.UserProfileApplicationProxy, profileManager.PartitionID, (objectClass == "user") ? ProfileType.User : ProfileType.Organization);
				lastChangeToken = userProfileChangeToken.ToString();
			}
			break;
		default:
			return null;
		case "group":
		case "contact":
			break;
		}
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			string dbSchema;
			SqlSession profileDatabaseSqlSession = applicationProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.SetCommandText(dbSchema, "profile_EnumDNs");
			sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionId));
			sqlCommand.Parameters.Add(new SqlParameter("@objectType", objectClass));
			sqlCommand.Parameters.Add(new SqlParameter("@beginID", recordId));
			sqlCommand.Parameters.Add(new SqlParameter("@pageSize", pageSize));
			using SqlDataReader sqlDataReader = profileDatabaseSqlSession.ExecuteReader(sqlCommand);
			int ordinal = sqlDataReader.GetOrdinal("DN");
			int ordinal2 = sqlDataReader.GetOrdinal("RecordId");
			while (sqlDataReader.Read())
			{
				recordId = sqlDataReader.GetInt64(ordinal2);
				string dn = sqlDataReader.GetString(ordinal);
				ProfileChangeData profileChangeData = new ProfileChangeData(dn, objectClass, ChangeTypes.Add);
				if (string.Compare(objectClass, "contact", StringComparison.OrdinalIgnoreCase) == 0)
				{
					GetContactData(applicationProxy, partitionId, recordId, profileChangeData);
				}
				else
				{
					ProfileBase profileBase = null;
					try
					{
						profileBase = profileManager.GetProfile(recordId);
						if (profileBase != null)
						{
							profileChangeData.Initialize(profileBase, propertyList);
						}
					}
					catch (UserProfileException)
					{
					}
					catch (MembershipException)
					{
					}
					if (profileBase == null)
					{
						continue;
					}
				}
				list.Add(profileChangeData);
			}
		}
		ProfileChangeDataContainer profileChangeDataContainer = null;
		if (list.Count > 0)
		{
			profileChangeDataContainer = new ProfileChangeDataContainer();
			profileChangeDataContainer.LastChangeToken = lastChangeToken;
			profileChangeDataContainer.ProfileChangeData = list.ToArray();
			profileChangeDataContainer.LastId = recordId;
		}
		return profileChangeDataContainer;
	}

	[WebMethod]
	public ProfileChangeDataContainer RetrieveProfileChangeDataDelta(long importExportId, string objectClass, string[] propertyList, string changeToken, int pageSize, Guid partitionId)
	{
		if (objectClass != "user")
		{
			return null;
		}
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		ProfileManagerBase profileManager = ProfileManagerInstance.GetProfileManager(applicationProxy, objectClass, partitionId);
		if (profileManager == null)
		{
			return null;
		}
		PropertyDataTypeCollection propertyDataTypes = PropertyDataTypeCollection.Get(applicationProxy, partitionId);
		CorePropertyManager coreProperties = ProfilePropertyManager.Get(applicationProxy, partitionId).GetCoreProperties();
		List<ProfileChangeData> list = new List<ProfileChangeData>();
		UserProfileChangeToken userProfileChangeToken = new UserProfileChangeToken(changeToken);
		ProfileChangeData profileChangeData = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			string dbSchema;
			SqlSession profileDatabaseSqlSession = applicationProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.SetCommandText(dbSchema, "profile_EnumProfileChanges");
			sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionId));
			sqlCommand.Parameters.Add(new SqlParameter("@objectType", objectClass));
			sqlCommand.Parameters.Add(new SqlParameter("@propertyIds", PackPropertyList(coreProperties, propertyList)));
			sqlCommand.Parameters.Add(new SqlParameter("@beginID", checked(userProfileChangeToken.EventId + 1)));
			sqlCommand.Parameters.Add(new SqlParameter("@pageSize", pageSize));
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = profileDatabaseSqlSession.ExecuteReader(sqlCommand);
				int ordinal = sqlDataReader.GetOrdinal("EventId");
				int ordinal2 = sqlDataReader.GetOrdinal("EventTime");
				int ordinal3 = sqlDataReader.GetOrdinal("ChangeType");
				int ordinal4 = sqlDataReader.GetOrdinal("ObjectType");
				int ordinal5 = sqlDataReader.GetOrdinal("DN");
				int ordinal6 = sqlDataReader.GetOrdinal("ChangedPropertyId");
				int ordinal7 = sqlDataReader.GetOrdinal("NewValueData");
				while (sqlDataReader.Read())
				{
					userProfileChangeToken.EventId = sqlDataReader.GetInt64(ordinal);
					userProfileChangeToken.ChangeTime = sqlDataReader.GetDateTime(ordinal2);
					ChangeTypes changeTypes = (ChangeTypes)sqlDataReader[ordinal3];
					ObjectTypes objectTypes = (ObjectTypes)sqlDataReader[ordinal4];
					string text = sqlDataReader.GetString(ordinal5);
					if (profileChangeData != null && string.CompareOrdinal(profileChangeData.DistinguishedName, text) != 0)
					{
						profileChangeData = null;
					}
					if (!sqlDataReader.IsDBNull(ordinal6))
					{
						CoreProperty propertyById = coreProperties.GetPropertyById(sqlDataReader.GetInt64(ordinal6));
						string text2 = propertyById.Name;
						if (string.CompareOrdinal(text2, "SPS-SavedAccountName") == 0)
						{
							text2 = "UserName";
						}
						else if (string.CompareOrdinal(text2, "SPS-SavedSID") == 0)
						{
							text2 = "SID";
						}
						object obj = ConvertPropertyValue(propertyDataTypes, propertyById, UserProfileGlobal.GetSafeObject(sqlDataReader[ordinal7]));
						if (obj == null)
						{
							if (changeTypes == ChangeTypes.Modify)
							{
								changeTypes = ChangeTypes.Delete;
							}
							else if (changeTypes != ChangeTypes.Delete || !sqlDataReader.IsDBNull(ordinal7))
							{
								continue;
							}
						}
						PropertyChangeData propertyChangeData = null;
						if (profileChangeData != null)
						{
							propertyChangeData = profileChangeData.AddPropertyChangeData(text2, changeTypes);
						}
						if (propertyChangeData == null)
						{
							profileChangeData = new ProfileChangeData(text, objectClass, ChangeTypes.Modify);
							list.Add(profileChangeData);
							propertyChangeData = profileChangeData.AddPropertyChangeData(text2, changeTypes);
						}
						if (obj == null)
						{
							continue;
						}
						if (objectTypes == ObjectTypes.SingleValueProperty)
						{
							propertyChangeData.ValueCollection.Clear();
						}
						string text3;
						if ((text3 = text2) != null && text3 == "PictureURL")
						{
							string text4 = obj as string;
							if (!string.IsNullOrEmpty(text4) && text4.EndsWith("_MThumb.jpg", StringComparison.Ordinal))
							{
								obj = text4.Replace("_MThumb", "_LThumb");
							}
						}
						propertyChangeData.ValueCollection.Add(obj);
					}
					else
					{
						profileChangeData = new ProfileChangeData(text, objectClass, changeTypes);
						list.Add(profileChangeData);
						if (changeTypes == ChangeTypes.Add && objectTypes == ObjectTypes.OrganizationProfile)
						{
							profileChangeData.AddPropertyChangeData("UserProfile_GUID", ChangeTypes.Add).ValueCollection.Add(sqlDataReader["NewValueData"]);
						}
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1717909817u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SQLException while populating ProfileChangeData from ProfileEventLog table: " + ex.ToString());
				throw;
			}
			finally
			{
				sqlDataReader?.Close();
			}
		}
		ProfileChangeDataContainer profileChangeDataContainer = null;
		if (list.Count > 0)
		{
			profileChangeDataContainer = new ProfileChangeDataContainer();
			profileChangeDataContainer.ProfileChangeData = list.ToArray();
			profileChangeDataContainer.LastChangeToken = userProfileChangeToken.ToString();
		}
		return profileChangeDataContainer;
	}

	[WebMethod]
	public ProfileChangeDataContainer RetrieveBDCProfileChangeData(string instanceName, string entityNameSpace, string entityName, string filterName, string mossJoinAttribute, string bdcJoinAttribute, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		List<ProfileChangeData> list = new List<ProfileChangeData>();
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		ProfileManagerBase profileManager = ProfileManagerInstance.GetProfileManager(applicationProxy, "user", partitionId);
		if (profileManager == null)
		{
			return null;
		}
		long num = 0L;
		IEntity val = null;
		ILobSystemInstance val2 = null;
		IIdentifierCollection val3 = null;
		Type identifierType = null;
		IFilterCollection val4 = null;
		FilterBase mossJoinfilter = null;
		try
		{
			val = BdcUtility.GetEntity(MetadataCatalog, entityNameSpace, entityName);
			val2 = BdcUtility.GetLobSystemInstance(MetadataCatalog, entityNameSpace, entityName, instanceName);
			if (string.IsNullOrEmpty(filterName))
			{
				val3 = val.GetIdentifiers();
				identifierType = ((IReadOnlyCollection<IIdentifier>)(object)val3)[0].IdentifierType;
			}
			else
			{
				val4 = val.GetDefaultFinderFilters();
				foreach (FilterBase item in (IEnumerable<IFilter>)val4)
				{
					FilterBase val5 = item;
					if (val5.Name.Equals(filterName))
					{
						mossJoinfilter = val5;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(73813u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception initializing BDC connection : {0}.", ex);
			throw;
		}
		IList<string> list2 = new List<string>();
		foreach (string text in propertyList)
		{
			if (text.EndsWith("(R)", StringComparison.CurrentCulture))
			{
				list2.Add(text);
			}
		}
		IDictionary<object, string> dictionary = ((list2.Count == 0) ? null : new Dictionary<object, string>());
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			string dbSchema;
			SqlSession profileDatabaseSqlSession = applicationProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.SetCommandText(dbSchema, "profile_EnumerateUsersForBDCImport");
			sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionId));
			sqlCommand.Parameters.Add(new SqlParameter("@mossJoinAttribute", mossJoinAttribute));
			SqlParameter sqlParameter = new SqlParameter("@beginID", recordId);
			sqlCommand.Parameters.Add(sqlParameter);
			sqlCommand.Parameters.Add(new SqlParameter("@pageSize", pageSize));
			while (true)
			{
				bool flag = true;
				using (SqlDataReader sqlDataReader = profileDatabaseSqlSession.ExecuteReader(sqlCommand))
				{
					int ordinal = sqlDataReader.GetOrdinal("DistinguishedName");
					int ordinal2 = sqlDataReader.GetOrdinal("DN");
					int ordinal3 = sqlDataReader.GetOrdinal("RecordId");
					int ordinal4 = sqlDataReader.GetOrdinal("MossJoinValue");
					while (sqlDataReader.Read())
					{
						flag = false;
						num = sqlDataReader.GetInt64(ordinal3);
						string text2 = sqlDataReader.GetString(ordinal2);
						string distinguishedName = sqlDataReader.GetString(ordinal);
						object value = sqlDataReader.GetValue(ordinal4);
						if (value == null)
						{
							continue;
						}
						if (dictionary != null && !dictionary.ContainsKey(value))
						{
							dictionary.Add(value, text2);
						}
						ProfileChangeData latestBDCData = GetLatestBDCData(text2, distinguishedName, entityName, propertyList, value, val, val2, identifierType, val4, mossJoinfilter, dictionary != null);
						if (latestBDCData != null)
						{
							list.Add(latestBDCData);
							if (list.Count >= pageSize)
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					sqlParameter.Value = checked(num + 1);
					continue;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(73814u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception getting user profiles : {0}.", ex2);
		}
		ProfileChangeDataContainer profileChangeDataContainer = null;
		if (list.Count > 0)
		{
			if (dictionary != null)
			{
				ResolveBDCReferences(applicationProxy, partitionId, mossJoinAttribute, list, list2, dictionary);
			}
			profileChangeDataContainer = new ProfileChangeDataContainer();
			profileChangeDataContainer.ProfileChangeData = list.ToArray();
			profileChangeDataContainer.LastId = num;
		}
		return profileChangeDataContainer;
	}

	private static void ResolveBDCReferences(UserProfileApplicationProxy upaProxy, Guid partitionId, string mossJoinAttribute, IEnumerable<ProfileChangeData> profileChangeDataCollection, IEnumerable<string> referenceProperties, IDictionary<object, string> attrToDN)
	{
		SqlParameter sqlParameter = null;
		SqlParameter sqlParameter2 = null;
		checked
		{
			foreach (ProfileChangeData item in profileChangeDataCollection)
			{
				foreach (string referenceProperty in referenceProperties)
				{
					PropertyChangeData propertyChangeData = item.GetPropertyChangeData(referenceProperty);
					if (propertyChangeData == null)
					{
						continue;
					}
					for (int i = 0; i < propertyChangeData.ValueCollection.Count; i++)
					{
						string value = null;
						if (!attrToDN.TryGetValue(propertyChangeData.ValueCollection[i], out value))
						{
							using SqlCommand sqlCommand = new SqlCommand();
							string dbSchema;
							SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
							sqlCommand.CommandType = CommandType.StoredProcedure;
							sqlCommand.SetCommandText(dbSchema, "ImportExport_GetUserByPropertyValue");
							sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionId));
							sqlCommand.Parameters.Add(new SqlParameter("@mossJoinAttribute", mossJoinAttribute));
							sqlParameter = new SqlParameter("@propertyVal", SqlDbType.Variant);
							sqlCommand.Parameters.Add(sqlParameter);
							sqlParameter2 = new SqlParameter("@distinguishedName", SqlDbType.NVarChar, 2048);
							sqlParameter2.Direction = ParameterDirection.Output;
							sqlCommand.Parameters.Add(sqlParameter2);
							sqlParameter.Value = propertyChangeData.ValueCollection[i];
							try
							{
								profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
								if (sqlParameter2.Value != DBNull.Value)
								{
									value = (string)sqlParameter2.Value;
								}
								attrToDN.Add(propertyChangeData.ValueCollection[i], value);
							}
							catch (SqlException ex)
							{
								ULS.SendTraceTag(1061407u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception resolving BDC reference properties: {0}.", ex);
							}
						}
						if (string.IsNullOrEmpty(value))
						{
							propertyChangeData.ValueCollection.RemoveAt(i);
							i--;
							if (propertyChangeData.ValueCollection.Count == 0)
							{
								item.RemovePropertyChangeData(referenceProperty);
							}
						}
						else
						{
							propertyChangeData.ValueCollection[i] = value;
						}
					}
				}
			}
		}
	}

	private static ProfileChangeData GetLatestBDCData(string dn, string distinguishedName, string entityName, string[] propertyList, object mossJoinAttributeValue, IEntity entity, ILobSystemInstance lobSystemInstance, Type identifierType, IFilterCollection filters, FilterBase mossJoinfilter, bool includeEmptyOnes)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		try
		{
			ProfileChangeData profileChangeData = new ProfileChangeData();
			bool flag = false;
			if (mossJoinfilter == null)
			{
				Identity val = new Identity(Convert.ChangeType(mossJoinAttributeValue, identifierType, CultureInfo.CurrentCulture));
				try
				{
					IEntityInstance val2 = entity.FindSpecific(val, lobSystemInstance);
					if (val2 != null)
					{
						importProperties(val2, profileChangeData, propertyList, fFirstMatch: true);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1698248298u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error calling FindSpecific : {0}.", ex);
					flag = true;
				}
			}
			else
			{
				string text = mossJoinAttributeValue as string;
				if (!string.IsNullOrEmpty(text))
				{
					SetFilterValue(mossJoinfilter, text);
				}
				try
				{
					IEntityInstanceEnumerator val3 = entity.FindFiltered(filters, lobSystemInstance);
					try
					{
						if (val3 != null)
						{
							bool fFirstMatch = true;
							while (((IEnumerator)val3).MoveNext())
							{
								importProperties(((IEnumerator<IEntityInstance>)val3).Current, profileChangeData, propertyList, fFirstMatch);
								fFirstMatch = false;
							}
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1735668578u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error adding FindFiltered results to the profileInstanceEnumerator : {0}.", ex2);
					flag = true;
				}
			}
			if (!flag && (includeEmptyOnes || profileChangeData.HasPropertyChanges))
			{
				profileChangeData.ChangeType = ChangeTypes.Add;
				profileChangeData.DistinguishedName = dn;
				profileChangeData.ObjectClass = entityName;
				PropertyChangeData propertyChangeData = profileChangeData.AddPropertyChangeData("SPS-DistinguishedName", ChangeTypes.None);
				propertyChangeData.ValueCollection.Add(distinguishedName);
				return profileChangeData;
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1735668579u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception getting data from BDC : {0}.", ex3);
		}
		return null;
	}

	private static void importProperties(IEntityInstance profileEntityInstance, ProfileChangeData profileChangeEntry, string[] propertyList, bool fFirstMatch)
	{
		if (profileEntityInstance == null)
		{
			return;
		}
		checked
		{
			foreach (string text in propertyList)
			{
				bool flag = false;
				if (text.Equals("SPS-DistinguishedName"))
				{
					continue;
				}
				string text2 = text;
				if (text2.EndsWith("(M)", StringComparison.CurrentCulture))
				{
					text2 = text.Substring(0, text.Length - "(M)".Length);
					flag = true;
				}
				else if (text2.EndsWith("(R)", StringComparison.CurrentCulture))
				{
					text2 = text.Substring(0, text.Length - "(R)".Length);
				}
				try
				{
					object obj = ((IFieldValueDictionary)profileEntityInstance)[text2];
					if (obj == null)
					{
						continue;
					}
					PropertyChangeData propertyChangeData = profileChangeEntry.AddPropertyChangeData(text, ChangeTypes.Add);
					if (flag)
					{
						if (propertyChangeData.ValueCollection.Count != 0 && !fFirstMatch)
						{
							propertyChangeData.ValueCollection.Add(obj);
							continue;
						}
						propertyChangeData.ValueCollection.Clear();
						propertyChangeData.ValueCollection.Add(obj);
					}
					else if (propertyChangeData.ValueCollection.Count == 0 || fFirstMatch)
					{
						propertyChangeData.ValueCollection.Clear();
						propertyChangeData.ValueCollection.Add(obj);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1698248299u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error calling importProperties : {0}.", ex);
				}
			}
		}
	}

	private static void SetFilterValue(FilterBase filter, string sValue)
	{
		IUserInputFilter val = (IUserInputFilter)(object)((filter is IUserInputFilter) ? filter : null);
		if (val == null || val.ValueCount > 1)
		{
			return;
		}
		WildcardFilter val2 = (WildcardFilter)(object)((filter is WildcardFilter) ? filter : null);
		if (val2 != null)
		{
			((ComparisonFilter)val2).Value = sValue;
			return;
		}
		Type valueType = val.GetValueType();
		ComparisonFilter val3 = (ComparisonFilter)(object)((val is ComparisonFilter) ? val : null);
		if (val3 == null)
		{
			return;
		}
		try
		{
			val3.Value = StringUtils.ChangeType(sValue, valueType, CultureInfo.CurrentCulture);
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(1698248300u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error calling SetFilterValue: {0}.", ex);
		}
		catch (FormatException ex2)
		{
			ULS.SendTraceTag(1698248301u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error calling SetFilterValue: {0}.", ex2);
		}
		catch (OverflowException ex3)
		{
			ULS.SendTraceTag(1698248302u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error calling SetFilterValue: {0}.", ex3);
		}
	}

	[WebMethod]
	public bool UpdateWithProfileChangeData(long importExportId, ProfileChangeData[] profileChangeData)
	{
		if (profileChangeData == null)
		{
			throw new ArgumentNullException("profileChangeData");
		}
		UserProfileApplicationProxy applicationProxy = ProfileManagerInstance.GetApplicationProxy();
		UserProfileApplication userProfileApplication = applicationProxy.UserProfileApplication;
		bool noILMUsed = userProfileApplication.NoILMUsed;
		Guid guid = Guid.Empty;
		if (noILMUsed)
		{
			foreach (ProfileChangeData profileChangeData2 in profileChangeData)
			{
				if (profileChangeData2 == null)
				{
					continue;
				}
				PropertyChangeData propertyChangeData = profileChangeData2.GetPropertyChangeData("DCId");
				if (propertyChangeData != null && propertyChangeData.ValueCollection.Count != 0)
				{
					guid = (Guid)propertyChangeData.ValueCollection[0];
					if (guid != Guid.Empty)
					{
						break;
					}
				}
			}
		}
		Dictionary<Guid, UserProfileADImportFailedItems.Failure> dictionary = new Dictionary<Guid, UserProfileADImportFailedItems.Failure>();
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		int countAdds;
		int countDeletes;
		int countUpdates;
		bool result = UpdateAllProfiles(importExportId, profileChangeData, applicationProxy, dictionary, noILMUsed, list, list2, out countAdds, out countDeletes, out countUpdates);
		if (noILMUsed)
		{
			if (dictionary.Count > 0)
			{
				try
				{
					UserProfileADImportFailedItems.Add(userProfileApplication, guid, dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1083534u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileImportExportService.UpdateWithProfileChangeData: call to UserProfileADImportFailedItems.Add() failed: {0}", ex.ToString());
					throw;
				}
			}
			Dictionary<Guid, UserProfileADImportFailedItems.Failure> dictionary2 = null;
			if (list.Count > 0)
			{
				try
				{
					dictionary2 = UserProfileADImportFailedItems.Remove(userProfileApplication, guid, list, list2.Count > 0);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1083535u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileImportExportService.UpdateWithProfileChangeData: call to UserProfileADImportFailedItems.Remove() failed: {0}", ex2.ToString());
					throw;
				}
			}
			Dictionary<Guid, UserProfileADImportFailedItems.Failure> dictionary3 = new Dictionary<Guid, UserProfileADImportFailedItems.Failure>();
			if (list2.Count > 0 && dictionary2 != null && dictionary2.Count > 0)
			{
				foreach (KeyValuePair<Guid, UserProfileADImportFailedItems.Failure> item in dictionary2)
				{
					if (list2.Contains(item.Key))
					{
						dictionary3.Add(item.Key, item.Value);
					}
				}
				if (dictionary3.Count > 0)
				{
					try
					{
						UserProfileADImportFailedItems.Add(userProfileApplication, guid, dictionary3);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1409489u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileImportExportService.UpdateWithProfileChangeData: second call to UserProfileADImportFailedItems.Add() failed: {0}", ex3.ToString());
						throw;
					}
				}
			}
			try
			{
				UserProfileADImportMappingCollection userProfileADImportMappingCollection = new UserProfileADImportMappingCollection(userProfileApplication);
				userProfileADImportMappingCollection[guid]?.AddProfileExportItems(list, dictionary.ToDictionary((KeyValuePair<Guid, UserProfileADImportFailedItems.Failure> item) => item.Key, (KeyValuePair<Guid, UserProfileADImportFailedItems.Failure> item) => item.Value.ErrorMessage), countAdds, countDeletes, countUpdates);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1083536u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileImportExportService.UpdateWithProfileChangeData: call to UserProfileADImportMap.SetLastItems() failed: {0}", ex4.ToString());
				throw;
			}
		}
		return result;
	}

	private static bool UpdateAllProfiles(long importExportId, ProfileChangeData[] profileChangeData, UserProfileApplicationProxy upaProxy, Dictionary<Guid, UserProfileADImportFailedItems.Failure> failedItemIds, bool isADImport, List<Guid> addedItemIds, List<Guid> modifiedItemIds, out int countAdds, out int countDeletes, out int countUpdates)
	{
		bool allUpdatesSucceeded = true;
		ParallelOptions parallelOptions = new ParallelOptions();
		parallelOptions.MaxDegreeOfParallelism = upaProxy.UserProfileApplication.ProfileImportThreadCount;
		ParallelOptions parallelOptions2 = parallelOptions;
		Guid correlationId = ULS.CorrelationGet();
		int countAdds2 = 0;
		int countDeletes2 = 0;
		int countUpdates2 = 0;
		int num = 0;
		using (new UserProfileApplicationProxyAdminCheckScope(upaProxy))
		{
			while (num < profileChangeData.Length)
			{
				int toExclusiveIndex = GetToExclusiveIndex(profileChangeData, num);
				Parallel.For(num, toExclusiveIndex, parallelOptions2, delegate(int idx)
				{
					ULS.CorrelationCloseExistingAndStartNew(correlationId);
					if (!UpdateSingleProfile(importExportId, isADImport, profileChangeData[idx], upaProxy, failedItemIds, addedItemIds, modifiedItemIds, ref countAdds2, ref countDeletes2, ref countUpdates2))
					{
						allUpdatesSucceeded = false;
					}
				});
				if (allUpdatesSucceeded)
				{
					num = toExclusiveIndex;
					continue;
				}
				break;
			}
		}
		countAdds = countAdds2;
		countDeletes = countDeletes2;
		countUpdates = countUpdates2;
		return allUpdatesSucceeded;
	}

	private static bool UpdateSingleProfile(long importExportId, bool isADImport, ProfileChangeData changeData, UserProfileApplicationProxy upaProxy, Dictionary<Guid, UserProfileADImportFailedItems.Failure> failedItemIds, List<Guid> addedItemIds, List<Guid> modifiedItemIds, ref int countAdds, ref int countDeletes, ref int countUpdates)
	{
		Guid partitionId = Guid.Empty;
		Dictionary<Guid, UserProfileADImportFailedItems.Failure> obj = default(Dictionary<Guid, UserProfileADImportFailedItems.Failure>);
		try
		{
			if (changeData == null)
			{
				return true;
			}
			string objectType = changeData.ObjectClass;
			Guid unifiedGroupId = Guid.Empty;
			if (!TryGetPartitionIdFromChangeData(upaProxy, changeData, out partitionId, out var foundOU) || partitionId == Guid.Empty)
			{
				string text = null;
				if (UserProfileGlobal.IsFlightEnabled(ExpFeatureId.ADImportFailedItemDetails))
				{
					text = GetProfileChangeDataPropertyString(changeData, "TenantDN");
				}
				ULS.SendTraceTag(8245520u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileImportExportService.UpdateWithProfileChangeData: No partitionId found for import of object (DN: {0}, ProfileIdentifier: {1}, TenantDN: {2} ChangeType: {3})", changeData.DistinguishedName, changeData.ProfileIdentifier, text, changeData.ChangeType.ToString());
				if (!SPKillSwitch.IsActivated(DirSyncWrapper.incrementRetryCountInFailedItemsKSId, "09/22/2017", "Increment RetryCount in ADImportFailedItems correctly"))
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(obj = failedItemIds, ref lockTaken);
						if (!failedItemIds.ContainsKey(changeData.ObjectGuid))
						{
							if (!string.IsNullOrEmpty(text))
							{
								failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(string.Format(CultureInfo.InvariantCulture, "Found OU: {0}, unable to determine PartitionID (TenantDN was set)", new object[1] { foundOU.ToString() }), text, changeData.ChangeType));
							}
							else
							{
								failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(string.Format(CultureInfo.InvariantCulture, "Found OU: {0}, unable to determine PartitionID (no TenantDN set)", new object[1] { foundOU.ToString() }), changeData.ProfileIdentifier, changeData.ChangeType));
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				else if (foundOU)
				{
					lock (failedItemIds)
					{
						if (!failedItemIds.ContainsKey(changeData.ObjectGuid))
						{
							if (!string.IsNullOrEmpty(text))
							{
								failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem("Found OU, but unable to determine PartitionID (TenantDN was set)", text, changeData.ChangeType));
							}
							else
							{
								failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem("Found OU, but unable to determine PartitionID (no TenantDN set)", changeData.ProfileIdentifier, changeData.ChangeType));
							}
						}
					}
				}
				return true;
			}
			changeData.RemovePropertyChangeData("TenantDN");
			changeData.RemovePropertyChangeData("PartitionId");
			ULS.SendTraceTag(8245521u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ProfileImportExportService.UpdateWithProfileChangeData: Found partitionId {2} for import of object (DN: {0}, ProfileIdentifier: {1})", changeData.DistinguishedName, changeData.ProfileIdentifier, partitionId);
			long recordId;
			if (isADImport)
			{
				GetProfileIdsFromDNInPartition(upaProxy, partitionId, changeData.DistinguishedName, ref objectType, out recordId, out unifiedGroupId);
			}
			else
			{
				GetProfileIdFromDNInPartition(upaProxy, partitionId, changeData.DistinguishedName, ref objectType, out recordId);
			}
			ChangeTypes changeType = changeData.ChangeType;
			changeData.ObjectClass = objectType;
			ProfileSubtypePropertyManager profileSubtypeProperties = ProfilePropertyManager.Get(upaProxy, partitionId).GetProfileSubtypeProperties("UserProfile");
			List<Guid> obj2 = default(List<Guid>);
			if (recordId <= 0)
			{
				if (changeData.ChangeType == ChangeTypes.Delete)
				{
					DeleteStagedLinks(upaProxy, partitionId, changeData.DistinguishedName);
					if (isADImport)
					{
						if (unifiedGroupId != Guid.Empty)
						{
							ADImportProcessDeleteForUnifiedGroup(upaProxy, unifiedGroupId, partitionId);
						}
						bool lockTaken2 = false;
						try
						{
							Monitor.Enter(obj2 = addedItemIds, ref lockTaken2);
							addedItemIds.Add(changeData.ObjectGuid);
						}
						finally
						{
							if (lockTaken2)
							{
								Monitor.Exit(obj2);
							}
						}
					}
					return true;
				}
				if (changeData.ChangeType == ChangeTypes.Modify)
				{
					if (isADImport)
					{
						bool flag = true;
						if (unifiedGroupId != Guid.Empty)
						{
							if (HasIsDeletedOrIsPublicPropertyChange(changeData, profileSubtypeProperties, out var isDeleted, out var isPublic))
							{
								UpdateUnifiedGroupState(upaProxy, partitionId, changeData.ObjectGuid, unifiedGroupId, isDeleted, isPublic);
							}
							ULS.SendTraceTag(4855775u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Modify: No regular group present, not adding unified group {0} to retry table", unifiedGroupId);
							flag = false;
						}
						if (flag)
						{
							string text2 = "ProfileImportExportService.UpdateWithProfileChangeData: Object to be modified, '" + changeData.DistinguishedName + " (" + changeData.ProfileIdentifier + ")'- is missing. Logging error to force retry as an add.";
							ULS.SendTraceTag(1083530u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, text2);
							lock (failedItemIds)
							{
								if (!failedItemIds.ContainsKey(changeData.ObjectGuid))
								{
									failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(text2, partitionId, changeData.ChangeType));
								}
							}
						}
						lock (addedItemIds)
						{
							addedItemIds.Add(changeData.ObjectGuid);
						}
						if (flag)
						{
							bool lockTaken3 = false;
							try
							{
								Monitor.Enter(obj2 = modifiedItemIds, ref lockTaken3);
								modifiedItemIds.Add(changeData.ObjectGuid);
							}
							finally
							{
								if (lockTaken3)
								{
									Monitor.Exit(obj2);
								}
							}
						}
						return true;
					}
					return false;
				}
			}
			if (changeData.ObjectClass == "contact")
			{
				if (changeData.ChangeType == ChangeTypes.Delete)
				{
					DeleteContact(upaProxy, partitionId, recordId);
				}
				else
				{
					string distinguishedName = null;
					PropertyChangeData propertyChangeData = changeData.GetPropertyChangeData("SPS-DistinguishedName");
					if (propertyChangeData != null && propertyChangeData.ChangeType != ChangeTypes.Delete && propertyChangeData.ValueCollection.Count > 0)
					{
						distinguishedName = (string)propertyChangeData.ValueCollection[0];
					}
					string preferredName = null;
					PropertyChangeData propertyChangeData2 = changeData.GetPropertyChangeData("PreferredName");
					if (propertyChangeData2 != null && propertyChangeData2.ChangeType != ChangeTypes.Delete && propertyChangeData2.ValueCollection.Count > 0)
					{
						preferredName = (string)propertyChangeData2.ValueCollection[0];
					}
					string sourceObjectDN = null;
					PropertyChangeData propertyChangeData3 = changeData.GetPropertyChangeData("SPS-SourceObjectDN");
					if (propertyChangeData3 != null && propertyChangeData3.ChangeType != ChangeTypes.Delete && propertyChangeData3.ValueCollection.Count > 0)
					{
						sourceObjectDN = (string)propertyChangeData3.ValueCollection[0];
					}
					if (!UpdateContact(upaProxy, partitionId, recordId, changeData.DistinguishedName, distinguishedName, changeData.ProfileIdentifier, sourceObjectDN, preferredName))
					{
						if (isADImport)
						{
							string text3 = "ProfileImportExportService.UpdateWithProfileChangeData: Object to be modified, '" + changeData.DistinguishedName + "', - is missing. Logging error to force retry as an add.";
							ULS.SendTraceTag(1439562u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, text3);
							bool lockTaken4 = false;
							try
							{
								Monitor.Enter(obj = failedItemIds, ref lockTaken4);
								if (!failedItemIds.ContainsKey(changeData.ObjectGuid))
								{
									failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(text3, partitionId, changeData.ChangeType));
								}
								return true;
							}
							finally
							{
								if (lockTaken4)
								{
									Monitor.Exit(obj);
								}
							}
						}
						return false;
					}
				}
				return true;
			}
			try
			{
				ULS.SendTraceTag(1664641146u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ProfileImportExportService.UpdateWithProfileChangeData: Begin {0} {1}", changeData.ChangeType, changeData.ProfileIdentifier);
				ProfileManagerBase profileManager = ProfileManagerInstance.GetProfileManager(upaProxy, changeData.ObjectClass, partitionId);
				ProfileBase profileBase = null;
				if (recordId > 0)
				{
					try
					{
						profileBase = profileManager.GetProfile(recordId);
						if (profileBase != null && changeData.ChangeType == ChangeTypes.Add)
						{
							changeData.ChangeType = ChangeTypes.Modify;
						}
					}
					catch (MemberGroupNotFoundException)
					{
						ULS.SendTraceTag(1731229047u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileImportExportService.UpdateWithProfileChangeData: found a DN for a non-existent group {0}.", changeData.DistinguishedName);
					}
					catch (UserNotFoundException)
					{
						ULS.SendTraceTag(1083531u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileImportExportService.UpdateWithProfileChangeData:  found a DN for a non-existent user {0}.", changeData.DistinguishedName);
					}
				}
				switch (changeData.ChangeType)
				{
				case ChangeTypes.Add:
				{
					Interlocked.Increment(ref countAdds);
					Hashtable properties2 = changeData.RetrieveProperties(profileSubtypeProperties);
					if (isADImport && IsUnifiedGroup(changeData, properties2) && ADImportProcessAddForUnifiedGroup(upaProxy, partitionId, changeData, properties2))
					{
						if (!SPKillSwitch.IsActivated(new Guid("77ae93b0-5d14-4d81-8e16-3d83bd2d4dad"), "04/18/2017", "ADImport update Unified Group IsDeleted & IsPublic on create") && HasIsDeletedOrIsPublicPropertyChange(changeData, profileSubtypeProperties, out var isDeleted3, out var isPublic3))
						{
							Guid groupId = GetGroupId(properties2);
							UpdateUnifiedGroupState(upaProxy, partitionId, changeData.ObjectGuid, groupId, isDeleted3, isPublic3);
						}
						break;
					}
					try
					{
						if (ObjectIsPlaceholder(properties2))
						{
							string text5 = $"IsPlaceholderObject is true. Skipping profile (AccountName '{changeData.ProfileIdentifier}').";
							ULS.SendTraceTag(6334080u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, text5);
							throw new ProfileCreationIgnoredException(text5);
						}
						profileBase = profileManager.CreateProfileWithBulkProperties(importExportId, changeData.ProfileIdentifier, properties2);
					}
					catch (ProfileCreationIgnoredException)
					{
						profileBase = null;
						string output = "ProfileImportExportService.UpdateWithProfileChangeData: Profile creation skipped for object with DN = '" + changeData.DistinguishedName + "': profile must be created outside of the import pipeline.";
						ULS.SendTraceTag(2420899u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, output);
						if (upaProxy.UserProfileApplication.ActiveDirectoryImportClearFilteredUserCreationsFromRetries)
						{
							ULS.SendTraceTag(3979086u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ActiveDirectoryImportClearFilteredUserCreationsFromRetries = true, profile creation skipped and entry cleared from failed items for object with DN = '{0}'", changeData.DistinguishedName);
							break;
						}
						return true;
					}
					catch (UserWithSameUPNAlreadyExistsException ex4)
					{
						bool lockTaken6 = false;
						try
						{
							Monitor.Enter(obj = failedItemIds, ref lockTaken6);
							Guid[] failedObjectGuids = ex4.FailedObjectGuids;
							foreach (Guid key in failedObjectGuids)
							{
								if (!failedItemIds.ContainsKey(key))
								{
									failedItemIds.Add(key, UserProfileADImportFailedItems.CreateItem(ex4.Message, partitionId, changeData.ChangeType));
								}
							}
						}
						finally
						{
							if (lockTaken6)
							{
								Monitor.Exit(obj);
							}
						}
					}
					profileBase.BulkPropertiesUpdate(importExportId, properties2, changeData.ProfileIdentifier);
					Utility.AddDNLookupTable(upaProxy, partitionId, profileBase.RecordId, changeData.ObjectClass, changeData.DistinguishedName);
					break;
				}
				case ChangeTypes.Delete:
					Interlocked.Increment(ref countDeletes);
					if (profileBase != null)
					{
						profileBase.RemoveProfile(importExportId);
					}
					else
					{
						Utility.DeleteDNLookupTable(upaProxy, partitionId, recordId, changeData.ObjectClass);
					}
					if (isADImport && unifiedGroupId != Guid.Empty)
					{
						ADImportProcessDeleteForUnifiedGroup(upaProxy, unifiedGroupId, partitionId);
					}
					break;
				case ChangeTypes.Modify:
					Interlocked.Increment(ref countUpdates);
					if (isADImport)
					{
						if (changeType == ChangeTypes.Add && IsUnifiedGroup(changeData, profileSubtypeProperties))
						{
							ULS.SendTraceTag(4855776u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Modify: Incoming change is unified group ADD. Processing as ADD");
							Hashtable properties = changeData.RetrieveProperties(profileSubtypeProperties);
							ADImportProcessAddForUnifiedGroup(upaProxy, partitionId, changeData, properties);
						}
						if (unifiedGroupId != Guid.Empty && HasIsDeletedOrIsPublicPropertyChange(changeData, profileSubtypeProperties, out var isDeleted2, out var isPublic2))
						{
							UpdateUnifiedGroupState(upaProxy, partitionId, changeData.ObjectGuid, unifiedGroupId, isDeleted2, isPublic2);
						}
						if (unifiedGroupId != Guid.Empty && profileBase == null)
						{
							ULS.SendTraceTag(4855777u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "No regular group present, ignoring unified group {0} MODIFY", unifiedGroupId);
							break;
						}
					}
					if (profileBase != null)
					{
						profileBase.BulkPropertiesUpdate(importExportId, changeData.RetrieveProperties(profileSubtypeProperties), changeData.ProfileIdentifier);
						break;
					}
					Utility.DeleteDNLookupTable(upaProxy, partitionId, recordId, changeData.ObjectClass);
					if (isADImport)
					{
						string text4 = "ProfileImportExportService.UpdateWithProfileChangeData: Object to be modified, '" + changeData.DistinguishedName + " (" + changeData.ProfileIdentifier + ")', - is missing. Logging error to force retry as an add.";
						ULS.SendTraceTag(1083532u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, text4);
						bool lockTaken5 = false;
						try
						{
							Monitor.Enter(obj = failedItemIds, ref lockTaken5);
							if (!failedItemIds.ContainsKey(changeData.ObjectGuid))
							{
								failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(text4, partitionId, changeData.ChangeType));
							}
						}
						finally
						{
							if (lockTaken5)
							{
								Monitor.Exit(obj);
							}
						}
						return true;
					}
					return false;
				default:
					throw new NotSupportedException(StringResourceManager.GetString((LocStringId)7261));
				}
				bool lockTaken7 = false;
				try
				{
					Monitor.Enter(obj2 = addedItemIds, ref lockTaken7);
					addedItemIds.Add(changeData.ObjectGuid);
				}
				finally
				{
					if (lockTaken7)
					{
						Monitor.Exit(obj2);
					}
				}
				if (changeType == ChangeTypes.Modify)
				{
					bool lockTaken8 = false;
					try
					{
						Monitor.Enter(obj2 = modifiedItemIds, ref lockTaken8);
						modifiedItemIds.Add(changeData.ObjectGuid);
					}
					finally
					{
						if (lockTaken8)
						{
							Monitor.Exit(obj2);
						}
					}
				}
			}
			catch (PropertyNotDefinedException ex5)
			{
				ULS.SendTraceTag(1764781171u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ProfileImportExportService.UpdateWithProfileChangeData: Property not defined for user {0} - {1}. ", changeData.DistinguishedName, ex5.Message);
			}
			finally
			{
				ULS.SendTraceTag(1664641328u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ProfileImportExportService.UpdateWithProfileChangeData: End {0} {1}", changeData.ChangeType, changeData.ProfileIdentifier);
			}
		}
		catch (Exception ex6)
		{
			if (isADImport)
			{
				ULS.SendTraceTag(1083533u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileImportExportService.UpdateWithProfileChangeData: Uncaught exception for object '{0} ({1})' - {2}. ", changeData.DistinguishedName, changeData.ProfileIdentifier, ex6.ToString());
				bool lockTaken9 = false;
				try
				{
					Monitor.Enter(obj = failedItemIds, ref lockTaken9);
					if (!failedItemIds.ContainsKey(changeData.ObjectGuid))
					{
						if (partitionId != Guid.Empty)
						{
							failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(ex6.ToString(), partitionId, changeData.ChangeType));
						}
						else
						{
							failedItemIds.Add(changeData.ObjectGuid, UserProfileADImportFailedItems.CreateItem(ex6.ToString(), changeData.ProfileIdentifier, changeData.ChangeType));
						}
					}
				}
				finally
				{
					if (lockTaken9)
					{
						Monitor.Exit(obj);
					}
				}
				return true;
			}
			throw;
		}
		return true;
	}

	private static string GetProfileChangeDataPropertyString(ProfileChangeData profile, string propertyName)
	{
		PropertyChangeData propertyChangeData = profile.GetPropertyChangeData(propertyName);
		if (propertyChangeData == null || propertyChangeData.Values == null || propertyChangeData.Values.Length == 0 || propertyChangeData.Values[0] == null)
		{
			ULS.SendTraceTag(19993886u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "GetProfileChangeDataPropertyString: Property change data did not contain '{0}' or it had no or null value.", propertyName);
			return null;
		}
		return (string)propertyChangeData.Values[0];
	}

	private static bool ObjectIsPlaceholder(Hashtable properties)
	{
		if (!(properties["SPO-IsPlaceholder"] is IList<object> { Count: 1 } list) || !(list[0] is bool))
		{
			return false;
		}
		return (bool)list[0];
	}

	private static int GetToExclusiveIndex(ProfileChangeData[] profileChangeData, int startIdx)
	{
		bool flag = true;
		ISet<string> set = new HashSet<string>();
		int i;
		for (i = startIdx; i < profileChangeData.Length; i = checked(i + 1))
		{
			ProfileChangeData profileChangeData2 = profileChangeData[i];
			if (!set.Add(profileChangeData2.DistinguishedName))
			{
				break;
			}
			if (profileChangeData2.ChangeType == ChangeTypes.Delete)
			{
				if (!flag)
				{
					break;
				}
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				if (profileChangeData2.ChangeType == ChangeTypes.Modify)
				{
					PropertyChangeData[] propertyChanges = profileChangeData2.PropertyChanges;
					foreach (PropertyChangeData propertyChangeData in propertyChanges)
					{
						if (propertyChangeData.ChangeType != ChangeTypes.Delete)
						{
							flag = false;
							break;
						}
					}
				}
				else
				{
					flag = false;
				}
				if (!flag && i > startIdx)
				{
					break;
				}
			}
		}
		return i;
	}

	private static string PackPropertyList(CorePropertyManager coreProperties, string[] propertyList)
	{
		if (propertyList == null)
		{
			throw new ArgumentNullException("propertyList");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in propertyList)
		{
			if (string.IsNullOrEmpty(text) || string.CompareOrdinal(text, "domain") == 0)
			{
				continue;
			}
			string text2 = text;
			if (string.CompareOrdinal(text2, "UserName") == 0)
			{
				text2 = "SPS-SavedAccountName";
			}
			else if (string.CompareOrdinal(text2, "SID") == 0)
			{
				text2 = "SPS-SavedSID";
			}
			try
			{
				CoreProperty propertyByName = coreProperties.GetPropertyByName(text2);
				if (propertyByName == null)
				{
					ULS.SendTraceTag(1718513208u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "This property was requested for delta import but doesn't exist: {0}.", text2);
					continue;
				}
				stringBuilder.Append(propertyByName.PropertyID);
			}
			catch (PropertyNotDefinedException)
			{
				ULS.SendTraceTag(1718760822u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "This property was requested for delta import but doesn't exist: {0}.", text2);
				continue;
			}
			if (stringBuilder.Length > 4000)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)7262), "propertyList");
			}
			stringBuilder.Append(';');
		}
		if (stringBuilder.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7263), "propertyList");
		}
		stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		return stringBuilder.ToString();
	}

	private static object ConvertPropertyValue(PropertyDataTypeCollection propertyDataTypes, CoreProperty prop, object value)
	{
		if (value == null)
		{
			return null;
		}
		if (prop.IsTaxonomic)
		{
			TermSet termSet = prop.TermSet;
			if (termSet == null)
			{
				termSet = prop.UserProfileApplicationProxy.GetTaxonomySession(prop.PartitionID).DefaultKeywordsTermStore.KeywordsTermSet;
			}
			return termSet?.GetTerm((Guid)value)?.Name;
		}
		PropertyDataType propertyDataType = propertyDataTypes[prop.Type];
		if (propertyDataType.IsPerson)
		{
			return ProfileChangeData.GetDNFromAccountName(prop.UserProfileApplicationProxy, prop.PartitionID, value.ToString());
		}
		return value;
	}

	private static bool TryGetPartitionIdFromChangeData(UserProfileApplicationProxy upaProxy, ProfileChangeData profileChangeData, out Guid partitionId, out bool foundOU)
	{
		if (!upaProxy.IsHosted)
		{
			partitionId = SPServiceApplicationUtilities.DefaultPartitionId;
			foundOU = true;
			ULS.SendTraceTag(8245522u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): UPA Proxy is not hosted, so returning default partition ID {1}.", upaProxy.AppID, partitionId);
			return true;
		}
		ULS.SendTraceTag(8245523u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): UPA Proxy is hosted, will attempt to parse OU from profile change data and determine the partition ID from it.", upaProxy.AppID);
		partitionId = Guid.Empty;
		foundOU = false;
		string text = string.Empty;
		string[] array = new string[2] { "SPS-DistinguishedName", "TenantDN" };
		foreach (string text2 in array)
		{
			ULS.SendTraceTag(8245524u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Parsing OU from '{1}'.", upaProxy.AppID, text2);
			PropertyChangeData propertyChangeData = profileChangeData.GetPropertyChangeData(text2);
			if (propertyChangeData == null || propertyChangeData.Values == null || propertyChangeData.Values.Length == 0 || propertyChangeData.Values[0] == null)
			{
				ULS.SendTraceTag(8245525u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Property change data did not contain '{1}' or it had no or null value.", upaProxy.AppID, text2);
				continue;
			}
			string text3 = (string)propertyChangeData.Values[0];
			ULS.SendTraceTag(8245526u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Property change data contains value for '{1}': '{2}'.", upaProxy.AppID, text2, text3);
			Match match = UserProfileGlobal.regExForUnescapedOU.Match(text3);
			if (match.Success)
			{
				text = match.Groups[1].Value;
				ULS.SendTraceTag(8245527u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Successfully parsed OU: '{1}'.", upaProxy.AppID, text);
			}
			else
			{
				ULS.SendTraceTag(8245528u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Property value not in a supported format, unable to parse out OU.", upaProxy.AppID);
			}
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			foundOU = true;
			if (upaProxy.TryGetPartitionIDFromSynchronizationOU(text, out partitionId))
			{
				ULS.SendTraceTag(8245529u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Returning partition ID '{1}'.", upaProxy.AppID, partitionId);
				return true;
			}
		}
		if (profileChangeData.ChangeType == ChangeTypes.Delete && UserProfileGlobal.ShouldProcessFailedDeletions())
		{
			ULS.SendTraceTag(19764631u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData. PropertyName: PartitionId.");
			PropertyChangeData propertyChangeData2 = profileChangeData.GetPropertyChangeData("PartitionId");
			if (propertyChangeData2 == null || propertyChangeData2.Values == null || propertyChangeData2.Values.Length == 0 || propertyChangeData2.Values[0] == null)
			{
				ULS.SendTraceTag(19764632u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData. Property change data did not contain 'PartitionId' or it had no or null value.");
				return false;
			}
			partitionId = (Guid)propertyChangeData2.Values[0];
			ULS.SendTraceTag(19764633u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData: Property change data contains value for 'PartitionId': '{0}'.", partitionId);
			return true;
		}
		ULS.SendTraceTag(8245530u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "TryGetPartitionIdFromChangeData(UPAProxy AppID {0}): Failed to determine partition ID. Returning empty ID.", upaProxy.AppID);
		return false;
	}

	private static void GetProfileIdFromDNInPartition(UserProfileApplicationProxy upaProxy, Guid partitionId, string distinguishedName, ref string objectType, out long recordId)
	{
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "profile_GetRecordIdFromDNInPartition");
		sqlCommand.Parameters.Add("@correlationId", SqlDbType.UniqueIdentifier).Value = ULS.CorrelationGet();
		sqlCommand.Parameters.Add("@DistinguishedName", SqlDbType.NVarChar, 2048).Value = distinguishedName;
		sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = partitionId;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@recordId", SqlDbType.BigInt);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@objectType", SqlDbType.NVarChar, 20);
		sqlParameter2.Direction = ParameterDirection.Output;
		try
		{
			profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
			if (sqlParameter.Value == DBNull.Value)
			{
				recordId = 0L;
			}
			else
			{
				recordId = (long)sqlParameter.Value;
				if (recordId <= 0)
				{
					recordId = 0L;
				}
			}
			if (recordId <= 0)
			{
				return;
			}
			string text = (string)sqlParameter2.Value;
			if (!string.IsNullOrEmpty(objectType))
			{
				if (!string.Equals(objectType, text, StringComparison.OrdinalIgnoreCase))
				{
					throw new UserProfileException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Exception_UserProfileManager_cs23"), new object[1] { objectType }));
				}
			}
			else
			{
				objectType = text;
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(8245531u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "GetProfileIdFromDNInPartition Exception: {0}", ex);
			throw new UserProfileException(StringResourceManager.GetString("Exception_UserProfileManager_cs21"));
		}
	}

	private static void DeleteStagedLinks(UserProfileApplicationProxy upaProxy, Guid partitionId, string distinguishedName)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@DistinguishedName", SqlDbType.NVarChar, 400).Value = distinguishedName;
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
		sqlCommand.SetCommandText(dbSchema, "ImportExport_DeleteStagedLinks");
		try
		{
			profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1451412u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "DeleteStagedLinks() Exception: {0}", ex);
			throw new UserProfileException(StringResourceManager.GetString("Exception_UserProfileManager_cs20"));
		}
	}

	private static void GetContactData(UserProfileApplicationProxy upaProxy, Guid partitionId, long contactId, ProfileChangeData profileChangeEntry)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "profile_GetContactEntry");
		sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionId));
		sqlCommand.Parameters.Add(new SqlParameter("@ContactID", contactId));
		using SqlDataReader sqlDataReader = profileDatabaseSqlSession.ExecuteReader(sqlCommand);
		int ordinal = sqlDataReader.GetOrdinal("ProfileID");
		int ordinal2 = sqlDataReader.GetOrdinal("SourceObjectDN");
		int ordinal3 = sqlDataReader.GetOrdinal("PreferredName");
		int ordinal4 = sqlDataReader.GetOrdinal("DN");
		if (!sqlDataReader.Read())
		{
			return;
		}
		if (!sqlDataReader.IsDBNull(ordinal4))
		{
			PropertyChangeData propertyChangeData = profileChangeEntry.AddPropertyChangeData("SPS-DistinguishedName", ChangeTypes.Add);
			propertyChangeData.ValueCollection.Add(sqlDataReader.GetString(ordinal4));
		}
		if (!sqlDataReader.IsDBNull(ordinal))
		{
			string text = sqlDataReader.GetString(ordinal);
			string domainFromAccountName = ProfileChangeData.GetDomainFromAccountName(text);
			PropertyChangeData propertyChangeData;
			if (!string.IsNullOrEmpty(domainFromAccountName))
			{
				propertyChangeData = profileChangeEntry.AddPropertyChangeData("domain", ChangeTypes.Add);
				propertyChangeData.ValueCollection.Add(domainFromAccountName);
				text = text.Substring(checked(domainFromAccountName.Length + 1));
			}
			propertyChangeData = profileChangeEntry.AddPropertyChangeData("UserName", ChangeTypes.Add);
			propertyChangeData.ValueCollection.Add(text);
		}
		if (!sqlDataReader.IsDBNull(ordinal2))
		{
			PropertyChangeData propertyChangeData = profileChangeEntry.AddPropertyChangeData("SPS-SourceObjectDN", ChangeTypes.Add);
			propertyChangeData.ValueCollection.Add(sqlDataReader.GetString(ordinal2));
		}
		if (!sqlDataReader.IsDBNull(ordinal3))
		{
			PropertyChangeData propertyChangeData = profileChangeEntry.AddPropertyChangeData("PreferredName", ChangeTypes.Add);
			propertyChangeData.ValueCollection.Add(sqlDataReader.GetString(ordinal3));
		}
	}

	private static bool UpdateContact(UserProfileApplicationProxy upaProxy, Guid partitionId, long contactID, string DN, string distinguishedName, string profileId, string sourceObjectDN, string preferredName)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "profile_UpdateDNContactEntry");
		sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = partitionId;
		sqlCommand.Parameters.Add("@correlationId", SqlDbType.UniqueIdentifier).Value = ULS.CorrelationGet();
		if (contactID > 0)
		{
			sqlCommand.Parameters.Add("@contactID", SqlDbType.BigInt).Value = contactID;
		}
		else
		{
			sqlCommand.Parameters.Add("@DN", SqlDbType.NVarChar, 2048).Value = DN;
		}
		if (!string.IsNullOrEmpty(profileId))
		{
			sqlCommand.Parameters.Add("@ProfileId", SqlDbType.NVarChar, 400).Value = profileId;
		}
		if (!string.IsNullOrEmpty(distinguishedName))
		{
			sqlCommand.Parameters.Add("@DistinguishedName", SqlDbType.NVarChar, 2048).Value = distinguishedName;
		}
		if (!string.IsNullOrEmpty(sourceObjectDN))
		{
			sqlCommand.Parameters.Add("@SourceObjectDN", SqlDbType.NVarChar, 2048).Value = sourceObjectDN;
		}
		if (!string.IsNullOrEmpty(preferredName))
		{
			sqlCommand.Parameters.Add("@PreferredName", SqlDbType.NVarChar, 256).Value = preferredName;
		}
		SqlParameter sqlParameter = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter);
		try
		{
			profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
			return (int)sqlParameter.Value switch
			{
				0 => true, 
				2 => false, 
				-2 => throw new InvalidOperationException("More than one DN specified for the same profile."), 
				_ => throw new InvalidOperationException(), 
			};
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1439563u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "UserProfileManager.UpdateDNLookupTable() Exception: {0}", ex);
			throw new UserProfileException(StringResourceManager.GetString("Exception_UserProfileManager_cs20"));
		}
	}

	private static void DeleteContact(UserProfileApplicationProxy upaProxy, Guid partitionId, long contactID)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "profile_DeleteContactEntry");
		sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionId));
		sqlCommand.Parameters.Add(new SqlParameter("@contactID", contactID));
		profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
	}

	private static void OverrideThrottleRuleToMax(IMetadataCatalog catalog)
	{
		if (catalog != null)
		{
			ILoadController loadController = catalog.GetLoadController();
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)1, (ThrottleType)1);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)1, (ThrottleType)4);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)2, (ThrottleType)2);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)2, (ThrottleType)4);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)3, (ThrottleType)2);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)3, (ThrottleType)4);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)0, (ThrottleType)3);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)4, (ThrottleType)1);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)4, (ThrottleType)2);
			OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)4, (ThrottleType)3);
		}
	}

	private static void OverrideThrottleRuleToMaxInThrottleScope(ILoadController loadController, ThrottleScope throttleScope, ThrottleType throttleType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (loadController.IsThrottleRuleEnabled(throttleScope, throttleType))
		{
			int throttleRuleMax = loadController.GetThrottleRuleMax(throttleScope, throttleType);
			loadController.OverrideThrottleRuleDefault(throttleScope, throttleType, throttleRuleMax);
		}
	}

	private static bool ADImportProcessAddForUnifiedGroup(UserProfileApplicationProxy upaProxy, Guid partitionId, ProfileChangeData profile, Hashtable properties)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ADImportProcessAddForUnifiedGroup", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (!IsUnifiedGroup(properties))
			{
				return false;
			}
			Guid groupId = GetGroupId(properties);
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ADImportProcessAddForUnifiedGroup", TaggingUtilities.ReserveTag(6333057u), TaggingUtilities.ReserveTag(6333058u), TaggingUtilities.ReserveTag(6333059u), (SPLogType)1, new Dictionary<string, object> { { "GroupId", groupId } });
			try
			{
				_ = upaProxy.UserProfileApplication;
				ULS.SendTraceTag(4855779u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ADImportProcessAddForUnifiedGroup: adding as unified group {0}.", profile.DistinguishedName);
				CreateUnifiedGroup(upaProxy, partitionId, profile.ObjectGuid, properties);
				sPReliabilityMonitor.Success(new Dictionary<string, object> { { "GroupId", groupId } });
				return true;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6333062u), ex, new Dictionary<string, object> { { "GroupId", groupId } });
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void ADImportProcessDeleteForUnifiedGroup(UserProfileApplicationProxy upaProxy, Guid groupId, Guid partitionId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ADImportDeleteUnifiedGroup", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			_ = upaProxy.UserProfileApplication;
			ULS.SendTraceTag(4855809u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ADImportProcessDeleteForUnifiedGroup: deleting unified group {0}.", groupId);
			DeleteUnifiedGroupIfExists(upaProxy, groupId, partitionId);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool IsUnifiedGroup(ProfileChangeData profile, ProfileSubtypePropertyManager userSubtypeProperties)
	{
		bool result = false;
		if (string.Equals(profile.ObjectClass, "group", StringComparison.OrdinalIgnoreCase))
		{
			Hashtable properties = profile.RetrieveProperties(userSubtypeProperties);
			result = IsUnifiedGroup(properties);
		}
		return result;
	}

	private static bool HasIsDeletedOrIsPublicPropertyChange(ProfileChangeData profile, ProfileSubtypePropertyManager profileSubtypeProperties, out bool? isDeleted, out bool? isPublic)
	{
		isDeleted = null;
		isPublic = null;
		bool result = false;
		if (string.Equals(profile.ObjectClass, "group", StringComparison.OrdinalIgnoreCase))
		{
			Hashtable hashtable = profile.RetrieveProperties(profileSubtypeProperties);
			if (hashtable != null && hashtable.ContainsKey("IsDeleted") && hashtable["IsDeleted"] is IList<object> { Count: >0 } list)
			{
				isDeleted = (bool)list[0];
				result = true;
			}
			if (hashtable != null && hashtable.ContainsKey("IsPublic") && hashtable["IsPublic"] is IList<object> { Count: >0 } list2)
			{
				isPublic = (bool)list2[0];
				result = true;
			}
		}
		return result;
	}

	private static bool IsUnifiedGroup(ProfileChangeData profile, Hashtable properties)
	{
		bool result = false;
		if (string.Equals(profile.ObjectClass, "group", StringComparison.OrdinalIgnoreCase))
		{
			result = IsUnifiedGroup(properties);
		}
		return result;
	}

	private static bool IsUnifiedGroup(Hashtable properties)
	{
		bool result = false;
		if (properties != null && properties.ContainsKey("IsUnifiedGroup") && properties["IsUnifiedGroup"] is IList<object> { Count: >0 } list)
		{
			result = (bool)list[0];
		}
		return result;
	}

	private static Guid GetGroupId(Hashtable properties)
	{
		Guid result = Guid.Empty;
		if (properties != null && properties.Contains("msOnline-ObjectID") && properties["msOnline-ObjectID"] != null)
		{
			List<object> list = (List<object>)properties["msOnline-ObjectID"];
			if (list.Count > 0)
			{
				result = (Guid)list[0];
			}
			else
			{
				ULS.SendTraceTag(4855812u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error extracting MSOnlineObjectId from properties");
			}
		}
		return result;
	}

	private static string GetPreferredDataLocation(Hashtable properties)
	{
		string result = null;
		if (properties != null && properties.Contains("PreferredDataLocation") && properties["PreferredDataLocation"] != null)
		{
			List<object> list = (List<object>)properties["PreferredDataLocation"];
			if (list.Count > 0)
			{
				result = (string)list[0];
			}
		}
		return result;
	}

	private static Guid GetTenantInstanceId(UserProfileApplicationProxy upaProxy, Guid partitionId, Guid groupId, Hashtable properties)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			SPServiceContext val = SPServiceContext.GetContext(upaProxy.ServiceApplicationProxyGroup, new SPSiteSubscriptionIdentifier(partitionId));
			SPServiceContextScope val2 = new SPServiceContextScope(val);
			try
			{
				return GetTenantInstanceIdInContext(partitionId, groupId, properties);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		return GetTenantInstanceIdInContext(partitionId, groupId, properties);
	}

	private static Guid GetTenantInstanceIdInContext(Guid partitionId, Guid groupId, Hashtable properties)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		string preferredDataLocation = GetPreferredDataLocation(properties);
		DirectorySession val = new DirectorySession((DirectorySessionOptions)262144);
		val.PreferredDataLocation = preferredDataLocation;
		GroupRequestSchema val2 = new GroupRequestSchema((GroupType)1);
		((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.TenantInstanceId);
		Group val3 = val.GetGroup(groupId, val2);
		if (val3 == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "[ADImport] Getting unified group [groupId={0}, partitionId={1}] from FBI returns null. Cause might be: after the group is deleted from FBI, ADImport tries syncing it to UPA before it's cleaned in SPODS.", new object[2] { groupId, partitionId });
			ULS.SendTraceTag(34710670u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text);
			throw new UnifiedGroupNotFoundException(text);
		}
		return val3.TenantInstanceId;
	}

	private static void CreateUnifiedGroup(UserProfileApplicationProxy upaProxy, Guid partitionId, Guid localDirectoryObjectId, Hashtable properties)
	{
		Guid groupId = GetGroupId(properties);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateUnifiedGroup", TaggingUtilities.ReserveTag(6333063u), TaggingUtilities.ReserveTag(6333064u), TaggingUtilities.ReserveTag(6333065u), (SPLogType)1, new Dictionary<string, object> { { "GroupId", groupId } });
		try
		{
			ULS.SendTraceTag(4855813u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Creating unified group with id {0}, localDirectoryObjectId {1}", groupId, localDirectoryObjectId);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				string commandText = "UpdateUnifiedGroupWithQueueNoProvision_Identity";
				string dbSchema;
				SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.SetCommandText(dbSchema, commandText);
				sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = partitionId;
				sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = groupId;
				sqlCommand.Parameters.Add("@LocalDirectoryObjectId ", SqlDbType.UniqueIdentifier).Value = localDirectoryObjectId;
				sqlCommand.Parameters.Add("@SiteAction ", SqlDbType.TinyInt).Value = 0;
				sqlCommand.Parameters.Add("@Version", SqlDbType.Timestamp).Value = DBNull.Value;
				sqlCommand.Parameters.Add("@NewVersion", SqlDbType.Timestamp).Value = DBNull.Value;
				sqlCommand.Parameters.Add("@LastModifiedTime", SqlDbType.DateTime).Value = DBNull.Value;
				sqlCommand.Parameters.Add("@correlationId", SqlDbType.UniqueIdentifier).Value = ULS.CorrelationGet();
				sqlCommand.Parameters.Add("@Source", SqlDbType.Bit).Value = 1;
				SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add(sqlParameter);
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add("Name", typeof(string));
				dataTable.Columns.Add("ValueType", typeof(string));
				dataTable.Columns.Add("Value", typeof(string));
				if (UserProfileGlobal.IsFlightEnabled(ExpFeatureId.FederatedDirectoryXGeoUnifiedGroups))
				{
					string text = GetTenantInstanceId(upaProxy, partitionId, groupId, properties).ToString();
					dataTable.Rows.Add("TenantInstanceId", "uniqueidentifier", text);
				}
				SqlParameter sqlParameter2 = sqlCommand.Parameters.AddWithValue("@Values", dataTable);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				SqlParameter sqlParameter3 = null;
				SqlParameter sqlParameter4 = null;
				sqlParameter3 = sqlCommand.Parameters.Add("@CreatedSiteActionItemId", SqlDbType.BigInt);
				sqlParameter3.Direction = ParameterDirection.Output;
				sqlParameter4 = sqlCommand.Parameters.Add("@CreatedNotificationItemId", SqlDbType.BigInt);
				sqlParameter4.Direction = ParameterDirection.Output;
				try
				{
					profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
					int num = (int)sqlParameter.Value;
					if (num < 0)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Error creating unified group with id {0} localDirectoryObjectId {1}: stored procedure return code of {2}.", new object[3] { groupId, localDirectoryObjectId, num });
						ULS.SendTraceTag(4855814u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text2);
						throw new InvalidOperationException(text2);
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(4855815u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error creating Group with id {0} localDirectoryObjectId {1}: Error {2}.", groupId, localDirectoryObjectId, ex.ToString());
					throw;
				}
			}
			sPReliabilityMonitor.Success(new Dictionary<string, object> { { "GroupId", groupId } });
			ULS.SendTraceTag(4855816u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Successfully created unified group with id {0} localDirectoryObjectId {1}", groupId, localDirectoryObjectId);
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6333066u), ex2, new Dictionary<string, object> { { "GroupId", groupId } });
			throw;
		}
	}

	private static void UpdateUnifiedGroupState(UserProfileApplicationProxy upaProxy, Guid partitionId, Guid localDirectoryObjectId, Guid groupId, bool? isDeleted, bool? isPublic)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateUnifiedGroupState", TaggingUtilities.ReserveTag(19268816u), TaggingUtilities.ReserveTag(19268817u), TaggingUtilities.ReserveTag(19268818u), (SPLogType)1, new Dictionary<string, object> { { "GroupId", groupId } });
		try
		{
			ULS.SendTraceTag(19268819u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Calling UpdateUnifiedGroupState for unified group with id {0}, localDirectoryObjectId {1}", groupId, localDirectoryObjectId);
			string commandText = "UpdateUnifiedGroupState_Identity";
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				string dbSchema;
				SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.SetCommandText(dbSchema, commandText);
				sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = partitionId;
				sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = groupId;
				sqlCommand.Parameters.Add("@LocalDirectoryObjectId", SqlDbType.UniqueIdentifier).Value = localDirectoryObjectId;
				if (isDeleted.HasValue)
				{
					sqlCommand.Parameters.Add("@IsDeleted", SqlDbType.Bit).Value = isDeleted.Value;
				}
				if (isPublic.HasValue)
				{
					sqlCommand.Parameters.Add("@IsPublic", SqlDbType.Bit).Value = isPublic.Value;
				}
				SqlParameter sqlParameter = null;
				sqlParameter = sqlCommand.Parameters.Add("@CreatedItemId", SqlDbType.BigInt);
				sqlParameter.Direction = ParameterDirection.Output;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("returnVal", SqlDbType.Int);
				sqlParameter2.Direction = ParameterDirection.ReturnValue;
				try
				{
					profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
					int num = (int)sqlParameter2.Value;
					if (num != 0)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "Error adding [Operation={0}] for tenant [Id={1}] unified group [Id={2}]: {3}.", 5, partitionId, groupId, num);
						ULS.SendTraceTag(19268820u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text);
						throw new InvalidOperationException(text);
					}
				}
				catch (SqlException ex)
				{
					if (ex.Number != 2627)
					{
						throw;
					}
					ULS.SendTraceTag(19268821u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "[Operation={0}] for tenant [Id={1}] unified group [Id={2}] is already in queue.", 5, partitionId, groupId);
				}
			}
			sPReliabilityMonitor.Success(new Dictionary<string, object> { { "GroupId", groupId } });
			ULS.SendTraceTag(19268822u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Successfully updated state for unified group with id {0} localDirectoryObjectId {1}", groupId, localDirectoryObjectId);
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19268823u), ex2, new Dictionary<string, object> { { "GroupId", groupId } });
			throw;
		}
	}

	private static void DeleteUnifiedGroupIfExists(UserProfileApplicationProxy upaProxy, Guid groupId, Guid partitionId)
	{
		ULS.SendTraceTag(4855817u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Trying to delete unified group '{0}'", groupId);
		using SqlCommand sqlCommand = new SqlCommand();
		string commandText = "RemoveUnifiedGroupWithQueue_Identity";
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, commandText);
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = partitionId;
		sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = groupId;
		sqlCommand.Parameters.Add("@correlationId", SqlDbType.UniqueIdentifier).Value = ULS.CorrelationGet();
		SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = null;
		sqlParameter2 = sqlCommand.Parameters.Add("@CreatedSiteActionItemId", SqlDbType.BigInt);
		sqlParameter2.Direction = ParameterDirection.Output;
		try
		{
			profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
			int num = (int)sqlParameter.Value;
			if (num < 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Error deleting unified group {0}: stored procedure return code of {1}.", new object[2] { groupId, num });
				ULS.SendTraceTag(4855818u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text);
				throw new InvalidOperationException(text);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4855819u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error deleting Group {0}: Error {1}.", groupId, ex.ToString());
			throw;
		}
	}

	private static void GetProfileIdsFromDNInPartition(UserProfileApplicationProxy upaProxy, Guid partitionId, string distinguishedName, ref string objectType, out long recordId, out Guid unifiedGroupId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetProfileIdsFromDNInPartition", 2000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			recordId = 0L;
			unifiedGroupId = Guid.Empty;
			string dbSchema;
			SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionId, out dbSchema);
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.SetCommandText(dbSchema, "GetProfileIdentifiersFromDNInPartition");
			sqlCommand.Parameters.Add("@correlationId", SqlDbType.UniqueIdentifier).Value = ULS.CorrelationGet();
			sqlCommand.Parameters.Add("@DistinguishedName", SqlDbType.NVarChar, 2048).Value = distinguishedName;
			sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = partitionId;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@recordId", SqlDbType.BigInt);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@unifiedGroupId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@objectType", SqlDbType.NVarChar, 20);
			sqlParameter3.Direction = ParameterDirection.Output;
			try
			{
				profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
				if (sqlParameter.Value == DBNull.Value)
				{
					recordId = 0L;
				}
				else
				{
					recordId = (long)sqlParameter.Value;
					if (recordId <= 0)
					{
						recordId = 0L;
					}
				}
				if (sqlParameter2.Value == DBNull.Value)
				{
					unifiedGroupId = Guid.Empty;
				}
				else
				{
					unifiedGroupId = (Guid)sqlParameter2.Value;
					ULS.SendTraceTag(8245532u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "GetProfileIdsFromDNInPartition Retrieved id {0} for unified group {1}", unifiedGroupId, distinguishedName);
				}
				if (recordId <= 0 && !(unifiedGroupId != Guid.Empty))
				{
					return;
				}
				string text = (string)sqlParameter3.Value;
				if (!string.IsNullOrEmpty(objectType))
				{
					if (!string.Equals(objectType, text, StringComparison.OrdinalIgnoreCase))
					{
						throw new UserProfileException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Exception_UserProfileManager_cs23"), new object[1] { objectType }));
					}
				}
				else
				{
					objectType = text;
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(8245533u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "GetProfileIdsFromDNInPartition Exception: {0}", ex);
				throw new UserProfileException(StringResourceManager.GetString("Exception_UserProfileManager_cs21"));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
