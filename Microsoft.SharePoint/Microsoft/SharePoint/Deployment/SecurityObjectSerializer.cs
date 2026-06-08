using System;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D0 RID: 6096
	internal class SecurityObjectSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FCEF RID: 64751 RVA: 0x006388CC File Offset: 0x00636ACC
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
			SPSite site = importStreamingContext.Site;
			XmlReader xmlReader = importStreamingContext.XmlReader;
			string text = info.FullTypeName;
			SPWeb spweb = null;
			DeploymentObject deploymentObject = null;
			text = text.Substring(text.LastIndexOf('.') + 1);
			if (text == "DeploymentRoles" || text == "DeploymentRoleX" || text == "DeploymentRoleAssignments" || text == "DeploymentRoleAssignmentX")
			{
				deploymentObject = (DeploymentObject)obj;
				spweb = SecurityObjectSerializer.ResolveWebObject(importStreamingContext, deploymentObject.ParentWebId, deploymentObject.ParentWebUrl);
			}
			if (!(text == "DeploymentUsers") && !(text == "DeploymentGroups"))
			{
				if (text == "DeploymentUserX")
				{
					UserXImport userXImport = new UserXImport(importStreamingContext, site, null, xmlReader);
					userXImport.Run();
				}
				else if (text == "DeploymentGroupX")
				{
					GroupXImport groupXImport = new GroupXImport(importStreamingContext, site, null, xmlReader);
					groupXImport.Run();
				}
				else if (text == "DeploymentRoles")
				{
					RolesImport rolesImport = new RolesImport(importStreamingContext, site, spweb, xmlReader, 100);
					rolesImport.Run();
				}
				else if (text == "DeploymentRoleAssignments")
				{
					RoleAssignmentsImport roleAssignmentsImport = new RoleAssignmentsImport(importStreamingContext, site, spweb, deploymentObject.ParentWebUrl, xmlReader, 1);
					roleAssignmentsImport.Run();
				}
				else if (text == "DeploymentRoleX")
				{
					RoleXImport roleXImport = new RoleXImport(importStreamingContext, site, spweb, xmlReader);
					roleXImport.Run();
				}
				else if (text == "DeploymentRoleAssignmentX")
				{
					RoleAssignmentXImport roleAssignmentXImport = new RoleAssignmentXImport(importStreamingContext, site, spweb, deploymentObject.ParentWebUrl, xmlReader);
					roleAssignmentXImport.Run();
				}
			}
			return null;
		}

		// Token: 0x0600FCF0 RID: 64752 RVA: 0x00638A64 File Offset: 0x00636C64
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			SPSite site = exportStreamingContext.Site;
			XmlTextWriter xmlWriter = exportStreamingContext.XmlWriter;
			ExportObject exportObject = (ExportObject)obj;
			Guid parentWebId = exportObject.ParentWebId;
			bool flag = SecurityObjectSerializer.IsRootElement(exportObject.ObjectType);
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

		// Token: 0x0600FCF1 RID: 64753 RVA: 0x00638C14 File Offset: 0x00636E14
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

		// Token: 0x0600FCF2 RID: 64754 RVA: 0x00638C54 File Offset: 0x00636E54
		public static bool IsRootElement(Type type)
		{
			return type == typeof(DeploymentUsers) || type == typeof(DeploymentUserX) || type == typeof(DeploymentGroups) || type == typeof(DeploymentGroupX) || type == typeof(DeploymentRoles) || type == typeof(DeploymentRoleX) || type == typeof(DeploymentRoleAssignments) || type == typeof(DeploymentRoleAssignmentX);
		}

		// Token: 0x0600FCF3 RID: 64755 RVA: 0x00638CF1 File Offset: 0x00636EF1
		public static void ExportWebSecurityAttributes(SPWeb web, SPExportSettings settings, SerializationInfo info)
		{
			if (settings.IncludeSecurity != SPIncludeSecurity.None)
			{
				info.AddValue("HasUniqueRoleDefinitions", web.HasUniqueRoleDefinitions);
				info.AddValue("HasUniqueRoleAssignments", web.HasUniqueRoleAssignments);
				info.AddValue("RequestAccessEmail", web.RequestAccessEmail);
			}
		}

		// Token: 0x0600FCF4 RID: 64756 RVA: 0x00638D30 File Offset: 0x00636F30
		public static void ExportListSecurityAttributes(SPWeb web, Guid scopeId, SPExportSettings settings, SerializationInfo info)
		{
			if (settings.IncludeSecurity != SPIncludeSecurity.None)
			{
				bool flag = scopeId != web.RoleAssignments.Id;
				info.AddValue("HasUniqueRoleAssignments", flag);
			}
		}

		// Token: 0x0600FCF5 RID: 64757 RVA: 0x00638D64 File Offset: 0x00636F64
		public static SPWeb ResolveWebObject(ImportStreamingContext context, Guid id, string url)
		{
			ImportObjectManager objectManager = context.ObjectManager;
			SPWeb spweb;
			if (!objectManager.IsSystemObject(id, SPObjectType.Web) && objectManager.ImportSettings.RetainObjectIdentity)
			{
				Guid targetId = objectManager.GetTargetId(id);
				spweb = objectManager.GetWeb(targetId);
			}
			else
			{
				spweb = objectManager.GetWeb(objectManager.GetTargetId(id));
				if (spweb == null)
				{
					string text = objectManager.ConvertToDestinationServerRelativeUrl(url, spweb, url);
					spweb = objectManager.GetWeb(text);
				}
			}
			return spweb;
		}

		// Token: 0x0600FCF6 RID: 64758 RVA: 0x00638DC8 File Offset: 0x00636FC8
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
				catch (SPException ex)
				{
					ImportObjectManager objectManager = context.ObjectManager;
					SPException ex2 = new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { string.Empty }), ex);
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex2, false);
					if (objectManager.ImportSettings.HaltOnWarning)
					{
						throw ex2;
					}
					return false;
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600FCF7 RID: 64759 RVA: 0x00638E5C File Offset: 0x0063705C
		public static bool ResolveUser(ImportStreamingContext context, SPWeb web, string strLogin, ref int idUser)
		{
			if (strLogin != null)
			{
				try
				{
					SPUser spuser = web.SiteUsers[strLogin];
					idUser = spuser.ID;
					return true;
				}
				catch (SPException ex)
				{
					ImportObjectManager objectManager = context.ObjectManager;
					SPException ex2 = new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { strLogin }), ex);
					if (!objectManager.IsUserDeleted(strLogin))
					{
						objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex2, false);
						if (objectManager.ImportSettings.HaltOnWarning)
						{
							throw ex2;
						}
					}
					return false;
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600FCF8 RID: 64760 RVA: 0x00638EF4 File Offset: 0x006370F4
		public static bool ResolveGroup(ImportStreamingContext context, SPWeb web, string strName, ref int idGroup)
		{
			return SecurityObjectSerializer.ResolveGroup(context, web, strName, true, ref idGroup);
		}

		// Token: 0x0600FCF9 RID: 64761 RVA: 0x00638F00 File Offset: 0x00637100
		public static bool ResolveGroup(ImportStreamingContext context, SPWeb web, string strName, bool logWarning, ref int idGroup)
		{
			if (strName != null)
			{
				try
				{
					SPGroup spgroup = web.SiteGroups[strName];
					idGroup = spgroup.ID;
					return true;
				}
				catch (SPException)
				{
					if (logWarning)
					{
						context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("UserGroupFailedImportExport", new object[] { strName }));
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600FCFA RID: 64762 RVA: 0x00638F6C File Offset: 0x0063716C
		public static string EventTypeNameFromEventTypeCode(int iEventType)
		{
			if (iEventType == 4096)
			{
				return "Add";
			}
			if (iEventType == 8192)
			{
				return "Update";
			}
			if (iEventType == 16384)
			{
				return "Delete";
			}
			if (iEventType == 262144)
			{
				return "RoleAdd";
			}
			if (iEventType == 524288)
			{
				return "RoleAssignmentAdd";
			}
			if (iEventType == 2097152)
			{
				return "MemberAdd";
			}
			if (iEventType == 4194304)
			{
				return "MemberDelete";
			}
			if (iEventType == 8388608)
			{
				return "RoleDelete";
			}
			if (iEventType == 16777216)
			{
				return "RoleUpdate";
			}
			if (iEventType == 33554432)
			{
				return "RoleAssignmentDelete";
			}
			if (iEventType == 786432)
			{
				return "ScopeAdd";
			}
			if (iEventType == 41943040)
			{
				return "ScopeDelete";
			}
			throw new InvalidOperationException(SecurityObjectSerializer.EventTypeNameFromEventTypeCode(iEventType));
		}

		// Token: 0x0600FCFB RID: 64763 RVA: 0x0063902C File Offset: 0x0063722C
		public static int EventTypeCodeFromEventTypeName(string strEventType)
		{
			if (strEventType == "Add")
			{
				return 4096;
			}
			if (strEventType == "Update")
			{
				return 8192;
			}
			if (strEventType == "Delete")
			{
				return 16384;
			}
			if (strEventType == "RoleAdd")
			{
				return 262144;
			}
			if (strEventType == "RoleAssignmentAdd")
			{
				return 524288;
			}
			if (strEventType == "MemberAdd")
			{
				return 2097152;
			}
			if (strEventType == "MemberDelete")
			{
				return 4194304;
			}
			if (strEventType == "RoleDelete")
			{
				return 8388608;
			}
			if (strEventType == "RoleUpdate")
			{
				return 16777216;
			}
			if (strEventType == "RoleAssignmentDelete")
			{
				return 33554432;
			}
			if (strEventType == "ScopeAdd")
			{
				return 786432;
			}
			if (strEventType == "ScopeDelete")
			{
				return 41943040;
			}
			throw new InvalidOperationException(strEventType);
		}

		// Token: 0x0600FCFC RID: 64764 RVA: 0x00639124 File Offset: 0x00637324
		private static SPObjectType ObjectTypeFromGlobalObjectType(SPObjectType type)
		{
			switch (type)
			{
			case SPObjectType.Web:
				return SPObjectType.Web;
			case SPObjectType.List:
				return SPObjectType.List;
			case SPObjectType.Item:
				return SPObjectType.ListItem;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600FCFD RID: 64765 RVA: 0x00639154 File Offset: 0x00637354
		private static string ConvertServerRelativeUrlToStoreRelativeUrl(string url)
		{
			char[] array = new char[] { '/' };
			url = url.TrimStart(array);
			return url.TrimEnd(array);
		}

		// Token: 0x0600FCFE RID: 64766 RVA: 0x00639180 File Offset: 0x00637380
		public static Guid ResolveScopeObject(ImportStreamingContext context, SqlSession session, Guid id, SPWeb web, SPObjectType type, string url, string parentWebUrl)
		{
			ImportObjectManager objectManager = context.ObjectManager;
			Guid guid = Guid.Empty;
			SPObjectType spobjectType = SecurityObjectSerializer.ObjectTypeFromGlobalObjectType(type);
			bool flag = !objectManager.IsSystemObject(id, spobjectType) || !SPKillSwitch.IsActivated(new Guid("ff9aabb8-afc8-47b5-8865-b5c9d36cb3ba"), "11/15/2017", "SkipSystemObjectCheckInSecScopeResolve");
			if (flag && objectManager.ImportSettings.RetainObjectIdentity)
			{
				Guid targetId = objectManager.GetTargetId(id);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeplFindScopeObjectById(new Guid?(context.Site.ID), new int?((int)type), new Guid?(targetId)))
				{
					session.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 0)
					{
						guid = targetId;
					}
				}
			}
			if (guid == Guid.Empty)
			{
				string text = objectManager.ConvertToDestinationServerRelativeUrl(url, web, parentWebUrl);
				text = SecurityObjectSerializer.ConvertServerRelativeUrlToStoreRelativeUrl(text);
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_DeplFindScopeObject(new Guid?(context.Site.ID), text, new int?((int)type), out sqlParameter))
				{
					sqlParameter.Value = guid;
					session.ExecuteNonQuery(spsqlCommand2);
					if (!Convert.IsDBNull(sqlParameter.Value))
					{
						guid = (Guid)sqlParameter.Value;
					}
				}
			}
			return guid;
		}

		// Token: 0x0600FCFF RID: 64767 RVA: 0x006392D8 File Offset: 0x006374D8
		public static SPSecurableObject SecurableObjectFromGuid(SPWeb web, Guid id, SPObjectType type)
		{
			switch (type)
			{
			case SPObjectType.Web:
				return web;
			case SPObjectType.List:
				return web.Lists[id];
			case SPObjectType.Item:
			{
				SPFile file = web.GetFile(id);
				return file.Item;
			}
			default:
				return null;
			}
		}

		// Token: 0x0600FD00 RID: 64768 RVA: 0x0063931C File Offset: 0x0063751C
		internal static void GroupFlagsToXmlAttributes(int flags, XmlTextWriter xw)
		{
			for (int i = 0; i < SecurityObjectSerializer.s_groupFlags.Length; i++)
			{
				if ((flags & (int)SecurityObjectSerializer.s_groupFlags[i]) != 0)
				{
					XmlFormatter.WriteBoolean(xw, true, SecurityObjectSerializer.s_groupFlagNames[i]);
				}
			}
		}

		// Token: 0x0600FD01 RID: 64769 RVA: 0x00639354 File Offset: 0x00637554
		internal static int XmlAttributesToGroupFlags(XmlReader xr)
		{
			int num = 0;
			for (int i = 0; i < SecurityObjectSerializer.s_groupFlags.Length; i++)
			{
				bool flag = false;
				ReadAttribute.Boolean(xr, SecurityObjectSerializer.s_groupFlagNames[i], out flag, false, false, "ImportUsersError");
				if (flag)
				{
					num |= (int)SecurityObjectSerializer.s_groupFlags[i];
				}
			}
			return num;
		}

		// Token: 0x04009BBE RID: 39870
		private static SPGroup.SPGroupFlags[] s_groupFlags = new SPGroup.SPGroupFlags[]
		{
			SPGroup.SPGroupFlags.OnlyAllowMembersViewMembership,
			SPGroup.SPGroupFlags.AllowMembersEditMembership,
			SPGroup.SPGroupFlags.AllowRequestToJoinLeave,
			SPGroup.SPGroupFlags.AutoAcceptRequestToJoinLeave
		};

		// Token: 0x04009BBF RID: 39871
		private static string[] s_groupFlagNames = new string[] { "OnlyAllowMembersViewMembership", "AllowMembersEditMembership", "AllowRequestToJoinLeave", "AutoAcceptRequestToJoinLeave" };
	}
}
