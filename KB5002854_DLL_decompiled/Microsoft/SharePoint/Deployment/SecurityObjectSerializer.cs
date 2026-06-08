using System;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class SecurityObjectSerializer : DeploymentSerializationSurrogate
{
	private static SPGroup.SPGroupFlags[] s_groupFlags = new SPGroup.SPGroupFlags[4]
	{
		SPGroup.SPGroupFlags.OnlyAllowMembersViewMembership,
		SPGroup.SPGroupFlags.AllowMembersEditMembership,
		SPGroup.SPGroupFlags.AllowRequestToJoinLeave,
		SPGroup.SPGroupFlags.AutoAcceptRequestToJoinLeave
	};

	private static string[] s_groupFlagNames = new string[4] { "OnlyAllowMembersViewMembership", "AllowMembersEditMembership", "AllowRequestToJoinLeave", "AutoAcceptRequestToJoinLeave" };

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
		SPSite site = importStreamingContext.Site;
		XmlReader xmlReader = importStreamingContext.XmlReader;
		string fullTypeName = info.FullTypeName;
		SPWeb web = null;
		DeploymentObject deploymentObject = null;
		fullTypeName = fullTypeName.Substring(fullTypeName.LastIndexOf('.') + 1);
		switch (fullTypeName)
		{
		case "DeploymentRoles":
		case "DeploymentRoleX":
		case "DeploymentRoleAssignments":
		case "DeploymentRoleAssignmentX":
			deploymentObject = (DeploymentObject)obj;
			web = ResolveWebObject(importStreamingContext, deploymentObject.ParentWebId, deploymentObject.ParentWebUrl);
			break;
		}
		switch (fullTypeName)
		{
		case "DeploymentUserX":
		{
			UserXImport userXImport = new UserXImport(importStreamingContext, site, null, xmlReader);
			userXImport.Run();
			break;
		}
		case "DeploymentGroupX":
		{
			GroupXImport groupXImport = new GroupXImport(importStreamingContext, site, null, xmlReader);
			groupXImport.Run();
			break;
		}
		case "DeploymentRoles":
		{
			RolesImport rolesImport = new RolesImport(importStreamingContext, site, web, xmlReader, 100);
			rolesImport.Run();
			break;
		}
		case "DeploymentRoleAssignments":
		{
			RoleAssignmentsImport roleAssignmentsImport = new RoleAssignmentsImport(importStreamingContext, site, web, deploymentObject.ParentWebUrl, xmlReader, 1);
			roleAssignmentsImport.Run();
			break;
		}
		case "DeploymentRoleX":
		{
			RoleXImport roleXImport = new RoleXImport(importStreamingContext, site, web, xmlReader);
			roleXImport.Run();
			break;
		}
		case "DeploymentRoleAssignmentX":
		{
			RoleAssignmentXImport roleAssignmentXImport = new RoleAssignmentXImport(importStreamingContext, site, web, deploymentObject.ParentWebUrl, xmlReader);
			roleAssignmentXImport.Run();
			break;
		}
		}
		return null;
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		SPSite site = exportStreamingContext.Site;
		XmlTextWriter xmlWriter = exportStreamingContext.XmlWriter;
		ExportObject exportObject = (ExportObject)obj;
		Guid parentWebId = exportObject.ParentWebId;
		bool flag = IsRootElement(exportObject.ObjectType);
		if (flag)
		{
			XmlFormatter.StartEnvelope(xmlWriter, exportObject);
		}
		if (!(exportObject.Type == typeof(DeploymentUsers)) && !(exportObject.Type == typeof(DeploymentGroups)))
		{
			if (exportObject.Type == typeof(DeploymentRoles))
			{
				RolesExport rolesExport = new RolesExport(exportStreamingContext, site, parentWebId, xmlWriter, 100, "urn:deployment-manifest-schema");
				rolesExport.Run();
			}
			else if (exportObject.Type == typeof(DeploymentRoleAssignments))
			{
				RoleAssignmentsExport roleAssignmentsExport = new RoleAssignmentsExport(exportStreamingContext, site, parentWebId, xmlWriter, 1, "urn:deployment-manifest-schema");
				roleAssignmentsExport.Run();
			}
			else if (exportObject.Type == typeof(DeploymentUserX))
			{
				UserXExport userXExport = new UserXExport(exportStreamingContext, exportObject, site, parentWebId, xmlWriter);
				userXExport.Run();
			}
			else if (exportObject.Type == typeof(DeploymentGroupX))
			{
				GroupXExport groupXExport = new GroupXExport(exportStreamingContext, exportObject, site, parentWebId, xmlWriter);
				groupXExport.Run();
			}
			else if (exportObject.Type == typeof(DeploymentRoleX))
			{
				RoleXExport roleXExport = new RoleXExport(exportStreamingContext, exportObject, site, parentWebId, xmlWriter);
				roleXExport.Run();
			}
			else if (exportObject.Type == typeof(DeploymentRoleAssignmentX))
			{
				RoleAssignmentXExport roleAssignmentXExport = new RoleAssignmentXExport(exportStreamingContext, exportObject, site, parentWebId, xmlWriter);
				roleAssignmentXExport.Run();
			}
		}
		if (flag)
		{
			XmlFormatter.CloseEnvelope(xmlWriter);
		}
	}

	public static bool IsRootElement(SPObjectType type)
	{
		switch (type)
		{
		case SPObjectType.Users:
		case SPObjectType.UserX:
		case SPObjectType.Groups:
		case SPObjectType.GroupX:
		case SPObjectType.Roles:
		case SPObjectType.RoleX:
		case SPObjectType.RoleAssignments:
		case SPObjectType.RoleAssignmentX:
			return true;
		default:
			return false;
		}
	}

	public static bool IsRootElement(Type type)
	{
		if (!(type == typeof(DeploymentUsers)) && !(type == typeof(DeploymentUserX)) && !(type == typeof(DeploymentGroups)) && !(type == typeof(DeploymentGroupX)) && !(type == typeof(DeploymentRoles)) && !(type == typeof(DeploymentRoleX)) && !(type == typeof(DeploymentRoleAssignments)))
		{
			return type == typeof(DeploymentRoleAssignmentX);
		}
		return true;
	}

	public static void ExportWebSecurityAttributes(SPWeb web, SPExportSettings settings, SerializationInfo info)
	{
		if (settings.IncludeSecurity != SPIncludeSecurity.None)
		{
			info.AddValue("HasUniqueRoleDefinitions", web.HasUniqueRoleDefinitions);
			info.AddValue("HasUniqueRoleAssignments", web.HasUniqueRoleAssignments);
			info.AddValue("RequestAccessEmail", web.RequestAccessEmail);
		}
	}

	public static void ExportListSecurityAttributes(SPWeb web, Guid scopeId, SPExportSettings settings, SerializationInfo info)
	{
		if (settings.IncludeSecurity != SPIncludeSecurity.None)
		{
			bool value = scopeId != web.RoleAssignments.Id;
			info.AddValue("HasUniqueRoleAssignments", value);
		}
	}

	public static SPWeb ResolveWebObject(ImportStreamingContext context, Guid id, string url)
	{
		ImportObjectManager objectManager = context.ObjectManager;
		SPWeb sPWeb = null;
		if (!objectManager.IsSystemObject(id, SPObjectType.Web) && objectManager.ImportSettings.RetainObjectIdentity)
		{
			Guid targetId = objectManager.GetTargetId(id);
			sPWeb = objectManager.GetWeb(targetId);
		}
		else
		{
			sPWeb = objectManager.GetWeb(objectManager.GetTargetId(id));
			if (sPWeb == null)
			{
				string webUrl = objectManager.ConvertToDestinationServerRelativeUrl(url, sPWeb, url);
				sPWeb = objectManager.GetWeb(webUrl);
			}
		}
		return sPWeb;
	}

	public static bool ResolveUser(ImportStreamingContext context, SPWeb web, byte[] sid, ref int idUser)
	{
		if (sid != null)
		{
			try
			{
				SPUser bySID = web.SiteUsers.GetBySID(sid);
				idUser = bySID.ID;
				return true;
			}
			catch (SPException innerEx)
			{
				ImportObjectManager objectManager = context.ObjectManager;
				SPException ex = new SPException(SPResource.GetString("UserCouldNotBeFound", string.Empty), innerEx);
				objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, throwNewException: false);
				if (objectManager.ImportSettings.HaltOnWarning)
				{
					throw ex;
				}
				return false;
			}
		}
		return false;
	}

	public static bool ResolveUser(ImportStreamingContext context, SPWeb web, string strLogin, ref int idUser)
	{
		if (strLogin != null)
		{
			try
			{
				SPUser sPUser = web.SiteUsers[strLogin];
				idUser = sPUser.ID;
				return true;
			}
			catch (SPException innerEx)
			{
				ImportObjectManager objectManager = context.ObjectManager;
				SPException ex = new SPException(SPResource.GetString("UserCouldNotBeFound", strLogin), innerEx);
				if (!objectManager.IsUserDeleted(strLogin))
				{
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, throwNewException: false);
					if (objectManager.ImportSettings.HaltOnWarning)
					{
						throw ex;
					}
				}
				return false;
			}
		}
		return false;
	}

	public static bool ResolveGroup(ImportStreamingContext context, SPWeb web, string strName, ref int idGroup)
	{
		return ResolveGroup(context, web, strName, logWarning: true, ref idGroup);
	}

	public static bool ResolveGroup(ImportStreamingContext context, SPWeb web, string strName, bool logWarning, ref int idGroup)
	{
		if (strName != null)
		{
			try
			{
				SPGroup sPGroup = web.SiteGroups[strName];
				idGroup = sPGroup.ID;
				return true;
			}
			catch (SPException)
			{
				if (logWarning)
				{
					context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("UserGroupFailedImportExport", strName));
				}
			}
		}
		return false;
	}

	public static string EventTypeNameFromEventTypeCode(int iEventType)
	{
		return iEventType switch
		{
			4096 => "Add", 
			8192 => "Update", 
			16384 => "Delete", 
			262144 => "RoleAdd", 
			524288 => "RoleAssignmentAdd", 
			2097152 => "MemberAdd", 
			4194304 => "MemberDelete", 
			8388608 => "RoleDelete", 
			16777216 => "RoleUpdate", 
			33554432 => "RoleAssignmentDelete", 
			786432 => "ScopeAdd", 
			41943040 => "ScopeDelete", 
			_ => throw new InvalidOperationException(EventTypeNameFromEventTypeCode(iEventType)), 
		};
	}

	public static int EventTypeCodeFromEventTypeName(string strEventType)
	{
		return strEventType switch
		{
			"Add" => 4096, 
			"Update" => 8192, 
			"Delete" => 16384, 
			"RoleAdd" => 262144, 
			"RoleAssignmentAdd" => 524288, 
			"MemberAdd" => 2097152, 
			"MemberDelete" => 4194304, 
			"RoleDelete" => 8388608, 
			"RoleUpdate" => 16777216, 
			"RoleAssignmentDelete" => 33554432, 
			"ScopeAdd" => 786432, 
			"ScopeDelete" => 41943040, 
			_ => throw new InvalidOperationException(strEventType), 
		};
	}

	private static SPObjectType ObjectTypeFromGlobalObjectType(Microsoft.SharePoint.SPObjectType type)
	{
		return type switch
		{
			Microsoft.SharePoint.SPObjectType.Web => SPObjectType.Web, 
			Microsoft.SharePoint.SPObjectType.List => SPObjectType.List, 
			Microsoft.SharePoint.SPObjectType.Item => SPObjectType.ListItem, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static string ConvertServerRelativeUrlToStoreRelativeUrl(string url)
	{
		char[] trimChars = new char[1] { '/' };
		url = url.TrimStart(trimChars);
		return url.TrimEnd(trimChars);
	}

	public static Guid ResolveScopeObject(ImportStreamingContext context, SqlSession session, Guid id, SPWeb web, Microsoft.SharePoint.SPObjectType type, string url, string parentWebUrl)
	{
		ImportObjectManager objectManager = context.ObjectManager;
		Guid guid = Guid.Empty;
		SPObjectType objectType = ObjectTypeFromGlobalObjectType(type);
		if ((!objectManager.IsSystemObject(id, objectType) || !SPKillSwitch.IsActivated(new Guid("ff9aabb8-afc8-47b5-8865-b5c9d36cb3ba"), "11/15/2017", "SkipSystemObjectCheckInSecScopeResolve")) && objectManager.ImportSettings.RetainObjectIdentity)
		{
			Guid targetId = objectManager.GetTargetId(id);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeplFindScopeObjectById(context.Site.ID, (int)type, targetId);
			session.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				guid = targetId;
			}
		}
		if (guid == Guid.Empty)
		{
			string url2 = objectManager.ConvertToDestinationServerRelativeUrl(url, web, parentWebUrl);
			url2 = ConvertServerRelativeUrlToStoreRelativeUrl(url2);
			SqlParameter ObjectId;
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_DeplFindScopeObject(context.Site.ID, url2, (int)type, out ObjectId);
			ObjectId.Value = guid;
			session.ExecuteNonQuery(sPSqlCommand2);
			if (!Convert.IsDBNull(ObjectId.Value))
			{
				guid = (Guid)ObjectId.Value;
			}
		}
		return guid;
	}

	public static SPSecurableObject SecurableObjectFromGuid(SPWeb web, Guid id, Microsoft.SharePoint.SPObjectType type)
	{
		switch (type)
		{
		case Microsoft.SharePoint.SPObjectType.Web:
			return web;
		case Microsoft.SharePoint.SPObjectType.List:
			return web.Lists[id];
		case Microsoft.SharePoint.SPObjectType.Item:
		{
			SPFile file = web.GetFile(id);
			return file.Item;
		}
		default:
			return null;
		}
	}

	internal static void GroupFlagsToXmlAttributes(int flags, XmlTextWriter xw)
	{
		for (int i = 0; i < s_groupFlags.Length; i++)
		{
			if (((uint)flags & (uint)s_groupFlags[i]) != 0)
			{
				XmlFormatter.WriteBoolean(xw, value: true, s_groupFlagNames[i]);
			}
		}
	}

	internal static int XmlAttributesToGroupFlags(XmlReader xr)
	{
		int num = 0;
		for (int i = 0; i < s_groupFlags.Length; i++)
		{
			bool b = false;
			ReadAttribute.Boolean(xr, s_groupFlagNames[i], out b, bRequired: false, bDefault: false, "ImportUsersError");
			if (b)
			{
				num |= (int)s_groupFlags[i];
			}
		}
		return num;
	}
}
