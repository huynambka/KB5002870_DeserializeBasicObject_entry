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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCustomActionCollection", CollectionChildItemType = typeof(SPUserCustomAction), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{70D1CB2D-D304-4d96-9B54-74B3F400FA28}", SampleUrl = "{apiroot}/web/UserCustomActions")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ICollection))]
[SubsetCallableType]
public sealed class SPUserCustomActionCollection : IEnumerable<SPUserCustomAction>, ICollection, IEnumerable
{
	private class SPUserCustomActionEnumerator : IEnumerator<SPUserCustomAction>, IDisposable, IEnumerator
	{
		private SPUserCustomActionCollection actions;

		private int index = -1;

		object IEnumerator.Current
		{
			get
			{
				if (index >= 0 && index < actions.Count)
				{
					return actions.ItemAtIndex(index);
				}
				return null;
			}
		}

		SPUserCustomAction IEnumerator<SPUserCustomAction>.Current
		{
			get
			{
				SPUserCustomAction sPUserCustomAction = ((IEnumerator)this).Current as SPUserCustomAction;
				if (sPUserCustomAction == null && ((IEnumerator)this).MoveNext())
				{
					sPUserCustomAction = ((IEnumerator)this).Current as SPUserCustomAction;
				}
				return sPUserCustomAction;
			}
		}

		internal SPUserCustomActionEnumerator(SPUserCustomActionCollection actions)
		{
			if (actions == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892613236u, ULSCat.msoulscat_WSS_General, "actions", typeof(ArgumentNullException));
			}
			this.actions = actions;
			((IEnumerator)this).Reset();
		}

		bool IEnumerator.MoveNext()
		{
			index++;
			if (actions.Dirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(892613237u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
			}
			return index < actions.Count;
		}

		void IEnumerator.Reset()
		{
			index = -1;
		}

		void IDisposable.Dispose()
		{
		}
	}

	private static Guid LogCustomActionCreation = new Guid("{8ABEC64C-8FB2-41CB-AF18-CBEDD81F6F19}");

	private SPUserCustomActionScope scope;

	private SPSite site;

	private SPWeb web;

	private SPList list;

	private Guid scopeId = Guid.Empty;

	private bool isDirty;

	private List<SPUserCustomAction> userCustomActions;

	internal List<SPUserCustomAction> PeekAtUserCustomActions => userCustomActions;

	private Guid WebId
	{
		get
		{
			if (web == null)
			{
				return Guid.Empty;
			}
			return web.ID;
		}
	}

