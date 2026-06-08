using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHierarchyManager
{
	private static object s_hierarchyManager;

	private SPVolatileCache<object, SPTree<object>> m_cache;

	private Collection<ISPTreeGraft> m_grafts;

	private SPLog m_log;

	public static SPHierarchyManager Instance
	{
		get
		{
			if (s_hierarchyManager == null)
			{
				SPHierarchyManager value = new SPHierarchyManager();
				Interlocked.CompareExchange(ref s_hierarchyManager, value, null);
			}
			return (SPHierarchyManager)s_hierarchyManager;
		}
	}

	private SPVolatileCache<object, SPTree<object>> Cache
	{
		get
		{
			if (m_cache == null)
			{
				m_cache = new SPVolatileCache<object, SPTree<object>>();
			}
			return m_cache;
		}
	}

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType().Name);
			}
			return m_log;
		}
	}

	internal bool ForceGrowBranches { get; set; }

	internal Collection<ISPTreeGraft> Grafts
	{
		get
		{
			if (m_grafts == null)
			{
				m_grafts = new Collection<ISPTreeGraft>();
			}
			return m_grafts;
		}
	}

	internal SPHierarchyManager()
	{
	}

	public void AddNextLevelObject(object current, object next)
	{
		if (current == null)
		{
			throw new ArgumentNullException("current");
		}
		if (next == null)
		{
			Log.ErrorTag(2459037u, string.Format(CultureInfo.InvariantCulture, "Attempt to register null pointer at: {0}.", new object[1]
			{
				new StackTrace(fNeedFileInfo: true)
			}));
			return;
		}
		SPTree<object> sPTree = Lookup(current, bAssertExists: true);
		SPTree<object> sPTree2 = (Cache[next] = new SPTree<object>(next));
		SPTree<object> branch = sPTree2;
		sPTree.Add(branch);
		if (next is ISPTreeGraft iSPTreeGraft)
		{
			sPTree.Graft = iSPTreeGraft;
			if (Grafts.Contains(iSPTreeGraft))
			{
				Grafts.Remove(iSPTreeGraft);
			}
			Grafts.Add(iSPTreeGraft);
		}
	}

	internal void AddNextLevelObjects(object current, IEnumerable nextObjects)
	{
		if (current == null)
		{
			throw new ArgumentNullException("current");
		}
		if (nextObjects == null)
		{
			Log.ErrorTag(2459038u, string.Format(CultureInfo.InvariantCulture, "Attempt to register null pointer at: {0}.", new object[1]
			{
				new StackTrace(fNeedFileInfo: true)
			}));
			return;
		}
		SPTree<object> sPTree = Lookup(current, bAssertExists: true);
		foreach (object nextObject in nextObjects)
		{
			if (nextObject == null)
			{
				Log.ErrorTag(2459039u, string.Format(CultureInfo.InvariantCulture, "Attempt to register null pointer at: {0}.", new object[1]
				{
					new StackTrace(fNeedFileInfo: true)
				}));
			}
			else
			{
				SPTree<object> sPTree2 = (Cache[nextObject] = new SPTree<object>(nextObject));
				SPTree<object> branch = sPTree2;
				sPTree.Add(branch);
			}
		}
	}

	internal SPTree<object> Lookup(object obj)
	{
		return Lookup(obj, bAssertExists: false);
	}

	public object ParentObject(object obj)
	{
		SPTree<object> sPTree = Cache[obj];
		if (sPTree == null || sPTree.Root == null)
		{
			return null;
		}
		return sPTree.Root.Value;
	}

	private SPTree<object> Lookup(object obj, bool bAssertExists)
	{
		SPTree<object> sPTree = Cache[obj];
		if (sPTree == null)
		{
			SPTree<object> sPTree2 = (Cache[obj] = new SPTree<object>(obj));
			sPTree = sPTree2;
			Log.DebugTag(2459040u, string.Format(CultureInfo.InvariantCulture, "[{0}] added to dependency cache by lookup", new object[1] { SPUpgradeSession.ObjectTitle(sPTree) }));
		}
		return sPTree;
	}

	internal void PrintAll()
	{
		int num = 0;
		Log.VerboseTag(2459041u, string.Format(CultureInfo.InvariantCulture, "------------------- Begin PrintAll Cache -------------------"));
		object[] keys = Cache.Keys;
		foreach (object obj in keys)
		{
			if (Cache[obj].IsRoot)
			{
				Log.VerboseTag(2459042u, string.Format(CultureInfo.InvariantCulture, "Object(R) no.{0}, {1}", new object[2]
				{
					num,
					obj.GetType()
				}));
			}
			else
			{
				Log.VerboseTag(2459043u, string.Format(CultureInfo.InvariantCulture, "Object(_) no.{0}, {1}", new object[2]
				{
					num,
					obj.GetType()
				}));
			}
			num++;
		}
		Log.VerboseTag(2459072u, string.Format(CultureInfo.InvariantCulture, "------------------- End PrintAll Cache -------------------"));
	}

	internal void Grow(SPTree<object> root, SPDelegateManager delegateManager)
	{
		Log.VerboseTag(2459073u, string.Format(CultureInfo.InvariantCulture, "------------------- Begin Growing Tree -------------------"));
		Grow(root, bRecursing: true, delegateManager);
		Log.VerboseTag(2459074u, string.Format(CultureInfo.InvariantCulture, "-------------------- End Growing Tree --------------------"));
	}

	internal void Grow(SPTree<object> root, bool bRecursing, SPDelegateManager delegateManager)
	{
		object value = root.Value;
		SPUpgradeSession session = SPManager.Instance.Session;
		IEnumerable enumerable = value as IEnumerable;
		SPContentDatabase sPContentDatabase = null;
		bool flag = false;
		bool flag2 = false;
		if (enumerable != null && !SPUtility.IsMarkedUpgradable(value))
		{
			return;
		}
		if (value is SPContentDatabase)
		{
			sPContentDatabase = (SPContentDatabase)value;
		}
		else if (value is SPSite)
		{
			sPContentDatabase = ((SPSite)value).ContentDatabase;
		}
		else if (value is SPWeb)
		{
			sPContentDatabase = ((SPWeb)value).Site.ContentDatabase;
		}
		flag = !SPManager.Instance.ShouldObjectBeExcluded(value) && session.ReflexiveNeedsUpgrade(value, bRecurse: false);
		if ((!ForceGrowBranches || bRecursing || flag) && (((!ForceGrowBranches || (!(value is SPContentDatabase) && (!(sPContentDatabase != null) || TriState.True != session.ReflexiveIsBackwardsCompatible(sPContentDatabase, bRecurse: false)))) && !bRecursing) || 1 == 0))
		{
			return;
		}
		List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> hierarchyBuilders = delegateManager.GetHierarchyBuilders(value);
		foreach (SortedList<int, SortedList<uint, List<IHierarchyBuilder>>> item in hierarchyBuilders)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<IHierarchyBuilder>>> item2 in item)
			{
				foreach (KeyValuePair<uint, List<IHierarchyBuilder>> item3 in item2.Value)
				{
					foreach (IHierarchyBuilder item4 in item3.Value)
					{
						item4.AddNextLevelObjects();
					}
				}
			}
		}
		root.IsGrown = true;
		if (!ForceGrowBranches || !bRecursing)
		{
			return;
		}
		foreach (SPTree<object> branch in root.Branches)
		{
			if (!SPManager.Instance.SkipGrowingContentDatabaseBranch(branch.Value))
			{
				Grow(branch, bRecursing: true, delegateManager);
			}
		}
	}

	internal void GraftTree(SPTree<object> root, SPDelegateManager delegateManager)
	{
		if (root.Graft != null && root.Graft.CanGraft)
		{
			GraftPrune(root);
			root.Graft.Graft();
			AddNextLevelObject(root.Value, root.Graft);
			ForceGrowBranches = true;
			Grow(root, bRecursing: true, delegateManager);
		}
	}

	private void GraftPrune(SPTree<object> root)
	{
		if (root.Graft == null)
		{
			foreach (SPTree<object> branch in root.Branches)
			{
				GraftPrune(branch);
			}
			return;
		}
		foreach (SPTree<object> branch2 in root.Branches)
		{
			DisposeBranch(branch2);
		}
		root.Prune();
	}

	internal void Prune(SPTree<object> root)
	{
		foreach (SPTree<object> branch in root.Branches)
		{
			Prune(branch);
		}
		foreach (SPTree<object> branch2 in root.Branches)
		{
			DisposeBranch(branch2);
		}
		root.IsGrown = false;
	}

	private void DisposeBranch(SPTree<object> branch)
	{
		if (branch.Value is IDisposable disposable)
		{
			Log.VerboseTag(2476050u, string.Format(CultureInfo.InvariantCulture, "Prune is disposing [{0}].", new object[1] { SPUpgradeSession.ObjectTitle(disposable) }));
			try
			{
				if (!(branch.Value is SPConfigurationDatabase))
				{
					disposable.Dispose();
				}
			}
			catch (Exception ex)
			{
				Log.WarningTag(2476051u, ex.ToString());
			}
		}
		Cache.Invalidate(branch.Value);
	}

	internal void Invalidate(object o)
	{
		SPTree<object> sPTree = Lookup(o);
		Prune(sPTree);
		if (sPTree.Graft != null)
		{
			Grafts.Remove(sPTree.Graft);
		}
	}

	internal void Invalidate()
	{
		if (m_cache != null)
		{
			object obj = null;
			object[] keys = Cache.Keys;
			foreach (object obj2 in keys)
			{
				if (Cache[obj2].IsRoot)
				{
					obj = obj2;
					break;
				}
			}
			if (obj != null)
			{
				Invalidate(obj);
			}
		}
		m_log = null;
		m_cache = null;
		m_grafts = null;
	}

	internal void PrintBranchValues(SPTree<object> root)
	{
		if (root.IsLeaf || !Log.ShouldLog(LogLevel.Verbose))
		{
			return;
		}
		Log.VerboseTag(2459075u, "--------------- Begin Objects In Next Level ---------------");
		foreach (SPTree<object> branch in root.Branches)
		{
			Log.VerboseTag(2459076u, string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { SPUpgradeSession.ObjectTitle(branch.Value) }));
		}
		Log.VerboseTag(2459077u, "---------------- End Objects In Next Level ----------------");
	}
}
