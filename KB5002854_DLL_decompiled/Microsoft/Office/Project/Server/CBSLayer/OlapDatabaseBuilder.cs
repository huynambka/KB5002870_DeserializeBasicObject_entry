using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using Microsoft.AnalysisServices;
using Microsoft.AnalysisServices.Core;
using Microsoft.Office.Project.PI.CBSCommon;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.CBSLayer;

internal class OlapDatabaseBuilder
{
	private sealed class OlapDatabaseNames : ILocalizable
	{
		public const string c_OlapDatabaseSuffix = "DA_OlapDatabase_";

		private string m_Name;

		public OlapDatabaseNames(string Name)
		{
			m_Name = Name;
		}

		public string GetKeyName()
		{
			return m_Name;
		}

		public string GetLocalizedNameId()
		{
			return "DA_OlapDatabase_" + m_Name.Replace(" ", "_");
		}
	}

	private sealed class OlapLoc
	{
		public const string c_Fiscal_Day_attribute = "Fiscal Day attribute";

		public const string c_AllDataCaption = "Alldata";

		public const string c_TimeByDay = "TimeByDay";

		public const string c_TimeByDay1 = "TimeByDay 1";

		public const string c_All = "All ";

		public const string c_Day = "Day";

		public const string c_Week = "Week";

		public const string c_Month = "Month";

		public const string c_Quarter = "Quarter";

		public const string c_Year = "Year";

		public const string c_Fiscal_Period = "Fiscal Period";

		public const string c_Fiscal_Quarter = "Fiscal Quarter";

		public const string c_Fiscal_Year = "Fiscal Year";

		public const string c_Fiscal_Day = "Fiscal Day";

		public const string c_Fiscal_Period_attribute = "Fiscal Period attribute";

		public const string c_Fiscal_Quarter_attribute = "Fiscal Quarter attribute";

		public const string c_Fiscal_Year_attribute = "Fiscal Year attribute";

		public const string c_Day_attribute = "Day attribute";

		public const string c_Week_attribute = "Week attribute";

		public const string c_Month_attribute = "Month attribute";

		public const string c_Quarter_attribute = "Quarter attribute";

		public const string c_Year_attribute = "Year attribute";

		public const string c_Unknown = "Unknown";

		public const string c_attribute = " attribute";

		public const string c_Level = " Level";

		public const string c_All_level = "All level";

		private CBSResource m_cbsResource;

		public OlapLoc(CBSResource cbsResource)
		{
			m_cbsResource = cbsResource;
		}

		public string GetNameUniqueID(string Name)
		{
			return Name;
		}

		public string GetDefaultLanguageName(string Name)
		{
			return Name;
		}

		public string GetLocalizedName(string Name)
		{
			string localizedString = m_cbsResource.GetLocalizedString(new OlapDatabaseNames(Name).GetLocalizedNameId());
			if (!string.IsNullOrEmpty(localizedString))
			{
				return localizedString;
			}
			return Name;
		}
	}

	private static class ConvertType
	{
		public static CalculationType AmoCalculationType(PropertType propertyType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected I4, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			return (CalculationType)((int)propertyType switch
			{
				0 => 2, 
				1 => 0, 
				2 => 1, 
				_ => throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, "Invalid Type"), 
			});
		}

