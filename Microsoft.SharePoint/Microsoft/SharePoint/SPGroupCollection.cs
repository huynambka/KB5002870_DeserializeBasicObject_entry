using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014AD RID: 5293
	[ClientCallableType(Name = "GroupCollection", ServerTypeId = "{0b9f0e6c-2c15-425e-b0b2-961f78bf1ecf}", CollectionChildItemType = typeof(SPGroup), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", SampleUrl = "{apiroot}/web/sitegroups")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPGroupCollection : SPMemberCollection
	{
		// Token: 0x0600D690 RID: 54928 RVA: 0x0054C829 File Offset: 0x0054AA29
		internal SPGroupCollection(SPWeb web, SPUser user, SPSecurableObject scope, SPRoleDefinition role, bool ownedGroups, SPGroupCollectionType groupCollectionType)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_user = user;
			this.m_SecurableObject = scope;
			this.m_role = role;
			this.m_OwnedGroups = ownedGroups;
			this.m_groupCollectionType = groupCollectionType;
		}

		// Token: 0x0600D691 RID: 54929 RVA: 0x0054C867 File Offset: 0x0054AA67
		internal SPGroupCollection(SPWeb web, string[] strNames)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_readonly = true;
			this.m_groupCollectionType = SPGroupCollectionType.GRCT_Collection;
			this.InitGroups(true, strNames, null);
		}

		// Token: 0x0600D692 RID: 54930 RVA: 0x0054C896 File Offset: 0x0054AA96
		internal SPGroupCollection(SPWeb web, int[] groupIds)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_readonly = true;
			this.m_groupCollectionType = SPGroupCollectionType.GRCT_Collection;
			this.InitGroups(true, null, groupIds);
		}

		// Token: 0x170041A2 RID: 16802
		// (get) Token: 0x0600D693 RID: 54931 RVA: 0x0054C8C5 File Offset: 0x0054AAC5
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bGroupsDataInitialized;
			}
		}

		// Token: 0x170041A3 RID: 16803
		// (get) Token: 0x0600D694 RID: 54932 RVA: 0x0054C8D0 File Offset: 0x0054AAD0
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bGroupsDataInitialized)
				{
					this.InitGroups();
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x170041A4 RID: 16804
		public SPGroup this[string name]
		{
			get
			{
				SPGlobal.FilterBlankSize(name, 255, "name");
				if (!this.m_bGroupsDataInitialized && this.m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
				{
					this.InitGroups();
				}
				if (this.m_bGroupsDataInitialized)
				{
					uint num = this.FindGroup(SPGroupCollection.GroupFields.Name, name);
					return new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, name, this.m_arrGroupsData, num, 0, this.m_groupCollectionType);
				}
				return new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, name, null, 0U, 0, this.m_groupCollectionType);
			}
		}

		// Token: 0x170041A5 RID: 16805
		public SPGroup this[int index]
		{
			get
			{
				if (!this.m_bGroupsDataInitialized)
				{
					this.InitGroups();
				}
				if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
				{
					return new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, null, this.m_arrGroupsData, (uint)index, 0, this.m_groupCollectionType);
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600D697 RID: 54935 RVA: 0x0054C9D2 File Offset: 0x0054ABD2
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D698 RID: 54936 RVA: 0x0054C9DB File Offset: 0x0054ABDB
		internal override void Undirty()
		{
			if (!this.m_bGroupsDataInitialized)
			{
				this.InitGroups();
			}
		}

		// Token: 0x0600D699 RID: 54937 RVA: 0x0054C9EC File Offset: 0x0054ABEC
		internal void GetXml(XmlTextWriter w)
		{
			this.Undirty();
			w.WriteStartElement("Groups");
			int num = 0;
			while ((long)num < (long)((ulong)this.m_dwCount))
			{
				this[num].GetXml(w);
				num++;
			}
			w.WriteEndElement();
		}

		// Token: 0x170041A6 RID: 16806
		// (get) Token: 0x0600D69A RID: 54938 RVA: 0x0054CA30 File Offset: 0x0054AC30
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

		// Token: 0x170041A7 RID: 16807
		// (get) Token: 0x0600D69B RID: 54939 RVA: 0x0054CA94 File Offset: 0x0054AC94
		internal SPUser User
		{
			get
			{
				return this.m_user;
			}
		}

		// Token: 0x170041A8 RID: 16808
		// (get) Token: 0x0600D69C RID: 54940 RVA: 0x0054CA9C File Offset: 0x0054AC9C
		internal object[,] GroupsData
		{
			get
			{
				return this.m_arrGroupsData;
			}
		}

		// Token: 0x170041A9 RID: 16809
		// (get) Token: 0x0600D69D RID: 54941 RVA: 0x0054CAA4 File Offset: 0x0054ACA4
		internal bool GroupsDataInitialized
		{
			get
			{
				return this.m_bGroupsDataInitialized;
			}
		}

		// Token: 0x170041AA RID: 16810
		// (get) Token: 0x0600D69E RID: 54942 RVA: 0x0054CAAC File Offset: 0x0054ACAC
		internal SPGroupCollectionType GroupRoleCollectionType
		{
			get
			{
				return this.m_groupCollectionType;
			}
		}

		// Token: 0x0600D69F RID: 54943 RVA: 0x0054CAB4 File Offset: 0x0054ACB4
		internal SPGroup GetByNameNoThrow(string name)
		{
			if (!this.m_bGroupsDataInitialized && this.m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
			{
				this.InitGroups();
			}
			if (!this.m_bGroupsDataInitialized)
			{
				SPGroup spgroup = null;
				try
				{
					spgroup = new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, name, null, 0U, 0, this.m_groupCollectionType);
				}
				catch (SPException)
				{
				}
				return spgroup;
			}
			uint num;
			if (this.FindGroupNoThrow(SPGroupCollection.GroupFields.Name, name, out num))
			{
				return new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, name, this.m_arrGroupsData, num, 0, this.m_groupCollectionType);
			}
			return null;
		}

		// Token: 0x0600D6A0 RID: 54944 RVA: 0x0054CB50 File Offset: 0x0054AD50
		internal SPGroup GetByIDNoThrow(int id)
		{
			if (!this.m_bGroupsDataInitialized && this.m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
			{
				this.InitGroups();
			}
			if (!this.m_bGroupsDataInitialized)
			{
				SPGroup spgroup = null;
				try
				{
					spgroup = new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, null, null, 0U, id, this.m_groupCollectionType);
				}
				catch (SPException)
				{
				}
				return spgroup;
			}
			uint num;
			if (!this.FindGroupNoThrow(SPGroupCollection.GroupFields.ID, id, out num))
			{
				return null;
			}
			return new SPGroup(this.m_web, this.m_SecurableObject, this.m_user, null, this.m_arrGroupsData, num, 0, this.m_groupCollectionType);
		}

		// Token: 0x0600D6A1 RID: 54945 RVA: 0x0054CBEC File Offset: 0x0054ADEC
		[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
		public SPGroup GetByName(string name)
		{
			SPGroup byNameNoThrow = this.GetByNameNoThrow(name);
			if (byNameNoThrow == null)
			{
				throw new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
			}
			return byNameNoThrow;
		}

		// Token: 0x0600D6A2 RID: 54946 RVA: 0x0054CC1C File Offset: 0x0054AE1C
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
		public SPGroup GetByID(int id)
		{
			SPGroup byIDNoThrow = this.GetByIDNoThrow(id);
			if (byIDNoThrow == null)
			{
				throw new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
			}
			return byIDNoThrow;
		}

		// Token: 0x0600D6A3 RID: 54947 RVA: 0x0054CC4C File Offset: 0x0054AE4C
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		internal SPGroup Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPGroupCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			string title = parameters.Title;
			string description = parameters.Description;
			SPMember currentUser = this.m_web.CurrentUser;
			int num = this.AddInternal(title, currentUser, null, description, false);
			return this.GetByID(num);
		}

		// Token: 0x0600D6A4 RID: 54948 RVA: 0x0054CC98 File Offset: 0x0054AE98
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPGroup Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPGroupEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (string.IsNullOrEmpty(parameters.Title) && string.IsNullOrEmpty(parameters.LoginName))
			{
				ULS.SendTraceTag(2216093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Both Title and LoginName are null.");
				throw SPUtility.GetStandardArgumentException("parameters");
			}
			if (!string.IsNullOrEmpty(parameters.Title) && !string.IsNullOrEmpty(parameters.LoginName) && parameters.Title != parameters.LoginName)
			{
				ULS.SendTraceTag(2216094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The LoginName and Title are not same. LoginName={0}, Title={1}", new object[] { parameters.LoginName, parameters.Title });
				throw SPUtility.GetStandardArgumentException("parameters");
			}
			string text = parameters.LoginName;
			if (string.IsNullOrEmpty(text))
			{
				text = parameters.Title;
			}
			SPMember currentUser = this.m_web.CurrentUser;
			int num = this.AddInternal(text, currentUser, null, parameters.Description, false);
			SPGroup byID = this.GetByID(num);
			if (byID != null && RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(byID);
				byID.Update();
			}
			return byID;
		}

		// Token: 0x0600D6A5 RID: 54949 RVA: 0x0054CDB1 File Offset: 0x0054AFB1
		public void Add(string name, SPMember owner, SPUser defaultUser, string description)
		{
			this.AddInternal(name, owner, defaultUser, description, false);
		}

		// Token: 0x0600D6A6 RID: 54950 RVA: 0x0054CDC0 File Offset: 0x0054AFC0
		internal int AddInternal(string name, SPMember owner, SPUser defaultUser, string description, bool hidden = false)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			SPGlobal.FilterBlankSize(name, 255, "name");
			SPGlobal.FilterSize(description, 512, "description");
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (this.m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
			{
				throw new SPException(SPResource.GetString("CannotAddGroupToGroupInRole", new object[0]));
			}
			if (owner is SPRole)
			{
				throw new SPException(SPResource.GetString("GroupNoRoleOwner", new object[0]));
			}
			SPUser spuser = owner as SPUser;
			if (spuser != null && spuser.IsDomainGroup)
			{
				throw new SPException(SPResource.GetString("GroupNoDomainGroupOwner", new object[0]));
			}
			if (defaultUser != null && defaultUser.IsDomainGroup)
			{
				throw new SPException(SPResource.GetString("GroupCannotAddDomainGroup", new object[0]));
			}
			int num = ((defaultUser != null) ? defaultUser.ID : (-1));
			int num2;
			try
			{
				num2 = this.m_web.Request.AddGroup(this.m_web.Url, name, description, owner.ID, spuser != null, 0UL, num, false, false, hidden);
			}
			finally
			{
				this.ClearAllVars();
			}
			if (SPAuditLog.Enabled)
			{
				SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
				sharePointAuditRecord.Operation = SharePointAuditOperation.GroupAdded.ToString();
				sharePointAuditRecord.ItemType = ItemType.Site.ToString();
				SPSite site = this.m_web.Site;
				sharePointAuditRecord.ObjectId = site.Url.ToString();
				sharePointAuditRecord.Site = new Guid?(site.SiteId);
				sharePointAuditRecord.ModifiedProperties = new List<ModifiedProperty>
				{
					new ModifiedProperty
					{
						Name = "Name",
						NewValue = name
					}
				};
				Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
				if (!SPKillSwitch.IsActivated(SPGroupCollection.AuditAddingWebTemplateIdKillSwitch, "2017/09/12", "AuditAddingWebTemplateIdKillSwitch"))
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, this.m_web.WebTemplateId.ToString()));
				}
				if (site != null)
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, site.ContentDatabaseId.ToString()));
				}
				SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
			}
			this.ClearAllVars();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>
			{
				{
					"Owner",
					owner.ToString()
				},
				{ "Description", description }
			};
			if (base.Web != null)
			{
				dictionary2["WebUrl"] = base.Web.Url;
			}
			if (defaultUser != null)
			{
				dictionary2["DefaultUser"] = defaultUser.ToString();
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Add", name, dictionary2);
			return num2;
		}

		// Token: 0x0600D6A7 RID: 54951 RVA: 0x0054D084 File Offset: 0x0054B284
		internal void EnsureHiddenGroup(string name, string description)
		{
			int num = 1;
			for (int i = 0; i < num; i++)
			{
				try
				{
					SPGroup byNameNoThrow = this.GetByNameNoThrow(name);
					if (byNameNoThrow != null)
					{
						break;
					}
					SPUser systemAccount = base.Web.Site.SystemAccount;
					this.AddInternal(name, systemAccount, null, description, true);
					break;
				}
				catch (COMException)
				{
					if (i >= num)
					{
						ULS.SendTraceTag(20714822U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed repeatedly, exiting.");
						throw;
					}
					ULS.SendTraceTag(20714821U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed. Retrying.");
					this.ClearAllVars();
					base.Web.SiteGroups.Undirty();
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2146232060 && ex.ErrorCode != -2130239158)
					{
						throw;
					}
					if (i >= num)
					{
						ULS.SendTraceTag(19772182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed repeatedly, exiting.");
						throw;
					}
					ULS.SendTraceTag(19772181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed. Retrying.");
					this.ClearAllVars();
					base.Web.SiteGroups.Undirty();
				}
			}
		}

		// Token: 0x0600D6A8 RID: 54952 RVA: 0x0054D1B0 File Offset: 0x0054B3B0
		[ClientCallableMethod(Name = "RemoveByLoginName")]
		public void Remove([ClientCallableParameter(Name = "loginName")] string name)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			SPGlobal.FilterBlankSize(name, 255, "name");
			this.RemoveGroup(this[name]);
		}

		// Token: 0x0600D6A9 RID: 54953 RVA: 0x0054D1F0 File Offset: 0x0054B3F0
		[ClientCallableMethod(Name = "RemoveById")]
		public void RemoveByID(int id)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			SPGroup byID = this.GetByID(id);
			this.RemoveGroup(byID);
		}

		// Token: 0x0600D6AA RID: 54954 RVA: 0x0054D22A File Offset: 0x0054B42A
		public void Remove(int index)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			this.RemoveGroup(this[index]);
		}

		// Token: 0x0600D6AB RID: 54955 RVA: 0x0054D257 File Offset: 0x0054B457
		[ClientCallableExceptionConstraint(FixedId = "f", Condition = "Access denied when updating Farm Administrators group", ErrorType = typeof(SecurityException))]
		[ClientCallableMethod(Name = "Remove", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, RemoveParameterFromCollection = 0)]
		[ClientCallableExceptionConstraint(FixedId = "e", Condition = "Access denied on Inherited Permissions", ErrorType = typeof(InvalidOperationException))]
		internal void Remove_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPGroup group)
		{
			this.RemoveGroup(group);
		}

		// Token: 0x0600D6AC RID: 54956 RVA: 0x0054D260 File Offset: 0x0054B460
		internal string GetStringNoThrow()
		{
			string text = string.Empty;
			if (this.Count <= 0)
			{
				return text;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (object obj in this)
				{
					SPGroup spgroup = (SPGroup)obj;
					if (spgroup != null)
					{
						if (flag)
						{
							stringBuilder.Append(spgroup.Name);
							flag = false;
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[] { spgroup.Name });
						}
					}
				}
				text = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18374802U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPGroupCollection.GetStringNoThrow: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600D6AD RID: 54957 RVA: 0x0054D350 File Offset: 0x0054B550
		private void RemoveGroup(SPGroup groupRemove)
		{
			if (groupRemove != null && groupRemove.Name == SPConstants.FarmAdministratorsGroupId)
			{
				throw new ArgumentException(SPResource.GetString("CannotDeleteSharePointAdministratorsSiteGroup", new object[0]));
			}
			if (groupRemove != null)
			{
				if (this.m_groupCollectionType == SPGroupCollectionType.GRCT_SiteWeb)
				{
					SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded();
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (groupRemove.Owner != null)
				{
					dictionary["Owner"] = groupRemove.Owner.ToString();
				}
				if (groupRemove.ParentWeb != null)
				{
					dictionary["WebUrl"] = groupRemove.ParentWeb.Url;
				}
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Remove", groupRemove.Name, dictionary);
			}
			Exception ex = null;
			try
			{
				if (!string.IsNullOrEmpty(groupRemove.DistributionGroupAlias))
				{
					groupRemove.DeleteDistributionGroup();
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			int id = groupRemove.ID;
			switch (this.m_groupCollectionType)
			{
			case SPGroupCollectionType.GRCT_SiteWeb:
				this.m_web.Request.RemoveGroup(this.m_web.Url, id);
				SPDomainGroupCacheThrottle.ChargeQuota();
				if (SPAuditLog.Enabled)
				{
					SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
					sharePointAuditRecord.Operation = SharePointAuditOperation.GroupRemoved.ToString();
					sharePointAuditRecord.ItemType = ItemType.Site.ToString();
					SPSite site = this.m_web.Site;
					sharePointAuditRecord.ObjectId = site.Url.ToString();
					sharePointAuditRecord.Site = new Guid?(site.SiteId);
					sharePointAuditRecord.ModifiedProperties = new List<ModifiedProperty>
					{
						new ModifiedProperty
						{
							Name = "Name",
							NewValue = groupRemove.Name
						}
					};
					Dictionary<string, KeyValuePair<bool, string>> dictionary2 = new Dictionary<string, KeyValuePair<bool, string>>();
					dictionary2.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, this.m_web.WebTemplateId.ToString()));
					dictionary2.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, site.ContentDatabaseId.ToString()));
					SPAuditLog.WriteAudit(sharePointAuditRecord);
				}
				break;
			case SPGroupCollectionType.GRCT_User:
				groupRemove.Users.RemoveByID(this.m_user.ID);
				break;
			case SPGroupCollectionType.GRCT_GroupRole:
			{
				int[] array = new int[] { groupRemove.ID };
				this.m_SecurableObject.RoleAssignments.RemoveMembers(array, this.m_role.Id);
				break;
			}
			case SPGroupCollectionType.GRCT_AllGroupsInScope:
				this.m_SecurableObject.RoleAssignments.Remove(groupRemove);
				break;
			default:
				throw new InvalidOperationException();
			}
			this.ClearAllVars();
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x0600D6AE RID: 54958 RVA: 0x0054D5D4 File Offset: 0x0054B7D4
		public SPGroupCollection GetCollection(string[] names)
		{
			if (names == null)
			{
				throw new ArgumentException();
			}
			if (this.m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < names.GetUpperBound(0) + 1; i++)
			{
				SPGlobal.FilterBlankSize(names[i], 255, "names");
			}
			return new SPGroupCollection(this.m_web, names);
		}

		// Token: 0x0600D6AF RID: 54959 RVA: 0x0054D62A File Offset: 0x0054B82A
		public SPGroupCollection GetCollection(int[] groupIds)
		{
			if (this.m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
			{
				throw new InvalidOperationException();
			}
			return new SPGroupCollection(this.m_web, groupIds);
		}

		// Token: 0x0600D6B0 RID: 54960 RVA: 0x0054D646 File Offset: 0x0054B846
		private void InitGroups()
		{
			this.InitGroups(false, null, null);
		}

		// Token: 0x0600D6B1 RID: 54961 RVA: 0x0054D654 File Offset: 0x0054B854
		private void InitGroups(bool fCustomUsers, string[] strNames, int[] groupIds)
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			string url = this.m_web.Url;
			SPRequest request = this.m_web.Request;
			switch (this.m_groupCollectionType)
			{
			case SPGroupCollectionType.GRCT_SiteWeb:
				request.GetGroupsDataAsSafeArray(url, 0U, "", 0U, out num, out num2, out obj);
				break;
			case SPGroupCollectionType.GRCT_User:
				if (this.m_OwnedGroups)
				{
					request.GetGroupsDataAsSafeArray(url, 2U, this.m_user.ID.ToString(CultureInfo.InvariantCulture), 0U, out num, out num2, out obj);
				}
				else
				{
					request.GetGroupsDataAsSafeArray(url, 1U, this.m_user.ID.ToString(CultureInfo.InvariantCulture), 0U, out num, out num2, out obj);
				}
				break;
			case SPGroupCollectionType.GRCT_GroupRole:
				request.GetGroupsDataAsSafeArray(url, 5U, this.m_SecurableObject.RoleAssignments.Id.ToString(), (uint)this.m_role.Id, out num, out num2, out obj);
				break;
			case SPGroupCollectionType.GRCT_AllGroupsInScope:
				request.GetGroupsDataAsSafeArray(url, 6U, this.m_SecurableObject.RoleAssignments.Id.ToString(), 0U, out num, out num2, out obj);
				break;
			case SPGroupCollectionType.GRCT_Collection:
				if (!fCustomUsers)
				{
					throw new ArgumentException();
				}
				if (strNames != null)
				{
					object obj2 = strNames;
					request.QueryGroups(url, ref obj2, out num, out num2, out obj);
				}
				else if (groupIds.Length == 0)
				{
					num = 32U;
					num2 = 0U;
					obj = new object[(int)((UIntPtr)num), (int)((UIntPtr)num2)];
				}
				else
				{
					object obj3 = groupIds;
					request.QueryGroupsByIds(url, ref obj3, out num, out num2, out obj);
				}
				break;
			default:
				throw new ArgumentException();
			}
			this.m_arrGroupsData = (object[,])obj;
			this.m_dwCount = num2;
			this.m_bGroupsDataInitialized = true;
		}

		// Token: 0x0600D6B2 RID: 54962 RVA: 0x0054D803 File Offset: 0x0054BA03
		internal override void ClearAllVars()
		{
			base.ClearAllVars();
			this.m_dwCount = 0U;
			this.m_arrGroupsData = null;
			this.m_bGroupsDataInitialized = false;
		}

		// Token: 0x0600D6B3 RID: 54963 RVA: 0x0054D820 File Offset: 0x0054BA20
		private bool FindGroupNoThrow(SPGroupCollection.GroupFields field, string strSearchText, out uint pos)
		{
			for (pos = 0U; pos < this.m_dwCount; pos += 1U)
			{
				CultureInfo cultureInfo = ((this.m_web != null) ? this.m_web.Locale : CultureInfo.InvariantCulture);
				if (string.Compare((string)this.m_arrGroupsData[(int)((UIntPtr)field), (int)((UIntPtr)pos)], strSearchText, true, cultureInfo) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600D6B4 RID: 54964 RVA: 0x0054D880 File Offset: 0x0054BA80
		private uint FindGroup(SPGroupCollection.GroupFields field, string strSearchText)
		{
			uint num;
			if (this.FindGroupNoThrow(field, strSearchText, out num))
			{
				return num;
			}
			SPException ex = new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
			ULS.SendTraceTag(947284325U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following error was thrown while looking up the group, {0}: {1}", new object[]
			{
				strSearchText,
				ex.ToString()
			});
			throw ex;
		}

		// Token: 0x0600D6B5 RID: 54965 RVA: 0x0054D8E0 File Offset: 0x0054BAE0
		private bool FindGroupNoThrow(SPGroupCollection.GroupFields field, int iSearchValue, out uint pos)
		{
			pos = this.m_dwCount;
			for (uint num = 0U; num < this.m_dwCount; num += 1U)
			{
				if ((int)this.m_arrGroupsData[(int)((UIntPtr)field), (int)((UIntPtr)num)] == iSearchValue)
				{
					pos = num;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600D6B6 RID: 54966 RVA: 0x0054D924 File Offset: 0x0054BB24
		private uint FindGroup(SPGroupCollection.GroupFields field, int iSearchValue)
		{
			uint num;
			if (!this.FindGroupNoThrow(field, iSearchValue, out num))
			{
				SPException ex = new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
				ULS.SendTraceTag(947284326U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following error was thrown while looking up the group at index, {0}: {1}", new object[]
				{
					iSearchValue.ToString(NumberFormatInfo.InvariantInfo),
					ex.ToString()
				});
				throw ex;
			}
			return num;
		}

		// Token: 0x0600D6B7 RID: 54967 RVA: 0x0054D98C File Offset: 0x0054BB8C
		private uint FindGroup(SPGroupCollection.GroupFields field, byte iSearchValue)
		{
			for (uint num = 0U; num < this.m_dwCount; num += 1U)
			{
				if ((byte)this.m_arrGroupsData[(int)((UIntPtr)field), (int)((UIntPtr)num)] == iSearchValue)
				{
					return num;
				}
			}
			SPException ex = new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
			ULS.SendTraceTag(947284327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following error was thrown while looking up a group: {0}", new object[] { ex.ToString() });
			throw ex;
		}

		// Token: 0x0400876D RID: 34669
		private SPUser m_user;

		// Token: 0x0400876E RID: 34670
		private bool m_OwnedGroups;

		// Token: 0x0400876F RID: 34671
		private uint m_dwCount;

		// Token: 0x04008770 RID: 34672
		private object[,] m_arrGroupsData;

		// Token: 0x04008771 RID: 34673
		private bool m_bGroupsDataInitialized;

		// Token: 0x04008772 RID: 34674
		private bool m_readonly;

		// Token: 0x04008773 RID: 34675
		private SPGroupCollectionType m_groupCollectionType;

		// Token: 0x04008774 RID: 34676
		private static readonly Guid AuditAddingWebTemplateIdKillSwitch = new Guid("047DCF5B-2160-4994-ACD8-E216A7EB2304");

		// Token: 0x020014AE RID: 5294
		internal enum GroupFields
		{
			// Token: 0x04008776 RID: 34678
			ID,
			// Token: 0x04008777 RID: 34679
			Name,
			// Token: 0x04008778 RID: 34680
			Description,
			// Token: 0x04008779 RID: 34681
			SiteWebID,
			// Token: 0x0400877A RID: 34682
			OwnerID,
			// Token: 0x0400877B RID: 34683
			OwnerIsUser,
			// Token: 0x0400877C RID: 34684
			OwnerGlobal,
			// Token: 0x0400877D RID: 34685
			Type,
			// Token: 0x0400877E RID: 34686
			Global,
			// Token: 0x0400877F RID: 34687
			SiteID,
			// Token: 0x04008780 RID: 34688
			MaxGroupDescription,
			// Token: 0x04008781 RID: 34689
			UserID = 10,
			// Token: 0x04008782 RID: 34690
			UserSID,
			// Token: 0x04008783 RID: 34691
			UserName,
			// Token: 0x04008784 RID: 34692
			UserLogin,
			// Token: 0x04008785 RID: 34693
			UserEmail,
			// Token: 0x04008786 RID: 34694
			UserNotes,
			// Token: 0x04008787 RID: 34695
			UserSiteAdmin,
			// Token: 0x04008788 RID: 34696
			UserDomainGroup,
			// Token: 0x04008789 RID: 34697
			UserFlags,
			// Token: 0x0400878A RID: 34698
			GroupID,
			// Token: 0x0400878B RID: 34699
			GroupName,
			// Token: 0x0400878C RID: 34700
			GroupDescription,
			// Token: 0x0400878D RID: 34701
			GroupSiteID,
			// Token: 0x0400878E RID: 34702
			GroupOwner,
			// Token: 0x0400878F RID: 34703
			GroupOwnerIsUser,
			// Token: 0x04008790 RID: 34704
			DistributionGroupAlias,
			// Token: 0x04008791 RID: 34705
			DistributionGroupErrorMessage,
			// Token: 0x04008792 RID: 34706
			DistributionGroupStatus,
			// Token: 0x04008793 RID: 34707
			DistributionGroupJobId,
			// Token: 0x04008794 RID: 34708
			DistributionGroupArchives,
			// Token: 0x04008795 RID: 34709
			RequestEmail,
			// Token: 0x04008796 RID: 34710
			Flags,
			// Token: 0x04008797 RID: 34711
			Max
		}
	}
}