	private Guid SiteId
	{
		get
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612983u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			return site.ID;
		}
	}

	private bool HasUserCustomActions
	{
		get
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612984u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			if (SPUserCustomActionScope.Site == scope)
			{
				return site.HasSiteScopedUserCustomActions;
			}
			if (SPUserCustomActionScope.Web == scope)
			{
				if (web == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892612985u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
				}
				return web.HasWebScopedUserCustomActions;
			}
			if (SPUserCustomActionScope.List == scope)
			{
				if (list == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892612986u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
				}
				return list.HasListScopedUserCustomActions;
			}
			SPUtility.ThrowArgumentExceptionWithTraceTag(892613217u, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
			return false;
		}
	}

	bool ICollection.IsSynchronized
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			return false;
		}
	}

	object ICollection.SyncRoot
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			Ensure();
			return this;
		}
	}

	public int Count
	{
		get
		{
			Ensure();
			return userCustomActions.Count;
		}
	}

	public SPUserCustomAction this[[ClientCallableParameter(Name = "id")] Guid userCustomActionId]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			SPUserCustomAction result = null;
			Ensure();
			int count = Count;
			for (int i = 0; i < count; i++)
			{
				if (userCustomActions[i].Id == userCustomActionId)
				{
					result = userCustomActions[i];
					break;
				}
			}
			return result;
		}
	}

	public SPUserCustomActionScope Scope => scope;

	internal bool Dirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			isDirty = value;
		}
	}

	internal SPUserCustomActionCollection(SPList list)
	{
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612977u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
		}
		scope = SPUserCustomActionScope.List;
		site = list.ParentWeb.Site;
		web = list.ParentWeb;
		this.list = list;
		scopeId = list.ID;
		Ensure();
	}

	internal SPUserCustomActionCollection(SPSite site)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612978u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		scope = SPUserCustomActionScope.Site;
		this.site = site;
		scopeId = site.ID;
		Ensure();
	}

	internal SPUserCustomActionCollection(SPWeb web)
	{
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612982u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
		}
		scope = SPUserCustomActionScope.Web;
		site = web.Site;
		this.web = web;
		scopeId = web.ID;
		Ensure();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
	void ICollection.CopyTo(Array array, int index)
	{
		if (array == null || array.Rank != 1)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892613220u, ULSCat.msoulscat_WSS_General, "array", typeof(ArgumentException));
		}
		Ensure();
		if (0 > index || Count + index > array.Length)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892613221u, ULSCat.msoulscat_WSS_General, "index", typeof(ArgumentOutOfRangeException));
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(ItemAtIndex(i), index + i);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPUserCustomAction[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPUserCustomAction> IEnumerable<SPUserCustomAction>.GetEnumerator()
	{
		UnDirty(rebuildCollection: true);
		return new SPUserCustomActionEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<SPUserCustomAction>)this).GetEnumerator();
	}

	[ClientCallableExceptionConstraint(Condition = "The changes conflict with those made concurrently by another user.", ErrorType = typeof(SPException), FixedId = "saveconflict", ErrorCode = -2130575305)]
	[ClientCallableMethod]
	public void Clear()
	{
		int num = 0;
		Ensure();
		num = Count;
		for (int i = 0; i < num; i++)
		{
			SPUserCustomAction sPUserCustomAction = (SPUserCustomAction)ItemAtIndex(i);
			sPUserCustomAction.Delete();
		}
		Dirty = true;
	}

	private void LogAddingInformation(SPUserCustomAction action)
	{
		if (!SPKillSwitch.IsActivated(LogCustomActionCreation, "1/30/2018", "Always log when a custom action is created"))
		{
			ULS.SendTraceTag(34869252u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding new site custom action with ID {0}.", action.actionId);
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
	public SPUserCustomAction Add()
	{
		CheckACPPermissionsForCurrentUser();
		SPUserCustomAction sPUserCustomAction = null;
		sPUserCustomAction = CreateUserCustomActionFromNew();
		Dirty = true;
		LogAddingInformation(sPUserCustomAction);
		return sPUserCustomAction;
	}

	internal SPUserCustomAction Add(Guid newCustomActionId, string xmlProperties, string version, bool performFixUp)
	{
		CheckACPPermissionsForCurrentUser();
		SPUserCustomAction sPUserCustomAction = null;
		sPUserCustomAction = CreateUserCustomActionFromMarkup(newCustomActionId, xmlProperties, markupIsFromDataBase: false, version, performFixUp, Guid.Empty);
		Dirty = true;
		LogAddingInformation(sPUserCustomAction);
		return sPUserCustomAction;
	}

	private void CheckACPPermissionsForCurrentUser()
	{
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPUserCustomAction Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPUserCustomActionEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPUserCustomAction sPUserCustomAction = Add();
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(sPUserCustomAction);
			sPUserCustomAction.Update();
		}
		return sPUserCustomAction;
	}

	internal object ItemAtIndex(int index)
	{
		if (userCustomActions == null)
		{
			string text = SPResource.GetString("UnableToEnumTheCollection");
			ULS.SendTraceTag(892613227u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}
		if (0 > index || index >= userCustomActions.Count)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892613228u, ULSCat.msoulscat_WSS_General, "index", typeof(ArgumentOutOfRangeException), "SPUserCustomActionMatchingIndexNotFound", index);
		}
		return userCustomActions[index];
	}

	internal string SerializeActionsToXml(CultureInfo culture, bool isRootWebOnly)
	{
		int num = 0;
		Ensure();
		num = Count;
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(XmlWriter.Create(stringBuilder, xmlWriterSettings), null))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "CustomActions", string.Empty))
			{
				for (int i = 0; i < num; i++)
				{
					userCustomActions[i].WritePropertiesToXml(scopedXmlWriter.Value, culture, isRootWebOnly);
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal void UnDirty(bool rebuildCollection)
	{
		if (Dirty)
		{
			if (userCustomActions != null)
			{
				userCustomActions.Clear();
				userCustomActions = null;
			}
			Dirty = false;
			if (rebuildCollection)
			{
				Ensure();
			}
		}
	}

	internal void Ensure()
	{
		if (Dirty && userCustomActions == null)
		{
			UnDirty(rebuildCollection: false);
		}
		else if (Dirty)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(892613229u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
		}
		if (HasUserCustomActions)
		{
			if (userCustomActions == null || (userCustomActions != null && userCustomActions.Count == 0))
			{
				userCustomActions = LoadUserCustomActionsFromContext();
			}
			if (userCustomActions == null || (userCustomActions != null && userCustomActions.Count == 0))
			{
				userCustomActions = LoadUserCustomActionsFromDataSource();
			}
			if (userCustomActions == null || userCustomActions.Count == 0)
			{
				UpdateUserCustomActionFlags();
			}
		}
		else if (userCustomActions == null)
		{
			userCustomActions = new List<SPUserCustomAction>();
		}
		if (userCustomActions == null)
		{
			ULS.SendTraceTag(892613230u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A null SPUserCustomActionCollection was generated.  The underlying collection should be zero length");
			throw new InvalidOperationException();
		}
	}

	internal List<SPUserCustomAction> LoadUserCustomActionsFromDataSource()
	{
		SqlSession sqlSession = null;
		List<SPUserCustomAction> list = null;
		if (site == null || Guid.Empty == scopeId)
		{
			ULS.SendTraceTag(892613231u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The site and or scopeId are invalid.");
			throw new InvalidOperationException();
		}
		list = new List<SPUserCustomAction>();
		if (!HasUserCustomActions)
		{
			return null;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
		{
			sqlSession = site.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetCustomActionsFromScope(scopeId, SiteId, WebId, 1);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				SPUserCustomAction sPUserCustomAction = null;
				string text = null;
				string text2 = null;
				Guid userCustomActionId = new Guid(sqlDataReader[2].ToString());
				text = sqlDataReader[3].ToString();
				text2 = sqlDataReader[4].ToString();
				object obj = sqlDataReader[5];
				Guid solutionWebId = ((obj is DBNull) ? Guid.Empty : ((Guid)obj));
				sPUserCustomAction = CreateUserCustomActionFromMarkup(userCustomActionId, text, markupIsFromDataBase: true, text2, performFixUp: false, solutionWebId);
				list.Add(sPUserCustomAction);
			}
			return list;
		}
	}

	internal List<SPUserCustomAction> LoadUserCustomActionsFromContext()
	{
		SPWeb sPWeb = null;
		List<SPUserCustomAction> list = null;
		list = new List<SPUserCustomAction>();
		if (!HasUserCustomActions)
		{
			return null;
		}
		if (SPUserCustomActionScope.Site == scope)
		{
			sPWeb = site.FindWebInOpenedWebs(Guid.Empty);
		}
		else
		{
			if (SPUserCustomActionScope.Web != scope && SPUserCustomActionScope.List != scope)
			{
				ULS.SendTraceTag(892613232u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} is invalid.", scope.ToString());
				throw new InvalidOperationException();
			}
			sPWeb = web;
		}
		if (sPWeb != null)
		{
			object[,] array = null;
			uint num = 0u;
			uint num2 = 0u;
			SP2DSafeArrayWriter sP2DSafeArrayWriter = null;
			sP2DSafeArrayWriter = sPWeb.GetUserCustomActionsFromSessionCache(scopeId, scope);
			array = sP2DSafeArrayWriter.DataArray;
			num = (uint)sP2DSafeArrayWriter.ColumnCount;
			num2 = (uint)sP2DSafeArrayWriter.RowCount;
			if (array != null && num != 0 && num2 != 0)
			{
				if (4 != num)
				{
					ULS.SendTraceTag(892613233u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The count of columns returned from loading the custom actions from the session cache was {0}.  This should be 4.", num.ToString(CultureInfo.InvariantCulture));
					throw new InvalidOperationException();
				}
				for (int i = 0; i < num2; i++)
				{
					SPUserCustomAction sPUserCustomAction = null;
					string text = null;
					string text2 = null;
					Guid userCustomActionId = (Guid)array[0, i];
					text = (string)array[1, i];
					text2 = (string)array[2, i];
					Guid solutionWebId = (Guid)array[3, i];
					sPUserCustomAction = CreateUserCustomActionFromMarkup(userCustomActionId, text, markupIsFromDataBase: true, text2, performFixUp: false, solutionWebId);
					list.Add(sPUserCustomAction);
				}
			}
		}
		return list;
	}

	internal SPUserCustomAction CreateUserCustomActionFromMarkup(Guid userCustomActionId, string xmlProperties, bool markupIsFromDataBase, string version, bool performFixUp, Guid solutionWebId)
	{
		SPUserCustomAction sPUserCustomAction = null;
		if (SPUserCustomActionScope.Site == scope)
		{
			return new SPSiteUserCustomAction(userCustomActionId, site, xmlProperties, markupIsFromDataBase, version, this, solutionWebId);
		}
		if (SPUserCustomActionScope.Web == scope)
		{
			return new SPWebUserCustomAction(userCustomActionId, web, xmlProperties, markupIsFromDataBase, version, this, solutionWebId);
		}
		if (SPUserCustomActionScope.List == scope)
		{
			return new SPListUserCustomAction(userCustomActionId, list, xmlProperties, markupIsFromDataBase, version, performFixUp, this, solutionWebId);
		}
		ULS.SendTraceTag(892613234u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} is invalid.", scope.ToString());
		throw new InvalidOperationException();
	}

	private SPUserCustomAction CreateUserCustomActionFromNew()
	{
		SPUserCustomAction sPUserCustomAction = null;
		if (SPUserCustomActionScope.Site == scope)
		{
			return new SPSiteUserCustomAction(site, this);
		}
		if (SPUserCustomActionScope.Web == scope)
		{
			return new SPWebUserCustomAction(web, this);
		}
		if (SPUserCustomActionScope.List == scope)
		{
			return new SPListUserCustomAction(list, this);
		}
		ULS.SendTraceTag(892613235u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The scope {0} is invalid.", scope.ToString());
		throw new InvalidOperationException();
	}

	private void UpdateUserCustomActionFlags()
	{
		try
		{
			if (site.ReadLocked || site.WriteLocked || site.ReadOnly || site.ReadOnlyMode || site.DatabaseReadOnly || site.MaintenanceMode || site.Upgrading)
			{
				ULS.SendTraceTag(2410519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not attempting to update the user custom action flags for scope {0}. The site collection or content database is not writeable.", scope);
			}
			else if (SPUserCustomActionScope.Site == scope)
			{
				SPSiteUserCustomAction.UpdateSiteUserCustomActionFlag(site);
			}
			else if (SPUserCustomActionScope.Web == scope)
			{
				SPWebUserCustomAction.UpdateWebUserCustomActionFlag(site, web);
			}
			else if (SPUserCustomActionScope.List == scope)
			{
				SPListUserCustomAction.UpdateListUserCustomActionFlag(site, web, list);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2410520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to update the user custom action flags for scope {0}. Operation will continue. The following exception was encountered: {1}", scope, ex.ToString());
		}
	}
}
