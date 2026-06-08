using System;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200160F RID: 5647
	[SubsetCallableType]
	[ClientCallableType(Name = "RoleDefinitionCollection", ServerTypeId = "{964b9ab0-d026-4487-99d1-e06450963cc9}", CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", CollectionChildItemType = typeof(SPRoleDefinition), SampleUrl = "{apiroot}/web/roledefinitions")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRoleDefinitionCollection : SPBaseCollection
	{
		// Token: 0x17004653 RID: 18003
		// (get) Token: 0x0600E62F RID: 58927 RVA: 0x005A67EA File Offset: 0x005A49EA
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bInited)
				{
					this.Init();
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x17004654 RID: 18004
		public SPRoleDefinition this[int index]
		{
			get
			{
				if (!this.m_bInited)
				{
					this.Init();
				}
				if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
				{
					return (SPRoleDefinition)this.m_arrRoleDefinition[index];
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17004655 RID: 18005
		public SPRoleDefinition this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "$0$NotEmpty", Value = "Trimmed name MUST NOT be empty.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string name]
		{
			[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
			get
			{
				SPGlobal.FilterBlankSize(name, 255, "name");
				for (int i = 0; i < this.Count; i++)
				{
					if (string.Compare(this[i].Name, name, true, CultureInfo.CurrentUICulture) == 0)
					{
						return this[i];
					}
				}
				throw new SPException(SPResource.GetString("CannotFindRole", new object[0]));
			}
		}

		// Token: 0x0600E632 RID: 58930 RVA: 0x005A68A8 File Offset: 0x005A4AA8
		internal void GetXml(XmlTextWriter w)
		{
			this.Undirty();
			w.WriteStartElement("Roles");
			int num = 0;
			while ((long)num < (long)((ulong)this.m_dwCount))
			{
				this[num].GetXml(w);
				num++;
			}
			w.WriteEndElement();
		}

		// Token: 0x17004656 RID: 18006
		// (get) Token: 0x0600E633 RID: 58931 RVA: 0x005A68EC File Offset: 0x005A4AEC
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600E634 RID: 58932 RVA: 0x005A6950 File Offset: 0x005A4B50
		private void Init()
		{
			if (!this.m_bInited)
			{
				object obj = null;
				Guid empty = Guid.Empty;
				this.m_web.Request.GetRoleDefsDataAsSafeArray(this.m_web.Url, 0U, ref empty, out this.m_dwCount, out obj);
				object[,] array = (object[,])obj;
				this.m_arrRoleDefinition = new ArrayList((int)this.m_dwCount);
				int num = 0;
				while ((long)num < (long)((ulong)this.m_dwCount))
				{
					checked
					{
						int num2 = (int)array[(int)((IntPtr)7L), (int)((IntPtr)(unchecked((long)num)))];
						int num3 = (int)array[(int)((IntPtr)8L), (int)((IntPtr)(unchecked((long)num)))];
						ulong num4 = SPUtility.ConvertInt32PairToULong(num2, num3);
						this.m_arrRoleDefinition.Add(new SPRoleDefinition(this, this.m_web, (int)array[(int)((IntPtr)0L), (int)((IntPtr)(unchecked((long)num)))], (string)array[(int)((IntPtr)1L), (int)((IntPtr)(unchecked((long)num)))], (string)array[(int)((IntPtr)2L), (int)((IntPtr)(unchecked((long)num)))], (bool)array[(int)((IntPtr)3L), (int)((IntPtr)(unchecked((long)num)))], (int)array[(int)((IntPtr)4L), (int)((IntPtr)(unchecked((long)num)))], (SPRoleType)((byte)array[(int)((IntPtr)5L), (int)((IntPtr)(unchecked((long)num)))]), (SPBasePermissions)num4, (int)array[(int)((IntPtr)9L), (int)((IntPtr)(unchecked((long)num)))]));
					}
					num++;
				}
				if (this.m_dwCount > 0U)
				{
					this.m_guidRoleDefinitionWebId = new Guid((byte[])array[(int)((UIntPtr)6), (int)((UIntPtr)0)]);
				}
				else
				{
					this.m_guidRoleDefinitionWebId = this.GetRoleDefWebIdFromDatabase();
				}
				this.m_bInited = true;
			}
		}

		// Token: 0x0600E635 RID: 58933 RVA: 0x005A6AC4 File Offset: 0x005A4CC4
		private Guid GetRoleDefWebIdFromDatabase()
		{
			SPContentDatabase contentDatabase = this.m_web.Site.ContentDatabase;
			if (!contentDatabase.SupportsGetRoleDefWebId)
			{
				return Guid.Empty;
			}
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetRoleDefWebId(new Guid?(this.m_web.Site.ID), new Guid?(this.m_web.SecurableObjectImpl.ScopeId)))
				{
					using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
						{
							return sqlDataReader.GetGuid(0);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21537953U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetRoleDefWebIdFromDatabase Failure on content database {0} Exception: {1}", new object[] { contentDatabase.Name, ex });
			}
			return Guid.Empty;
		}

		// Token: 0x0600E636 RID: 58934 RVA: 0x005A6BCC File Offset: 0x005A4DCC
		internal void ClearAllVars()
		{
			this.m_bInited = false;
		}

		// Token: 0x0600E637 RID: 58935 RVA: 0x005A6BD5 File Offset: 0x005A4DD5
		internal void Delete(SPRoleDefinition roleDefinition)
		{
			this.Delete(roleDefinition, true);
		}

		// Token: 0x0600E638 RID: 58936 RVA: 0x005A6BE0 File Offset: 0x005A4DE0
		internal void Delete(SPRoleDefinition roleDefinition, bool deleteSystemRole)
		{
			if (!this.m_web.HasUniqueRoleDefinitions)
			{
				throw new ArgumentException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb", new object[0]));
			}
			if (roleDefinition.Type == SPRoleType.Guest || roleDefinition.Type == SPRoleType.Administrator || (!deleteSystemRole && roleDefinition.Type == SPRoleType.System))
			{
				throw new SPException(SPResource.GetString("CannotRemoveSysRole", new object[0]));
			}
			this.m_web.Request.RemoveRoleDef(this.m_web.Url, roleDefinition.Id);
			if (roleDefinition.Type == SPRoleType.None)
			{
				this.PermissionLevelAuditing(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PermissionLevelRemoved, roleDefinition.Name, roleDefinition.BasePermissions);
			}
			this.ClearAllVars();
		}

		// Token: 0x0600E639 RID: 58937 RVA: 0x005A6C8E File Offset: 0x005A4E8E
		internal SPRoleDefinitionCollection(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
		}

		// Token: 0x17004657 RID: 18007
		// (get) Token: 0x0600E63A RID: 58938 RVA: 0x005A6CA6 File Offset: 0x005A4EA6
		internal Guid WebId
		{
			get
			{
				if (!this.m_bInited)
				{
					this.Init();
				}
				return this.m_guidRoleDefinitionWebId;
			}
		}

		// Token: 0x0600E63B RID: 58939 RVA: 0x005A6CBC File Offset: 0x005A4EBC
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600E63C RID: 58940 RVA: 0x005A6CC5 File Offset: 0x005A4EC5
		internal override void Undirty()
		{
			if (!this.m_bInited)
			{
				this.Init();
			}
		}

		// Token: 0x17004658 RID: 18008
		// (get) Token: 0x0600E63D RID: 58941 RVA: 0x005A6CD5 File Offset: 0x005A4ED5
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bInited;
			}
		}

		// Token: 0x0600E63E RID: 58942 RVA: 0x005A6CE0 File Offset: 0x005A4EE0
		internal SPRoleDefinition GetByIdNoThrow(int id)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (id == this[i].Id)
				{
					return this[i];
				}
			}
			return null;
		}

		// Token: 0x0600E63F RID: 58943 RVA: 0x005A6D16 File Offset: 0x005A4F16
		public void Add(SPRoleDefinition role)
		{
			this.AddCore(role, false);
		}

		// Token: 0x0600E640 RID: 58944 RVA: 0x005A6D21 File Offset: 0x005A4F21
		internal void AddInternal(SPRoleDefinition role)
		{
			this.AddCore(role, true);
		}

		// Token: 0x0600E641 RID: 58945 RVA: 0x005A6D2C File Offset: 0x005A4F2C
		internal void AddReviewerRole(SPRoleDefinition role)
		{
			this.AddCore(role, SPRoleType.Reviewer, false, 0);
		}

		// Token: 0x0600E642 RID: 58946 RVA: 0x005A6D3C File Offset: 0x005A4F3C
		internal void EnsureRestrictedReaderRole()
		{
			if (this.GetByTypeNoThrow(SPRoleType.RestrictedReader) == null)
			{
				SPRoleDefinition sproleDefinition = new SPRoleDefinition
				{
					Name = "$Resources:core,RestrictedReaderRole;",
					Description = "$Resources:core,RestrictedReaderRoleDesc;",
					Order = 144,
					BasePermissions = (SPBasePermissions.ViewListItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.ViewItemsRequiresOpen)
				};
				int num = 1073741832;
				this.AddCore(sproleDefinition, SPRoleType.RestrictedReader, false, num);
				ULS.SendTraceTag(36735195U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added RestrictedReader role.");
			}
		}

		// Token: 0x0600E643 RID: 58947 RVA: 0x005A6DB1 File Offset: 0x005A4FB1
		internal int AddSystemRole(SPRoleDefinition role)
		{
			return this.AddCore(role, SPRoleType.System, true, 0);
		}

		// Token: 0x0600E644 RID: 58948 RVA: 0x005A6DC1 File Offset: 0x005A4FC1
		private int AddCore(SPRoleDefinition role, bool allowType)
		{
			return this.AddCore(role, allowType ? role.Type : SPRoleType.None, false, 0);
		}

		// Token: 0x0600E645 RID: 58949 RVA: 0x005A6DD8 File Offset: 0x005A4FD8
		private int AddCore(SPRoleDefinition role, SPRoleType type, bool hidden, int roleId = 0)
		{
			if (!this.m_web.HasUniqueRoleDefinitions)
			{
				throw new ArgumentException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb", new object[0]));
			}
			int num = this.m_web.Request.AddRoleDef(this.m_web.Url, role.NameInternal, role.DescriptionInternal, hidden, role.Order, (ulong)role.BasePermissions, (byte)type, roleId);
			if (role.Type == SPRoleType.None)
			{
				this.PermissionLevelAuditing(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PermissionLevelAdded, role.Name, role.BasePermissions);
			}
			this.ClearAllVars();
			return num;
		}

		// Token: 0x0600E646 RID: 58950 RVA: 0x005A6E68 File Offset: 0x005A5068
		private void PermissionLevelAuditing(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation operation, string permissionLevelName, SPBasePermissions basePermissions)
		{
			if (this.m_web == null || !SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				SPAuditContext spauditContext = new SPAuditContext();
				spauditContext.EventData.Add("PermissionLevel", permissionLevelName);
				spauditContext.EventData.Add("BasePermissions", basePermissions.ToString());
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(operation, this.m_web, spauditContext, false, null, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, default(Guid), false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22913734U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event PermissionLevelAdded/PermissionLevelRemoved. Web: '{0}'. Permission Level: '{1}'. Exception: '{2}'.", new object[]
				{
					this.m_web.ID.ToString(),
					permissionLevelName,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600E647 RID: 58951 RVA: 0x005A6F30 File Offset: 0x005A5130
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[ClientCallableExceptionConstraint(FixedId = "SPException$1", ErrorType = typeof(SPException), ErrorCode = -2130575259, Condition = "There are more than 1000 role definitions added to the same site")]
		internal SPRoleDefinition Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinitionCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			int num = this.AddCore(new SPRoleDefinition
			{
				Name = parameters.Name,
				Description = parameters.Description,
				Order = parameters.Order,
				BasePermissions = parameters.BasePermissions.BasePermissions
			}, false);
			return this.GetById(num);
		}

		// Token: 0x0600E648 RID: 58952 RVA: 0x005A6F98 File Offset: 0x005A5198
		[ClientCallableExceptionConstraint(FixedId = "SPException$0", ErrorType = typeof(SPException), ErrorCode = -2130575293, Condition = "A role definition with the same characteristics already exists")]
		[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$0", ErrorType = typeof(ArgumentException), ErrorCode = 0, Condition = "HasUniqueRoleDefinitions property is not set to true for the current site")]
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		[ClientCallableExceptionConstraint(FixedId = "SPException$1", ErrorType = typeof(SPException), ErrorCode = -2130575259, Condition = "There are more than 1000 role definitions added to the same site")]
		internal SPRoleDefinition Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinitionEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			int num = this.AddCore(new SPRoleDefinition
			{
				Name = parameters.Name,
				Description = parameters.Description,
				BasePermissions = parameters.BasePermissions.BasePermissions
			}, false);
			SPRoleDefinition byId = this.GetById(num);
			if (byId != null && RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(byId);
				byId.Update();
			}
			return byId;
		}

		// Token: 0x0600E649 RID: 58953 RVA: 0x005A7010 File Offset: 0x005A5210
		[ClientCallable]
		public void RecreateMissingDefaultRoleDefinitions()
		{
			if (!this.m_web.HasUniqueRoleDefinitions)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb", new object[0]));
			}
			this.m_web.Request.RecreateMissingDefaultRoleDefinitions(this.m_web.Url);
			this.ClearAllVars();
		}

		// Token: 0x0600E64A RID: 58954 RVA: 0x005A7061 File Offset: 0x005A5261
		public void Delete(int indexer)
		{
			this.Delete(this[indexer]);
		}

		// Token: 0x0600E64B RID: 58955 RVA: 0x005A7070 File Offset: 0x005A5270
		public void Delete(string roleName)
		{
			this.Delete(this[roleName]);
		}

		// Token: 0x0600E64C RID: 58956 RVA: 0x005A707F File Offset: 0x005A527F
		public void DeleteById(int id)
		{
			this.Delete(this.GetById(id));
		}

		// Token: 0x0600E64D RID: 58957 RVA: 0x005A7090 File Offset: 0x005A5290
		[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
		public SPRoleDefinition GetById(int id)
		{
			SPRoleDefinition byIdNoThrow = this.GetByIdNoThrow(id);
			if (byIdNoThrow == null)
			{
				throw new ArgumentException();
			}
			return byIdNoThrow;
		}

		// Token: 0x0600E64E RID: 58958 RVA: 0x005A70B0 File Offset: 0x005A52B0
		[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
		public SPRoleDefinition GetByType(SPRoleType roleType)
		{
			SPRoleDefinition byTypeNoThrow = this.GetByTypeNoThrow(roleType);
			if (byTypeNoThrow == null)
			{
				throw new ArgumentException();
			}
			return byTypeNoThrow;
		}

		// Token: 0x0600E64F RID: 58959 RVA: 0x005A70D0 File Offset: 0x005A52D0
		internal SPRoleDefinition GetByTypeNoThrow(SPRoleType roleType)
		{
			if (roleType != SPRoleType.None)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (roleType == this[i].Type)
					{
						return this[i];
					}
				}
			}
			return null;
		}

		// Token: 0x0600E650 RID: 58960 RVA: 0x005A710C File Offset: 0x005A530C
		internal SPRoleDefinition GetByNameInternalNoThrow(string nameInternal)
		{
			if (!string.IsNullOrWhiteSpace(nameInternal))
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (string.Compare(this[i].NameInternal, nameInternal, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return this[i];
					}
				}
			}
			return null;
		}

		// Token: 0x0600E651 RID: 58961 RVA: 0x005A7150 File Offset: 0x005A5350
		public void BreakInheritance(bool CopyRoleDefinitions, bool KeepRoleAssignments)
		{
			if (this.m_web.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", new object[] { this.m_web.Url }));
			}
			if (this.m_web.HasUniqueRoleDefinitions)
			{
				return;
			}
			if (!CopyRoleDefinitions && KeepRoleAssignments)
			{
				throw new ArgumentException(SPResource.GetString("CannotCopyRoleAssignmentsWithoutRoleDefinitions", new object[0]));
			}
			this.m_web.BreakRoleDefinitionsInheritance(CopyRoleDefinitions, KeepRoleAssignments);
			this.m_guidRoleDefinitionWebId = this.m_web.ID;
			this.ClearAllVars();
		}

		// Token: 0x040090C1 RID: 37057
		private const string RestrictedReader_RoleDefinition_NameInternal = "$Resources:core,RestrictedReaderRole;";

		// Token: 0x040090C2 RID: 37058
		private const string RestrictedReader_RoleDefinition_Description = "$Resources:core,RestrictedReaderRoleDesc;";

		// Token: 0x040090C3 RID: 37059
		private const int ROLE_RESTRICTEDREADER_ORDER = 144;

		// Token: 0x040090C4 RID: 37060
		private bool m_bInited;

		// Token: 0x040090C5 RID: 37061
		private uint m_dwCount;

		// Token: 0x040090C6 RID: 37062
		private SPWeb m_web;

		// Token: 0x040090C7 RID: 37063
		private ArrayList m_arrRoleDefinition;

		// Token: 0x040090C8 RID: 37064
		private Guid m_guidRoleDefinitionWebId;
	}
}
