using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public class SPClaimsMigrationConfiguration
{
	public enum SPMigrateEntityMappingFormat
	{
		None,
		ClaimMigrationOnlineToOnline,
		ClaimMigrationOnlineToOnlineForDeletingEntity
	}

	private Dictionary<Guid, Guid> m_FarmIdMappings;

	private HashSet<string> m_SourceSkipMigrationList;

	private Dictionary<string, SPMigrationMappingData> m_MappingData;

	public Dictionary<Guid, Guid> FarmIdMappings => m_FarmIdMappings;

	public HashSet<string> SourceSkipMigrationList => m_SourceSkipMigrationList;

	public Dictionary<string, SPMigrationMappingData> MappingData => m_MappingData;

	private static FileShare MappingFileShareSetting => FileShare.Read;

	public SPClaimsMigrationConfiguration()
	{
		m_FarmIdMappings = new Dictionary<Guid, Guid>();
		m_SourceSkipMigrationList = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		m_MappingData = new Dictionary<string, SPMigrationMappingData>(StringComparer.OrdinalIgnoreCase);
	}

	public SPClaimsMigrationConfiguration(Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
	{
		if (farmIdMappings == null)
		{
			m_FarmIdMappings = new Dictionary<Guid, Guid>();
		}
		else
		{
			m_FarmIdMappings = farmIdMappings;
		}
		if (sourceEntitiesToSkip == null)
		{
			m_SourceSkipMigrationList = new HashSet<string>();
		}
		else if (StringComparer.OrdinalIgnoreCase == sourceEntitiesToSkip.Comparer)
		{
			m_SourceSkipMigrationList = sourceEntitiesToSkip;
		}
		else
		{
			m_SourceSkipMigrationList = new HashSet<string>(sourceEntitiesToSkip, StringComparer.OrdinalIgnoreCase);
		}
		if (entityMappingData == null)
		{
			m_MappingData = new Dictionary<string, SPMigrationMappingData>(StringComparer.OrdinalIgnoreCase);
		}
		else
		{
			m_MappingData = new Dictionary<string, SPMigrationMappingData>(entityMappingData, StringComparer.OrdinalIgnoreCase);
		}
	}

	public static Dictionary<string, SPMigrationMappingData> LoadMapList(string filePath)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20828959u), ULSCat.msoulscat_WSS_Migrate, "filePath", filePath);
		FileInfo fileInfo = new FileInfo(filePath);
		LogAndThrowIfFileDoesNotExist(fileInfo, filePath);
		Dictionary<string, SPMigrationMappingData> dictionary = new Dictionary<string, SPMigrationMappingData>(StringComparer.OrdinalIgnoreCase);
		List<SidMapData> list = new List<SidMapData>();
		try
		{
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				if (!LoadMapListWithFormat(fileInfo, dictionary))
				{
					ULS.SendTraceTag(22552902u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "continuing with old logic to load map list.");
					LoadMapListWithoutFormat(fileInfo, dictionary, list);
				}
			}
			else
			{
				LoadMapListWithoutFormat(fileInfo, dictionary, list);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20828963u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LoadMapList fails. File: '{0}', Exception '{1}'.", filePath, ex);
			throw;
		}
		if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			if (list.Count != 0)
			{
				PersistMappingsOrThrow(list);
			}
		}
		else
		{
			PersistMappingsOrThrow(list);
		}
		return dictionary;
	}

	private static void LoadMapListWithoutFormat(FileInfo fileInfo, Dictionary<string, SPMigrationMappingData> mappingsToReturn, List<SidMapData> mappingsToPersist)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552903u), ULSCat.msoulscat_WSS_Migrate, "fileInfo", fileInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552904u), ULSCat.msoulscat_WSS_Migrate, "mappingsToReturn", mappingsToReturn);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552905u), ULSCat.msoulscat_WSS_Migrate, "mappingsToPersist", mappingsToPersist);
		using FileStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read, MappingFileShareSetting);
		using StreamReader streamReader = new StreamReader(stream);
		int num = 1;
		string text = streamReader.ReadLine();
		while (text != null)
		{
			string[] array = text.Split(',');
			if (array.Length != 3 && array.Length != 5)
			{
				ULS.SendTraceTag(20828960u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file line is invalid. Either 3 or 5 columns expected. Line number: '{0}', Line content: '{1}', Column count: '{2}'.", num.ToString(CultureInfo.InvariantCulture), text, array.Length.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				ULS.SendTraceTag(20828961u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Processing mapping file line. Line number: '{0}', Line content: '{1}'.", num.ToString(CultureInfo.InvariantCulture), text);
				string text2 = array[0].Trim();
				SPMigrationMappingData sPMigrationMappingData = new SPMigrationMappingData(array[1].Trim(), array[2].Trim());
				if (mappingsToReturn.ContainsKey(text2))
				{
					ULS.SendTraceTag(20828962u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains duplicate key. Line number: '{0}', Line: '{1}', Key: '{2}'.", num.ToString(CultureInfo.InvariantCulture), text, text2);
				}
				else
				{
					mappingsToReturn.Add(text2, sPMigrationMappingData);
				}
				if (array.Length == 5)
				{
					Guid result = Guid.Empty;
					if (!Guid.TryParse(array[3].Trim(), out result))
					{
						ULS.SendTraceTag(22288528u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Skipping line with non-GUID CN. Line number: '{0}', Line: '{1}', Key: '{2}'.", num.ToString(CultureInfo.InvariantCulture), text, text2);
					}
					else
					{
						Guid siteSubscriptionId = Guid.Parse(array[4].Trim());
						SecurityIdentifier sid = null;
						if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(text2, out sid))
						{
							SidMapData item = CreatePersistedSecurityGroupMappingEntry(sid, sPMigrationMappingData.MigratedKey, result, siteSubscriptionId);
							mappingsToPersist.Add(item);
						}
						else
						{
							ULS.SendTraceTag(20985220u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Mapping file entry is not persisted. Line number: '{0}', Line: '{1}', Key: '{2}'.", num.ToString(CultureInfo.InvariantCulture), text, text2);
						}
					}
				}
			}
			text = streamReader.ReadLine();
			num++;
		}
	}

	private static bool LoadMapListWithFormat(FileInfo fileInfo, Dictionary<string, SPMigrationMappingData> mappingsToReturn)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552906u), ULSCat.msoulscat_WSS_Migrate, "fileInfo", fileInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552907u), ULSCat.msoulscat_WSS_Migrate, "mappingsToReturn", mappingsToReturn);
		bool result = true;
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		SPMigrateEntityMappingFormat sPMigrateEntityMappingFormat = SPMigrateEntityMappingFormat.None;
		using FileStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read, MappingFileShareSetting);
		using StreamReader streamReader = new StreamReader(stream);
		int num = 1;
		string text = streamReader.ReadLine();
		ULS.SendTraceTag(22552908u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Reading mapping file according to the format");
		try
		{
			sPMigrateEntityMappingFormat = (SPMigrateEntityMappingFormat)Enum.Parse(typeof(SPMigrateEntityMappingFormat), text.Split(':')[0], ignoreCase: true);
			text = streamReader.ReadLine();
			num++;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22552909u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The mapping file format is not defined: '{0}', Exception '{1}'.", fileInfo.Name, ex);
			return false;
		}
		if (SPMigrateEntityMappingFormat.ClaimMigrationOnlineToOnline == sPMigrateEntityMappingFormat)
		{
			ULS.SendTraceTag(22131085u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The mapping file format is for claim migration from SPO to SPO.");
			while (text != null)
			{
				string[] array = text.Split(',');
				string text2 = array[0].Trim();
				SPMigrationMappingData sPMigrationMappingData = null;
				if (mappingsToReturn.ContainsKey(text2))
				{
					ULS.SendTraceTag(22131087u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains duplicate key. Line number: '{0}', Line: '{1}', Key: '{2}'.", num.ToString(CultureInfo.InvariantCulture), text, text2);
				}
				else
				{
					try
					{
						sPMigrationMappingData = new SPMigrationMappingData(array[1].Trim(), array[2].Trim(), array[3].Trim());
						mappingsToReturn.Add(text2, sPMigrationMappingData);
					}
					catch (Exception ex2)
					{
						string text3 = string.Format(CultureInfo.InvariantCulture, "LoadMapListWithFormat failed to load a line. Line number: '{0}', Line: '{1}', Exception: '{2}'.", new object[3]
						{
							num.ToString(CultureInfo.InvariantCulture),
							text,
							ex2
						});
						ULS.SendTraceTag(22131086u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text3);
						stringBuilder.AppendLine(text3);
						if (flag)
						{
							flag = false;
						}
					}
				}
				text = streamReader.ReadLine();
				num++;
			}
		}
		if (SPMigrateEntityMappingFormat.ClaimMigrationOnlineToOnlineForDeletingEntity == sPMigrateEntityMappingFormat)
		{
			ULS.SendTraceTag(22684565u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The mapping file format is for deleting entities.");
			while (text != null)
			{
				string[] array2 = text.Split(',');
				string text4 = array2[0].Trim();
				SPMigrationMappingData value = null;
				try
				{
					value = new SPMigrationMappingData(includesKey: true);
				}
				catch (Exception ex3)
				{
					string text5 = string.Format(CultureInfo.InvariantCulture, "LoadMapListWithFormat failed to load a line. \r\n                                    Line number: '{0}', Line: '{1}', Exception: '{2}'.", new object[3]
					{
						num.ToString(CultureInfo.InvariantCulture),
						text,
						ex3
					});
					ULS.SendTraceTag(22684566u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text5);
					stringBuilder.AppendLine(text5);
					if (flag)
					{
						flag = false;
					}
				}
				if (mappingsToReturn.ContainsKey(text4))
				{
					ULS.SendTraceTag(22684567u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains duplicate key. Line number: '{0}', Line: '{1}', Key: '{2}'.", num.ToString(CultureInfo.InvariantCulture), text, text4);
				}
				else
				{
					mappingsToReturn.Add(text4, value);
				}
				text = streamReader.ReadLine();
				num++;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(22552910u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains invalid data.");
			throw new Exception(stringBuilder.ToString());
		}
		return result;
	}

	public static HashSet<string> LoadSkipList(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			ULS.SendTraceTag(6943810u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The filePath is null or empty.");
			throw new ArgumentNullException("filePath");
		}
		FileInfo fileInfo = new FileInfo(filePath);
		if (!fileInfo.Exists)
		{
			ULS.SendTraceTag(6943811u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The filePath does not exist.");
			throw new FileNotFoundException();
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			using FileStream stream = fileInfo.Open(FileMode.Open, FileAccess.Read, MappingFileShareSetting);
			using StreamReader streamReader = new StreamReader(stream);
			while (true)
			{
				string text = streamReader.ReadLine();
				if (text != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						hashSet.Add(text);
					}
					continue;
				}
				break;
			}
			return hashSet;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5793811u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Exception during loading the skip file. File: '{0}', Exception '{1}'.", filePath, ex);
			throw;
		}
	}

	public virtual SPMigrationMappingData GetMappingDataForEntity(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943812u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		SPMigrationMappingData result = null;
		if (MappingData.ContainsKey(entity.Name))
		{
			result = MappingData[entity.Name];
		}
		else if (entity.NameClaim != null && MappingData.ContainsKey(entity.NameClaim.Value))
		{
			result = MappingData[entity.NameClaim.Value];
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5325905u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key and we found no match in mapping file for the name . '{0}'.", entity.LogString());
			result = null;
		}
		else if (MappingData.ContainsKey(entity.Key))
		{
			result = MappingData[entity.Key];
		}
		else if (entity.KeyClaim != null && MappingData.ContainsKey(entity.KeyClaim.Value))
		{
			result = MappingData[entity.KeyClaim.Value];
		}
		return result;
	}

	public virtual bool IsEntityOnSourceSkipMigrationList(SPMigrationEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6943813u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			result = false;
		}
		else if (SourceSkipMigrationList == null)
		{
			result = false;
		}
		else if (SourceSkipMigrationList.Contains(entity.Name))
		{
			result = true;
		}
		else if (entity.NameClaim != null && SourceSkipMigrationList.Contains(entity.NameClaim.Value))
		{
			result = true;
		}
		else if (!entity.IncludesKey)
		{
			ULS.SendTraceTag(5325906u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key and we didn't find the name on the skip list. '{0}'.", entity.LogString());
			result = false;
		}
		else if (SourceSkipMigrationList.Contains(entity.Key))
		{
			result = true;
		}
		else if (entity.KeyClaim != null && SourceSkipMigrationList.Contains(entity.KeyClaim.Value))
		{
			result = true;
		}
		return result;
	}

	public virtual bool IsEntityOnSourceSkipMigrationList(SPMigrationEntity entity, ref SPMigrateEntityCallbackResult skipValue)
	{
		bool flag = false;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
		{
			flag = false;
		}
		else
		{
			if (entity == null)
			{
				ULS.SendTraceTag(17690652u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (SourceSkipMigrationList == null)
			{
				flag = false;
			}
			if (SourceSkipMigrationList.Contains(entity.Name))
			{
				flag = true;
				skipValue = SPMigrateEntityCallbackResult.Skipped;
			}
			else if (entity.NameClaim != null && SourceSkipMigrationList.Contains(entity.NameClaim.Value))
			{
				flag = true;
				skipValue = SPMigrateEntityCallbackResult.Skipped;
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(17690653u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key and we didn't find the name on the skip list. '{0}'.", entity.LogString());
				flag = false;
			}
			else if (SourceSkipMigrationList.Contains(entity.Key))
			{
				flag = true;
				skipValue = SPMigrateEntityCallbackResult.Skipped;
			}
			else if (entity.KeyClaim != null && SourceSkipMigrationList.Contains(entity.KeyClaim.Value))
			{
				flag = true;
				skipValue = SPMigrateEntityCallbackResult.Skipped;
			}
			else
			{
				ULS.SendTraceTag(17690654u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not on the skip list. '{0}'.", entity.LogString());
				flag = false;
			}
		}
		return flag;
	}

	private static SidMapData CreatePersistedSecurityGroupMappingEntry(SecurityIdentifier sourceSid, string targetKey, Guid objectId, Guid siteSubscriptionId)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20828992u), ULSCat.msoulscat_WSS_Migrate, "sourceSid", sourceSid);
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20828993u), ULSCat.msoulscat_WSS_Migrate, "targetKey", targetKey);
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20828994u), ULSCat.msoulscat_WSS_Migrate, "objectId", objectId);
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20828995u), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionId", siteSubscriptionId);
		SidMapData result = null;
		SecurityIdentifier sid = null;
		Guid result2 = Guid.Empty;
		if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(targetKey, out sid))
		{
			result = new SidMapData(sourceSid, sid, objectId, siteSubscriptionId);
		}
		else if (Guid.TryParse(targetKey, out result2))
		{
			if (result2 != objectId)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "CreatePersistedSecurityGroupMappingEntry expects target key to match the object ID and it does not. Target: '{0}', Object ID: '{1}'.", new object[2]
				{
					result2.ToString(),
					objectId.ToString()
				});
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(20828997u), ULSCat.msoulscat_WSS_Migrate, message, "targetKey", targetKey);
			}
			result = new SidMapData(sourceSid, result2, siteSubscriptionId);
		}
		else
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "CreatePersistedSecurityGroupMappingEntry expects target to be either SID or GUID and it is neither. Target: '{0}'.", new object[1] { targetKey });
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(20828998u), ULSCat.msoulscat_WSS_Migrate, message2, "targetKey", targetKey);
		}
		return result;
	}

	private static void LogAndThrowIfFileDoesNotExist(FileInfo fileInfo, string filePath)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20828999u), ULSCat.msoulscat_WSS_Migrate, "fileInfo", fileInfo);
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20829000u), ULSCat.msoulscat_WSS_Migrate, "filePath", filePath);
		if (!fileInfo.Exists)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "File does not exist at the supplied path. Path: '{0}'.", new object[1] { filePath });
			ULS.SendTraceTag(20829001u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text);
			throw new FileNotFoundException(text);
		}
	}

	private static void PersistMappingsOrThrow(ICollection<SidMapData> mappings)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829002u), ULSCat.msoulscat_WSS_Migrate, "mappings", mappings);
		int num = 3;
		bool flag = false;
		while (!flag)
		{
			try
			{
				SPSidMapping sPSidMapping = new SPSidMapping();
				sPSidMapping.WriteSidMappings(mappings);
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				num--;
				ULS.SendTraceTag(20829003u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSidMapping.WriteSidMappings fails. Retries remaining: '{0}', Exception: '{1}'.", num.ToString(CultureInfo.InvariantCulture), ex);
				if (num == 0)
				{
					throw;
				}
				ULS.SendTraceTag(20829004u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Retrying WriteSidMappings after backoff. Backoff (ms): '{0}'.", 10000.ToString(CultureInfo.InvariantCulture));
				Thread.Sleep(10000);
			}
		}
		ULS.SendTraceTag(20829005u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully persisted mappings. Retries remaining: '{0}'.", num.ToString(CultureInfo.InvariantCulture));
	}
}
