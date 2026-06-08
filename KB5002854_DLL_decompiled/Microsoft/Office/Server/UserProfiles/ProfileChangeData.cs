using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileChangeData
{
	private string m_profileId;

	private string m_distinguishedName;

	private Guid m_objectGuid;

	private IDictionary<string, PropertyChangeData> m_propertyChanges = new Dictionary<string, PropertyChangeData>();

	private string m_strObjectClass;

	private ChangeTypes m_changeType;

	public string ProfileIdentifier
	{
		get
		{
			return m_profileId;
		}
		set
		{
			m_profileId = value;
		}
	}

	public string DistinguishedName
	{
		get
		{
			return m_distinguishedName;
		}
		set
		{
			m_distinguishedName = value;
		}
	}

	public Guid ObjectGuid
	{
		get
		{
			return m_objectGuid;
		}
		set
		{
			m_objectGuid = value;
		}
	}

	public string ObjectClass
	{
		get
		{
			return m_strObjectClass;
		}
		set
		{
			m_strObjectClass = value;
		}
	}

	public PropertyChangeData[] PropertyChanges
	{
		get
		{
			PropertyChangeData[] array = new PropertyChangeData[m_propertyChanges.Count];
			m_propertyChanges.Values.CopyTo(array, 0);
			return array;
		}
		set
		{
			m_propertyChanges.Clear();
			if (value == null)
			{
				return;
			}
			foreach (PropertyChangeData propertyChangeData in value)
			{
				if (m_propertyChanges.ContainsKey(propertyChangeData.Name))
				{
					throw new InvalidOperationException("Multiple change requests per property are not allowed");
				}
				m_propertyChanges.Add(propertyChangeData.Name, propertyChangeData);
			}
		}
	}

	public ChangeTypes ChangeType
	{
		get
		{
			return m_changeType;
		}
		set
		{
			m_changeType = value;
		}
	}

	internal bool HasPropertyChanges => m_propertyChanges.Count > 0;

	public ProfileChangeData()
	{
	}

	internal ProfileChangeData(string dn, string objectClass, ChangeTypes changeType)
	{
		DistinguishedName = dn;
		ObjectClass = objectClass;
		ChangeType = changeType;
	}

	internal PropertyChangeData GetPropertyChangeData(string propertyName)
	{
		m_propertyChanges.TryGetValue(propertyName, out var value);
		return value;
	}

	internal void RemovePropertyChangeData(string propertyName)
	{
		m_propertyChanges.Remove(propertyName);
	}

	internal PropertyChangeData AddPropertyChangeData(string propertyName, ChangeTypes changeType)
	{
		if (ChangeType == ChangeTypes.Add)
		{
			switch (changeType)
			{
			case ChangeTypes.Delete:
				return null;
			case ChangeTypes.Modify:
				changeType = ChangeTypes.Add;
				break;
			}
		}
		else if (ChangeType == ChangeTypes.Delete)
		{
			return null;
		}
		PropertyChangeData value = null;
		if (m_propertyChanges.TryGetValue(propertyName, out value))
		{
			if (value.ChangeType == changeType)
			{
				return value;
			}
			return null;
		}
		value = new PropertyChangeData(propertyName, changeType);
		m_propertyChanges.Add(propertyName, value);
		return value;
	}

	internal Hashtable RetrieveProperties(ProfileSubtypePropertyManager userSubtypeProperties)
	{
		Hashtable hashtable = new Hashtable();
		if (userSubtypeProperties == null)
		{
			return hashtable;
		}
		if (ChangeType != ChangeTypes.Delete)
		{
			foreach (KeyValuePair<string, PropertyChangeData> propertyChange in m_propertyChanges)
			{
				if (!(ObjectClass == "user") || userSubtypeProperties.GetPropertyByName(propertyChange.Key) != null)
				{
					if ((ChangeType == ChangeTypes.Modify && propertyChange.Value.ChangeType == ChangeTypes.Add) || (propertyChange.Value.ChangeType == ChangeTypes.Delete && propertyChange.Value.ValueCollection.Count > 0))
					{
						throw new InvalidOperationException("Adds and deletes of single values are not supported.");
					}
					hashtable.Add(propertyChange.Key, propertyChange.Value.ValueCollection);
				}
			}
		}
		return hashtable;
	}

	private static string TryGetSavedUserName(ProfileBase profile)
	{
		if (profile.ProfileType != ProfileType.User)
		{
			return null;
		}
		string result = null;
		try
		{
			UserProfile userProfile = profile as UserProfile;
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("SPS-SavedAccountName");
			if (profileValueCollection != null)
			{
				result = profileValueCollection.Value as string;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1681469806u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception while getting SavedUserName '{0}'.", ex);
		}
		return result;
	}

	private static byte[] TryGetSavedSID(ProfileBase profile)
	{
		if (profile.ProfileType != ProfileType.User)
		{
			return null;
		}
		byte[] result = null;
		try
		{
			UserProfile userProfile = profile as UserProfile;
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("SPS-SavedSID");
			if (profileValueCollection != null)
			{
				result = profileValueCollection.Value as byte[];
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1681469807u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception while getting SavedSID '{0}'.", ex);
		}
		return result;
	}

	internal static string GetDomainFromAccountName(string accountName)
	{
		if (!string.IsNullOrEmpty(accountName))
		{
			int num = accountName.IndexOf('\\');
			if (num < 0)
			{
				num = accountName.IndexOf(':');
			}
			if (num >= 0)
			{
				return accountName.Substring(0, num);
			}
		}
		return null;
	}

	internal void Initialize(ProfileBase profile, string[] propertyList)
	{
		m_propertyChanges.Clear();
		foreach (string text in propertyList)
		{
			PropertyChangeData propertyChangeData = new PropertyChangeData(text, ChangeTypes.Add);
			switch (text)
			{
			case "PictureURL":
				if (profile.ProfileType == ProfileType.User)
				{
					string text3 = profile.GetProfileValueCollection("PictureURL").Value as string;
					if (!string.IsNullOrEmpty(text3) && text3.EndsWith("_MThumb.jpg", StringComparison.Ordinal))
					{
						text3 = text3.Replace("_MThumb", "_LThumb");
						propertyChangeData.ValueCollection.Add(text3);
					}
				}
				break;
			case "Member":
				if (profile.ProfileType == ProfileType.Organization)
				{
					UserProfile[] users = (profile as OrganizationProfile).GetUsers(OrganizationMembershipType.Member);
					UserProfile[] array2 = users;
					foreach (UserProfile userProfile in array2)
					{
						propertyChangeData.ValueCollection.Add(userProfile["SPS-DistinguishedName"].Value);
					}
					break;
				}
				goto default;
			case "domain":
				if (profile.ProfileType == ProfileType.User)
				{
					string domainFromAccountName = GetDomainFromAccountName(TryGetSavedUserName(profile));
					if (!string.IsNullOrEmpty(domainFromAccountName))
					{
						propertyChangeData.ValueCollection.Add(domainFromAccountName);
					}
					break;
				}
				goto default;
			case "AccountName":
				if (ProfileType.User == profile.ProfileType)
				{
					string text2 = TryGetSavedUserName(profile);
					if (!string.IsNullOrEmpty(text2))
					{
						propertyChangeData.ValueCollection.Add(text2);
					}
					break;
				}
				goto default;
			case "SID":
				if (ProfileType.User == profile.ProfileType)
				{
					byte[] array = TryGetSavedSID(profile);
					if (array != null && array.Length > 0)
					{
						propertyChangeData.ValueCollection.Add(array);
					}
					break;
				}
				goto default;
			default:
			{
				ProfileValueCollectionBase profileValueCollection;
				try
				{
					profileValueCollection = profile.GetProfileValueCollection(text);
				}
				catch (PropertyNotDefinedException)
				{
					continue;
				}
				if (profileValueCollection == null)
				{
					continue;
				}
				ProfileSubtypeProperty profileSubtypeProperty;
				try
				{
					profileSubtypeProperty = profile.Properties.GetPropertyByName(text);
				}
				catch
				{
					profileSubtypeProperty = null;
				}
				for (int k = 0; k < profileValueCollection.Count; k = checked(k + 1))
				{
					if (profileSubtypeProperty != null && profileSubtypeProperty.CoreProperty.Type == "Person")
					{
						string dNFromAccountName = GetDNFromAccountName(profile.UserProfileManager.UserProfileApplicationProxy, profile.PartitionID, profileValueCollection[k].ToString());
						if (!string.IsNullOrEmpty(dNFromAccountName))
						{
							propertyChangeData.ValueCollection.Add(dNFromAccountName);
						}
					}
					else
					{
						propertyChangeData.ValueCollection.Add(profileValueCollection[k]);
					}
				}
				break;
			}
			case "SPS-SavedAccountName":
			case "SPS-SavedSID":
				continue;
			}
			if (propertyChangeData.ValueCollection.Count > 0)
			{
				m_propertyChanges.Add(text, propertyChangeData);
			}
		}
		if (profile.ProfileType == ProfileType.Organization)
		{
			m_strObjectClass = "organization";
			return;
		}
		if (profile.ProfileType == ProfileType.User)
		{
			m_strObjectClass = "user";
			return;
		}
		if (profile.ProfileType == ProfileType.Group)
		{
			m_strObjectClass = "group";
			return;
		}
		throw new NotSupportedException();
	}

	internal static string GetDNFromAccountName(UserProfileApplicationProxy upaProxy, Guid partitionID, string accountName)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		string dbSchema;
		SqlSession profileDatabaseSqlSession = upaProxy.GetProfileDatabaseSqlSession(partitionID, out dbSchema);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.SetCommandText(dbSchema, "profile_GetDNFromAccountName");
		sqlCommand.Parameters.Add(new SqlParameter("@partitionID", partitionID));
		sqlCommand.Parameters.Add(new SqlParameter("@accountName", accountName));
		using SqlDataReader sqlDataReader = profileDatabaseSqlSession.ExecuteReader(sqlCommand);
		if (sqlDataReader.Read())
		{
			return UserProfileGlobal.GetSafeString(sqlDataReader["DistinguishedName"]);
		}
		return null;
	}
}
