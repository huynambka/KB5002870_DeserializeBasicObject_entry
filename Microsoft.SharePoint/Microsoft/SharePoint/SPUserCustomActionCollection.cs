using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E6 RID: 5862
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ICollection))]
	[SubsetCallableType]
	[ClientCallableType(Name = "UserCustomActionCollection", CollectionChildItemType = typeof(SPUserCustomAction), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{70D1CB2D-D304-4d96-9B54-74B3F400FA28}", SampleUrl = "{apiroot}/web/UserCustomActions")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCustomActionCollection : IEnumerable<SPUserCustomAction>, ICollection, IEnumerable
	{
		// Token: 0x0600EEAD RID: 61101 RVA: 0x005D8900 File Offset: 0x005D6B00
		internal SPUserCustomActionCollection(SPList list)
		{
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612977U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
			}
			this.scope = SPUserCustomActionScope.List;
			this.site = list.ParentWeb.Site;
			this.web = list.ParentWeb;
			this.list = list;
			this.scopeId = list.ID;
			this.Ensure();
		}

		// Token: 0x0600EEAE RID: 61102 RVA: 0x005D897C File Offset: 0x005D6B7C
		internal SPUserCustomActionCollection(SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612978U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			this.scope = SPUserCustomActionScope.Site;
			this.site = site;
			this.scopeId = site.ID;
			this.Ensure();
		}

		// Token: 0x0600EEAF RID: 61103 RVA: 0x005D89DC File Offset: 0x005D6BDC
		internal SPUserCustomActionCollection(SPWeb web)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612982U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
			}
			this.scope = SPUserCustomActionScope.Web;
			this.site = web.Site;
			this.web = web;
			this.scopeId = web.ID;
			this.Ensure();
		}

		// Token: 0x17004908 RID: 18696
		// (get) Token: 0x0600EEB0 RID: 61104 RVA: 0x005D8A47 File Offset: 0x005D6C47
		internal List<SPUserCustomAction> PeekAtUserCustomActions
		{
			get
			{
				return this.userCustomActions;
			}
		}

		// Token: 0x17004909 RID: 18697
		// (get) Token: 0x0600EEB1 RID: 61105 RVA: 0x005D8A4F File Offset: 0x005D6C4F
		private Guid WebId
		{
			get
			{
				if (this.web == null)
				{
					return Guid.Empty;
				}
				return this.web.ID;
			}
		}

		// Token: 0x1700490A RID: 18698
		// (get) Token: 0x0600EEB2 RID: 61106 RVA: 0x005D8A6A File Offset: 0x005D6C6A
		private Guid SiteId
		{
			get
			{
				if (this.site == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892612983U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
				}
				return this.site.ID;
			}
		}

		// Token: 0x1700490B RID: 18699
		// (get) Token: 0x0600EEB3 RID: 61107 RVA: 0x005D8AA0 File Offset: 0x005D6CA0
		private bool HasUserCustomActions
		{
			get
			{
				if (this.site == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892612984U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
				}
				if (SPUserCustomActionScope.Site == this.scope)
				{
					return this.site.HasSiteScopedUserCustomActions;
				}
				if (SPUserCustomActionScope.Web == this.scope)
				{
					if (this.web == null)
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(892612985U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
					}
					return this.web.HasWebScopedUserCustomActions;
				}
				if (SPUserCustomActionScope.List == this.scope)
				{
					if (this.list == null)
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(892612986U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
					}
					return this.list.HasListScopedUserCustomActions;
				}
				SPUtility.ThrowArgumentExceptionWithTraceTag(892613217U, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
				return false;
			}
		}

		// Token: 0x1700490C RID: 18700
		// (get) Token: 0x0600EEB4 RID: 61108 RVA: 0x005D8B7D File Offset: 0x005D6D7D
		bool ICollection.IsSynchronized
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x1700490D RID: 18701
		// (get) Token: 0x0600EEB5 RID: 61109 RVA: 0x005D8B80 File Offset: 0x005D6D80
		object ICollection.SyncRoot
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.Ensure();
				return this;
			}
		}

		// Token: 0x0600EEB6 RID: 61110 RVA: 0x005D8B8C File Offset: 0x005D6D8C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null || array.Rank != 1)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892613220U, ULSCat.msoulscat_WSS_General, "array", typeof(ArgumentException));
			}
			this.Ensure();
			if (0 > index || this.Count + index > array.Length)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892613221U, ULSCat.msoulscat_WSS_General, "index", typeof(ArgumentOutOfRangeException));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this.ItemAtIndex(i), index + i);
			}
		}

		// Token: 0x0600EEB7 RID: 61111 RVA: 0x005D8C1C File Offset: 0x005D6E1C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(SPUserCustomAction[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x1700490E RID: 18702
		// (get) Token: 0x0600EEB8 RID: 61112 RVA: 0x005D8C26 File Offset: 0x005D6E26
		public int Count
		{
			get
			{
				this.Ensure();
				return this.userCustomActions.Count;
			}
		}

		// Token: 0x0600EEB9 RID: 61113 RVA: 0x005D8C3C File Offset: 0x005D6E3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPUserCustomAction> IEnumerable<SPUserCustomAction>.GetEnumerator()
		{
			this.UnDirty(true);
			return new SPUserCustomActionCollection.SPUserCustomActionEnumerator(this);
		}

		// Token: 0x0600EEBA RID: 61114 RVA: 0x005D8C58 File Offset: 0x005D6E58
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<SPUserCustomAction>)this).GetEnumerator();
		}

		// Token: 0x0600EEBB RID: 61115 RVA: 0x005D8C60 File Offset: 0x005D6E60
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(Condition = "The changes conflict with those made concurrently by another user.", ErrorType = typeof(SPException), FixedId = "saveconflict", ErrorCode = -2130575305)]
		public void Clear()
		{
			this.Ensure();
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				SPUserCustomAction spuserCustomAction = (SPUserCustomAction)this.ItemAtIndex(i);
				spuserCustomAction.Delete();
			}
			this.Dirty = true;
		}

		// Token: 0x0600EEBC RID: 61116 RVA: 0x005D8CA4 File Offset: 0x005D6EA4
		private void LogAddingInformation(SPUserCustomAction action)
		{
			if (!SPKillSwitch.IsActivated(SPUserCustomActionCollection.LogCustomActionCreation, "1/30/2018", "Always log when a custom action is created"))
			{
				ULS.SendTraceTag(34869252U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding new site custom action with ID {0}.", new object[] { action.actionId });
			}
		}

		// Token: 0x0600EEBD RID: 61117 RVA: 0x005D8CF4 File Offset: 0x005D6EF4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
		public SPUserCustomAction Add()
		{
			this.CheckACPPermissionsForCurrentUser();
			SPUserCustomAction spuserCustomAction = this.CreateUserCustomActionFromNew();
			this.Dirty = true;
			this.LogAddingInformation(spuserCustomAction);
			return spuserCustomAction;
		}

		// Token: 0x1700490F RID: 18703
		public SPUserCustomAction this[[ClientCallableParameter(Name = "id")] Guid userCustomActionId]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				SPUserCustomAction spuserCustomAction = null;
				this.Ensure();
				int count = this.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.userCustomActions[i].Id == userCustomActionId)
					{
						spuserCustomAction = this.userCustomActions[i];
						break;
					}
				}
				return spuserCustomAction;
			}
		}

		// Token: 0x17004910 RID: 18704
		// (get) Token: 0x0600EEBF RID: 61119 RVA: 0x005D8D71 File Offset: 0x005D6F71
		public SPUserCustomActionScope Scope
		{
			get
			{
				return this.scope;
			}
		}

		// Token: 0x0600EEC0 RID: 61120 RVA: 0x005D8D7C File Offset: 0x005D6F7C
		internal SPUserCustomAction Add(Guid newCustomActionId, string xmlProperties, string version, bool performFixUp)
		{
			this.CheckACPPermissionsForCurrentUser();
			SPUserCustomAction spuserCustomAction = this.CreateUserCustomActionFromMarkup(newCustomActionId, xmlProperties, false, version, performFixUp, Guid.Empty);
			this.Dirty = true;
			this.LogAddingInformation(spuserCustomAction);
			return spuserCustomAction;
		}

		// Token: 0x0600EEC1 RID: 61121 RVA: 0x005D8DB2 File Offset: 0x005D6FB2
		private void CheckACPPermissionsForCurrentUser()
		{
		}

		// Token: 0x0600EEC2 RID: 61122 RVA: 0x005D8DB4 File Offset: 0x005D6FB4
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPUserCustomAction Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPUserCustomActionEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPUserCustomAction spuserCustomAction = this.Add();
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(spuserCustomAction);
				spuserCustomAction.Update();
			}
			return spuserCustomAction;
		}

		// Token: 0x0600EEC3 RID: 61123 RVA: 0x005D8DF0 File Offset: 0x005D6FF0
		internal object ItemAtIndex(int index)
		{
			if (this.userCustomActions == null)
			{
				string @string = SPResource.GetString("UnableToEnumTheCollection", new object[0]);
				ULS.SendTraceTag(892613227U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, @string);
				throw new InvalidOperationException(@string);
			}
			if (0 > index || index >= this.userCustomActions.Count)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892613228U, ULSCat.msoulscat_WSS_General, "index", typeof(ArgumentOutOfRangeException), "SPUserCustomActionMatchingIndexNotFound", new object[] { index });
			}
			return this.userCustomActions[index];
		}

		// Token: 0x17004911 RID: 18705
		// (get) Token: 0x0600EEC4 RID: 61124 RVA: 0x005D8E83 File Offset: 0x005D7083
		// (set) Token: 0x0600EEC5 RID: 61125 RVA: 0x005D8E8B File Offset: 0x005D708B
		internal bool Dirty
		{
			get
			{
				return this.isDirty;
			}
			set
			{
				this.isDirty = value;
			}
		}

		// Token: 0x0600EEC6 RID: 61126 RVA: 0x005D8E94 File Offset: 0x005D7094
		internal string SerializeActionsToXml(CultureInfo culture, bool isRootWebOnly)
		{
			this.Ensure();
			int count = this.Count;
			StringBuilder stringBuilder = new StringBuilder();
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			}), null))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "CustomActions", string.Empty))
				{
					for (int i = 0; i < count; i++)
					{
						this.userCustomActions[i].WritePropertiesToXml(scopedXmlWriter.Value, culture, new bool?(isRootWebOnly));
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600EEC7 RID: 61127 RVA: 0x005D8F58 File Offset: 0x005D7158
		internal void UnDirty(bool rebuildCollection)
		{
			if (this.Dirty)
			{
				if (this.userCustomActions != null)
				{
					this.userCustomActions.Clear();
					this.userCustomActions = null;
				}
				this.Dirty = false;
				if (rebuildCollection)
				{
					this.Ensure();
				}
			}
		}

		// Token: 0x0600EEC8 RID: 61128 RVA: 0x005D8F8C File Offset: 0x005D718C
		internal void Ensure()
		{
			if (this.Dirty && this.userCustomActions == null)
			{
				this.UnDirty(false);
			}
			else if (this.Dirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(892613229U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
			}
			if (this.HasUserCustomActions)
			{
				if (this.userCustomActions == null || (this.userCustomActions != null && this.userCustomActions.Count == 0))
				{
					this.userCustomActions = this.LoadUserCustomActionsFromContext();
				}
				if (this.userCustomActions == null || (this.userCustomActions != null && this.userCustomActions.Count == 0))
				{
					this.userCustomActions = this.LoadUserCustomActionsFromDataSource();
				}
				if (this.userCustomActions == null || this.userCustomActions.Count == 0)
				{
					this.UpdateUserCustomActionFlags();
				}
			}
			else if (this.userCustomActions == null)
			{
				this.userCustomActions = new List<SPUserCustomAction>();
			}
			if (this.userCustomActions == null)
			{
				ULS.SendTraceTag(892613230U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A null SPUserCustomActionCollection was generated.  The underlying collection should be zero length");
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600EEC9 RID: 61129 RVA: 0x005D9084 File Offset: 0x005D7284
		internal List<SPUserCustomAction> LoadUserCustomActionsFromDataSource()
		{
			List<SPUserCustomAction> list = null;
			if (this.site == null || Guid.Empty == this.scopeId)
			{
				ULS.SendTraceTag(892613231U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The site and or scopeId are invalid.");
				throw new InvalidOperationException();
			}
			list = new List<SPUserCustomAction>();
			if (!this.HasUserCustomActions)
			{
				return null;
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				SqlSession sqlSession = this.site.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetCustomActionsFromScope(new Guid?(this.scopeId), new Guid?(this.SiteId), new Guid?(this.WebId), new int?(1)))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = new Guid(sqlDataReader[2].ToString());
							string text = sqlDataReader[3].ToString();
							string text2 = sqlDataReader[4].ToString();
							object obj = sqlDataReader[5];
							Guid guid2 = ((obj is DBNull) ? Guid.Empty : ((Guid)obj));
							SPUserCustomAction spuserCustomAction = this.CreateUserCustomActionFromMarkup(guid, text, true, text2, false, guid2);
							list.Add(spuserCustomAction);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600EECA RID: 61130 RVA: 0x005D91FC File Offset: 0x005D73FC
		internal List<SPUserCustomAction> LoadUserCustomActionsFromContext()
		{
			List<SPUserCustomAction> list = new List<SPUserCustomAction>();
			if (!this.HasUserCustomActions)
			{
				return null;
			}
			SPWeb spweb;
			if (SPUserCustomActionScope.Site == this.scope)
			{
				spweb = this.site.FindWebInOpenedWebs(Guid.Empty);
			}
			else
			{
				if (SPUserCustomActionScope.Web != this.scope && SPUserCustomActionScope.List != this.scope)
				{
					ULS.SendTraceTag(892613232U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} is invalid.", new object[] { this.scope.ToString() });
					throw new InvalidOperationException();
				}
				spweb = this.web;
			}
			if (spweb != null)
			{
				SP2DSafeArrayWriter userCustomActionsFromSessionCache = spweb.GetUserCustomActionsFromSessionCache(this.scopeId, this.scope);
				object[,] dataArray = userCustomActionsFromSessionCache.DataArray;
				uint columnCount = (uint)userCustomActionsFromSessionCache.ColumnCount;
				uint rowCount = (uint)userCustomActionsFromSessionCache.RowCount;
				if (dataArray != null && columnCount != 0U && rowCount != 0U)
				{
					if (4U != columnCount)
					{
						ULS.SendTraceTag(892613233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The count of columns returned from loading the custom actions from the session cache was {0}.  This should be 4.", new object[] { columnCount.ToString(CultureInfo.InvariantCulture) });
						throw new InvalidOperationException();
					}
					int num = 0;
					while ((long)num < (long)((ulong)rowCount))
					{
						Guid guid = (Guid)dataArray[0, num];
						string text = (string)dataArray[1, num];
						string text2 = (string)dataArray[2, num];
						Guid guid2 = (Guid)dataArray[3, num];
						SPUserCustomAction spuserCustomAction = this.CreateUserCustomActionFromMarkup(guid, text, true, text2, false, guid2);
						list.Add(spuserCustomAction);
						num++;
					}
				}
			}
			return list;
		}

		// Token: 0x0600EECB RID: 61131 RVA: 0x005D9390 File Offset: 0x005D7590
		internal SPUserCustomAction CreateUserCustomActionFromMarkup(Guid userCustomActionId, string xmlProperties, bool markupIsFromDataBase, string version, bool performFixUp, Guid solutionWebId)
		{
			SPUserCustomAction spuserCustomAction;
			if (SPUserCustomActionScope.Site == this.scope)
			{
				spuserCustomAction = new SPSiteUserCustomAction(userCustomActionId, this.site, xmlProperties, markupIsFromDataBase, version, this, solutionWebId);
			}
			else if (SPUserCustomActionScope.Web == this.scope)
			{
				spuserCustomAction = new SPWebUserCustomAction(userCustomActionId, this.web, xmlProperties, markupIsFromDataBase, version, this, solutionWebId);
			}
			else
			{
				if (SPUserCustomActionScope.List != this.scope)
				{
					ULS.SendTraceTag(892613234U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} is invalid.", new object[] { this.scope.ToString() });
					throw new InvalidOperationException();
				}
				spuserCustomAction = new SPListUserCustomAction(userCustomActionId, this.list, xmlProperties, markupIsFromDataBase, version, performFixUp, this, solutionWebId);
			}
			return spuserCustomAction;
		}

		// Token: 0x0600EECC RID: 61132 RVA: 0x005D9438 File Offset: 0x005D7638
		private SPUserCustomAction CreateUserCustomActionFromNew()
		{
			SPUserCustomAction spuserCustomAction;
			if (SPUserCustomActionScope.Site == this.scope)
			{
				spuserCustomAction = new SPSiteUserCustomAction(this.site, this);
			}
			else if (SPUserCustomActionScope.Web == this.scope)
			{
				spuserCustomAction = new SPWebUserCustomAction(this.web, this);
			}
			else
			{
				if (SPUserCustomActionScope.List != this.scope)
				{
					ULS.SendTraceTag(892613235U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} is invalid.", new object[] { this.scope.ToString() });
					throw new InvalidOperationException();
				}
				spuserCustomAction = new SPListUserCustomAction(this.list, this);
			}
			return spuserCustomAction;
		}

		// Token: 0x0600EECD RID: 61133 RVA: 0x005D94C8 File Offset: 0x005D76C8
		private void UpdateUserCustomActionFlags()
		{
			try
			{
				if (this.site.ReadLocked || this.site.WriteLocked || this.site.ReadOnly || this.site.ReadOnlyMode || this.site.DatabaseReadOnly || this.site.MaintenanceMode || this.site.Upgrading)
				{
					ULS.SendTraceTag(2410519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not attempting to update the user custom action flags for scope {0}. The site collection or content database is not writeable.", new object[] { this.scope });
				}
				else if (SPUserCustomActionScope.Site == this.scope)
				{
					SPSiteUserCustomAction.UpdateSiteUserCustomActionFlag(this.site);
				}
				else if (SPUserCustomActionScope.Web == this.scope)
				{
					SPWebUserCustomAction.UpdateWebUserCustomActionFlag(this.site, this.web);
				}
				else if (SPUserCustomActionScope.List == this.scope)
				{
					SPListUserCustomAction.UpdateListUserCustomActionFlag(this.site, this.web, this.list);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2410520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to update the user custom action flags for scope {0}. Operation will continue. The following exception was encountered: {1}", new object[]
				{
					this.scope,
					ex.ToString()
				});
			}
		}

		// Token: 0x0400959F RID: 38303
		private static Guid LogCustomActionCreation = new Guid("{8ABEC64C-8FB2-41CB-AF18-CBEDD81F6F19}");

		// Token: 0x040095A0 RID: 38304
		private SPUserCustomActionScope scope;

		// Token: 0x040095A1 RID: 38305
		private SPSite site;

		// Token: 0x040095A2 RID: 38306
		private SPWeb web;

		// Token: 0x040095A3 RID: 38307
		private SPList list;

		// Token: 0x040095A4 RID: 38308
		private Guid scopeId = Guid.Empty;

		// Token: 0x040095A5 RID: 38309
		private bool isDirty;

		// Token: 0x040095A6 RID: 38310
		private List<SPUserCustomAction> userCustomActions;

		// Token: 0x020016E7 RID: 5863
		private class SPUserCustomActionEnumerator : IEnumerator<SPUserCustomAction>, IDisposable, IEnumerator
		{
			// Token: 0x0600EECF RID: 61135 RVA: 0x005D9611 File Offset: 0x005D7811
			internal SPUserCustomActionEnumerator(SPUserCustomActionCollection actions)
			{
				if (actions == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892613236U, ULSCat.msoulscat_WSS_General, "actions", typeof(ArgumentNullException));
				}
				this.actions = actions;
				((IEnumerator)this).Reset();
			}

			// Token: 0x17004912 RID: 18706
			// (get) Token: 0x0600EED0 RID: 61136 RVA: 0x005D964E File Offset: 0x005D784E
			object IEnumerator.Current
			{
				get
				{
					if (this.index >= 0 && this.index < this.actions.Count)
					{
						return this.actions.ItemAtIndex(this.index);
					}
					return null;
				}
			}

			// Token: 0x0600EED1 RID: 61137 RVA: 0x005D9680 File Offset: 0x005D7880
			bool IEnumerator.MoveNext()
			{
				this.index++;
				if (this.actions.Dirty)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(892613237U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
				}
				return this.index < this.actions.Count;
			}

			// Token: 0x0600EED2 RID: 61138 RVA: 0x005D96D5 File Offset: 0x005D78D5
			void IEnumerator.Reset()
			{
				this.index = -1;
			}

			// Token: 0x17004913 RID: 18707
			// (get) Token: 0x0600EED3 RID: 61139 RVA: 0x005D96E0 File Offset: 0x005D78E0
			SPUserCustomAction IEnumerator<SPUserCustomAction>.Current
			{
				get
				{
					SPUserCustomAction spuserCustomAction = ((IEnumerator)this).Current as SPUserCustomAction;
					if (spuserCustomAction == null && ((IEnumerator)this).MoveNext())
					{
						spuserCustomAction = ((IEnumerator)this).Current as SPUserCustomAction;
					}
					return spuserCustomAction;
				}
			}

			// Token: 0x0600EED4 RID: 61140 RVA: 0x005D9711 File Offset: 0x005D7911
			void IDisposable.Dispose()
			{
			}

			// Token: 0x040095A7 RID: 38311
			private SPUserCustomActionCollection actions;

			// Token: 0x040095A8 RID: 38312
			private int index = -1;
		}
	}
}
