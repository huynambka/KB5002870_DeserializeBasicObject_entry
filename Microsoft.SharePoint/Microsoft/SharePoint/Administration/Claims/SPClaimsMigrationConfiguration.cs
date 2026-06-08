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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B20 RID: 6944
	public class SPClaimsMigrationConfiguration
	{
		// Token: 0x06011420 RID: 70688 RVA: 0x006B279B File Offset: 0x006B099B
		public SPClaimsMigrationConfiguration()
		{
			this.m_FarmIdMappings = new Dictionary<Guid, Guid>();
			this.m_SourceSkipMigrationList = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			this.m_MappingData = new Dictionary<string, SPMigrationMappingData>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06011421 RID: 70689 RVA: 0x006B27D0 File Offset: 0x006B09D0
		public SPClaimsMigrationConfiguration(Dictionary<Guid, Guid> farmIdMappings, HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		{
			if (farmIdMappings == null)
			{
				this.m_FarmIdMappings = new Dictionary<Guid, Guid>();
			}
			else
			{
				this.m_FarmIdMappings = farmIdMappings;
			}
			if (sourceEntitiesToSkip == null)
			{
				this.m_SourceSkipMigrationList = new HashSet<string>();
			}
			else if (StringComparer.OrdinalIgnoreCase == sourceEntitiesToSkip.Comparer)
			{
				this.m_SourceSkipMigrationList = sourceEntitiesToSkip;
			}
			else
			{
				this.m_SourceSkipMigrationList = new HashSet<string>(sourceEntitiesToSkip, StringComparer.OrdinalIgnoreCase);
			}
			if (entityMappingData == null)
			{
				this.m_MappingData = new Dictionary<string, SPMigrationMappingData>(StringComparer.OrdinalIgnoreCase);
				return;
			}
			this.m_MappingData = new Dictionary<string, SPMigrationMappingData>(entityMappingData, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17005458 RID: 21592
		// (get) Token: 0x06011422 RID: 70690 RVA: 0x006B2856 File Offset: 0x006B0A56
		public Dictionary<Guid, Guid> FarmIdMappings
		{
			get
			{
				return this.m_FarmIdMappings;
			}
		}

		// Token: 0x17005459 RID: 21593
		// (get) Token: 0x06011423 RID: 70691 RVA: 0x006B285E File Offset: 0x006B0A5E
		public HashSet<string> SourceSkipMigrationList
		{
			get
			{
				return this.m_SourceSkipMigrationList;
			}
		}

		// Token: 0x1700545A RID: 21594
		// (get) Token: 0x06011424 RID: 70692 RVA: 0x006B2866 File Offset: 0x006B0A66
		public Dictionary<string, SPMigrationMappingData> MappingData
		{
			get
			{
				return this.m_MappingData;
			}
		}

		// Token: 0x1700545B RID: 21595
		// (get) Token: 0x06011425 RID: 70693 RVA: 0x006B286E File Offset: 0x006B0A6E
		private static FileShare MappingFileShareSetting
		{
			get
			{
				return FileShare.Read;
			}
		}

		// Token: 0x06011426 RID: 70694 RVA: 0x006B2874 File Offset: 0x006B0A74
		public static Dictionary<string, SPMigrationMappingData> LoadMapList(string filePath)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20828959U), ULSCat.msoulscat_WSS_Migrate, "filePath", filePath);
			FileInfo fileInfo = new FileInfo(filePath);
			SPClaimsMigrationConfiguration.LogAndThrowIfFileDoesNotExist(fileInfo, filePath);
			Dictionary<string, SPMigrationMappingData> dictionary = new Dictionary<string, SPMigrationMappingData>(StringComparer.OrdinalIgnoreCase);
			List<SidMapData> list = new List<SidMapData>();
			try
			{
				if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
				{
					if (!SPClaimsMigrationConfiguration.LoadMapListWithFormat(fileInfo, dictionary))
					{
						ULS.SendTraceTag(22552902U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "continuing with old logic to load map list.");
						SPClaimsMigrationConfiguration.LoadMapListWithoutFormat(fileInfo, dictionary, list);
					}
				}
				else
				{
					SPClaimsMigrationConfiguration.LoadMapListWithoutFormat(fileInfo, dictionary, list);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20828963U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LoadMapList fails. File: '{0}', Exception '{1}'.", new object[] { filePath, ex });
				throw;
			}
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				if (list.Count != 0)
				{
					SPClaimsMigrationConfiguration.PersistMappingsOrThrow(list);
				}
			}
			else
			{
				SPClaimsMigrationConfiguration.PersistMappingsOrThrow(list);
			}
			return dictionary;
		}

		// Token: 0x06011427 RID: 70695 RVA: 0x006B2950 File Offset: 0x006B0B50
		private static void LoadMapListWithoutFormat(FileInfo fileInfo, Dictionary<string, SPMigrationMappingData> mappingsToReturn, List<SidMapData> mappingsToPersist)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552903U), ULSCat.msoulscat_WSS_Migrate, "fileInfo", fileInfo);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552904U), ULSCat.msoulscat_WSS_Migrate, "mappingsToReturn", mappingsToReturn);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552905U), ULSCat.msoulscat_WSS_Migrate, "mappingsToPersist", mappingsToPersist);
			using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, SPClaimsMigrationConfiguration.MappingFileShareSetting))
			{
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					int num = 1;
					string text = streamReader.ReadLine();
					while (text != null)
					{
						string[] array = text.Split(new char[] { ',' });
						if (array.Length != 3 && array.Length != 5)
						{
							ULS.SendTraceTag(20828960U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file line is invalid. Either 3 or 5 columns expected. Line number: '{0}', Line content: '{1}', Column count: '{2}'.", new object[]
							{
								num.ToString(CultureInfo.InvariantCulture),
								text,
								array.Length.ToString(CultureInfo.InvariantCulture)
							});
						}
						else
						{
							ULS.SendTraceTag(20828961U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Processing mapping file line. Line number: '{0}', Line content: '{1}'.", new object[]
							{
								num.ToString(CultureInfo.InvariantCulture),
								text
							});
							string text2 = array[0].Trim();
							SPMigrationMappingData spmigrationMappingData = new SPMigrationMappingData(array[1].Trim(), array[2].Trim());
							if (mappingsToReturn.ContainsKey(text2))
							{
								ULS.SendTraceTag(20828962U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains duplicate key. Line number: '{0}', Line: '{1}', Key: '{2}'.", new object[]
								{
									num.ToString(CultureInfo.InvariantCulture),
									text,
									text2
								});
							}
							else
							{
								mappingsToReturn.Add(text2, spmigrationMappingData);
							}
							if (array.Length == 5)
							{
								Guid empty = Guid.Empty;
								if (!Guid.TryParse(array[3].Trim(), out empty))
								{
									ULS.SendTraceTag(22288528U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Skipping line with non-GUID CN. Line number: '{0}', Line: '{1}', Key: '{2}'.", new object[]
									{
										num.ToString(CultureInfo.InvariantCulture),
										text,
										text2
									});
								}
								else
								{
									Guid guid = Guid.Parse(array[4].Trim());
									SecurityIdentifier securityIdentifier = null;
									if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(text2, out securityIdentifier))
									{
										SidMapData sidMapData = SPClaimsMigrationConfiguration.CreatePersistedSecurityGroupMappingEntry(securityIdentifier, spmigrationMappingData.MigratedKey, empty, guid);
										mappingsToPersist.Add(sidMapData);
									}
									else
									{
										ULS.SendTraceTag(20985220U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Mapping file entry is not persisted. Line number: '{0}', Line: '{1}', Key: '{2}'.", new object[]
										{
											num.ToString(CultureInfo.InvariantCulture),
											text,
											text2
										});
									}
								}
							}
						}
						text = streamReader.ReadLine();
						num++;
					}
				}
			}
		}

		// Token: 0x06011428 RID: 70696 RVA: 0x006B2C24 File Offset: 0x006B0E24
		private static bool LoadMapListWithFormat(FileInfo fileInfo, Dictionary<string, SPMigrationMappingData> mappingsToReturn)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552906U), ULSCat.msoulscat_WSS_Migrate, "fileInfo", fileInfo);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22552907U), ULSCat.msoulscat_WSS_Migrate, "mappingsToReturn", mappingsToReturn);
			bool flag = true;
			bool flag2 = true;
			StringBuilder stringBuilder = new StringBuilder();
			SPClaimsMigrationConfiguration.SPMigrateEntityMappingFormat spmigrateEntityMappingFormat = SPClaimsMigrationConfiguration.SPMigrateEntityMappingFormat.None;
			using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, SPClaimsMigrationConfiguration.MappingFileShareSetting))
			{
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					int num = 1;
					string text = streamReader.ReadLine();
					ULS.SendTraceTag(22552908U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Reading mapping file according to the format");
					try
					{
						spmigrateEntityMappingFormat = (SPClaimsMigrationConfiguration.SPMigrateEntityMappingFormat)Enum.Parse(typeof(SPClaimsMigrationConfiguration.SPMigrateEntityMappingFormat), text.Split(new char[] { ':' })[0], true);
						text = streamReader.ReadLine();
						num++;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22552909U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The mapping file format is not defined: '{0}', Exception '{1}'.", new object[] { fileInfo.Name, ex });
						return false;
					}
					if (SPClaimsMigrationConfiguration.SPMigrateEntityMappingFormat.ClaimMigrationOnlineToOnline == spmigrateEntityMappingFormat)
					{
						ULS.SendTraceTag(22131085U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The mapping file format is for claim migration from SPO to SPO.");
						while (text != null)
						{
							string[] array = text.Split(new char[] { ',' });
							string text2 = array[0].Trim();
							if (mappingsToReturn.ContainsKey(text2))
							{
								ULS.SendTraceTag(22131087U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains duplicate key. Line number: '{0}', Line: '{1}', Key: '{2}'.", new object[]
								{
									num.ToString(CultureInfo.InvariantCulture),
									text,
									text2
								});
							}
							else
							{
								try
								{
									SPMigrationMappingData spmigrationMappingData = new SPMigrationMappingData(array[1].Trim(), array[2].Trim(), array[3].Trim());
									mappingsToReturn.Add(text2, spmigrationMappingData);
								}
								catch (Exception ex2)
								{
									string text3 = string.Format(CultureInfo.InvariantCulture, "LoadMapListWithFormat failed to load a line. Line number: '{0}', Line: '{1}', Exception: '{2}'.", new object[]
									{
										num.ToString(CultureInfo.InvariantCulture),
										text,
										ex2
									});
									ULS.SendTraceTag(22131086U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text3);
									stringBuilder.AppendLine(text3);
									if (flag2)
									{
										flag2 = false;
									}
								}
							}
							text = streamReader.ReadLine();
							num++;
						}
					}
					if (SPClaimsMigrationConfiguration.SPMigrateEntityMappingFormat.ClaimMigrationOnlineToOnlineForDeletingEntity == spmigrateEntityMappingFormat)
					{
						ULS.SendTraceTag(22684565U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The mapping file format is for deleting entities.");
						while (text != null)
						{
							string[] array2 = text.Split(new char[] { ',' });
							string text4 = array2[0].Trim();
							SPMigrationMappingData spmigrationMappingData2 = null;
							try
							{
								spmigrationMappingData2 = new SPMigrationMappingData(true);
							}
							catch (Exception ex3)
							{
								string text5 = string.Format(CultureInfo.InvariantCulture, "LoadMapListWithFormat failed to load a line. \r\n                                    Line number: '{0}', Line: '{1}', Exception: '{2}'.", new object[]
								{
									num.ToString(CultureInfo.InvariantCulture),
									text,
									ex3
								});
								ULS.SendTraceTag(22684566U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text5);
								stringBuilder.AppendLine(text5);
								if (flag2)
								{
									flag2 = false;
								}
							}
							if (mappingsToReturn.ContainsKey(text4))
							{
								ULS.SendTraceTag(22684567U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains duplicate key. Line number: '{0}', Line: '{1}', Key: '{2}'.", new object[]
								{
									num.ToString(CultureInfo.InvariantCulture),
									text,
									text4
								});
							}
							else
							{
								mappingsToReturn.Add(text4, spmigrationMappingData2);
							}
							text = streamReader.ReadLine();
							num++;
						}
					}
					if (!flag2)
					{
						ULS.SendTraceTag(22552910U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Mapping file contains invalid data.");
						throw new Exception(stringBuilder.ToString());
					}
				}
			}
			return flag;
		}

		// Token: 0x06011429 RID: 70697 RVA: 0x006B3034 File Offset: 0x006B1234
		public static HashSet<string> LoadSkipList(string filePath)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				ULS.SendTraceTag(6943810U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The filePath is null or empty.");
				throw new ArgumentNullException("filePath");
			}
			FileInfo fileInfo = new FileInfo(filePath);
			if (!fileInfo.Exists)
			{
				ULS.SendTraceTag(6943811U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The filePath does not exist.");
				throw new FileNotFoundException();
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, SPClaimsMigrationConfiguration.MappingFileShareSetting))
				{
					using (StreamReader streamReader = new StreamReader(fileStream))
					{
						for (;;)
						{
							string text = streamReader.ReadLine();
							if (text == null)
							{
								break;
							}
							if (!string.IsNullOrEmpty(text))
							{
								hashSet.Add(text);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5793811U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Exception during loading the skip file. File: '{0}', Exception '{1}'.", new object[] { filePath, ex });
				throw;
			}
			return hashSet;
		}

		// Token: 0x0601142A RID: 70698 RVA: 0x006B3148 File Offset: 0x006B1348
		public virtual SPMigrationMappingData GetMappingDataForEntity(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943812U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			SPMigrationMappingData spmigrationMappingData = null;
			if (this.MappingData.ContainsKey(entity.Name))
			{
				spmigrationMappingData = this.MappingData[entity.Name];
			}
			else if (entity.NameClaim != null && this.MappingData.ContainsKey(entity.NameClaim.Value))
			{
				spmigrationMappingData = this.MappingData[entity.NameClaim.Value];
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5325905U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key and we found no match in mapping file for the name . '{0}'.", new object[] { entity.LogString() });
				spmigrationMappingData = null;
			}
			else if (this.MappingData.ContainsKey(entity.Key))
			{
				spmigrationMappingData = this.MappingData[entity.Key];
			}
			else if (entity.KeyClaim != null && this.MappingData.ContainsKey(entity.KeyClaim.Value))
			{
				spmigrationMappingData = this.MappingData[entity.KeyClaim.Value];
			}
			return spmigrationMappingData;
		}

		// Token: 0x0601142B RID: 70699 RVA: 0x006B3278 File Offset: 0x006B1478
		public virtual bool IsEntityOnSourceSkipMigrationList(SPMigrationEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6943813U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				flag = false;
			}
			else if (this.SourceSkipMigrationList == null)
			{
				flag = false;
			}
			else if (this.SourceSkipMigrationList.Contains(entity.Name))
			{
				flag = true;
			}
			else if (entity.NameClaim != null && this.SourceSkipMigrationList.Contains(entity.NameClaim.Value))
			{
				flag = true;
			}
			else if (!entity.IncludesKey)
			{
				ULS.SendTraceTag(5325906U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key and we didn't find the name on the skip list. '{0}'.", new object[] { entity.LogString() });
				flag = false;
			}
			else if (this.SourceSkipMigrationList.Contains(entity.Key))
			{
				flag = true;
			}
			else if (entity.KeyClaim != null && this.SourceSkipMigrationList.Contains(entity.KeyClaim.Value))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601142C RID: 70700 RVA: 0x006B337C File Offset: 0x006B157C
		public virtual bool IsEntityOnSourceSkipMigrationList(SPMigrationEntity entity, ref SPMigrateEntityCallbackResult skipValue)
		{
			bool flag;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnhancedMigrationForOnline))
			{
				flag = false;
			}
			else
			{
				if (entity == null)
				{
					ULS.SendTraceTag(17690652U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is null.");
					throw new ArgumentNullException("entity");
				}
				if (this.SourceSkipMigrationList == null)
				{
				}
				if (this.SourceSkipMigrationList.Contains(entity.Name))
				{
					flag = true;
					skipValue = SPMigrateEntityCallbackResult.Skipped;
				}
				else if (entity.NameClaim != null && this.SourceSkipMigrationList.Contains(entity.NameClaim.Value))
				{
					flag = true;
					skipValue = SPMigrateEntityCallbackResult.Skipped;
				}
				else if (!entity.IncludesKey)
				{
					ULS.SendTraceTag(17690653U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity does not have key and we didn't find the name on the skip list. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
				else if (this.SourceSkipMigrationList.Contains(entity.Key))
				{
					flag = true;
					skipValue = SPMigrateEntityCallbackResult.Skipped;
				}
				else if (entity.KeyClaim != null && this.SourceSkipMigrationList.Contains(entity.KeyClaim.Value))
				{
					flag = true;
					skipValue = SPMigrateEntityCallbackResult.Skipped;
				}
				else
				{
					ULS.SendTraceTag(17690654U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.VerboseEx, "Entity is not on the skip list. '{0}'.", new object[] { entity.LogString() });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0601142D RID: 70701 RVA: 0x006B34B8 File Offset: 0x006B16B8
		private static SidMapData CreatePersistedSecurityGroupMappingEntry(SecurityIdentifier sourceSid, string targetKey, Guid objectId, Guid siteSubscriptionId)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20828992U), ULSCat.msoulscat_WSS_Migrate, "sourceSid", sourceSid);
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20828993U), ULSCat.msoulscat_WSS_Migrate, "targetKey", targetKey);
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20828994U), ULSCat.msoulscat_WSS_Migrate, "objectId", objectId);
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20828995U), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionId", siteSubscriptionId);
			SidMapData sidMapData = null;
			SecurityIdentifier securityIdentifier = null;
			Guid empty = Guid.Empty;
			if (SPSecurityGroupIdentifierUtility.TryGetSecurityIdentifierFromSidString(targetKey, out securityIdentifier))
			{
				sidMapData = new SidMapData(sourceSid, securityIdentifier, objectId, siteSubscriptionId);
			}
			else if (Guid.TryParse(targetKey, out empty))
			{
				if (empty != objectId)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "CreatePersistedSecurityGroupMappingEntry expects target key to match the object ID and it does not. Target: '{0}', Object ID: '{1}'.", new object[]
					{
						empty.ToString(),
						objectId.ToString()
					});
					SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(20828997U), ULSCat.msoulscat_WSS_Migrate, text, "targetKey", targetKey);
				}
				sidMapData = new SidMapData(sourceSid, empty, siteSubscriptionId);
			}
			else
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "CreatePersistedSecurityGroupMappingEntry expects target to be either SID or GUID and it is neither. Target: '{0}'.", new object[] { targetKey });
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(20828998U), ULSCat.msoulscat_WSS_Migrate, text2, "targetKey", targetKey);
			}
			return sidMapData;
		}

		// Token: 0x0601142E RID: 70702 RVA: 0x006B3604 File Offset: 0x006B1804
		private static void LogAndThrowIfFileDoesNotExist(FileInfo fileInfo, string filePath)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20828999U), ULSCat.msoulscat_WSS_Migrate, "fileInfo", fileInfo);
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20829000U), ULSCat.msoulscat_WSS_Migrate, "filePath", filePath);
			if (!fileInfo.Exists)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "File does not exist at the supplied path. Path: '{0}'.", new object[] { filePath });
				ULS.SendTraceTag(20829001U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, text);
				throw new FileNotFoundException(text);
			}
		}

		// Token: 0x0601142F RID: 70703 RVA: 0x006B3684 File Offset: 0x006B1884
		private static void PersistMappingsOrThrow(ICollection<SidMapData> mappings)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829002U), ULSCat.msoulscat_WSS_Migrate, "mappings", mappings);
			int num = 3;
			bool flag = false;
			while (!flag)
			{
				try
				{
					SPSidMapping spsidMapping = new SPSidMapping();
					spsidMapping.WriteSidMappings(mappings);
					flag = true;
				}
				catch (Exception ex)
				{
					flag = false;
					num--;
					ULS.SendTraceTag(20829003U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "SPSidMapping.WriteSidMappings fails. Retries remaining: '{0}', Exception: '{1}'.", new object[]
					{
						num.ToString(CultureInfo.InvariantCulture),
						ex
					});
					if (num == 0)
					{
						throw;
					}
					ULS.SendTraceTag(20829004U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Retrying WriteSidMappings after backoff. Backoff (ms): '{0}'.", new object[] { 10000.ToString(CultureInfo.InvariantCulture) });
					Thread.Sleep(10000);
				}
			}
			ULS.SendTraceTag(20829005U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Successfully persisted mappings. Retries remaining: '{0}'.", new object[] { num.ToString(CultureInfo.InvariantCulture) });
		}

		// Token: 0x0400B6EE RID: 46830
		private Dictionary<Guid, Guid> m_FarmIdMappings;

		// Token: 0x0400B6EF RID: 46831
		private HashSet<string> m_SourceSkipMigrationList;

		// Token: 0x0400B6F0 RID: 46832
		private Dictionary<string, SPMigrationMappingData> m_MappingData;

		// Token: 0x02001B21 RID: 6945
		public enum SPMigrateEntityMappingFormat
		{
			// Token: 0x0400B6F2 RID: 46834
			None,
			// Token: 0x0400B6F3 RID: 46835
			ClaimMigrationOnlineToOnline,
			// Token: 0x0400B6F4 RID: 46836
			ClaimMigrationOnlineToOnlineForDeletingEntity
		}
	}
}
