using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.Security;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PluggableSecurityTrimmerManager
{
	private const int LockTimeout = 1000;

	private static object syncRoot = new object();

	private static PluggableSecurityTrimmerManager pluggableSecurityTrimmerManager = new PluggableSecurityTrimmerManager();

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	private ReaderWriterLock rwLock2 = new ReaderWriterLock();

	private SearchContext searchContext;

	private SearchServiceApplication searchApp;

	private List<int> pluggableSecurityTrimmerIds;

	private List<string> pluggableSecurityTrimmerTypeNames;

	private List<string> pluggableSecurityTrimmerProperties;

	private List<bool> pluggableSecurityTrimmerIsPrePhase;

	private IDictionary<int, object> trimmersById = new Dictionary<int, object>();

	public static PluggableSecurityTrimmerManager Instance => pluggableSecurityTrimmerManager;

	private PluggableSecurityTrimmerManager()
	{
	}

	[Obsolete("This method is deprecated. Use SetSearchApplicationToUse(SearchServiceApplication searchApp) instead.")]
	public void SetSearchContextToUse(SearchContext searchContextToUse)
	{
		lock (syncRoot)
		{
			if (searchContextToUse == null)
			{
				throw new ArgumentNullException("searchContextToUse");
			}
			searchContext = searchContextToUse;
			searchApp = searchContextToUse.SearchApplication;
			ULS.SendTraceTag(1684878949u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set SearchContext to '{0}'", new object[1] { ((SPPersistedObject)(object)searchContext.SearchApplication != (SPPersistedObject)null) ? ((SPPersistedObject)searchContext.SearchApplication).Name : "<null>" }));
		}
	}

	public void SetSearchApplicationToUse(SearchServiceApplication searchApp)
	{
		lock (syncRoot)
		{
			if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("searchApp");
			}
			this.searchApp = searchApp;
			ULS.SendTraceTag(1684878950u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "PluggableSecurityTrimmerManager:SetSearchApplicationToUse: Set SearchApplication to '{0}'", new object[1] { ((SPPersistedObject)this.searchApp).Name }));
		}
	}

	[Obsolete("This method is deprecated. Use GetSearchApplicationToUse() instead.")]
	public SearchContext GetSearchContextToUse()
	{
		if (searchContext != null)
		{
			return searchContext;
		}
		throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_NoContext));
	}

	public SearchServiceApplication GetSearchApplicationToUse()
	{
		return searchApp;
	}

	[Obsolete("This method is deprecated.")]
	public bool HasSearchContextSet()
	{
		return searchContext != null;
	}

	public void RegisterPluggableSecurityTrimmer(int idRequested, string fullyQualifiedTypeName, NameValueCollection properties, bool isPrePhaseTrimmer)
	{
		if (idRequested < 0)
		{
			throw new ArgumentException("idRequested");
		}
		if (fullyQualifiedTypeName == null)
		{
			throw new ArgumentNullException("fullyQualifiedTypeName");
		}
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		rwLock2.AcquireWriterLock(1000);
		try
		{
			Load();
		}
		finally
		{
			rwLock2.ReleaseWriterLock();
		}
		rwLock2.AcquireReaderLock(1000);
		try
		{
			for (int i = 0; i < pluggableSecurityTrimmerIds.Count; i++)
			{
				if (pluggableSecurityTrimmerIds[i] == idRequested)
				{
					pluggableSecurityTrimmerIds.RemoveAt(i);
					pluggableSecurityTrimmerTypeNames.RemoveAt(i);
					pluggableSecurityTrimmerProperties.RemoveAt(i);
					pluggableSecurityTrimmerIsPrePhase.RemoveAt(i);
				}
			}
			Type type = null;
			try
			{
				type = Type.GetType(fullyQualifiedTypeName, throwOnError: true);
			}
			catch (Exception innerException)
			{
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_BadTrimmerType), "fullyQualifiedTypeName", innerException);
			}
			if (!typeof(ISecurityTrimmer2).IsAssignableFrom(type) && !typeof(ISecurityTrimmerPre).IsAssignableFrom(type) && !typeof(ISecurityTrimmerPost).IsAssignableFrom(type))
			{
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_BadTrimmerInterface), "fullyQualifiedTypeName");
			}
			string text = "";
			for (int j = 0; j < properties.Count; j++)
			{
				string key = properties.GetKey(j);
				string text2 = properties.Get(j);
				if (key.Contains("~") || text2.Contains("~"))
				{
					throw new ArgumentException(StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_BadTrimmerPropertyOrValue), "properties");
				}
				string text3 = text;
				text = text3 + key + "~" + text2 + "~";
			}
			LockCookie lockCookie = rwLock2.UpgradeToWriterLock(1000);
			try
			{
				pluggableSecurityTrimmerIds.Add(idRequested);
				pluggableSecurityTrimmerTypeNames.Add(fullyQualifiedTypeName);
				pluggableSecurityTrimmerProperties.Add(text);
				pluggableSecurityTrimmerIsPrePhase.Add(isPrePhaseTrimmer);
			}
			finally
			{
				rwLock2.DowngradeFromWriterLock(ref lockCookie);
			}
			Save();
		}
		finally
		{
			rwLock2.ReleaseReaderLock();
		}
	}

	public void UnregisterPluggableSecurityTrimmer(int idRequested)
	{
		rwLock2.AcquireWriterLock(1000);
		try
		{
			Load();
		}
		finally
		{
			rwLock2.ReleaseWriterLock();
		}
		if (idRequested < 0)
		{
			throw new ArgumentException("idRequested");
		}
		lock (syncRoot)
		{
			for (int i = 0; i < pluggableSecurityTrimmerIds.Count; i++)
			{
				if (pluggableSecurityTrimmerIds[i] == idRequested)
				{
					rwLock2.AcquireWriterLock(1000);
					try
					{
						pluggableSecurityTrimmerIds.RemoveAt(i);
						pluggableSecurityTrimmerTypeNames.RemoveAt(i);
						pluggableSecurityTrimmerProperties.RemoveAt(i);
						pluggableSecurityTrimmerIsPrePhase.RemoveAt(i);
					}
					finally
					{
						rwLock2.ReleaseWriterLock();
					}
					Save();
					return;
				}
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_NoSuchId), new object[1] { idRequested }), "idRequested");
	}

	internal object GetPluggableSecurityTrimmer(int id)
	{
		object value = null;
		rwLock.AcquireReaderLock(1000);
		try
		{
			trimmersById.TryGetValue(id, out value);
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		if (value == null)
		{
			value = Instantiate(id);
			rwLock.AcquireWriterLock(1000);
			try
			{
				trimmersById[id] = value;
			}
			finally
			{
				rwLock.ReleaseWriterLock();
			}
		}
		ULS.SendTraceTag(1684878951u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Returned trimmer with Id '{0}'.", new object[1] { id }));
		return value;
	}

	private object Instantiate(int idRequested)
	{
		object obj = null;
		rwLock2.AcquireWriterLock(1000);
		try
		{
			Load();
		}
		finally
		{
			rwLock2.ReleaseWriterLock();
		}
		int num = -1;
		int num2 = 0;
		NameValueCollection nameValueCollection = new NameValueCollection();
		rwLock2.AcquireReaderLock(1000);
		try
		{
			foreach (int pluggableSecurityTrimmerId in pluggableSecurityTrimmerIds)
			{
				if (pluggableSecurityTrimmerId == idRequested)
				{
					num = num2;
					break;
				}
				num2++;
			}
			if (num == -1)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_NoSuchId), new object[1] { idRequested.ToString(CultureInfo.InvariantCulture) }));
			}
			obj = Activator.CreateInstance(Type.GetType(pluggableSecurityTrimmerTypeNames[num], throwOnError: true));
			string[] array = pluggableSecurityTrimmerProperties[num].Split(new char[1] { '~' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i++];
				string value = array[i];
				nameValueCollection.Add(name, value);
			}
		}
		finally
		{
			rwLock2.ReleaseReaderLock();
		}
		try
		{
			if (pluggableSecurityTrimmerIsPrePhase[num])
			{
				if (obj is ISecurityTrimmerPre securityTrimmerPre)
				{
					securityTrimmerPre.Initialize(nameValueCollection, GetSearchApplicationToUse());
					ULS.SendTraceTag(1684878953u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Initialized trimmer Pre with Id '{0}'.", new object[1] { idRequested }));
				}
				else
				{
					ULS.SendTraceTag(1718777139u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "TrimmerId = '{0}', does not implement interface ISecurityTrimmerPre", new object[1] { idRequested }));
				}
			}
			else if (obj is ISecurityTrimmer2 securityTrimmer)
			{
				securityTrimmer.Initialize(nameValueCollection, GetSearchApplicationToUse());
				ULS.SendTraceTag(2101777u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Initialized trimmer2 with Id '{0}'.", new object[1] { idRequested }));
			}
			else if (obj is ISecurityTrimmerPost securityTrimmerPost)
			{
				securityTrimmerPost.Initialize(nameValueCollection, GetSearchApplicationToUse());
				ULS.SendTraceTag(2101778u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Initialized trimmer Post with Id '{0}'.", new object[1] { idRequested }));
			}
			else
			{
				ULS.SendTraceTag(2101779u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "TrimmerId = '{0}', does not implement interface ISecurityTrimmer2 or ISecurityTrimmerPost", new object[1] { idRequested }));
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1718777140u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ex, "Error occurred when initializing pluggable security trimmer with Id {0}", idRequested);
		}
		return obj;
	}

	private void Load()
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_NoSearchApplication));
		}
		pluggableSecurityTrimmerIds = searchApp.PluggableSecurityTrimmerIds;
		pluggableSecurityTrimmerTypeNames = searchApp.PluggableSecurityTrimmerTypeNames;
		pluggableSecurityTrimmerProperties = searchApp.PluggableSecurityTrimmerProperties;
		pluggableSecurityTrimmerIsPrePhase = searchApp.PluggableSecurityTrimmerIsPrePhase;
	}

	private void Save()
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.PluggableSecurityTrimmerManager_NoSearchApplication));
		}
		searchApp.SetPluggableSecurityTrimmers(pluggableSecurityTrimmerIds, pluggableSecurityTrimmerTypeNames, pluggableSecurityTrimmerProperties, pluggableSecurityTrimmerIsPrePhase);
		((SPPersistedObject)searchApp).Update();
	}
}