		public static PropertType OlapCalculationType(CalculationType calcType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected I4, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			return (PropertType)((int)calcType switch
			{
				2 => 0, 
				0 => 1, 
				1 => 2, 
				_ => throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, "Invalid Type"), 
			});
		}
	}

	private class JoinSegment
	{
		private string m_fromTableName;

		private string m_fromTableAlias;

		private string m_fromColumnName;

		private string m_toTableName;

		private string m_toTableAlias;

		private string m_toColumnName;

		internal string FromTableName => m_fromTableName;

		internal string FromTableAlias => m_fromTableAlias;

		internal string FromColumnName => m_fromColumnName;

		internal string ToTableName => m_toTableName;

		internal string ToTableAlias => m_toTableAlias;

		internal string ToColumnName => m_toColumnName;

		internal JoinSegment(string fromTableName, string fromTableAlias, string fromColumnName, string toTableName, string toTableAlias, string toColumnName)
		{
			m_fromTableName = fromTableName;
			m_fromTableAlias = fromTableAlias;
			m_fromColumnName = fromColumnName;
			m_toTableName = toTableName;
			m_toTableAlias = toTableAlias;
			m_toColumnName = toColumnName;
		}

		internal static bool IsTheSameJoin(JoinSegment joinSegment1, JoinSegment joinSegment2)
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			if (joinSegment1.ToTableAlias == joinSegment2.ToTableAlias && joinSegment1.ToTableName != joinSegment2.ToTableName)
			{
				throw new CBSProcessException(CubeStatus.CbsProcessErrorId.MetadataProcessingFailure, string.Format(CultureInfo.InvariantCulture, "Invalid join segments detected. The same alias is used for different tables. Alias: {0}. Table1: {1}. Table2: {2}", new object[3] { joinSegment1.ToTableAlias, joinSegment1.ToTableName, joinSegment2.ToTableName }));
			}
			if (joinSegment1.FromTableAlias == joinSegment2.FromTableAlias && joinSegment1.FromColumnName == joinSegment2.FromColumnName && joinSegment1.ToTableAlias == joinSegment2.ToTableAlias)
			{
				return joinSegment1.ToColumnName == joinSegment2.ToColumnName;
			}
			return false;
		}
	}

	private class CubeToDimensionProcessor
	{
		private string m_cubeName;

		private List<CubeToDimensionLink> m_cubeToDimensionLinkList;

		private List<JoinSegment> m_joinSegmentList;

		public string CubeName => m_cubeName;

		public CubeToDimensionProcessor(string cubeName)
		{
			m_cubeName = cubeName;
			m_cubeToDimensionLinkList = new List<CubeToDimensionLink>();
			m_joinSegmentList = new List<JoinSegment>();
		}

		internal void AddDimensionLink(CubeToDimensionLink cubeToDimensionLink)
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			m_cubeToDimensionLinkList.Add(cubeToDimensionLink);
			List<JoinNode> joinNodeList = cubeToDimensionLink.JoinPath.GetJoinNodeList();
			if (joinNodeList.Count > 0)
			{
				if (joinNodeList.Count == 1)
				{
					throw new CBSProcessException(CubeStatus.CbsProcessErrorId.MetadataProcessingFailure, string.Format(CultureInfo.InvariantCulture, "Invalid call to AddDimensionLink. A join path to dimension {0} has only one element.", new object[1] { cubeToDimensionLink.DimensionName }));
				}
				JoinNode val = joinNodeList[0];
				JoinNode val2 = joinNodeList[1];
				if (JoinNode.SameTableAlias(val, val2))
				{
					throw new CBSProcessException(CubeStatus.CbsProcessErrorId.MetadataProcessingFailure, string.Format(CultureInfo.InvariantCulture, "Invalid call to AddDimensionLink. A join path has the first nodes using the same alias: {0}", new object[1] { val.TableAlias }));
				}
				JoinNode fromNode = val;
				for (int i = 1; i < joinNodeList.Count; i++)
				{
					JoinNode val3 = joinNodeList[i];
					AddJoin(cubeToDimensionLink.DimensionName, fromNode, val3);
					fromNode = val3;
				}
			}
		}

		internal List<JoinSegment> GetJoinSegments()
		{
			return m_joinSegmentList;
		}

		internal List<CubeToDimensionLink> GetCubeToDimensionLinkList()
		{
			return m_cubeToDimensionLinkList;
		}

		private void AddJoin(string dimensionName, JoinNode fromNode, JoinNode toNode)
		{
			JoinSegment joinSegment = new JoinSegment(fromNode.TableName, fromNode.TableAlias, fromNode.FromColumnName, toNode.TableName, toNode.TableAlias, toNode.ToColumnName);
			foreach (JoinSegment joinSegment2 in m_joinSegmentList)
			{
				if (JoinSegment.IsTheSameJoin(joinSegment, joinSegment2))
				{
					return;
				}
			}
			m_joinSegmentList.Add(joinSegment);
		}
	}

	internal class PermissionDescriptionRules
	{
		private string m_Name;

		private string m_ID;

		private string m_Description;

		private string m_LinkedRoleName;

		private ReadAccess m_Read;

		private bool m_Process;

		private ReadDefinitionAccess m_ReadDefintion;

		private WriteAccess m_Write;

		private ReadSourceDataAccess m_ReadSourceData;

		private bool m_Administer;

		internal string LinkedRoleName => m_LinkedRoleName;

		internal string ID => m_ID;

		internal string Name => m_Name;

		internal Permission PermissionRules
		{
			set
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				m_ID = ((NamedComponent)value).ID;
				m_Description = ((NamedComponent)value).Description;
				m_Process = value.Process;
				m_Read = value.Read;
				m_Write = value.Write;
				m_LinkedRoleName = ((NamedComponent)value.Role).Name;
				m_ReadDefintion = value.ReadDefinition;
			}
		}

		internal DatabasePermission DatabasePermissionRules
		{
			set
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				m_ID = ((NamedComponent)value).ID;
				m_Description = ((NamedComponent)value).Description;
				m_Process = ((Permission)value).Process;
				m_Read = ((Permission)value).Read;
				m_Write = ((Permission)value).Write;
				m_LinkedRoleName = ((NamedComponent)((Permission)value).Role).Name;
				m_ReadDefintion = ((Permission)value).ReadDefinition;
				m_Administer = value.Administer;
			}
		}

		internal ReadSourceDataAccess CubeDimensionRead
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return m_ReadSourceData;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				m_ReadSourceData = value;
			}
		}

		internal PermissionDescriptionRules(string Name)
		{
			m_Name = Name;
		}

		internal void RestorePermission(Permission permission)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			((NamedComponent)permission).Description = m_Description;
			permission.Process = m_Process;
			permission.Read = m_Read;
			permission.Write = m_Write;
			permission.ReadDefinition = m_ReadDefintion;
		}

		internal void RestorePermission(DatabasePermission permission)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			((NamedComponent)permission).Description = m_Description;
			((Permission)permission).Process = m_Process;
			((Permission)permission).Read = m_Read;
			((Permission)permission).Write = m_Write;
			((Permission)permission).ReadDefinition = m_ReadDefintion;
			permission.Administer = m_Administer;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Permission Name :{0}.Description: {1} LinkedRole: {2}", new object[3] { m_Name, m_Description, m_LinkedRoleName });
		}
	}

	internal class DatabaseRoleDescription
	{
		private string m_name;

		private string m_description;

		private List<string> m_membersList;

		internal List<string> Members => m_membersList;

		internal string Name => m_name;

		internal string Description => m_description;

		internal DatabaseRoleDescription(Role role)
		{
			m_name = ((NamedComponent)role).Name;
			m_description = ((NamedComponent)role).Description;
			m_membersList = new List<string>();
			AddMembers(((Role)role).Members);
		}

		private void AddMembers(RoleMemberCollection members)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			foreach (RoleMember item in (IEnumerable)members)
			{
				RoleMember val = item;
				m_membersList.Add(val.Name);
			}
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}. UserList: {1}", new object[2] { Name, m_membersList });
		}
	}

	internal class PermissionsPerCube
	{
		private string m_cubeName;

		private List<PermissionDescriptionRules> m_PermissionsList;

		internal string CubeName => m_cubeName;

		internal PermissionsPerCube(string name)
		{
			m_cubeName = name;
			m_PermissionsList = new List<PermissionDescriptionRules>();
		}

		internal void AddPermission(CubePermission permission)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (permission != null)
			{
				PermissionDescriptionRules permissionDescriptionRules = new PermissionDescriptionRules(((NamedComponent)permission).Name);
				permissionDescriptionRules.PermissionRules = (Permission)(object)permission;
				permissionDescriptionRules.CubeDimensionRead = permission.ReadSourceData;
				m_PermissionsList.Add(permissionDescriptionRules);
			}
		}

		internal List<PermissionDescriptionRules> GetPermissions()
		{
			return m_PermissionsList;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Name: '{0}' PermissionsCount: {1}", new object[2]
			{
				CubeName,
				GetPermissions().Count
			});
		}
	}

	private const string c_strASRoleName = "ProjectServerViewOlapDataRole";

	private const string c_projectServerSiteUIDPrefix = "Project Server Site UID: ";

	private const int c_guidStringLength = 36;

	private CBSResource m_cbsResource;

	private List<PermissionDescriptionRules> m_cachedDatabasePermissionDescriptionList;

	private List<PermissionsPerCube> m_cachedCubePermissionsList;

	private List<DatabaseRoleDescription> m_cachedDatabaseRolesList;

	private List<CalculatedMemberDescription> m_cachedCalculatedMemberList;

	private List<CubeToDimensionProcessor> m_cachedCubeToDimensionProcessorList;

	private CubeGenerationSettings m_cubeGenerationSettings;

	private OlapDatabaseDescription m_olapDatabaseDescription;

	private CubeAdmin m_cubeAdmin;

	private Guid m_requestUid;

	private IPlatformContext m_context;

	private CubeStatus.BuildStage m_buildStage;

	private OlapLoc m_olapLoc;

	private List<string> m_defaultRoleMembers = new List<string>();

	internal OlapDatabaseBuilder(IPlatformContext context, CubeStatus.BuildStage buildStage, CubeAdmin cubeAdmin, Guid requestUid, CBSResource cbsResource, CubeGenerationSettings cubeGenerationSettings, OlapDatabaseDescription olapDatabaseDescription)
	{
		m_context = context;
		m_buildStage = buildStage;
		m_cubeAdmin = cubeAdmin;
		m_requestUid = requestUid;
		m_cubeGenerationSettings = cubeGenerationSettings;
		m_olapDatabaseDescription = olapDatabaseDescription;
		m_cbsResource = cbsResource;
		m_olapLoc = new OlapLoc(cbsResource);
		m_cachedDatabasePermissionDescriptionList = new List<PermissionDescriptionRules>();
		m_cachedCubePermissionsList = new List<PermissionsPerCube>();
		m_cachedDatabaseRolesList = new List<DatabaseRoleDescription>();
		m_cachedCalculatedMemberList = new List<CalculatedMemberDescription>();
		m_cachedCubeToDimensionProcessorList = new List<CubeToDimensionProcessor>();
	}

	private void SaveCbsStatusMessageLocalized(CubeStatus.BuildStage buildStage, CubeStatus.MessageStatus messageStatus, string msgTextID, params object[] args)
	{
		string formattedString = m_cbsResource.GetFormattedString(msgTextID, args);
		m_cubeAdmin.SaveCbsStatusMessage(m_requestUid, messageStatus, buildStage, CubeStatus.MessageLevel.ProcessSubLevel, formattedString);
	}

	private void SaveCBSTraceStatusMessage(CubeStatus.BuildStage buildStage, CubeStatus.MessageStatus messageStatus, string messageText)
	{
		m_cubeAdmin.SaveCbsStatusMessage(m_requestUid, messageStatus, buildStage, CubeStatus.MessageLevel.ProcessSubLevelHidden, messageText);
	}

	private Server ConnectToAnalysisServer()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0054: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Server val = new Server();
		string analysisServerName = m_cubeGenerationSettings.AnalysisServerName;
		try
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Connect to Analysis Server '{0}'", new object[1] { m_cubeGenerationSettings.AnalysisServerName }));
			((Server)val).Connect(analysisServerName);
			return val;
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorConnectingToASServer", new object[2]
			{
				analysisServerName,
				((Exception)(object)ex2).Message
			});
			if (val != null)
			{
				try
				{
					((Server)val).Disconnect();
				}
				catch (Exception)
				{
				}
				((Component)(object)val).Dispose();
				val = null;
			}
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.ASConnectionFailure, formattedString, (Exception)(object)ex2);
		}
		catch (Exception ex4)
		{
			string formattedString2 = m_cbsResource.GetFormattedString("CBS_ErrorConnectingToASServer", new object[2] { m_cubeGenerationSettings.AnalysisServerName, ex4.Message });
			if (val != null)
			{
				try
				{
					((Server)val).Disconnect();
				}
				catch (Exception)
				{
				}
				((Component)(object)val).Dispose();
				val = null;
			}
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.ASConnectionFailure, formattedString2, ex4);
		}
	}

	private static Guid ExtractSiteUidFromOlapDatabaseDescription(Database oldASDatabase)
	{
		string description = ((NamedComponent)oldASDatabase).Description;
		if (description == null)
		{
			return Guid.Empty;
		}
		int num = description.IndexOf("Project Server Site UID: ", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return Guid.Empty;
		}
		if (description.Length < num + "Project Server Site UID: ".Length + 36)
		{
			return Guid.Empty;
		}
		string g = description.Substring(num + "Project Server Site UID: ".Length, 36);
		try
		{
			return new Guid(g);
		}
		catch (Exception)
		{
			return Guid.Empty;
		}
	}

	private void BackupDatabasePermissions(Database ASDatabase)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (DatabasePermission item in (ModelComponentCollection)ASDatabase.DatabasePermissions)
		{
			DatabasePermission val = item;
			if (!(((NamedComponent)((Permission)val).Role).Name == "ProjectServerViewOlapDataRole"))
			{
				PermissionDescriptionRules permissionDescriptionRules = new PermissionDescriptionRules(((NamedComponent)val).Name);
				permissionDescriptionRules.DatabasePermissionRules = val;
				m_cachedDatabasePermissionDescriptionList.Add(permissionDescriptionRules);
			}
		}
	}

	private void BackupCubesPermissions(Database ASDatabase)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		foreach (Cube item in (ModelComponentCollection)ASDatabase.Cubes)
		{
			Cube val = item;
			PermissionsPerCube permissionsPerCube = new PermissionsPerCube(((NamedComponent)val).Name);
			foreach (CubePermission item2 in (ModelComponentCollection)val.CubePermissions)
			{
				CubePermission val2 = item2;
				if (!(((NamedComponent)((Permission)val2).Role).Name == "ProjectServerViewOlapDataRole"))
				{
					permissionsPerCube.AddPermission(val2);
				}
			}
			if (permissionsPerCube.GetPermissions().Count > 0)
			{
				m_cachedCubePermissionsList.Add(permissionsPerCube);
			}
		}
	}

	private void BackupDatabaseRoles(Database ASDatabase)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (Role item2 in (ModelComponentCollection)ASDatabase.Roles)
		{
			Role val = item2;
			if (((NamedComponent)val).Name == "ProjectServerViewOlapDataRole")
			{
				SaveMembersOfDefaultGroup(val);
				continue;
			}
			DatabaseRoleDescription item = new DatabaseRoleDescription(val);
			m_cachedDatabaseRolesList.Add(item);
		}
	}

	private void SaveMembersOfDefaultGroup(Role role)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (RoleMember item in (IEnumerable)((Role)role).Members)
		{
			RoleMember val = item;
			m_defaultRoleMembers.Add(val.Name);
		}
	}

	private void BackupDatabaseAndCubePermissions(Database ASDatabase)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			BackupDatabasePermissions(ASDatabase);
			BackupCubesPermissions(ASDatabase);
			BackupDatabaseRoles(ASDatabase);
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorBackingUpRoles", new object[1] { ex.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void BackupCubeCalculatedMembers(Cube cube)
	{
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		try
		{
			foreach (MdxScript item in (ModelComponentCollection)cube.MdxScripts)
			{
				MdxScript val = item;
				if (string.Compare(((NamedComponent)val).Description, CalculatedMemberDescription.IntrinsicCalculatedCommandDescription, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					continue;
				}
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Backing up user defined calculated measure for Cube '{0}'. Calculated member '{1}' ", new object[2]
				{
					((NamedComponent)cube).Name,
					((NamedComponent)val).Name
				}));
				CalculatedMemberDescription val2 = new CalculatedMemberDescription(((NamedComponent)cube).Name, ((NamedComponent)val).Name, ((NamedComponent)val).Description);
				foreach (Command item2 in (IEnumerable)val.Commands)
				{
					Command val3 = item2;
					val2.Commands.Add(val3.Text);
				}
				foreach (CalculationProperty item3 in (ModelComponentCollection)val.CalculationProperties)
				{
					CalculationProperty val4 = item3;
					CalculationProperty val5 = new CalculationProperty(val4.CalculationReference, ConvertType.OlapCalculationType(val4.CalculationType));
					foreach (Translation item4 in (ModelComponentCollection)val4.Translations)
					{
						Translation val6 = item4;
						val5.Translations.Add(new CBSTranslation(val6.Language, val6.Caption));
					}
					val2.Properties.Add(val5);
				}
				m_cachedCalculatedMemberList.Add(val2);
			}
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorBackingUpMembers", new object[2]
			{
				((NamedComponent)cube).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void BackupPreviousCubeSettings(Database oldASDatabase)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		BackupDatabaseAndCubePermissions(oldASDatabase);
		foreach (Cube item in (ModelComponentCollection)oldASDatabase.Cubes)
		{
			Cube cube = item;
			BackupCubeCalculatedMembers(cube);
		}
	}

	private void RestorePermissionsForAllCubes(Database ASDatabase, RestoreErrorCollection errorList)
	{
		foreach (PermissionsPerCube cachedCubePermissions in m_cachedCubePermissionsList)
		{
			Cube val = ASDatabase.Cubes.FindByName(cachedCubePermissions.CubeName);
			if (val != null)
			{
				RestorePermissionsForOneCube(val, cachedCubePermissions, errorList);
				((MajorObject)val).Update();
			}
			else
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot restore Permissions for cube {0}. Cube not found.", new object[1] { cachedCubePermissions.CubeName }));
			}
		}
	}

	private void RestorePermissionsForOneCube(Cube cube, PermissionsPerCube cubePermissions, RestoreErrorCollection errorList)
	{
		foreach (PermissionDescriptionRules permission in cubePermissions.GetPermissions())
		{
			try
			{
				RestoreOnePermissionForOneCube(cube, permission);
			}
			catch (Exception ex)
			{
				errorList.AddRestoringPermissionsError(permission.Name, ex);
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Fail to restore a permission in the OLAP cube {0}. Permissions: '{1}'", new object[2]
				{
					((NamedComponent)cube).Name,
					permission.Name
				}));
			}
		}
	}

	private void RestoreOnePermissionForOneCube(Cube cube, PermissionDescriptionRules cubePermissionDescription)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		CubePermission val = cube.CubePermissions.FindByName(cubePermissionDescription.Name);
		if (val != null)
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, "RestoreOnePermissionForOneCube: This case shouldn't ever happen, if so there is a flaw in the code");
			return;
		}
		Role val2 = cube.Parent.Roles.FindByName(cubePermissionDescription.LinkedRoleName);
		if (val2 == null)
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Error: Role '{0}' does not exist in current Database '{1}' ", new object[2]
			{
				cubePermissionDescription.LinkedRoleName,
				((NamedComponent)cube.Parent).Name
			}));
		}
		else
		{
			val = cube.CubePermissions.Add(((NamedComponent)val2).ID, cubePermissionDescription.Name, cubePermissionDescription.ID);
			cubePermissionDescription.RestorePermission((Permission)(object)val);
			val.ReadSourceData = cubePermissionDescription.CubeDimensionRead;
			((MajorObject)val).Update();
		}
	}

	private void RestoredCachedCalculatedMembers(Database ASDatabase, RestoreErrorCollection errorList)
	{
		foreach (CalculatedMemberDescription cachedCalculatedMember in m_cachedCalculatedMemberList)
		{
			try
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Restore calculated member '{0}'", new object[1] { ((object)cachedCalculatedMember).ToString() }));
				DefineCalculatedMember(ASDatabase, cachedCalculatedMember);
			}
			catch (Exception ex)
			{
				errorList.AddCalculatedMembersError(cachedCalculatedMember.MemberName, ex);
				try
				{
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Fail to restore calculated member: '{0}'", new object[1] { ((object)cachedCalculatedMember).ToString() }));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private void RestorePreviousCubeSettings(Database ASDatabase)
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		RestoreErrorCollection restoreErrorCollection = new RestoreErrorCollection();
		RestoreDatabaseAndCubePermissions(ASDatabase, restoreErrorCollection);
		RestoredCachedCalculatedMembers(ASDatabase, restoreErrorCollection);
		if (!restoreErrorCollection.HasErrors())
		{
			return;
		}
		string text = "";
		if (restoreErrorCollection.HasErrorsRestoringCalculatedMembers())
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ObjectErrorPair errorListRestoringCalculatedMember in restoreErrorCollection.GetErrorListRestoringCalculatedMembers())
			{
				stringBuilder.Append(errorListRestoringCalculatedMember.Ex.Message);
				stringBuilder.Append(" ");
				stringBuilder.Append(errorListRestoringCalculatedMember.ObjectName);
				stringBuilder.Append(" ");
			}
			text += m_cbsResource.GetFormattedString("CBS_ErrorRestoringMembers", new object[1] { stringBuilder.ToString() });
			text += " ";
		}
		if (restoreErrorCollection.HasErrorsRestoringPermissions())
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (ObjectErrorPair errorListRestoringPermission in restoreErrorCollection.GetErrorListRestoringPermissions())
			{
				stringBuilder2.Append(errorListRestoringPermission.Ex.Message);
				stringBuilder2.Append(" ");
				stringBuilder2.Append(errorListRestoringPermission.ObjectName);
				stringBuilder2.Append(" ");
			}
			text += m_cbsResource.GetFormattedString("CBS_ErrorRestoringOlapRoles", new object[1] { stringBuilder2.ToString() });
		}
		throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, text);
	}

	private void RestoreDatabaseAndCubePermissions(Database ASDatabase, RestoreErrorCollection errorList)
	{
		RestoreASDatabaseRoles(ASDatabase, errorList);
		RestoreASDatabasePermissions(ASDatabase, errorList);
		RestorePermissionsForAllCubes(ASDatabase, errorList);
	}

	private void VerifySiteOwner(Server AnalysisServer, Database oldASDatabase, Guid siteUid)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Guid guid = ExtractSiteUidFromOlapDatabaseDescription(oldASDatabase);
		if (guid != siteUid)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorAttemptToOverwrite", new object[0]);
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.AttemptToOverwrite, formattedString);
		}
	}

	private void RestoreASDatabaseRoles(Database ASDatabase, RestoreErrorCollection errorList)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		foreach (DatabaseRoleDescription cachedDatabaseRoles in m_cachedDatabaseRolesList)
		{
			try
			{
				Role val = ASDatabase.Roles.Add(cachedDatabaseRoles.Name);
				((NamedComponent)val).Description = cachedDatabaseRoles.Description;
				int num = 0;
				foreach (string member in cachedDatabaseRoles.Members)
				{
					RoleMember val2 = new RoleMember(member);
					SecurityIdentifier userSID = GetUserSID(member);
					if (userSID == null)
					{
						num++;
						SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Failed to add the NT account '{0}' to the Project Server default OLAP role {1}", new object[2] { member, cachedDatabaseRoles.Name }));
					}
					else
					{
						val2.Sid = userSID.Value;
						((Role)val).Members.Add(val2);
					}
				}
				if (num > 0)
				{
					SaveCbsStatusMessageLocalized(m_buildStage, CubeStatus.MessageStatus.Warning, "CBS_ErrorAddingSomeNTAccountToOlapRole", num, cachedDatabaseRoles.Name);
				}
				((MajorObject)val).Update();
			}
			catch (Exception ex)
			{
				errorList.AddRestoringPermissionsError(cachedDatabaseRoles.Name, ex);
				try
				{
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Fail to restore a role in the OLAP database {0}. Role: '{1}'", new object[2]
					{
						((NamedComponent)ASDatabase).Name,
						cachedDatabaseRoles.ToString()
					}));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private void RestoreASDatabasePermissions(Database ASDatabase, RestoreErrorCollection errorList)
	{
		foreach (PermissionDescriptionRules cachedDatabasePermissionDescription in m_cachedDatabasePermissionDescriptionList)
		{
			try
			{
				RestoreOneOlapDatabasePermission(ASDatabase, cachedDatabasePermissionDescription);
			}
			catch (Exception ex)
			{
				errorList.AddRestoringPermissionsError(cachedDatabasePermissionDescription.Name, ex);
				try
				{
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Fail to restore a Permission in the OLAP database {0}. DatabasePermission: '{1}'", new object[2]
					{
						((NamedComponent)ASDatabase).Name,
						cachedDatabasePermissionDescription.ToString()
					}));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private Database CreateEmptyDatabase(Server AnalysisServer, string databaseName)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Create empty database '{0}'", new object[1] { databaseName }));
			Database val = AnalysisServer.Databases.Add(databaseName);
			string text = "";
			if (m_cubeGenerationSettings.AsDatabaseDescription != null)
			{
				text = m_cubeGenerationSettings.AsDatabaseDescription;
			}
			text = string.Format(CultureInfo.InvariantCulture, "{0}\n{1}{2}", new object[3] { text, "Project Server Site UID: ", m_olapDatabaseDescription.SiteUid });
			((NamedComponent)val).Description = text;
			((Database)val).LastUpdate = PlatformContextUtility.GetCurrentDateTime(m_context);
			((MajorObject)val).Update();
			return val;
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapDatabase", new object[2] { databaseName, ex.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private static DataItem CreateDataItem(DataSourceView dsv, string tableName, string columnName)
	{
		return CreateDataItem(dsv, tableName, columnName, OleDbType.Empty);
	}

	private static DataItem CreateDataItem(DataSourceView dsv, string tableName, string columnName, OleDbType oleType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		DataTable dataTable = dsv.Schema.Tables[tableName];
		DataColumn dataColumn = dataTable.Columns[columnName];
		return new DataItem(tableName, columnName, (oleType == OleDbType.Empty) ? OleDbTypeConverter.GetRestrictedOleDbType(dataColumn.DataType) : oleType);
	}

	private void SetFiscalTimeHierarchy(Dimension dimensionTime, DataSourceView dataSourceView, TimeDimensionDescription timeDimensionDescription)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Expected O, but got Unknown
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DimensionAttribute val = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Fiscal Day attribute"));
			AddAttributeTranslations(val.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Day attribute"));
			val.Usage = (AttributeUsage)0;
			val.Type = (AttributeType)47;
			val.OrderBy = (OrderBy)0;
			val.MembersWithData = (MembersWithData)0;
			val.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val.EstimatedCount = 3L;
			val.AttributeHierarchyVisible = false;
			val.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberKeyDay"));
			val.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberNameDay");
			DimensionAttribute val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("TimeByDay 1"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("TimeByDay 1"));
			val2.Usage = (AttributeUsage)1;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "TimeByDay"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "TimeByDay", OleDbType.WChar);
			val2.AttributeHierarchyVisible = false;
			AttributeRelationship val3 = new AttributeRelationship(((NamedComponent)val).ID);
			val3.Visible = false;
			val2.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Fiscal Period attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Period attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)133;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberKeyPeriod"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberNamePeriod");
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Fiscal Period");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Period"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Fiscal Quarter attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Quarter attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)174;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberKeyQuarter"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberNameQuarter");
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Fiscal Quarter");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Quarter"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Fiscal Year attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Year attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)236;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberKeyYear"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "FiscalMemberNameYear", OleDbType.WChar);
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Fiscal Year");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Year"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			Hierarchy val4 = dimensionTime.Hierarchies.Add(((DimensionDescription)timeDimensionDescription).Name);
			AddTranslations(val4.Translations, (ILocalizable)(object)timeDimensionDescription);
			val4.AllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)timeDimensionDescription).Name);
			AddTranslations(val4.AllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)timeDimensionDescription).Name));
			val4.AllowDuplicateNames = true;
			Level val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Fiscal Year"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Year"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Fiscal Year attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Fiscal Quarter"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Quarter"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Fiscal Quarter attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Fiscal Period"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Period"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Fiscal Period attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Fiscal Day"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Fiscal Day"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Fiscal Day attribute");
			((MajorObject)dimensionTime).Update();
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapDimension", new object[2]
			{
				((DimensionDescription)timeDimensionDescription).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void SetCalendarTimeHierarchy(Dimension dimensionTime, DataSourceView dataSourceView, TimeDimensionDescription timeDimensionDescription)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected O, but got Unknown
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Expected O, but got Unknown
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DimensionAttribute val = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Day attribute"));
			AddAttributeTranslations(val.Translations, (ILocalizable)(object)new OlapDatabaseNames("Day attribute"));
			val.Usage = (AttributeUsage)0;
			val.Type = (AttributeType)47;
			val.OrderBy = (OrderBy)0;
			val.MembersWithData = (MembersWithData)0;
			val.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val.EstimatedCount = 3L;
			val.AttributeHierarchyVisible = false;
			val.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberKeyDay"));
			val.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberNameDay");
			DimensionAttribute val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("TimeByDay"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("TimeByDay"));
			val2.Usage = (AttributeUsage)1;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "TimeByDay"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "TimeByDay", OleDbType.WChar);
			val2.AttributeHierarchyVisible = false;
			AttributeRelationship val3 = new AttributeRelationship(((NamedComponent)val).ID);
			val3.Visible = false;
			val2.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Week attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Week attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)234;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberKeyWeek"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberNameWeek");
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Week");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Week"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Month attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Month attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)133;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberKeyMonth"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberNameMonth");
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Month");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Month"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Quarter attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Quarter attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)174;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberKeyQuarter"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberNameQuarter");
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Quarter");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Quarter"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			val2 = dimensionTime.Attributes.Add(m_olapLoc.GetNameUniqueID("Year attribute"));
			AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames("Year attribute"));
			val2.Usage = (AttributeUsage)0;
			val2.Type = (AttributeType)236;
			val2.OrderBy = (OrderBy)0;
			val2.EstimatedCount = 3L;
			val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberKeyYear"));
			val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)timeDimensionDescription).TableAlias, "CalendarMemberNameYear", OleDbType.WChar);
			val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
			val2.AttributeHierarchyVisible = false;
			val3 = null;
			val3 = new AttributeRelationship(((NamedComponent)val2).ID);
			val3.Name = m_olapLoc.GetDefaultLanguageName("Year");
			AddTranslations(val3.Translations, (ILocalizable)(object)new OlapDatabaseNames("Year"));
			val3.RelationshipType = (RelationshipType)0;
			val3.Visible = false;
			val.AttributeRelationships.Add(val3);
			Hierarchy val4 = dimensionTime.Hierarchies.Add(((DimensionDescription)timeDimensionDescription).Name);
			AddTranslations(val4.Translations, (ILocalizable)(object)timeDimensionDescription);
			val4.AllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)timeDimensionDescription).Name);
			AddTranslations(val4.AllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)timeDimensionDescription).Name));
			val4.AllowDuplicateNames = true;
			Level val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Year"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Year"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Year attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Quarter"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Quarter"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Quarter attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Month"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Month"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Month attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Week"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Week"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Week attribute");
			val5 = val4.Levels.Add(m_olapLoc.GetNameUniqueID("Day"));
			AddTranslations(val5.Translations, (ILocalizable)(object)new OlapDatabaseNames("Day"));
			val5.SourceAttributeID = m_olapLoc.GetNameUniqueID("Day attribute");
			((MajorObject)dimensionTime).Update();
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapDimension", new object[2]
			{
				((DimensionDescription)timeDimensionDescription).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private string GetDateTimeFilterClause(string tableName, string columnName, DateTime dtStart, DateTime dtEnd)
	{
		string empty = string.Empty;
		return DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal) + "." + tableName + "." + columnName + " >= " + GetODBCDateFormat(dtStart) + " AND " + DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal) + "." + tableName + "." + columnName + " <= " + GetODBCDateFormat(dtEnd);
	}

	public static string GetODBCDateFormat(DateTime dt)
	{
		StringBuilder stringBuilder = new StringBuilder(32);
		stringBuilder.Append("{d '");
		if (dt == DateTime.MinValue)
		{
			stringBuilder.Append(ValidationConst.MinProjectDate.Year.ToString("D4", CultureInfo.InvariantCulture));
		}
		else
		{
			stringBuilder.Append(dt.Year.ToString("D4", CultureInfo.InvariantCulture));
		}
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Month.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Day.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append("'}");
		return stringBuilder.ToString();
	}

	private void AddTranslations(TranslationCollection trans, ILocalizable localizedDescription)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		Collection<CBSTranslation> translationsForString = m_cbsResource.GetTranslationsForString(localizedDescription.GetLocalizedNameId());
		foreach (CBSTranslation item in translationsForString)
		{
			trans.Add(new Translation(item.Lcid, string.IsNullOrEmpty(item.ResourceName) ? localizedDescription.GetKeyName() : item.ResourceName));
		}
	}

	private void AddAttributeTranslations(AttributeTranslationCollection attributeTrans, ILocalizable localizedDescription)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		Collection<CBSTranslation> translationsForString = m_cbsResource.GetTranslationsForString(localizedDescription.GetLocalizedNameId());
		foreach (CBSTranslation item in translationsForString)
		{
			attributeTrans.Add(new AttributeTranslation(item.Lcid, string.IsNullOrEmpty(item.ResourceName) ? localizedDescription.GetKeyName() : item.ResourceName));
		}
	}

	private void CreateSharedTimeDimension(Database ASDatabase, DataSourceView dataSourceView, TimeDimensionDescription timeDimensionDescritpion)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		Dimension val = ASDatabase.Dimensions.FindByName(((DimensionDescription)timeDimensionDescritpion).Name);
		if (val != null)
		{
			((MajorObject)val).Drop();
		}
		val = ASDatabase.Dimensions.Add(((DimensionDescription)timeDimensionDescritpion).Name);
		((NamedComponent)val).Description = ((DimensionDescription)timeDimensionDescritpion).Description;
		AddTranslations(val.Translations, (ILocalizable)(object)timeDimensionDescritpion);
		val.Source = (Binding)new DataSourceViewBinding(dataSourceView.DataSourceID);
		val.Type = (DimensionType)1;
		val.UnknownMemberName = m_olapLoc.GetDefaultLanguageName("Unknown");
		AddTranslations(val.UnknownMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("Unknown"));
		val.ProcessingMode = (ProcessingMode)0;
		val.ProcessingGroup = (ProcessingGroup)1;
		val.AttributeAllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)timeDimensionDescritpion).Name);
		AddTranslations(val.AttributeAllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)timeDimensionDescritpion).Name));
		val.ProcessingGroup = (ProcessingGroup)1;
		if (((DimensionDescription)timeDimensionDescritpion).Name == "Time")
		{
			SetCalendarTimeHierarchy(val, dataSourceView, timeDimensionDescritpion);
		}
		if (((DimensionDescription)timeDimensionDescritpion).Name == "Fiscal Time")
		{
			SetFiscalTimeHierarchy(val, dataSourceView, timeDimensionDescritpion);
		}
	}

	private void CreateSharedDegenerateDimension(Database ASDatabase, DataSourceView dataSourceView, DegenerateDimensionDescription degnerateDimension)
	{
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		Dimension val = ASDatabase.Dimensions.FindByName(((DimensionDescription)degnerateDimension).Name);
		if (val != null)
		{
			((MajorObject)val).Drop();
		}
		val = ASDatabase.Dimensions.Add(((DimensionDescription)degnerateDimension).Name);
		((NamedComponent)val).Description = ((DimensionDescription)degnerateDimension).Description;
		AddTranslations(val.Translations, (ILocalizable)(object)degnerateDimension);
		val.Source = (Binding)new DataSourceViewBinding(dataSourceView.DataSourceID);
		val.UnknownMember = (UnknownMemberBehavior)0;
		val.UnknownMemberName = m_olapLoc.GetDefaultLanguageName("Unknown");
		AddTranslations(val.UnknownMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("Unknown"));
		val.ProcessingMode = (ProcessingMode)0;
		val.ProcessingGroup = (ProcessingGroup)1;
		DimensionAttribute val2 = val.Attributes.Add(m_olapLoc.GetNameUniqueID(((DimensionDescription)degnerateDimension).Name + " attribute"));
		AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames(((DimensionDescription)degnerateDimension).Name + " attribute"));
		((NamedComponent)val2).Description = m_olapLoc.GetLocalizedName(((DimensionDescription)degnerateDimension).Name + " Level");
		val2.Usage = (AttributeUsage)1;
		val2.EstimatedCount = 3L;
		val2.MembersWithData = (MembersWithData)0;
		val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
		val2.AttributeHierarchyVisible = false;
		val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)degnerateDimension).TableAlias, ((DimensionDescription)degnerateDimension).MemberKeyColumn));
		val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)degnerateDimension).TableAlias, ((DimensionDescription)degnerateDimension).MemberNameColumn, OleDbType.WChar);
		Hierarchy val3 = val.Hierarchies.Add(((DimensionDescription)degnerateDimension).Name);
		AddTranslations(val3.Translations, (ILocalizable)(object)degnerateDimension);
		val3.AllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)degnerateDimension).Name);
		AddTranslations(val3.AllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)degnerateDimension).Name));
		val3.AllowDuplicateNames = true;
		Level val4 = val3.Levels.Add(((DimensionDescription)degnerateDimension).Name);
		AddTranslations(val4.Translations, (ILocalizable)(object)degnerateDimension);
		((NamedComponent)val4).Description = m_olapLoc.GetLocalizedName(((DimensionDescription)degnerateDimension).Name + " Level");
		val4.SourceAttribute = val2;
		try
		{
			((MajorObject)val).Update();
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapDimension", new object[2]
			{
				((DimensionDescription)degnerateDimension).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void CreateParentChildSharedDimension(Database ASDatabase, DataSourceView dataSourceView, ParentChildDimensionDescription parentChildDimension)
	{
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected I4, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		Dimension val = ASDatabase.Dimensions.FindByName(((DimensionDescription)parentChildDimension).Name);
		if (val != null)
		{
			((MajorObject)val).Drop();
		}
		val = ASDatabase.Dimensions.Add(((DimensionDescription)parentChildDimension).Name);
		AddTranslations(val.Translations, (ILocalizable)(object)parentChildDimension);
		((NamedComponent)val).Description = ((DimensionDescription)parentChildDimension).Description;
		val.Source = (Binding)new DataSourceViewBinding(dataSourceView.DataSourceID);
		val.Type = (DimensionType)0;
		val.ProcessingMode = (ProcessingMode)0;
		val.ProcessingGroup = (ProcessingGroup)1;
		val.UnknownMember = (UnknownMemberBehavior)0;
		val.AttributeAllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)parentChildDimension).Name);
		AddTranslations(val.AttributeAllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)parentChildDimension).Name));
		DimensionAttribute val2 = null;
		val2 = val.Attributes.Add(m_olapLoc.GetNameUniqueID(((DimensionDescription)parentChildDimension).Name + " attribute"));
		AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames(m_olapLoc.GetNameUniqueID(((DimensionDescription)parentChildDimension).Name + " attribute")));
		val2.Usage = (AttributeUsage)1;
		val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)parentChildDimension).TableAlias, ((DimensionDescription)parentChildDimension).MemberKeyColumn));
		val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)parentChildDimension).TableAlias, ((DimensionDescription)parentChildDimension).MemberNameColumn);
		val2.AttributeHierarchyVisible = false;
		AttributeRelationship val3 = val2.AttributeRelationships.Add(((DimensionDescription)parentChildDimension).Name);
		val3.AttributeID = ((DimensionDescription)parentChildDimension).Name;
		val3.Visible = false;
		DimensionAttribute val4 = null;
		DimensionAttribute val5 = null;
		foreach (PropertyDescription property in ((DimensionDescription)parentChildDimension).GetProperties())
		{
			val4 = val.Attributes.Add(property.Name);
			AddAttributeTranslations(val4.Translations, (ILocalizable)(object)property);
			((NamedComponent)val4).Description = property.Description;
			val4.AttributeHierarchyEnabled = false;
			val4.AttributeHierarchyVisible = true;
			val4.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)parentChildDimension).TableAlias, property.ColumnName));
			val2.AttributeRelationships.Add(((NamedComponent)val4).ID);
			if (property.Name == parentChildDimension.OrderingMemberProperty)
			{
				val5 = val4;
			}
		}
		DimensionAttribute val6 = null;
		val6 = val.Attributes.Add(((DimensionDescription)parentChildDimension).Name);
		AddAttributeTranslations(val6.Translations, (ILocalizable)(object)parentChildDimension);
		val6.Usage = (AttributeUsage)2;
		val6.EstimatedCount = 3L;
		val6.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)parentChildDimension).TableAlias, parentChildDimension.ParentKeyColumn));
		val6.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)parentChildDimension).TableAlias, ((DimensionDescription)parentChildDimension).MemberNameColumn);
		val6.MemberNamesUnique = false;
		val6.KeyUniquenessGuarantee = false;
		val6.MembersWithData = (MembersWithData)1;
		AddTranslations(val6.NamingTemplateTranslations, (ILocalizable)(object)new OlapDatabaseNames(((DimensionDescription)parentChildDimension).Name + " Level"));
		val6.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
		LevelOrdering ordering = parentChildDimension.Ordering;
		switch ((int)ordering)
		{
		case 0:
			val2.OrderBy = (OrderBy)0;
			break;
		case 1:
			val2.OrderBy = (OrderBy)1;
			break;
		case 2:
			if (val5 == null)
			{
				string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorDimensionPropertyWasNotFound", new object[2]
				{
					((DimensionDescription)parentChildDimension).Name,
					parentChildDimension.OrderingMemberProperty
				});
				throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString);
			}
			val2.OrderBy = (OrderBy)2;
			val2.OrderByAttributeID = ((NamedComponent)val5).ID;
			break;
		}
		try
		{
			((MajorObject)val).Update();
		}
		catch (Exception ex)
		{
			string formattedString2 = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapDimension", new object[2]
			{
				((DimensionDescription)parentChildDimension).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString2, ex);
		}
	}

	private void CreateRegularSharedDimension(Database ASDatabase, DataSourceView dataSourceView, RegularDimensionDescription regularDimension)
	{
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		Dimension val = ASDatabase.Dimensions.FindByName(((DimensionDescription)regularDimension).Name);
		if (val != null)
		{
			((MajorObject)val).Drop();
		}
		val = ASDatabase.Dimensions.Add(((DimensionDescription)regularDimension).Name);
		AddTranslations(val.Translations, (ILocalizable)(object)regularDimension);
		((NamedComponent)val).Description = ((DimensionDescription)regularDimension).Description;
		val.Source = (Binding)new DataSourceViewBinding(dataSourceView.DataSourceID);
		val.UnknownMemberName = m_olapLoc.GetDefaultLanguageName("Unknown");
		AddTranslations(val.UnknownMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("Unknown"));
		val.ProcessingMode = (ProcessingMode)0;
		val.ProcessingGroup = (ProcessingGroup)1;
		val.AttributeAllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)regularDimension).Name);
		AddTranslations(val.AttributeAllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)regularDimension).Name));
		DimensionAttribute val2 = val.Attributes.Add(m_olapLoc.GetNameUniqueID(((DimensionDescription)regularDimension).Name + " attribute"));
		AddAttributeTranslations(val2.Translations, (ILocalizable)(object)new OlapDatabaseNames(m_olapLoc.GetNameUniqueID(((DimensionDescription)regularDimension).Name + " attribute")));
		((NamedComponent)val2).Description = m_olapLoc.GetLocalizedName(((DimensionDescription)regularDimension).Name + " Level");
		val2.Usage = (AttributeUsage)1;
		val2.Type = (AttributeType)180;
		val2.OrderBy = (OrderBy)1;
		val2.EstimatedCount = 3L;
		val2.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)regularDimension).TableAlias, ((DimensionDescription)regularDimension).MemberKeyColumn));
		val2.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)regularDimension).TableAlias, ((DimensionDescription)regularDimension).MemberNameColumn, OleDbType.WChar);
		val2.MembersWithData = (MembersWithData)0;
		val2.MembersWithDataCaption = m_olapLoc.GetLocalizedName("Alldata");
		val2.AttributeHierarchyVisible = false;
		foreach (PropertyDescription property in ((DimensionDescription)regularDimension).GetProperties())
		{
			DimensionAttribute val3 = val.Attributes.Add(property.Name);
			AddAttributeTranslations(val3.Translations, (ILocalizable)(object)property);
			((NamedComponent)val3).Description = property.Description;
			val3.KeyColumns.Add(CreateDataItem(dataSourceView, ((DimensionDescription)regularDimension).TableAlias, property.ColumnName));
			val3.NameColumn = CreateDataItem(dataSourceView, ((DimensionDescription)regularDimension).TableAlias, property.ColumnName, OleDbType.WChar);
			val3.AttributeHierarchyVisible = false;
			val3.AttributeHierarchyEnabled = false;
			AttributeRelationship val4 = new AttributeRelationship(((NamedComponent)val3).ID);
			val4.Name = property.Name;
			val4.RelationshipType = (RelationshipType)0;
			val2.AttributeRelationships.Add(val4);
		}
		Hierarchy val5 = val.Hierarchies.Add(((DimensionDescription)regularDimension).Name);
		AddTranslations(val5.Translations, (ILocalizable)(object)regularDimension);
		val5.AllMemberName = m_olapLoc.GetDefaultLanguageName("All " + ((DimensionDescription)regularDimension).Name);
		AddTranslations(val5.AllMemberTranslations, (ILocalizable)(object)new OlapDatabaseNames("All " + ((DimensionDescription)regularDimension).Name));
		val5.AllowDuplicateNames = true;
		((NamedComponent)val5).Description = m_olapLoc.GetLocalizedName("All level");
		Level val6 = val5.Levels.Add(((DimensionDescription)regularDimension).Name);
		AddTranslations(val6.Translations, (ILocalizable)(object)regularDimension);
		val6.SourceAttribute = val2;
		((NamedComponent)val6).Description = m_olapLoc.GetLocalizedName("All level");
		try
		{
			((MajorObject)val).Update();
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapDimension", new object[2]
			{
				((DimensionDescription)regularDimension).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void CreateSharedDimension(Database ASDatabase, DataSourceView dataSourceView, DimensionDescription dimensionDescription)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		DimensionType dimensionType = dimensionDescription.GetDimensionType();
		switch ((int)dimensionType)
		{
		case 0:
			CreateSharedTimeDimension(ASDatabase, dataSourceView, (TimeDimensionDescription)dimensionDescription);
			break;
		case 1:
			CreateSharedDegenerateDimension(ASDatabase, dataSourceView, (DegenerateDimensionDescription)dimensionDescription);
			break;
		case 2:
			CreateParentChildSharedDimension(ASDatabase, dataSourceView, (ParentChildDimensionDescription)dimensionDescription);
			break;
		case 3:
			CreateRegularSharedDimension(ASDatabase, dataSourceView, (RegularDimensionDescription)dimensionDescription);
			break;
		default:
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorInvalidDimensionType", new object[1] { dimensionDescription.GetDimensionType() });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString);
		}
		}
	}

	private void CreateAllSharedDimensions(Database ASDatabase, DataSourceView dataSourceView)
	{
		foreach (DimensionDescription sharedDimension in m_olapDatabaseDescription.GetSharedDimensions())
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Create Shared dimension for '{0}'", new object[1] { sharedDimension.Name }));
			CreateSharedDimension(ASDatabase, dataSourceView, sharedDimension);
		}
	}

	private void AddTableView(DataSourceView dsv, OleDbConnection connection, string tableName, string tableAlias, string queryColumnName, string filterQuery)
	{
		//IL_02aa: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		DataTable[] array = null;
		DataTable dataTable = null;
		StringBuilder stringBuilder = new StringBuilder();
		string selectCommandText = "SELECT * FROM [" + DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal) + "].[" + tableName + "] WHERE 1=0";
		using OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, connection);
		try
		{
			string messageText = string.Format(CultureInfo.InvariantCulture, "Filling Schema for TableAlias '{0}' Based on Table Name '{1}' into DataSourceView '{2}'", new object[3]
			{
				tableAlias,
				tableName,
				((NamedComponent)dsv).Name
			});
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, messageText);
			array = oleDbDataAdapter.FillSchema(dsv.Schema, SchemaType.Mapped, tableAlias);
			if (array.Length > 0)
			{
				dataTable = array[0];
				int num = 0;
				foreach (DataColumn column in dataTable.Columns)
				{
					column.ColumnName = column.ColumnName.TrimEnd(" ".ToCharArray());
					stringBuilder.Append((num == 0) ? " " : ", ");
					stringBuilder.Append(column.ColumnName);
					num++;
				}
				if (!dataTable.Columns.Contains(queryColumnName))
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Failed to add tableview to DSV since the column '{0}' doesn't exist in the table '{1}'", new object[2] { queryColumnName, tableName });
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, text);
					throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, text);
				}
				dataTable.ExtendedProperties.Add("Name", tableName);
				dataTable.ExtendedProperties.Add("TableType", "View");
				dataTable.ExtendedProperties.Add("DbTableName", tableAlias);
				dataTable.ExtendedProperties.Add("FriendlyName", tableAlias);
				dataTable.ExtendedProperties.Add("IsLogical", "true");
				dataTable.ExtendedProperties.Add("QueryBuilder", "SpecificQueryBuilder");
				dataTable.ExtendedProperties.Add("QueryDefinition", "SELECT" + stringBuilder.ToString() + " FROM [" + DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal) + "].[" + tableName + "] WHERE " + filterQuery);
				return;
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Error Filling current schema for TableView '{0}'", new object[1] { tableAlias });
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, text2);
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, text2);
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorAddingTableViewToDatabase", new object[2]
			{
				tableName,
				((Exception)(object)ex2).Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, (Exception)(object)ex2);
		}
		catch (Exception ex3)
		{
			string formattedString2 = m_cbsResource.GetFormattedString("CBS_ErrorAddingTableViewToDatabase", new object[2] { tableName, ex3.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString2, ex3);
		}
		finally
		{
			dataTable = null;
			array = null;
		}
	}

	private void AddTable(DataSourceView dsv, OleDbConnection connection, string tableName, string tableAlias)
	{
		//IL_01b0: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		DataTable[] array = null;
		DataTable dataTable = null;
		string selectCommandText = "SELECT * FROM [" + DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal) + "].[" + tableName + "] WHERE 1=0";
		using OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, connection);
		try
		{
			string messageText = string.Format(CultureInfo.InvariantCulture, "Filling Schema for TableAlias '{0}' Based on Table Name '{1}' into DataSourceView '{2}'", new object[3]
			{
				tableAlias,
				tableName,
				((NamedComponent)dsv).Name
			});
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, messageText);
			array = oleDbDataAdapter.FillSchema(dsv.Schema, SchemaType.Mapped, tableAlias);
			if (array.Length > 0)
			{
				dataTable = array[0];
				foreach (DataColumn column in dataTable.Columns)
				{
					column.ColumnName = column.ColumnName.TrimEnd(" ".ToCharArray());
				}
				dataTable.ExtendedProperties.Add("TableType", "Table");
				dataTable.ExtendedProperties.Add("DbSchemaName", DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal));
				dataTable.ExtendedProperties.Add("DbTableName", tableName);
				dataTable.ExtendedProperties.Add("FriendlyName", tableAlias);
				dataTable.ExtendedProperties.Add("Name", tableName);
				return;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "Error Filling current schema for table '{0}'", new object[1] { tableAlias });
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, text);
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, text);
		}
		catch (AmoException ex)
		{
			AmoException ex2 = ex;
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorAddingTableToDatabase", new object[2]
			{
				tableName,
				((Exception)(object)ex2).Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, (Exception)(object)ex2);
		}
		catch (Exception ex3)
		{
			string formattedString2 = m_cbsResource.GetFormattedString("CBS_ErrorAddingTableToDatabase", new object[2] { tableName, ex3.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString2, ex3);
		}
		finally
		{
			dataTable = null;
			array = null;
		}
	}

	private void AddRelation(DataSourceView dsv, string fkTableName, string fkColumnName, string pkTableName, string pkColumnName)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DataColumn childColumn = dsv.Schema.Tables[fkTableName].Columns[fkColumnName];
			DataColumn parentColumn = dsv.Schema.Tables[pkTableName].Columns[pkColumnName];
			string name = "FK_" + fkTableName + "_" + fkColumnName + "_To_" + pkTableName + "_" + pkColumnName;
			if (!dsv.Schema.Relations.Contains(name))
			{
				dsv.Schema.Relations.Add(name, parentColumn, childColumn, createConstraints: true);
			}
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorAddingRelation", new object[5] { fkTableName, fkColumnName, pkTableName, pkColumnName, ex.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private DataSourceView CreateDataSourceView(Database ASDatabase, string dsvName)
	{
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		OleDbConnection oleDbConnection = null;
		try
		{
			DataSourceView val = ASDatabase.DataSourceViews.FindByName(dsvName);
			if (val != null)
			{
				((MajorObject)val).Drop();
			}
			val = ASDatabase.DataSourceViews.Add(dsvName);
			val.DataSourceID = dsvName;
			val.Schema = new DataSet();
			val.Schema.Locale = CultureInfo.CurrentCulture;
			oleDbConnection = new OleDbConnection(val.DataSource.ConnectionString);
			foreach (DimensionDescription sharedDimension in m_olapDatabaseDescription.GetSharedDimensions())
			{
				if (val.Schema.Tables.Contains(sharedDimension.TableAlias))
				{
					continue;
				}
				DimensionType dimensionType = sharedDimension.GetDimensionType();
				if ((int)dimensionType == 0)
				{
					if (m_cubeGenerationSettings.DateFilterSet)
					{
						string dateTimeFilterClause = GetDateTimeFilterClause(sharedDimension.TableName, "TimeByDay", m_cubeGenerationSettings.StartDateRange, m_cubeGenerationSettings.EndDateRange);
						AddTableView(val, oleDbConnection, sharedDimension.TableName, sharedDimension.TableAlias, "TimeByDay", dateTimeFilterClause);
					}
					else
					{
						AddTable(val, oleDbConnection, sharedDimension.TableName, sharedDimension.TableAlias);
					}
				}
				else
				{
					AddTable(val, oleDbConnection, sharedDimension.TableName, sharedDimension.TableAlias);
				}
			}
			foreach (CubeDescription cube in m_olapDatabaseDescription.GetCubes())
			{
				if (!val.Schema.Tables.Contains(cube.FactTableName))
				{
					if (cube.CanFilterOnDateTime && m_cubeGenerationSettings.DateFilterSet)
					{
						string dateTimeFilterClause2 = GetDateTimeFilterClause(cube.FactTableName, "TimeByDay", m_cubeGenerationSettings.StartDateRange, m_cubeGenerationSettings.EndDateRange);
						AddTableView(val, oleDbConnection, cube.FactTableName, cube.FactTableName, "TimeByDay", dateTimeFilterClause2);
					}
					else
					{
						AddTable(val, oleDbConnection, cube.FactTableName, cube.FactTableName);
					}
				}
			}
			foreach (CubeToDimensionProcessor cachedCubeToDimensionProcessor in m_cachedCubeToDimensionProcessorList)
			{
				foreach (JoinSegment joinSegment in cachedCubeToDimensionProcessor.GetJoinSegments())
				{
					if (!val.Schema.Tables.Contains(joinSegment.FromTableAlias))
					{
						AddTable(val, oleDbConnection, joinSegment.FromTableName, joinSegment.FromTableAlias);
					}
					if (!val.Schema.Tables.Contains(joinSegment.ToTableAlias))
					{
						AddTable(val, oleDbConnection, joinSegment.ToTableName, joinSegment.ToTableAlias);
					}
				}
			}
			((MajorObject)val).Update();
			return val;
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorAddingDataSourceView", new object[3]
			{
				dsvName,
				((NamedComponent)ASDatabase).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private DataSource CreateDataSource(Database ASDatabase, string dsName)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DataSource val = ASDatabase.DataSources.FindByName(dsName);
			if (val != null)
			{
				((MajorObject)val).Drop();
			}
			val = (DataSource)(object)ASDatabase.DataSources.Add(dsName);
			val.ConnectionString = m_cubeGenerationSettings.OlapDataSourceConnectionString;
			((MajorObject)val).Update();
			return val;
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorAddingDataSource", new object[3]
			{
				dsName,
				((NamedComponent)ASDatabase).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private int CreateMeasureGroupsForVirtualCube(VirtualCubeDescription virtualCubeDescription, Cube cubeVirtual)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		Dimension val = null;
		CubeDimension val2 = null;
		foreach (DimensionDescription componentDimension in virtualCubeDescription.GetComponentDimensions())
		{
			val = cubeVirtual.Parent.Dimensions.FindByName(componentDimension.Name);
			if (val == null)
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Warning, string.Format(CultureInfo.InvariantCulture, "Database '{0}' doesn't include Dimension '{1}'", new object[2]
				{
					((NamedComponent)cubeVirtual.Parent).Name,
					componentDimension.Name
				}));
				continue;
			}
			val2 = cubeVirtual.Dimensions.Find(((NamedComponent)val).ID);
			if (val2 == null)
			{
				cubeVirtual.Dimensions.Add(((NamedComponent)val).ID, componentDimension.Name, componentDimension.Name);
			}
		}
		foreach (CubeDescription componentCube in virtualCubeDescription.GetComponentCubeList())
		{
			MeasureGroup val3 = cubeVirtual.MeasureGroups.FindByName(componentCube.Name);
			if (val3 != null)
			{
				((MajorObject)val3).Drop();
			}
			Cube val4 = cubeVirtual.Parent.Cubes.FindByName(componentCube.Name);
			if (val4 == null)
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Warning, string.Format(CultureInfo.InvariantCulture, "CreateMeasureGroupsForVirtualCube: Error finding linked cube: '{0}'", new object[1] { componentCube.Name }));
				continue;
			}
			val3 = cubeVirtual.MeasureGroups.Add(componentCube.Name);
			AddTranslations(val3.Translations, (ILocalizable)(object)componentCube);
			val3.ErrorConfiguration = new ErrorConfiguration();
			val3.ErrorConfiguration.KeyDuplicate = (ErrorOption)0;
			val3.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
			val3.ErrorConfiguration.KeyErrorAction = (KeyErrorAction)1;
			val3.ErrorConfiguration.NullKeyConvertedToUnknown = (ErrorOption)0;
			val3.StorageMode = (StorageMode)0;
			val3.ProcessingMode = (ProcessingMode)0;
			val3.Type = (MeasureGroupType)0;
			val3.IgnoreUnrelatedDimensions = false;
			val3.Source = new MeasureGroupBinding(".", ((NamedComponent)val4).ID, ((NamedComponent)val4.MeasureGroups[0]).ID);
			foreach (VirtualComponentMeasure componentMeasure in virtualCubeDescription.GetComponentMeasures())
			{
				if (componentMeasure.SourceCubeName == ((NamedComponent)val4).Name)
				{
					string text = CBSStringUtility.TruncateStringTo50(CBSStringUtility.SanitizeString(componentMeasure.VirtualName));
					Measure val5 = val4.MeasureGroups[0].Measures.FindByName(componentMeasure.SourceMeasureName);
					if (val5 != null)
					{
						Measure val6 = val3.Measures.Add(text, text);
						val6.Source = new DataItem((Binding)new MeasureBinding(((NamedComponent)val5).ID), val5.Source.DataType);
					}
				}
			}
		}
		return ((ModelComponentCollection)cubeVirtual.MeasureGroups).Count;
	}

	private void CreatePartition(MeasureGroup mg, CubeDescription cubeDescription)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		Partition val = mg.Partitions.Add(((NamedComponent)mg).Name);
		val.StorageMode = (StorageMode)0;
		val.EstimatedRows = 164558L;
		val.EstimatedSize = 958L;
		val.AggregationPrefix = ((NamedComponent)mg).Name + "_";
		val.Source = (TabularBinding)new TableBinding(((NamedComponent)mg.Parent.DataSource).ID, DataStoreEnum.ReportingStore.GetSchemaName(m_context.Dal), cubeDescription.FactTableName);
		val.ProcessingMode = (ProcessingMode)0;
	}

	private Measure AddMeasure(MeasureGroup mg, MeasureDescription measureDescription)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (mg == null)
		{
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.ASEntityLimitation, "Error setting up MeasureGroup function");
		}
		string text = CBSStringUtility.TruncateStringTo50(CBSStringUtility.SanitizeString(measureDescription.Name));
		Measure val = mg.Measures.Add(text);
		AddTranslations(val.Translations, (ILocalizable)(object)measureDescription);
		switch (measureDescription.DsoAggregateType)
		{
		case -1:
			val.AggregateFunction = (AggregationFunction)4;
			break;
		case 0:
			val.AggregateFunction = (AggregationFunction)0;
			break;
		case 1:
			val.AggregateFunction = (AggregationFunction)1;
			break;
		case 2:
			val.AggregateFunction = (AggregationFunction)2;
			break;
		case 3:
			val.AggregateFunction = (AggregationFunction)3;
			break;
		default:
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.ASEntityLimitation, "Error with Measure Aggregate functions");
		}
		return val;
	}

	private int CreateMeasureGroup(Cube cube, string strMeasureGroupName, CubeDescription cubeDescription)
	{
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		try
		{
			DataSourceView dsv = cube.Parent.DataSourceViews[0];
			MeasureGroup val = cube.MeasureGroups.FindByName(strMeasureGroupName);
			if (val != null)
			{
				((MajorObject)val).Drop();
			}
			val = cube.MeasureGroups.Add(strMeasureGroupName);
			AddTranslations(val.Translations, (ILocalizable)(object)cubeDescription);
			val.StorageMode = (StorageMode)0;
			val.ProcessingMode = (ProcessingMode)0;
			val.Type = (MeasureGroupType)0;
			val.ErrorConfiguration = new ErrorConfiguration();
			val.ErrorConfiguration.KeyDuplicate = (ErrorOption)0;
			val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
			val.ErrorConfiguration.KeyErrorAction = (KeyErrorAction)1;
			val.ErrorConfiguration.NullKeyConvertedToUnknown = (ErrorOption)0;
			foreach (MeasureDescription measure in cubeDescription.GetMeasures())
			{
				Measure val2 = AddMeasure(val, measure);
				((NamedComponent)val2).Description = measure.Description;
				val2.Source = CreateDataItem(dsv, cubeDescription.FactTableName, measure.ColumnName);
			}
			Dimension val3 = null;
			CubeDimension val4 = null;
			int num = 0;
			foreach (CubeToDimensionProcessor cachedCubeToDimensionProcessor in m_cachedCubeToDimensionProcessorList)
			{
				if (!(cachedCubeToDimensionProcessor.CubeName == ((NamedComponent)cube).Name))
				{
					continue;
				}
				foreach (CubeToDimensionLink cubeToDimensionLink in cachedCubeToDimensionProcessor.GetCubeToDimensionLinkList())
				{
					val3 = cube.Parent.Dimensions.FindByName(cubeToDimensionLink.DimensionName);
					if (val3 == null)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "Database '{0}' doesn't include Dimension '{1}'", new object[2]
						{
							((NamedComponent)cube.Parent).Name,
							cubeToDimensionLink.DimensionName
						});
						throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, text);
					}
					val4 = cube.Dimensions.Find(((NamedComponent)val3).ID);
					if (val4 == null)
					{
						cube.Dimensions.Add(((NamedComponent)val3).ID, cubeToDimensionLink.DimensionName, cubeToDimensionLink.DimensionName);
					}
					val4 = cube.Dimensions.GetByName(cubeToDimensionLink.DimensionName);
					RegularMeasureGroupDimension val5 = new RegularMeasureGroupDimension(((NamedComponent)val4).ID);
					val.Dimensions.Add((MeasureGroupDimension)(object)val5);
					DimensionAttribute keyAttribute = val4.Dimension.KeyAttribute;
					MeasureGroupAttribute val6 = val5.Attributes.Add(((NamedComponent)keyAttribute).ID);
					val6.Type = (MeasureGroupAttributeType)1;
					if (cubeToDimensionLink.HasExplicitMemberKeyColumn)
					{
						char[] trimChars = new char[1] { '"' };
						string[] array = cubeToDimensionLink.MemberKeyColumn.Split(".".ToCharArray());
						array[0] = array[0].Trim(trimChars);
						array[1] = array[1].Trim(trimChars);
						val6.KeyColumns.Add(CreateDataItem(dsv, array[0], array[1], keyAttribute.KeyColumns[0].DataType));
					}
					num++;
				}
			}
			CreatePartition(val, cubeDescription);
			return num;
		}
		catch (Exception)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Error in Building Default MeasureGroup '{0}'", new object[1] { strMeasureGroupName });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.GeneralFailure, text2);
		}
	}

	private void CreateCube(Database ASDatabase, DataSourceView dataSourceView, CubeDescription cubeDescription)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		try
		{
			string text = CBSStringUtility.TruncateStringTo50(CBSStringUtility.SanitizeString(cubeDescription.Name));
			Cube val = ASDatabase.Cubes.FindByName(text);
			if (val != null)
			{
				((MajorObject)val).Drop();
			}
			val = ASDatabase.Cubes.Add(text);
			((NamedComponent)val).Description = cubeDescription.Description;
			AddTranslations(val.Translations, (ILocalizable)(object)cubeDescription);
			val.EstimatedRows = 164558L;
			val.Source = new DataSourceViewBinding(dataSourceView.DataSourceID);
			val.Visible = true;
			int num = CreateMeasureGroup(val, ((NamedComponent)val).Name, cubeDescription);
			if (num > 0 && ((ModelComponentCollection)val.MeasureGroups[0].Measures).Count > 0)
			{
				cubeDescription.IsActive = true;
				((MajorObject)val).Update((UpdateOptions)1);
			}
			else
			{
				ASDatabase.Cubes.Remove(text);
			}
		}
		catch (CBSProcessException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingOlapCube", new object[2] { cubeDescription.Name, ex2.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex2);
		}
	}

	private void CreateAllCubes(Database ASDatabase, DataSourceView dataSourceView)
	{
		foreach (CubeDescription cube in m_olapDatabaseDescription.GetCubes())
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Create OLAP cube '{0}'", new object[1] { cube.Name }));
			CreateCube(ASDatabase, dataSourceView, cube);
		}
		((MajorObject)ASDatabase).Update();
	}

	private void CreateVirtualCube(Database ASDatabase, DataSourceView dataSourceView, VirtualCubeDescription virtualCubeDescription)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		try
		{
			string text = CBSStringUtility.TruncateStringTo50(CBSStringUtility.SanitizeString(virtualCubeDescription.Name));
			Cube val = ASDatabase.Cubes.FindByName(text);
			if (val != null)
			{
				((MajorObject)val).Drop();
			}
			val = ASDatabase.Cubes.Add(text);
			AddTranslations(val.Translations, (ILocalizable)(object)virtualCubeDescription);
			((NamedComponent)val).Description = virtualCubeDescription.Description;
			val.Source = new DataSourceViewBinding(dataSourceView.DataSourceID);
			val.Visible = true;
			int num = CreateMeasureGroupsForVirtualCube(virtualCubeDescription, val);
			if (num > 0)
			{
				((MajorObject)val).Update((UpdateOptions)1);
			}
			else
			{
				ASDatabase.Cubes.Remove(text);
			}
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorCreatingVistualCube", new object[2] { virtualCubeDescription.Name, ex });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void CreateAllVirtualCubes(Database ASDatabase, DataSourceView dataSourceView)
	{
		foreach (VirtualCubeDescription virtualCubeDescription in m_olapDatabaseDescription.GetVirtualCubeDescriptions())
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Create OLAP virtual cube '{0}'", new object[1] { virtualCubeDescription.Name }));
			CreateVirtualCube(ASDatabase, dataSourceView, virtualCubeDescription);
		}
		((MajorObject)ASDatabase).Update();
	}

	private void DefineCalculatedMember(Database ASDatabase, CalculatedMemberDescription calculatedMemberDescription)
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		try
		{
			Cube val = ASDatabase.Cubes.FindByName(calculatedMemberDescription.CubeName);
			if (val == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "DefineCalculatedMember called for a cube '{0}' that is not defined", new object[1] { calculatedMemberDescription.CubeName }));
			}
			MdxScript val2 = null;
			MdxScript val3 = val.MdxScripts.FindByName(calculatedMemberDescription.CubeName);
			if (val3 == null)
			{
				val2 = new MdxScript(calculatedMemberDescription.CubeName, calculatedMemberDescription.CubeName);
				((NamedComponent)val2).Description = calculatedMemberDescription.Description;
			}
			else
			{
				val2 = val3.Clone();
				((MajorObject)val3).Drop();
			}
			foreach (string command in calculatedMemberDescription.Commands)
			{
				bool flag = false;
				foreach (Command item in (IEnumerable)val2.Commands)
				{
					Command val4 = item;
					if (val4.Text == command)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Command val5 = new Command(command);
					val2.Commands.Add(val5);
				}
			}
			foreach (CalculationProperty property in calculatedMemberDescription.Properties)
			{
				if (val2.CalculationProperties.Contains(property.PropertyName))
				{
					continue;
				}
				CalculationProperty val6 = new CalculationProperty();
				val6.CalculationReference = property.PropertyName;
				val6.CalculationType = ConvertType.AmoCalculationType(property.Type);
				val6.Visible = true;
				foreach (CBSTranslation translation in property.Translations)
				{
					if (!string.IsNullOrEmpty(translation.ResourceName))
					{
						val6.Translations.Add(new Translation(translation.Lcid, translation.ResourceName));
					}
				}
				val2.CalculationProperties.Add(val6);
			}
			val.MdxScripts.Add(val2);
			((MajorObject)val).Update((UpdateOptions)1);
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorBuildCubeCalculatedMeasure", new object[3] { calculatedMemberDescription.MemberName, calculatedMemberDescription.CubeName, calculatedMemberDescription.MemberName });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	private void CreateStandardCalculatedMembers(Database ASDatabase, List<CalculatedMemberDescription> standardCalculatedMemberList)
	{
		foreach (CalculatedMemberDescription standardCalculatedMember in standardCalculatedMemberList)
		{
			if (ASDatabase.Cubes.FindByName(standardCalculatedMember.CubeName) != null)
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "CreateStandardCalculatedMembers failed for CubeName: '{0}' and MemberName: '{1}'", new object[2] { standardCalculatedMember.CubeName, standardCalculatedMember.MemberName }));
				DefineCalculatedMember(ASDatabase, standardCalculatedMember);
			}
		}
	}

	private void CreateUserDefinedCalculatedMembers(Database ASDatabase, List<CalculatedMemberDescription> userDefinedCalculatedMemberList)
	{
		foreach (CalculatedMemberDescription userDefinedCalculatedMember in userDefinedCalculatedMemberList)
		{
			if (ASDatabase.Cubes.Find(userDefinedCalculatedMember.CubeName) != null)
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Creating user defined calculated member '{0}'. Cube: '{1}'", new object[2] { userDefinedCalculatedMember.MemberName, userDefinedCalculatedMember.CubeName }));
				try
				{
					DefineCalculatedMember(ASDatabase, userDefinedCalculatedMember);
				}
				catch (Exception ex)
				{
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Failed to create user defined calculated member '{0}' for Cube: '{1}'. Error: {2}", new object[3]
					{
						userDefinedCalculatedMember.MemberName,
						userDefinedCalculatedMember.CubeName,
						ex.ToString()
					}));
				}
			}
		}
	}

	private void InitCubeToDimensionProcessorList()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		foreach (CubeDescription cube in m_olapDatabaseDescription.GetCubes())
		{
			int num = 0;
			CubeToDimensionProcessor cubeToDimensionProcessor = new CubeToDimensionProcessor(cube.Name);
			foreach (CubeToDimensionLink dimensionLink in cube.GetDimensionLinks())
			{
				if (!dimensionLink.IsDimensionEmpty)
				{
					if (num >= 128)
					{
						string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorBuildCubeDimensionLink", new object[1] { cube.Name });
						throw new CBSProcessException(CubeStatus.CbsProcessErrorId.ASEntityLimitation, formattedString);
					}
					cubeToDimensionProcessor.AddDimensionLink(dimensionLink);
					num++;
				}
			}
			m_cachedCubeToDimensionProcessorList.Add(cubeToDimensionProcessor);
		}
	}

	private void CreateDSVRelationships(DataSourceView dsv)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (CubeToDimensionProcessor cachedCubeToDimensionProcessor in m_cachedCubeToDimensionProcessorList)
			{
				foreach (JoinSegment joinSegment in cachedCubeToDimensionProcessor.GetJoinSegments())
				{
					AddRelation(dsv, joinSegment.FromTableAlias, joinSegment.FromColumnName, joinSegment.ToTableAlias, joinSegment.ToColumnName);
				}
			}
			((MajorObject)dsv).Update();
		}
		catch (Exception)
		{
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.GeneralFailure, "Can't set relationships between tables");
		}
	}

	private void BuildOlapDatabase(Database ASDatabase)
	{
		try
		{
			CreateDataSource(ASDatabase, "Project Reporting data source");
			InitCubeToDimensionProcessorList();
			DataSourceView val = CreateDataSourceView(ASDatabase, "Project Reporting data source");
			CreateDSVRelationships(val);
			CreateAllSharedDimensions(ASDatabase, val);
			CreateAllCubes(ASDatabase, val);
			CreateAllVirtualCubes(ASDatabase, val);
			CreateStandardCalculatedMembers(ASDatabase, m_olapDatabaseDescription.GetStandardCalculatedMembers());
			CreateUserDefinedCalculatedMembers(ASDatabase, m_olapDatabaseDescription.GetUserDefinedCalculatedMembers());
		}
		catch (Exception ex)
		{
			SaveCbsStatusMessageLocalized(m_buildStage, CubeStatus.MessageStatus.Fail, "BUILDCUBE_DSOFAIL", ex.Message);
			throw;
		}
	}

	private void RestoreOneOlapDatabasePermission(Database ASDatabase, PermissionDescriptionRules permissionDescription)
	{
		DatabasePermission val = ASDatabase.DatabasePermissions.FindByName(permissionDescription.Name);
		if (val == null)
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, "RestoreOneOlapDatabasePermission: This case shouldn't ever happen, if so there is a flaw in the code");
			return;
		}
		Role val2 = ASDatabase.Roles.FindByName(permissionDescription.LinkedRoleName);
		if (val2 == null)
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Error: Role '{0}' does not exist in current Database '{1}' ", new object[2]
			{
				permissionDescription.LinkedRoleName,
				((NamedComponent)ASDatabase).Name
			}));
		}
		else
		{
			val = ASDatabase.DatabasePermissions.Add(((NamedComponent)val2).ID, permissionDescription.Name, permissionDescription.ID);
			permissionDescription.RestorePermission(val);
			((MajorObject)val).Update();
		}
	}

	private static SecurityIdentifier GetUserSID(string UserName)
	{
		SecurityIdentifier securityIdentifier = null;
		try
		{
			NTAccount nTAccount = new NTAccount(UserName);
			return (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		}
		catch (IdentityNotMappedException)
		{
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (SystemException)
		{
			return null;
		}
	}

	private void SetDatabasePermissionsToRoles(Database ASDatabase)
	{
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		string text = "ProjectServerViewOlapDataRole";
		try
		{
			Role val = ASDatabase.Roles.FindByName(text);
			if (val != null)
			{
				SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Project Server default OLAP role {0} already present", new object[1] { text }));
				return;
			}
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Adding Project Server default OLAP role {0} ", new object[1] { text }));
			val = ASDatabase.Roles.Add(text);
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Successfully added Project Server default OLAP role {0} ", new object[1] { text }));
			int num = 0;
			foreach (string defaultRoleMember in m_defaultRoleMembers)
			{
				RoleMember val2 = new RoleMember(defaultRoleMember);
				SecurityIdentifier userSID = GetUserSID(defaultRoleMember);
				if (userSID == null)
				{
					num++;
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Failed to add the NT account '{0}' to the Project Server default OLAP role", new object[1] { defaultRoleMember }));
				}
				else
				{
					val2.Sid = userSID.Value;
					((Role)val).Members.Add(val2);
				}
			}
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Adding role members to Project Server default OLAP role {0} ", new object[1] { text }));
			((MajorObject)val).Update();
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Successfully added role members to Project Server default OLAP role {0} ", new object[1] { text }));
			if (num > 0)
			{
				SaveCbsStatusMessageLocalized(m_buildStage, CubeStatus.MessageStatus.Warning, "CBS_ErrorAddingSomeNTAccountToOlapRole", num, text);
			}
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Adding Project Server default OLAP role {0} to database permission list", new object[1] { text }));
			DatabasePermission val3 = ASDatabase.DatabasePermissions.Add(((NamedComponent)val).ID, text, text);
			val3.Administer = true;
			((MajorObject)val3).Update();
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Successfully added Project Server default OLAP role {0} to database permission list", new object[1] { text }));
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Adding Project Server default OLAP role {0} to all cubes ", new object[1] { text }));
			foreach (Cube item in (ModelComponentCollection)ASDatabase.Cubes)
			{
				Cube val4 = item;
				CubePermission val5 = val4.CubePermissions.FindByRole(text);
				if (val5 == null)
				{
					val5 = val4.CubePermissions.Add(((NamedComponent)val).ID, text, text);
					((Permission)val5).Read = (ReadAccess)1;
					((Permission)val5).Process = true;
					((Permission)val5).Write = (WriteAccess)1;
					((Permission)val5).ReadDefinition = (ReadDefinitionAccess)2;
					val5.ReadSourceData = (ReadSourceDataAccess)0;
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Adding Project Server default OLAP role {0} to cube {1} ", new object[2]
					{
						text,
						((NamedComponent)val4).Name
					}));
					((MajorObject)val5).Update();
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Adding Project Server default OLAP role {0} to cube {1} ", new object[2]
					{
						text,
						((NamedComponent)val4).Name
					}));
				}
				else
				{
					SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Fail, string.Format(CultureInfo.InvariantCulture, "Failed to add the Project Server default OLAP role {0} to cube {1}", new object[2]
					{
						text,
						((NamedComponent)val4).Name
					}));
				}
			}
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Successfully added Project Server default OLAP role {0} to all cubes", new object[1] { text }));
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorSettingOlapDatabaseRoles", new object[2]
			{
				((NamedComponent)ASDatabase).Name,
				ex.Message
			});
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure, formattedString, ex);
		}
	}

	public void GenerateOlapDatabase()
	{
		Server val = ConnectToAnalysisServer();
		try
		{
			Database val2 = val.Databases.FindByName(m_cubeGenerationSettings.AsDatabaseName);
			if (val2 != null)
			{
				VerifySiteOwner(val, val2, m_olapDatabaseDescription.SiteUid);
				BackupPreviousCubeSettings(val2);
				((MajorObject)val2).Drop();
			}
			Database val3 = CreateEmptyDatabase(val, m_cubeGenerationSettings.AsDatabaseName);
			BuildOlapDatabase(val3);
			RestorePreviousCubeSettings(val3);
			SetDatabasePermissionsToRoles(val3);
		}
		finally
		{
			try
			{
				((Server)val).Disconnect();
			}
			catch (Exception)
			{
			}
			val = null;
		}
	}

	private void ProcessOlapDatabase(Database ASDatabase)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SaveCBSTraceStatusMessage(m_buildStage, CubeStatus.MessageStatus.Information, string.Format(CultureInfo.InvariantCulture, "Process Olap database '{0}'", new object[1] { m_cubeGenerationSettings.AsDatabaseName }));
			((ProcessableMajorObject)ASDatabase).Process((ProcessType)0);
		}
		catch (Exception ex)
		{
			string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorProcessingOlapDatabase", new object[3] { m_cubeGenerationSettings.AsDatabaseName, m_cubeGenerationSettings.AnalysisServerName, ex.Message });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapProcessingFailure, formattedString, ex);
		}
	}

	public void ProcessOlapDatabase()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Server val = ConnectToAnalysisServer();
		try
		{
			Database val2 = val.Databases.FindByName(m_cubeGenerationSettings.AsDatabaseName);
			if (val2 == null)
			{
				string formattedString = m_cbsResource.GetFormattedString("CBS_ErrorProcessingOlapDatabaseNotFound", new object[2] { m_cubeGenerationSettings.AsDatabaseName, m_cubeGenerationSettings.AnalysisServerName });
				throw new CBSProcessException(CubeStatus.CbsProcessErrorId.OlapProcessingFailure, formattedString);
			}
			ProcessOlapDatabase(val2);
		}
		finally
		{
			try
			{
				((Server)val).Disconnect();
			}
			catch (Exception)
			{
			}
			val = null;
		}
	}
}
