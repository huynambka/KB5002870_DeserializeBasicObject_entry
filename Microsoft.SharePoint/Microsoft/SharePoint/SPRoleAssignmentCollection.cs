using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001608 RID: 5640
	[SubsetCallableType]
	[ClientCallableType(Name = "RoleAssignmentCollection", ServerTypeId = "{2690207a-e174-4d49-b2ca-cff663225dc1}", CollectionIndexerMethodClientName = "GetByPrincipalId", CollectionChildItemType = typeof(SPRoleAssignment), SampleUrl = "{apiroot}/web/RoleAssignments")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRoleAssignmentCollection : SPBaseCollection
	{
		// Token: 0x0600E5C8 RID: 58824 RVA: 0x005A4F14 File Offset: 0x005A3114
		private void Init()
		{
			if (!this.m_bInited)
			{
				this.ParentSecurableObject.CheckPermissions(SPBasePermissions.EnumeratePermissions);
				this.m_Count = this.Users.Count + this.Groups.Count;
				this.m_arrRoleAssignment = new ArrayList(this.m_Count);
				object obj = null;
				uint num = 0U;
				this.m_web.Request.GetRoleDefsDataAsSafeArray(this.m_web.Url, 1U, ref this.m_Guid, out num, out obj);
				object[,] array = (object[,])obj;
				if (array != null)
				{
					int num2 = (int)array[1, 0];
					SPPrincipal spprincipal = this.GetPrincipalFromId(num2);
					SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
					int num3 = 0;
					while ((long)num3 < (long)((ulong)num))
					{
						int num4 = (int)array[1, num3];
						if (num4 != num2)
						{
							if (spprincipal != null)
							{
								SPRoleAssignment sproleAssignment = new SPRoleAssignment(this.m_SecurableObject, spprincipal, sproleDefinitionBindingCollection);
								this.m_arrRoleAssignment.Add(sproleAssignment);
							}
							num2 = num4;
							spprincipal = this.GetPrincipalFromId(num2);
							sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
						}
						SPRoleDefinition byIdNoThrow = this.m_web.RoleDefinitions.GetByIdNoThrow((int)array[0, num3]);
						if (byIdNoThrow != null)
						{
							sproleDefinitionBindingCollection.AddInternal(byIdNoThrow);
						}
						else
						{
							ULS.SendTraceTag(946155641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid RoleId {0} at scope {1}", new object[]
							{
								(int)array[0, num3],
								this.m_Guid
							});
						}
						num3++;
					}
					if (spprincipal != null)
					{
						SPRoleAssignment sproleAssignment = new SPRoleAssignment(this.m_SecurableObject, spprincipal, sproleDefinitionBindingCollection);
						this.m_arrRoleAssignment.Add(sproleAssignment);
					}
				}
				if (this.m_arrRoleAssignment.Count < this.m_Count)
				{
					this.m_Count = this.m_arrRoleAssignment.Count;
				}
				this.m_bInited = true;
			}
		}

		// Token: 0x0600E5C9 RID: 58825 RVA: 0x005A50F8 File Offset: 0x005A32F8
		private SPPrincipal GetPrincipalFromId(int id)
		{
			SPPrincipal spprincipal = this.Users.GetByIDNoThrow(id);
			if (spprincipal == null)
			{
				spprincipal = this.Groups.GetByIDNoThrow(id);
			}
			return spprincipal;
		}

		// Token: 0x0600E5CA RID: 58826 RVA: 0x005A5124 File Offset: 0x005A3324
		private void RemoveMember(int id)
		{
			this.RemoveMembers(new int[] { id }, -1);
		}

		// Token: 0x0600E5CB RID: 58827 RVA: 0x005A5144 File Offset: 0x005A3344
		private void ClearVars()
		{
			this.m_bInited = false;
			this.m_Users = null;
			this.m_Groups = null;
			this.m_arrRoleAssignment = null;
			this.m_Count = 0;
		}

		// Token: 0x17004630 RID: 17968
		// (get) Token: 0x0600E5CC RID: 58828 RVA: 0x005A5169 File Offset: 0x005A3369
		internal SPUserCollection Users
		{
			get
			{
				if (this.m_Users == null)
				{
					this.m_Users = new SPUserCollection(this.m_web, null, this.m_SecurableObject, null, SPUserCollectionType.UCT_AllUsersInRoles);
				}
				return this.m_Users;
			}
		}

		// Token: 0x0600E5CD RID: 58829 RVA: 0x005A5193 File Offset: 0x005A3393
		internal static SPUserCollection GetAllUsersOfScope(SPWeb web, SPSecurableObject so)
		{
			return new SPUserCollection(web, null, so, null, SPUserCollectionType.UCT_AllUsersInScopeExpanded);
		}

		// Token: 0x17004631 RID: 17969
		// (get) Token: 0x0600E5CE RID: 58830 RVA: 0x005A519F File Offset: 0x005A339F
		[ClientCallable]
		public SPGroupCollection Groups
		{
			get
			{
				if (this.m_Groups == null)
				{
					this.m_Groups = new SPGroupCollection(this.m_web, null, this.m_SecurableObject, null, false, SPGroupCollectionType.GRCT_AllGroupsInScope);
				}
				return this.m_Groups;
			}
		}

		// Token: 0x0600E5CF RID: 58831 RVA: 0x005A51CA File Offset: 0x005A33CA
		internal void RemoveMembers(int[] IdsToRemove, int roleId)
		{
			this.RemoveMembers(IdsToRemove, roleId, false);
		}

		// Token: 0x0600E5D0 RID: 58832 RVA: 0x005A51E4 File Offset: 0x005A33E4
		internal void RemoveMembers(int[] IdsToRemove, int roleId, bool removeFromCurrentScopeOnly)
		{
			if (!this.m_SecurableObject.HasUniqueRoleAssignments)
			{
				throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions", new object[0]));
			}
			object obj = null;
			object obj2 = null;
			object obj3 = null;
			object obj4 = IdsToRemove;
			if (IdsToRemove != null && IdsToRemove.Any<int>())
			{
				try
				{
					IList<AffectedPrincipal> list = IdsToRemove.Select<int, AffectedPrincipal>((int principalId) => new AffectedPrincipal(this.GetPrincipalFromId(principalId))).ToList<AffectedPrincipal>();
					SharePointSharingOperationAuditRecord.WriteItem(SharePointAuditOperation.SharingRevoked, this.m_SecurableObject, list, null, true, default(Guid));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22913735U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event SharingRevoked. Web: '{0}'. Exception: '{1}'.", new object[]
					{
						this.m_web.ID.ToString(),
						ex.ToString()
					});
				}
			}
			this.m_web.Request.UpdateMembers(this.m_web.Url, (uint)this.m_SecurableObject.SecurableObjectImpl.ObjectType, this.m_SecurableObject.SecurableObjectImpl.ObjectId, ref this.m_Guid, roleId, -1, ref obj, ref obj3, ref obj2, ref obj4, removeFromCurrentScopeOnly, false);
			this.ClearVars();
		}

		// Token: 0x0600E5D1 RID: 58833 RVA: 0x005A5320 File Offset: 0x005A3520
		internal void UpdateAssignment(int principalId, SPRoleDefinitionBindingCollection bindings, List<int> originalRoleBindingIds, bool addOnly, bool addToCurrentScopeOnly, bool allowAddToLimitedAccess, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
		{
			if (!this.m_SecurableObject.HasUniqueRoleAssignments)
			{
				throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions", new object[0]));
			}
			this.ParentSecurableObject.CheckPermissions(SPBasePermissions.ManagePermissions);
			List<int> list = new List<int>();
			foreach (object obj in bindings)
			{
				SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
				int id = sproleDefinition.Id;
				if (!addOnly && originalRoleBindingIds != null && originalRoleBindingIds.Contains(id))
				{
					originalRoleBindingIds.Remove(id);
				}
				else
				{
					list.Add(id);
				}
			}
			int[] array = list.ToArray();
			int[] array2 = ((originalRoleBindingIds == null || originalRoleBindingIds.Count == 0) ? null : originalRoleBindingIds.ToArray());
			object obj2 = array;
			object obj3 = array2;
			object obj4 = ((requiredPermsForPropagation == null) ? null : requiredPermsForPropagation.ToArray());
			this.m_web.Request.UpdateRoleAssignment(this.m_web.Url, (uint)this.m_SecurableObject.SecurableObjectImpl.ObjectType, this.m_SecurableObject.SecurableObjectImpl.ObjectId, ref this.m_Guid, principalId, addToCurrentScopeOnly, allowAddToLimitedAccess, propagateAcl, ref obj4, ref obj2, ref obj3);
			this.HandleRoleAssignmentAudit(principalId, bindings);
		}

		// Token: 0x0600E5D2 RID: 58834 RVA: 0x005A5460 File Offset: 0x005A3660
		private void HandleRoleAssignmentAudit(int principalId, SPRoleDefinitionBindingCollection bindings)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				SPAuditContext spauditContext = new SPAuditContext();
				if (bindings != null)
				{
					spauditContext.EventData.Add("Permissions granted", bindings.GetStringNoThrow());
				}
				SharePointSharingOperationAuditRecord.WriteItem(SharePointAuditOperation.SharingSet, this.m_SecurableObject, new AffectedPrincipal(this.GetPrincipalFromId(principalId)), spauditContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22913736U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event SharingSet/PermissionsSet. PrincipalId: '{0}'. Web: '{1}'. Exception: '{2}'.", new object[]
				{
					principalId,
					this.m_web.ID.ToString(),
					ex.ToString()
				});
			}
		}

		// Token: 0x17004632 RID: 17970
		// (get) Token: 0x0600E5D3 RID: 58835 RVA: 0x005A5510 File Offset: 0x005A3710
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600E5D4 RID: 58836 RVA: 0x005A5518 File Offset: 0x005A3718
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600E5D5 RID: 58837 RVA: 0x005A5521 File Offset: 0x005A3721
		internal override void Undirty()
		{
			this.Init();
		}

		// Token: 0x17004633 RID: 17971
		// (get) Token: 0x0600E5D6 RID: 58838 RVA: 0x005A5529 File Offset: 0x005A3729
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bInited;
			}
		}

		// Token: 0x17004634 RID: 17972
		// (get) Token: 0x0600E5D7 RID: 58839 RVA: 0x005A5534 File Offset: 0x005A3734
		public Guid Id
		{
			get
			{
				return this.m_Guid;
			}
		}

		// Token: 0x17004635 RID: 17973
		// (get) Token: 0x0600E5D8 RID: 58840 RVA: 0x005A553C File Offset: 0x005A373C
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bInited)
				{
					this.Undirty();
				}
				return this.m_Count;
			}
		}

		// Token: 0x17004636 RID: 17974
		// (get) Token: 0x0600E5D9 RID: 58841 RVA: 0x005A5552 File Offset: 0x005A3752
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("Use ParentSecurableObject instead")]
		public ISecurableObject Parent
		{
			get
			{
				return this.ParentSecurableObject;
			}
		}

		// Token: 0x17004637 RID: 17975
		// (get) Token: 0x0600E5DA RID: 58842 RVA: 0x005A555A File Offset: 0x005A375A
		public SPSecurableObject ParentSecurableObject
		{
			get
			{
				return this.m_SecurableObject;
			}
		}

		// Token: 0x17004638 RID: 17976
		public SPRoleAssignment this[int index]
		{
			get
			{
				this.Init();
				return (SPRoleAssignment)this.m_arrRoleAssignment[index];
			}
		}

		// Token: 0x0600E5DC RID: 58844 RVA: 0x005A557B File Offset: 0x005A377B
		internal SPRoleAssignmentCollection(SPWeb web, SPSecurableObject scope, Guid scopeId)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_SecurableObject = scope;
			this.m_Guid = scopeId;
		}

		// Token: 0x0600E5DD RID: 58845 RVA: 0x005A55A1 File Offset: 0x005A37A1
		[ClientCallableMethod(Name = "GetByPrincipal", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ReturnObjectIdentity = true)]
		public SPRoleAssignment GetAssignmentByPrincipal([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPPrincipal principalToFind)
		{
			if (principalToFind == null)
			{
				throw new ArgumentNullException();
			}
			return this.GetByPrincipalId(principalToFind.ID);
		}

		// Token: 0x0600E5DE RID: 58846 RVA: 0x005A55B8 File Offset: 0x005A37B8
		[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPRoleAssignment GetByPrincipalId(int principalId)
		{
			SPRoleAssignment sproleAssignment = this.TryGetByPrincipalId(principalId);
			if (sproleAssignment == null)
			{
				throw new ArgumentException(SPResource.GetString("PrincipalNotFound", new object[] { principalId }), new ResourceNotFoundException());
			}
			return sproleAssignment;
		}

		// Token: 0x0600E5DF RID: 58847 RVA: 0x005A55F8 File Offset: 0x005A37F8
		internal SPRoleAssignment TryGetByPrincipalId(int principalId)
		{
			this.Init();
			foreach (object obj in this.m_arrRoleAssignment)
			{
				SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
				if (sproleAssignment.Member.ID == principalId)
				{
					return sproleAssignment;
				}
			}
			return null;
		}

		// Token: 0x0600E5E0 RID: 58848 RVA: 0x005A5668 File Offset: 0x005A3868
		[ClientCallableMethod(Name = "Add", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		internal SPRoleAssignment Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPPrincipal principal, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "childcount", Type = ClientCallableConstraintType.Custom, Value = "It MUST have at least one child in the collection. ")] SPRoleDefinitionBindingCollection roleBindings)
		{
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(principal);
			sproleAssignment.ImportRoleDefinitionBindings(roleBindings);
			this.Add(sproleAssignment);
			return this.GetAssignmentByPrincipal(principal);
		}

		// Token: 0x0600E5E1 RID: 58849 RVA: 0x005A5693 File Offset: 0x005A3893
		public void AddToCurrentScopeOnly(SPRoleAssignment roleAssignment)
		{
			this.AddInternal(roleAssignment, true, false, false, null);
		}

		// Token: 0x0600E5E2 RID: 58850 RVA: 0x005A56A0 File Offset: 0x005A38A0
		internal void AddToCurrentScopeOnlyWithGuest(SPRoleAssignment roleAssignment)
		{
			this.AddInternal(roleAssignment, true, true, false, null);
		}

		// Token: 0x0600E5E3 RID: 58851 RVA: 0x005A56AD File Offset: 0x005A38AD
		internal void AddToCurrentScopeAndBelow(SPRoleAssignment roleAssignment, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
		{
			this.AddInternal(roleAssignment, true, false, propagateAcl, requiredPermsForPropagation);
		}

		// Token: 0x0600E5E4 RID: 58852 RVA: 0x005A56BA File Offset: 0x005A38BA
		public void Add(SPRoleAssignment roleAssignment)
		{
			this.AddInternal(roleAssignment, false, false, false, null);
		}

		// Token: 0x0600E5E5 RID: 58853 RVA: 0x005A56C7 File Offset: 0x005A38C7
		public void Add(SPRoleAssignment roleAssignment, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
		{
			this.AddInternal(roleAssignment, false, false, propagateAcl, requiredPermsForPropagation);
		}

		// Token: 0x0600E5E6 RID: 58854 RVA: 0x005A56D4 File Offset: 0x005A38D4
		public void Add(SPPrincipal principal)
		{
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(principal);
			SPRoleDefinition byType = this.m_web.RoleDefinitions.GetByType(SPRoleType.Guest);
			sproleAssignment.RoleDefinitionBindings.AddInternal(byType);
			this.AddInternal(sproleAssignment, false, true, false, null);
		}

		// Token: 0x0600E5E7 RID: 58855 RVA: 0x005A5714 File Offset: 0x005A3914
		[ClientCallableMethod(Name = "AddRoleAssignment", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void Add_Rest(int principalId, int roleDefId)
		{
			SPPrincipal spprincipal = this.Web.SiteUsers.GetByIDNoThrow(principalId);
			if (spprincipal == null)
			{
				spprincipal = this.Web.SiteGroups.GetByIDNoThrow(principalId);
			}
			if (spprincipal == null)
			{
				ULS.SendTraceTag(2991062U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid PrincipalId {0}", new object[] { principalId });
				throw new ArgumentException();
			}
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(spprincipal);
			SPRoleDefinition byId = this.m_web.RoleDefinitions.GetById(roleDefId);
			sproleAssignment.RoleDefinitionBindings.AddInternal(byId);
			this.AddInternal(sproleAssignment, false, true, false, null);
		}

		// Token: 0x0600E5E8 RID: 58856 RVA: 0x005A57A8 File Offset: 0x005A39A8
		[ClientCallableMethod(Name = "RemoveRoleAssignment", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void Remove_Rest(int principalId, int roleDefId)
		{
			this.RemoveMembers(new int[] { principalId }, roleDefId, false);
		}

		// Token: 0x0600E5E9 RID: 58857 RVA: 0x005A57CC File Offset: 0x005A39CC
		private void AddInternal(SPRoleAssignment roleAssignment, bool addToCurrentScopeOnly, bool allowAddToLimitedAccess, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation)
		{
			if (roleAssignment == null)
			{
				throw new ArgumentNullException();
			}
			if (!this.m_SecurableObject.HasUniqueRoleAssignments)
			{
				throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions", new object[0]));
			}
			if (roleAssignment.RoleDefinitionBindings.Count < 1)
			{
				throw new SPException(SPResource.GetString("CannotAddRoleAssignmentWithoutRoleDefinitionBindings", new object[0]));
			}
			SPPrincipal member = roleAssignment.Member;
			string loginName = roleAssignment.LoginName;
			int id;
			if (member != null)
			{
				id = member.ID;
			}
			else
			{
				if (!this.m_web.IsADAccountCreationMode)
				{
					SPUtility.FilterValidLoginName(loginName, this.m_web.Site);
				}
				bool flag = SPUtility.IsAccountARole(roleAssignment.LoginName, this.m_web.Site);
				byte[] array = null;
				int num = -1;
				if (SPClaimProviderOperations.IsDynamicClaim(new Uri(this.m_web.Url), loginName))
				{
					num = 256;
				}
				this.m_web.Request.EnsureUserExists(this.m_web.Url, loginName, roleAssignment.Email, roleAssignment.Name, roleAssignment.Notes, "", num, flag, false, false, ref array, false, out id);
			}
			this.UpdateAssignment(id, roleAssignment.RoleDefinitionBindings, null, true, addToCurrentScopeOnly, allowAddToLimitedAccess, propagateAcl, requiredPermsForPropagation);
			if (!string.IsNullOrEmpty(roleAssignment.LoginName))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"WebUrl",
						this.Web.Url
					},
					{
						"Role",
						roleAssignment.RoleDefinitionBindings.Xml
					}
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Role.Update", roleAssignment.LoginName, dictionary);
			}
			this.ClearVars();
		}

		// Token: 0x0600E5EA RID: 58858 RVA: 0x005A5954 File Offset: 0x005A3B54
		public void RemoveFromCurrentScopeOnly(SPPrincipal member)
		{
			this.RemoveMembers(new int[] { member.ID }, -1, true);
		}

		// Token: 0x0600E5EB RID: 58859 RVA: 0x005A597A File Offset: 0x005A3B7A
		public void Remove(int index)
		{
			this.RemoveMember(this[index].Member.ID);
		}

		// Token: 0x0600E5EC RID: 58860 RVA: 0x005A5993 File Offset: 0x005A3B93
		public void Remove(SPPrincipal member)
		{
			this.RemoveMember(member.ID);
		}

		// Token: 0x0600E5ED RID: 58861 RVA: 0x005A59A1 File Offset: 0x005A3BA1
		public void RemoveById(int Id)
		{
			this.RemoveMember(Id);
		}

		// Token: 0x17004639 RID: 17977
		// (get) Token: 0x0600E5EE RID: 58862 RVA: 0x005A59AC File Offset: 0x005A3BAC
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer xml = this.GetXml(SPRoleAssignmentCollection.GetXmlFlags.None))
				{
					text = xml.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600E5EF RID: 58863 RVA: 0x005A59E8 File Offset: 0x005A3BE8
		internal SPChunkedStringBuffer GetXml(SPRoleAssignmentCollection.GetXmlFlags flags)
		{
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
			{
				this.GetXml(spxmlTextWriter, flags);
				spxmlTextWriter.Flush();
			}
			return spchunkedStringBuffer;
		}

		// Token: 0x0600E5F0 RID: 58864 RVA: 0x005A5A30 File Offset: 0x005A3C30
		internal void GetXml(XmlTextWriter w, SPRoleAssignmentCollection.GetXmlFlags flags)
		{
			w.WriteStartElement("permissions");
			if (this.m_bInited)
			{
				using (IEnumerator enumerator = this.m_arrRoleAssignment.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
						ulong num = 0UL;
						for (int i = 0; i < sproleAssignment.RoleDefinitionBindings.Count; i++)
						{
							num |= (ulong)sproleAssignment.RoleDefinitionBindings[i].BasePermissions;
						}
						this.AppendPermissionXml(w, sproleAssignment.Member.ID, num, flags);
					}
					goto IL_0185;
				}
			}
			if (!this.m_SecurableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetRoleAssignments(new Guid?(this.m_web.Site.ID), new Guid?(this.m_Guid)))
			{
				using (SqlDataReader sqlDataReader = this.m_web.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					int num2 = -1;
					ulong num = 0UL;
					while (sqlDataReader.Read())
					{
						int num3 = 0;
						int @int = sqlDataReader.GetInt32(num3++);
						if (@int != num2)
						{
							if (num != 0UL)
							{
								this.AppendPermissionXml(w, num2, num, flags);
							}
							num = 0UL;
						}
						long int2 = sqlDataReader.GetInt64(num3++);
						num |= (ulong)int2;
						num2 = @int;
					}
					if (num != 0UL)
					{
						this.AppendPermissionXml(w, num2, num, flags);
					}
				}
			}
			IL_0185:
			w.WriteEndElement();
		}

		// Token: 0x0600E5F1 RID: 58865 RVA: 0x005A5BF0 File Offset: 0x005A3DF0
		private void AppendPermissionXml(XmlTextWriter w, int principalId, ulong lmask, SPRoleAssignmentCollection.GetXmlFlags flags)
		{
			if (flags.HasFlag(SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask) && this.m_web != null)
			{
				ulong denyPermissionsMask = (ulong)this.m_web.Site.DenyPermissionsMask;
				lmask &= ~denyPermissionsMask;
			}
			w.WriteStartElement("permission");
			w.WriteAttributeString("memberid", principalId.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("mask", lmask.ToString(CultureInfo.InvariantCulture));
			w.WriteEndElement();
		}

		// Token: 0x04009092 RID: 37010
		private SPSecurableObject m_SecurableObject;

		// Token: 0x04009093 RID: 37011
		private Guid m_Guid;

		// Token: 0x04009094 RID: 37012
		private bool m_bInited;

		// Token: 0x04009095 RID: 37013
		private int m_Count;

		// Token: 0x04009096 RID: 37014
		private ArrayList m_arrRoleAssignment;

		// Token: 0x04009097 RID: 37015
		private SPWeb m_web;

		// Token: 0x04009098 RID: 37016
		private SPUserCollection m_Users;

		// Token: 0x04009099 RID: 37017
		private SPGroupCollection m_Groups;

		// Token: 0x02001609 RID: 5641
		[Flags]
		internal enum GetXmlFlags
		{
			// Token: 0x0400909B RID: 37019
			None = 0,
			// Token: 0x0400909C RID: 37020
			IncludeDenyMask = 1
		}
	}
}
