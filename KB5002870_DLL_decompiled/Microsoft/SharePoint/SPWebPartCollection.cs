using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[Obsolete("Use SPLimitedWebPartManager instead.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebPartCollection : CollectionBase, IList, ICollection, IEnumerable
{
	private SPWeb m_web;

	private string m_serverRelativeUrl;

	private PageView m_pageView;

	private bool m_initialized;

	private bool m_hiddenInitialized;

	private ArrayList m_hiddenWebParts;

	private bool m_includeHidden;

	private int m_personalizationCount;

	private SPWebPartManager m_webPartManager;

	private bool m_forRender;

	internal ArrayList NotIncludedWebParts
	{
		get
		{
			if (m_hiddenWebParts == null)
			{
				LoadWebParts(m_includeHidden, initializeHidden: true);
				if (m_hiddenWebParts == null)
				{
					m_hiddenWebParts = new ArrayList();
				}
			}
			return m_hiddenWebParts;
		}
	}

	internal ArrayList AsArrayList => base.InnerList;

	public SPWeb Web => m_web;

	public string ServerRelativeUrl => m_serverRelativeUrl;

	public Storage Storage
	{
		get
		{
			if (m_pageView != PageView.Shared)
			{
				return Storage.Personal;
			}
			return Storage.Shared;
		}
	}

	public Microsoft.SharePoint.WebPartPages.WebPart this[int index]
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return (Microsoft.SharePoint.WebPartPages.WebPart)base.List[index];
		}
	}

	public Microsoft.SharePoint.WebPartPages.WebPart this[Guid storageKey]
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			foreach (Microsoft.SharePoint.WebPartPages.WebPart item in base.List)
			{
				if (WSSProps.GetStorageKey(item, WebPartManager.AttachedProperties).Equals(storageKey))
				{
					return item;
				}
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public object SyncRoot
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return this;
		}
	}

	public bool IsSynchronized
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	internal bool IsPersonalized => m_personalizationCount > 0;

	internal int PersonalizationCount
	{
		get
		{
			return m_personalizationCount;
		}
		set
		{
			m_personalizationCount = value;
		}
	}

	internal SPUserStorageCollection LengthByUser => WebPartManager.LengthByUser;

	internal SPWebPartManager WebPartManager
	{
		get
		{
			if (m_webPartManager == null)
			{
				throw new InvalidOperationException();
			}
			m_webPartManager.ThrowIfManagerIsInvalid();
			return m_webPartManager;
		}
		set
		{
			if (m_webPartManager == null)
			{
				m_webPartManager = value;
				if (m_webPartManager != null)
				{
					m_webPartManager.ThrowIfManagerIsInvalid();
				}
			}
		}
	}

	internal SPWebPartCollection(SPWebPartCollectionInitialState initialState)
	{
		m_web = initialState.Web;
		m_serverRelativeUrl = initialState.ServerRelativeUrl;
		m_pageView = initialState.PageView;
		m_initialized = false;
		m_hiddenInitialized = false;
		m_hiddenWebParts = null;
		m_includeHidden = initialState.IncludeHidden;
		m_forRender = initialState.ForRender;
		m_personalizationCount = 0;
		m_webPartManager = initialState.WebPartManager;
		if (m_webPartManager != null)
		{
			m_webPartManager.ThrowIfManagerIsInvalid();
		}
		LoadWebParts(initialState.IncludeHidden, initialState.IncludeHidden);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(Microsoft.SharePoint.WebPartPages.WebPart[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < base.Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public Guid Add(Microsoft.SharePoint.WebPartPages.WebPart webPart)
	{
		SPSupersetWebPart superset = new SPSupersetWebPart(webPart);
		return WebPartManager.AddWebPartInternal(superset);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public Guid Add(System.Web.UI.WebControls.WebParts.WebPart webPart, bool throwIfLocked)
	{
		SPSupersetWebPart superset = new SPSupersetWebPart(webPart);
		return WebPartManager.AddWebPartInternal(superset, throwIfLocked);
	}

	internal void OnWebPartAdding(WebPartEventArgs eventArgs)
	{
		if (eventArgs.WebPart is Microsoft.SharePoint.WebPartPages.WebPart webPart && (webPart.Web == null || webPart.Web != m_web))
		{
			webPart.Web = m_web;
		}
	}

	internal void OnWebPartAdded(WebPartEventArgs eventArgs)
	{
		if (eventArgs.WebPart is Microsoft.SharePoint.WebPartPages.WebPart webPart)
		{
			if (!webPart.IsClosed || m_includeHidden)
			{
				base.InnerList.Add(webPart);
			}
			else if (m_hiddenWebParts != null)
			{
				m_hiddenWebParts.Add(webPart);
			}
			if (Storage.Personal == Storage)
			{
				m_personalizationCount++;
			}
			webPart.ParentCollection = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public Guid Add(string dwp)
	{
		if (dwp == null)
		{
			throw new ArgumentNullException();
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart;
		using (StringReader input = new StringReader(dwp))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			webPart = WebPartManager.ImportWebPart(xmlTextReader, out var errorMessage);
			if (webPart == null)
			{
				throw new WebPartPageUserException(errorMessage);
			}
		}
		SPSupersetWebPart superset = ((WebPartManager.ImportedZoneId != null) ? new SPSupersetWebPart(webPart, WebPartManager.ImportedZoneId, 0) : new SPSupersetWebPart(webPart));
		return WebPartManager.AddWebPartInternal(superset);
	}

	internal void AddStatic(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part == null)
		{
			throw new ArgumentNullException();
		}
		if (part.Zone != null)
		{
			throw new InvalidOperationException();
		}
		base.InnerList.Add(part);
	}

	public void Delete(Guid storageKey)
	{
		Microsoft.SharePoint.WebPartPages.WebPart webPart = (Microsoft.SharePoint.WebPartPages.WebPart)WebPartManager.ThrowIfInvalidStorageKey(storageKey, SPBehaviorInternal.Version2);
		WebPartManager.DeleteWebPartInternal(webPart);
	}

	internal void OnWebPartDeleting(WebPartCancelEventArgs cancelEventArgs)
	{
	}

	internal void OnWebPartDeleted(WebPartEventArgs eventArgs)
	{
		if (eventArgs.WebPart is Microsoft.SharePoint.WebPartPages.WebPart webPart)
		{
			base.InnerList.Remove(webPart);
			WebPartType sPWebPartType = SPWebPartManager.GetSPWebPartType(webPart);
			if (WebPartType.Shared != sPWebPartType)
			{
				m_personalizationCount--;
			}
			WSSProps.SetParentCollection(webPart, null);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IList.Insert(int index, object value)
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IList.Clear()
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new void Clear()
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new IEnumerator GetEnumerator()
	{
		return base.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public int IndexOf(Microsoft.SharePoint.WebPartPages.WebPart webPart)
	{
		return base.List.IndexOf(webPart);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(Microsoft.SharePoint.WebPartPages.WebPart webPart)
	{
		if (base.List.Contains(webPart) || (!m_includeHidden && NotIncludedWebParts.Contains(webPart)))
		{
			return true;
		}
		return false;
	}

	internal bool Contains(System.Web.UI.WebControls.WebParts.WebPart aspPart)
	{
		if (!(aspPart is Microsoft.SharePoint.WebPartPages.WebPart webPart))
		{
			return false;
		}
		return Contains(webPart);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IList.Remove(object value)
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IList.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	int IList.Add(object value)
	{
		throw new NotSupportedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public Guid Add(ListViewWebPart listWebPart)
	{
		SPSupersetWebPart superset = new SPSupersetWebPart(listWebPart);
		return WebPartManager.AddWebPartInternal(superset);
	}

	internal void ApplyViewToListWebPart(string storageKey, string listID, string viewID, uint toolbarType, out uint flags, out uint baseViewId)
	{
		flags = 0u;
		try
		{
			m_web.Request.ApplyViewToListWebPart(m_web.Url, storageKey, listID, viewID, toolbarType, out flags, out baseViewId);
		}
		catch (Exception ex)
		{
			throw new WebPartPageUserException(ex.Message);
		}
	}

	internal void LoadWebParts(bool includeHidden, bool initializeHidden, bool initialized)
	{
		m_initialized = initialized;
		LoadWebParts(includeHidden, initializeHidden);
	}

	private void LoadWebParts(bool includeHidden, bool initializeHidden)
	{
		ArrayList innerList = base.InnerList;
		if (m_initialized && m_hiddenInitialized)
		{
			if (m_includeHidden == includeHidden)
			{
				return;
			}
			m_includeHidden = includeHidden;
			if (includeHidden)
			{
				if (m_hiddenWebParts == null)
				{
					return;
				}
				{
					foreach (Control hiddenWebPart in m_hiddenWebParts)
					{
						base.InnerList.Add(hiddenWebPart);
					}
					return;
				}
			}
			if (m_hiddenWebParts == null)
			{
				return;
			}
			{
				foreach (Control hiddenWebPart2 in m_hiddenWebParts)
				{
					base.InnerList.Remove(hiddenWebPart2);
				}
				return;
			}
		}
		if (HttpContext.Current != null)
		{
			_ = WebPartManager.ClosedWebParts;
		}
		object obj2;
		if (HttpContext.Current != null && WebPartManager.OnPage)
		{
			IEnumerable webParts = WebPartManager.WebParts;
			obj2 = webParts;
		}
		else
		{
			obj2 = WebPartManager.LimitedWebPartManager.WebParts;
		}
		IEnumerable enumerable = (IEnumerable)obj2;
		foreach (System.Web.UI.WebControls.WebParts.WebPart item in enumerable)
		{
			if (!(item is Microsoft.SharePoint.WebPartPages.WebPart webPart2))
			{
				continue;
			}
			bool flag = !item.IsClosed;
			webPart2.ParentCollection = this;
			if (WebPartManager.GetIsPersonalized(item))
			{
				m_personalizationCount++;
			}
			if ((m_initialized && flag) || m_hiddenInitialized || (!flag && !includeHidden && !initializeHidden))
			{
				continue;
			}
			if (flag || includeHidden)
			{
				innerList.Add(item);
			}
			if (!flag)
			{
				if (m_hiddenWebParts == null)
				{
					m_hiddenWebParts = new ArrayList(5);
				}
				m_hiddenWebParts.Add(item);
			}
		}
		if (IsPersonalized)
		{
			m_pageView = PageView.Personal;
		}
		m_initialized = true;
		if (initializeHidden)
		{
			m_hiddenInitialized = true;
		}
	}

	internal void UpdateNotIncludedCollection(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		ArrayList notIncludedWebParts = NotIncludedWebParts;
		if (!part.IsClosed)
		{
			if (!m_includeHidden)
			{
				base.InnerList.Insert(0, part);
			}
		}
		else if (!m_includeHidden)
		{
			base.InnerList.Remove(part);
		}
		if (!part.IsClosed)
		{
			notIncludedWebParts.Remove(part);
		}
		else
		{
			notIncludedWebParts.Add(part);
		}
	}

	public void CacheInvalidate(Guid storageKey, Storage storage)
	{
		WebPartManager.CacheWriteInternal(storageKey, null, storage, omCall: true);
	}

	public void SaveChanges(Guid storageKey)
	{
		WebPartManager.SaveChanges(storageKey);
	}

	public void DeletePersonalizations(Guid storageKey)
	{
		WebPartManager.ResetPersonalizationState(storageKey);
	}

	public void DeleteAllPersonalizations()
	{
		WebPartManager.ResetAllPersonalizationState();
	}

	public void DeleteAllPersonalizations(int userId)
	{
		WebPartManager.ResetAllPersonalizationState(userId);
	}

	internal void RevertToShared()
	{
		m_personalizationCount = 0;
		ArrayList arrayList = new ArrayList();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart = (System.Web.UI.WebControls.WebParts.WebPart)enumerator.Current;
				if (WebPartType.Personalized == SPWebPartManager.GetSPWebPartType(webPart))
				{
					WebPartManager.SetSPWebPartType(webPart, WebPartType.Shared);
				}
				else if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(webPart))
				{
					arrayList.Add(webPart);
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart item in arrayList)
		{
			base.InnerList.Remove(item);
			WSSProps.SetParentCollection(item, null);
		}
		arrayList.Clear();
		foreach (System.Web.UI.WebControls.WebParts.WebPart notIncludedWebPart in NotIncludedWebParts)
		{
			if (WebPartType.Personalized == SPWebPartManager.GetSPWebPartType(notIncludedWebPart))
			{
				WebPartManager.SetSPWebPartType(notIncludedWebPart, WebPartType.Shared);
			}
			else if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(notIncludedWebPart))
			{
				arrayList.Add(notIncludedWebPart);
			}
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart item2 in arrayList)
		{
			NotIncludedWebParts.Remove(item2);
			WSSProps.SetParentCollection(item2, null);
		}
	}

	internal void BasicRemove(System.Web.UI.WebControls.WebParts.WebPart aspPart)
	{
		if (aspPart is Microsoft.SharePoint.WebPartPages.WebPart obj)
		{
			base.InnerList.Remove(obj);
		}
	}

	internal void BasicAdd(System.Web.UI.WebControls.WebParts.WebPart aspPart)
	{
		if (aspPart is Microsoft.SharePoint.WebPartPages.WebPart value)
		{
			base.InnerList.Add(value);
		}
	}
}
