using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[XmlRoot("u")]
public sealed class UserPreferenceSerializeHelper
{
	private ulong settings = 3uL;

	private int[] queryLanguages;

	private ulong customSettings;

	private string customString;

	private int version = -1;

	[DataMember]
	[XmlAttribute("f")]
	public ulong Settings
	{
		get
		{
			return settings;
		}
		set
		{
			settings = value;
		}
	}

	[DataMember]
	[XmlAttribute("l")]
	public int[] QueryLanguages
	{
		get
		{
			return queryLanguages;
		}
		set
		{
			queryLanguages = value;
			if (queryLanguages == null || queryLanguages.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < queryLanguages.Length; i++)
			{
				if (queryLanguages[i] == 4)
				{
					queryLanguages[i] = 2052;
				}
				if (queryLanguages[i] == 1034)
				{
					queryLanguages[i] = 3082;
				}
			}
		}
	}

	[DataMember]
	[XmlAttribute("c")]
	public ulong CustomSettings
	{
		get
		{
			return customSettings;
		}
		set
		{
			customSettings = value;
		}
	}

	[DataMember]
	[XmlAttribute("s")]
	public string CustomString
	{
		get
		{
			return customString;
		}
		set
		{
			customString = value;
		}
	}

	[DataMember]
	[XmlAttribute("v")]
	public int Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public bool ShouldSerializeSettings()
	{
		return true;
	}

	public bool ShouldSerializeQueryLanguages()
	{
		if (QueryLanguages != null)
		{
			return QueryLanguages.Length > 0;
		}
		return false;
	}

	public bool ShouldSerializeCustomSettings()
	{
		return customSettings != 0;
	}

	public bool ShouldSerializeCustomString()
	{
		return string.IsNullOrEmpty(CustomString);
	}

	internal UserPreferenceSerializeHelper()
	{
	}

	internal string Serialize()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(UserPreferenceSerializeHelper));
		XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
		xmlSerializerNamespaces.Add(string.Empty, string.Empty);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		StringBuilder stringBuilder = new StringBuilder();
		using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		ULS.SendTraceTag(1701590635u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::Serialize - Object version is '{0}'", Version);
		xmlSerializer.Serialize(xmlWriter, this, xmlSerializerNamespaces);
		ULS.SendTraceTag(1701590636u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::Serialize - Size is '{0}'", stringBuilder.Length);
		return stringBuilder.ToString();
	}

	internal static UserPreferenceSerializeHelper Deserialize(string xml)
	{
		DataVerification.ThrowIfInvalidString(xml, "xml", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty, int.MaxValue);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(UserPreferenceSerializeHelper));
		using XmlReader xmlReader = XmlReader.Create(new StringReader(xml));
		ULS.SendTraceTag(1701590637u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::Deserialize - Size is '{0}'", xml.Length);
		UserPreferenceSerializeHelper userPreferenceSerializeHelper = xmlSerializer.Deserialize(xmlReader) as UserPreferenceSerializeHelper;
		if (userPreferenceSerializeHelper != null)
		{
			ULS.SendTraceTag(1701590638u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::Deserialize - Object version is '{0}'", userPreferenceSerializeHelper.Version);
		}
		return userPreferenceSerializeHelper;
	}

	internal static UserPreferenceSerializeHelper GetUserPreferenceSerializeHelper(SqlSession session, Guid tenantId, byte[] userID)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		DataVerification.ThrowIfNull(userID, "userID");
		DataVerification.ThrowIfNull(session, "session");
		UserPreferenceSerializeHelper userPreferenceSerializeHelper = null;
		string text = string.Empty;
		int num = -1;
		ULS.SendTraceTag(1701590639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::GetUserPreferenceSerializeHelper - Retrieving user preference from DB.");
		SPMonitoredScope val = new SPMonitoredScope("proc_MSS_GetUserPreference", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetUserPreference");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@UserID", SqlDbType.VarBinary, 512).Value = userID;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				text = sqlDataReader[0] as string;
				num = (int)sqlDataReader[1];
				ULS.SendTraceTag(1701590640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::GetUserPreferenceSerializeHelper - DB version is '{0}'", num);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!string.IsNullOrEmpty(text))
		{
			userPreferenceSerializeHelper = Deserialize(text);
			if (userPreferenceSerializeHelper != null)
			{
				ULS.SendTraceTag(1701590641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::GetUserPreferenceSerializeHelper - Updating object version from '{0}' to DB version '{1}'", userPreferenceSerializeHelper.Version, num);
				userPreferenceSerializeHelper.Version = num;
			}
		}
		return userPreferenceSerializeHelper;
	}

	internal static int SetUserPreferenceSerializeHelper(SqlSession session, byte[] userID, UserPreferenceSerializeHelper preference)
	{
		return SetUserPreferenceSerializeHelper(session, Guid.Empty, userID, string.Empty, fEnableQuerySuggestions: true, fEnablePersonalSuggestions: true, preference);
	}

	internal static int SetUserPreferenceSerializeHelper(SqlSession session, Guid tenantId, byte[] userID, string strUserName, bool fEnableQuerySuggestions, bool fEnablePersonalSuggestions, UserPreferenceSerializeHelper preference)
	{
		DataVerification.ThrowIfNull(userID, "userID");
		DataVerification.ThrowIfNull(strUserName, "userName");
		DataVerification.ThrowIfNull(session, "session");
		DataVerification.ThrowIfNull(preference, "preference");
		ULS.SendTraceTag(1701590642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::SetUserPreferenceSerializeHelper - Object version is '{0}'", preference.Version);
		string value = preference.Serialize();
		int num = -1;
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_SetUserPreference"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@UserID", SqlDbType.VarBinary, 512).Value = userID;
			sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = strUserName;
			sqlCommand.Parameters.Add("@EnableQuerySuggestions", SqlDbType.Bit).Value = fEnableQuerySuggestions;
			sqlCommand.Parameters.Add("@EnablePersonalSuggestions ", SqlDbType.Bit).Value = fEnablePersonalSuggestions;
			sqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = preference.Version;
			SqlParameter sqlParameter = new SqlParameter("@Preference", SqlDbType.NVarChar);
			sqlParameter.Value = value;
			sqlCommand.Parameters.Add(sqlParameter);
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				num = (int)sqlDataReader[0];
				ULS.SendTraceTag(1701590643u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::SetUserPreferenceSerializeHelper - DB version is '{0}'", num);
			}
		}
		return num;
	}

	internal static int ClearUserClickHistory(SqlSession session, Guid tenantId, byte[] userID, string strUserName, UserPreferenceSerializeHelper preference)
	{
		DataVerification.ThrowIfNull(userID, "userID");
		DataVerification.ThrowIfNull(strUserName, "userName");
		DataVerification.ThrowIfNull(session, "session");
		ULS.SendTraceTag(833615u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::ClearUserClickHistory - Object version is '{0}'", preference.Version);
		int num = -1;
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_ClearUserClickHistory"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@UserID", SqlDbType.VarBinary, 512).Value = userID;
			sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = strUserName;
			sqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = preference.Version;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				num = (int)sqlDataReader[0];
				ULS.SendTraceTag(833616u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UserPreferenceSerializeHelper::ClearUserClickHistory - DB version is '{0}'", num);
			}
		}
		return num;
	}

	internal static void RemoveUserPreferencesForTenant(SqlSession session, Guid tenantId)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveUserPreferencesForTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		session.ExecuteNonQuery(sqlCommand);
	}
}
