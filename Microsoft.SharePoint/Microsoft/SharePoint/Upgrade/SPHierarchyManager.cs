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

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003073 RID: 12403
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHierarchyManager
	{
		// Token: 0x0601DFFF RID: 122879 RVA: 0x00A5F183 File Offset: 0x00A5D383
		internal SPHierarchyManager()
		{
		}

		// Token: 0x17009A68 RID: 39528
		// (get) Token: 0x0601E000 RID: 122880 RVA: 0x00A5F18C File Offset: 0x00A5D38C
		public static SPHierarchyManager Instance
		{
			get
			{
				if (SPHierarchyManager.s_hierarchyManager == null)
				{
					SPHierarchyManager sphierarchyManager = new SPHierarchyManager();
					Interlocked.CompareExchange(ref SPHierarchyManager.s_hierarchyManager, sphierarchyManager, null);
				}
				return (SPHierarchyManager)SPHierarchyManager.s_hierarchyManager;
			}
		}

		// Token: 0x17009A69 RID: 39529
		// (get) Token: 0x0601E001 RID: 122881 RVA: 0x00A5F1BD File Offset: 0x00A5D3BD
		private SPVolatileCache<object, SPTree<object>> Cache
		{
			get
			{
				if (this.m_cache == null)
				{
					this.m_cache = new SPVolatileCache<object, SPTree<object>>();
				}
				return this.m_cache;
			}
		}

		// Token: 0x17009A6A RID: 39530
		// (get) Token: 0x0601E002 RID: 122882 RVA: 0x00A5F1D8 File Offset: 0x00A5D3D8
		private SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType().Name);
				}
				return this.m_log;
			}
		}

		// Token: 0x17009A6B RID: 39531
		// (get) Token: 0x0601E003 RID: 122883 RVA: 0x00A5F1FE File Offset: 0x00A5D3FE
		// (set) Token: 0x0601E004 RID: 122884 RVA: 0x00A5F206 File Offset: 0x00A5D406
		internal bool ForceGrowBranches { get; set; }

		// Token: 0x17009A6C RID: 39532
		// (get) Token: 0x0601E005 RID: 122885 RVA: 0x00A5F20F File Offset: 0x00A5D40F
		internal Collection<ISPTreeGraft> Grafts
		{
			get
			{
				if (this.m_grafts == null)
				{
					this.m_grafts = new Collection<ISPTreeGraft>();
				}
				return this.m_grafts;
			}
		}

		// Token: 0x0601E006 RID: 122886 RVA: 0x00A5F22C File Offset: 0x00A5D42C
		public void AddNextLevelObject(object current, object next)
		{
			if (current == null)
			{
				throw new ArgumentNullException("current");
			}
			if (next == null)
			{
				this.Log.ErrorTag(2459037U, string.Format(CultureInfo.InvariantCulture, "Attempt to register null pointer at: {0}.", new object[]
				{
					new StackTrace(true)
				}));
				return;
			}
			SPTree<object> sptree = this.Lookup(current, true);
			SPTree<object> sptree2 = (this.Cache[next] = new SPTree<object>(next));
			sptree.Add(sptree2);
			ISPTreeGraft isptreeGraft = next as ISPTreeGraft;
			if (isptreeGraft != null)
			{
				sptree.Graft = isptreeGraft;
				if (this.Grafts.Contains(isptreeGraft))
				{
					this.Grafts.Remove(isptreeGraft);
				}
				this.Grafts.Add(isptreeGraft);
			}
		}

		// Token: 0x0601E007 RID: 122887 RVA: 0x00A5F2DC File Offset: 0x00A5D4DC
		internal void AddNextLevelObjects(object current, IEnumerable nextObjects)
		{
			if (current == null)
			{
				throw new ArgumentNullException("current");
			}
			if (nextObjects == null)
			{
				this.Log.ErrorTag(2459038U, string.Format(CultureInfo.InvariantCulture, "Attempt to register null pointer at: {0}.", new object[]
				{
					new StackTrace(true)
				}));
				return;
			}
			SPTree<object> sptree = this.Lookup(current, true);
			foreach (object obj in nextObjects)
			{
				if (obj == null)
				{
					this.Log.ErrorTag(2459039U, string.Format(CultureInfo.InvariantCulture, "Attempt to register null pointer at: {0}.", new object[]
					{
						new StackTrace(true)
					}));
				}
				else
				{
					SPTree<object> sptree2 = (this.Cache[obj] = new SPTree<object>(obj));
					sptree.Add(sptree2);
				}
			}
		}

		// Token: 0x0601E008 RID: 122888 RVA: 0x00A5F3D0 File Offset: 0x00A5D5D0
		internal SPTree<object> Lookup(object obj)
		{
			return this.Lookup(obj, false);
		}

		// Token: 0x0601E009 RID: 122889 RVA: 0x00A5F3DC File Offset: 0x00A5D5DC
		public object ParentObject(object obj)
		{
			SPTree<object> sptree = this.Cache[obj];
			if (sptree == null || sptree.Root == null)
			{
				return null;
			}
			return sptree.Root.Value;
		}

		// Token: 0x0601E00A RID: 122890 RVA: 0x00A5F410 File Offset: 0x00A5D610
		private SPTree<object> Lookup(object obj, bool bAssertExists)
		{
			SPTree<object> sptree = this.Cache[obj];
			if (sptree == null)
			{
				sptree = (this.Cache[obj] = new SPTree<object>(obj));
				this.Log.DebugTag(2459040U, string.Format(CultureInfo.InvariantCulture, "[{0}] added to dependency cache by lookup", new object[] { SPUpgradeSession.ObjectTitle(sptree) }));
			}
			return sptree;
		}

		// Token: 0x0601E00B RID: 122891 RVA: 0x00A5F478 File Offset: 0x00A5D678
		internal void PrintAll()
		{
			int num = 0;
			this.Log.VerboseTag(2459041U, string.Format(CultureInfo.InvariantCulture, "------------------- Begin PrintAll Cache -------------------", new object[0]));
			foreach (object obj in this.Cache.Keys)
			{
				if (this.Cache[obj].IsRoot)
				{
					this.Log.VerboseTag(2459042U, string.Format(CultureInfo.InvariantCulture, "Object(R) no.{0}, {1}", new object[]
					{
						num,
						obj.GetType()
					}));
				}
				else
				{
					this.Log.VerboseTag(2459043U, string.Format(CultureInfo.InvariantCulture, "Object(_) no.{0}, {1}", new object[]
					{
						num,
						obj.GetType()
					}));
				}
				num++;
			}
			this.Log.VerboseTag(2459072U, string.Format(CultureInfo.InvariantCulture, "------------------- End PrintAll Cache -------------------", new object[0]));
		}

		// Token: 0x0601E00C RID: 122892 RVA: 0x00A5F588 File Offset: 0x00A5D788
		internal void Grow(SPTree<object> root, SPDelegateManager delegateManager)
		{
			this.Log.VerboseTag(2459073U, string.Format(CultureInfo.InvariantCulture, "------------------- Begin Growing Tree -------------------", new object[0]));
			this.Grow(root, true, delegateManager);
			this.Log.VerboseTag(2459074U, string.Format(CultureInfo.InvariantCulture, "-------------------- End Growing Tree --------------------", new object[0]));
		}

		// Token: 0x0601E00D RID: 122893 RVA: 0x00A5F5E8 File Offset: 0x00A5D7E8
		internal void Grow(SPTree<object> root, bool bRecursing, SPDelegateManager delegateManager)
		{
			object value = root.Value;
			SPUpgradeSession session = SPManager.Instance.Session;
			IEnumerable enumerable = value as IEnumerable;
			SPContentDatabase spcontentDatabase = null;
			if (enumerable != null && !SPUtility.IsMarkedUpgradable(value))
			{
				return;
			}
			if (value is SPContentDatabase)
			{
				spcontentDatabase = (SPContentDatabase)value;
			}
			else if (value is SPSite)
			{
				spcontentDatabase = ((SPSite)value).ContentDatabase;
			}
			else if (value is SPWeb)
			{
				spcontentDatabase = ((SPWeb)value).Site.ContentDatabase;
			}
			bool flag = !SPManager.Instance.ShouldObjectBeExcluded(value) && session.ReflexiveNeedsUpgrade(value, false);
			bool flag2 = (this.ForceGrowBranches && !bRecursing && !flag) || ((this.ForceGrowBranches && (value is SPContentDatabase || (spcontentDatabase != null && TriState.True == session.ReflexiveIsBackwardsCompatible(spcontentDatabase, false)))) || bRecursing);
			if (flag2)
			{
				List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> hierarchyBuilders = delegateManager.GetHierarchyBuilders(value);
				foreach (SortedList<int, SortedList<uint, List<IHierarchyBuilder>>> sortedList in hierarchyBuilders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IHierarchyBuilder>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IHierarchyBuilder>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IHierarchyBuilder hierarchyBuilder in keyValuePair2.Value)
							{
								hierarchyBuilder.AddNextLevelObjects();
							}
						}
					}
				}
				root.IsGrown = true;
				if (this.ForceGrowBranches && bRecursing)
				{
					foreach (SPTree<object> sptree in root.Branches)
					{
						if (!SPManager.Instance.SkipGrowingContentDatabaseBranch(sptree.Value))
						{
							this.Grow(sptree, true, delegateManager);
						}
					}
				}
			}
		}

		// Token: 0x0601E00E RID: 122894 RVA: 0x00A5F838 File Offset: 0x00A5DA38
		internal void GraftTree(SPTree<object> root, SPDelegateManager delegateManager)
		{
			if (root.Graft != null && root.Graft.CanGraft)
			{
				this.GraftPrune(root);
				root.Graft.Graft();
				this.AddNextLevelObject(root.Value, root.Graft);
				this.ForceGrowBranches = true;
				this.Grow(root, true, delegateManager);
			}
		}

		// Token: 0x0601E00F RID: 122895 RVA: 0x00A5F890 File Offset: 0x00A5DA90
		private void GraftPrune(SPTree<object> root)
		{
			if (root.Graft == null)
			{
				using (IEnumerator<SPTree<object>> enumerator = root.Branches.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPTree<object> sptree = enumerator.Current;
						this.GraftPrune(sptree);
					}
					return;
				}
			}
			foreach (SPTree<object> sptree2 in root.Branches)
			{
				this.DisposeBranch(sptree2);
			}
			root.Prune();
		}

		// Token: 0x0601E010 RID: 122896 RVA: 0x00A5F928 File Offset: 0x00A5DB28
		internal void Prune(SPTree<object> root)
		{
			foreach (SPTree<object> sptree in root.Branches)
			{
				this.Prune(sptree);
			}
			foreach (SPTree<object> sptree2 in root.Branches)
			{
				this.DisposeBranch(sptree2);
			}
			root.IsGrown = false;
		}

		// Token: 0x0601E011 RID: 122897 RVA: 0x00A5F9B8 File Offset: 0x00A5DBB8
		private void DisposeBranch(SPTree<object> branch)
		{
			IDisposable disposable = branch.Value as IDisposable;
			if (disposable != null)
			{
				this.Log.VerboseTag(2476050U, string.Format(CultureInfo.InvariantCulture, "Prune is disposing [{0}].", new object[] { SPUpgradeSession.ObjectTitle(disposable) }));
				try
				{
					if (!(branch.Value is SPConfigurationDatabase))
					{
						disposable.Dispose();
					}
				}
				catch (Exception ex)
				{
					this.Log.WarningTag(2476051U, ex.ToString());
				}
			}
			this.Cache.Invalidate(branch.Value);
		}

		// Token: 0x0601E012 RID: 122898 RVA: 0x00A5FA54 File Offset: 0x00A5DC54
		internal void Invalidate(object o)
		{
			SPTree<object> sptree = this.Lookup(o);
			this.Prune(sptree);
			if (sptree.Graft != null)
			{
				this.Grafts.Remove(sptree.Graft);
			}
		}

		// Token: 0x0601E013 RID: 122899 RVA: 0x00A5FA8C File Offset: 0x00A5DC8C
		internal void Invalidate()
		{
			if (this.m_cache != null)
			{
				object obj = null;
				foreach (object obj2 in this.Cache.Keys)
				{
					if (this.Cache[obj2].IsRoot)
					{
						obj = obj2;
						break;
					}
				}
				if (obj != null)
				{
					this.Invalidate(obj);
				}
			}
			this.m_log = null;
			this.m_cache = null;
			this.m_grafts = null;
		}

		// Token: 0x0601E014 RID: 122900 RVA: 0x00A5FAF8 File Offset: 0x00A5DCF8
		internal void PrintBranchValues(SPTree<object> root)
		{
			if (!root.IsLeaf && this.Log.ShouldLog(LogLevel.Verbose))
			{
				this.Log.VerboseTag(2459075U, "--------------- Begin Objects In Next Level ---------------");
				foreach (SPTree<object> sptree in root.Branches)
				{
					this.Log.VerboseTag(2459076U, string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[] { SPUpgradeSession.ObjectTitle(sptree.Value) }));
				}
				this.Log.VerboseTag(2459077U, "---------------- End Objects In Next Level ----------------");
			}
		}

		// Token: 0x04019171 RID: 102769
		private static object s_hierarchyManager;

		// Token: 0x04019172 RID: 102770
		private SPVolatileCache<object, SPTree<object>> m_cache;

		// Token: 0x04019173 RID: 102771
		private Collection<ISPTreeGraft> m_grafts;

		// Token: 0x04019174 RID: 102772
		private SPLog m_log;
	}
}
