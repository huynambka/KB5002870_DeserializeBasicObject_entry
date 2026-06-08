using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013C0 RID: 5056
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPFallback<T>
	{
		// Token: 0x0600CA08 RID: 51720 RVA: 0x0050D060 File Offset: 0x0050B260
		public SPFallback(SPFallbackCollection<T> fallbackCollection)
		{
			if (fallbackCollection == null)
			{
				throw new ArgumentNullException("fallbackCollection");
			}
			this.m_fallbackCollection = fallbackCollection;
			this.m_paths = new ConcurrentDictionary<int, ArrayList>();
		}

		// Token: 0x0600CA09 RID: 51721 RVA: 0x0050D088 File Offset: 0x0050B288
		public ArrayList GetPath(T node)
		{
			ArrayList arrayList = null;
			if (this.m_fallbackCollection.IsDirty)
			{
				lock (SPFallback<T>.s_syncRoot)
				{
					if (this.m_fallbackCollection.IsDirty)
					{
						this.m_paths.Clear();
						this.m_fallbackCollection.Undirty();
					}
				}
			}
			if (!this.m_paths.TryGetValue(node.GetHashCode(), out arrayList))
			{
				arrayList = new ArrayList();
				arrayList.Add(node);
				T t = node;
				while (this.m_fallbackCollection.TryGetFallbackIdentifier(t, out t))
				{
					if (this.m_paths.ContainsKey(t.GetHashCode()))
					{
						arrayList.InsertRange(0, this.m_paths[t.GetHashCode()]);
						break;
					}
					arrayList.Insert(0, t);
				}
				this.m_paths[node.GetHashCode()] = arrayList;
				t = node;
				ArrayList arrayList2 = arrayList;
				while (this.m_fallbackCollection.TryGetFallbackIdentifier(t, out t) && !this.m_paths.ContainsKey(t.GetHashCode()))
				{
					arrayList2 = new ArrayList(arrayList2);
					arrayList2.RemoveAt(arrayList2.Count - 1);
					this.m_paths[t.GetHashCode()] = arrayList2;
				}
			}
			arrayList = this.m_paths[node.GetHashCode()];
			return arrayList;
		}

		// Token: 0x0600CA0A RID: 51722 RVA: 0x0050D214 File Offset: 0x0050B414
		private bool GetPathLength(T startNode, T endNode, out int length)
		{
			bool flag = false;
			length = 32767;
			ArrayList path = this.GetPath(startNode);
			ArrayList path2 = this.GetPath(endNode);
			int count = path.Count;
			int count2 = path2.Count;
			int num = 0;
			while (num < count && num < count2 && path[num].Equals(path2[num]))
			{
				num++;
			}
			length = count + count2 - 2 * num;
			if (num == count || num == count2)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600CA0B RID: 51723 RVA: 0x0050D290 File Offset: 0x0050B490
		public bool TryDetermineBestMatch(T[] supporteds, T[] desireds, SPFallback<T>.IsMatched isMatched, LanguageDecisionOptions options, out T bestMatch)
		{
			bool flag = false;
			bestMatch = default(T);
			if (desireds == null || supporteds == null)
			{
				return false;
			}
			if (desireds.GetLength(0) == 0 || supporteds.GetLength(0) == 0)
			{
				return false;
			}
			int num = 32767;
			bool flag2 = false;
			foreach (T t in desireds)
			{
				foreach (T t2 in supporteds)
				{
					if (t2.Equals(t))
					{
						bestMatch = t2;
						return true;
					}
				}
				foreach (T t3 in supporteds)
				{
					if (isMatched != null && isMatched(t3, t))
					{
						bestMatch = t3;
						return true;
					}
					if ((options & LanguageDecisionOptions.NoFuzzyMatching) != LanguageDecisionOptions.NoFuzzyMatching)
					{
						int num2;
						bool pathLength = this.GetPathLength(t, t3, out num2);
						if (num2 < num)
						{
							num = num2;
							bestMatch = t3;
							if (!flag)
							{
								flag = true;
							}
						}
						else if (num2 == num && !flag2 && pathLength)
						{
							flag2 = pathLength;
							bestMatch = t3;
							if (!flag)
							{
								flag = true;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x04008256 RID: 33366
		private static object s_syncRoot = new object();

		// Token: 0x04008257 RID: 33367
		private SPFallbackCollection<T> m_fallbackCollection;

		// Token: 0x04008258 RID: 33368
		private ConcurrentDictionary<int, ArrayList> m_paths;

		// Token: 0x020013C1 RID: 5057
		// (Invoke) Token: 0x0600CA0E RID: 51726
		public delegate bool IsMatched(T supported, T desired);
	}
}
