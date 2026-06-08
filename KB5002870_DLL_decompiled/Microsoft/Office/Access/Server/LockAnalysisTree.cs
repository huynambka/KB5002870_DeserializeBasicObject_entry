using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal class LockAnalysisTree
{
	internal sealed class LockNodeList : List<LockNode>
	{
		internal LockNodeList()
		{
		}
	}

	internal sealed class LockNodeHash : Dictionary<ExcelServerLock.SavedLockInfo, LockNode>
	{
		internal LockNodeHash()
		{
		}
	}

	internal sealed class LockNode
	{
		private LockNodeList m_nodes = new LockNodeList();

		private ExcelServerLock.SavedLockInfo m_info;

		private LockAnalysisTree m_tree;

		internal ExcelServerLock.SavedLockInfo Info => m_info;

		internal LockNodeList ChildList => m_nodes;

		private LockNodeList Nodes => m_nodes;

		internal LockNode(ExcelServerLock.SavedLockInfo info, LockAnalysisTree tree)
		{
			m_info = info;
			m_tree = tree;
		}

		internal LockNode Add(ExcelServerLock.SavedLockInfo info)
		{
			LockNode lockNode = m_tree.FindNode(info);
			if (lockNode == null)
			{
				lockNode = new LockNode(info, m_tree);
			}
			if (!Nodes.Contains(lockNode))
			{
				Nodes.Add(lockNode);
			}
			return lockNode;
		}
	}

	private LockNode m_root;

	private LockNodeHash m_hash = new LockNodeHash();

	private Dictionary<LockNode, LockNode> m_foundLoops = new Dictionary<LockNode, LockNode>();

	private List<LockNode> m_loopSearchList;

	private Dictionary<LockNode, LockNode> m_visitedNodes;

	private int m_deepestCompoundLockPattern;

	internal LockNode Root => m_root;

	internal LockAnalysisTree()
	{
		m_root = new LockNode(null, this);
	}

	internal LockNode AddDepending(ExcelServerLock.SavedLockInfo info, LockNode dependant)
	{
		LockNode lockNode = FindNode(info);
		bool flag = lockNode != null;
		if (lockNode == null && dependant == null)
		{
			dependant = Root;
		}
		if (dependant != null)
		{
			lockNode = dependant.Add(info);
			if (!flag)
			{
				m_hash.Add(info, lockNode);
			}
		}
		return lockNode;
	}

	internal LockNode FindNode(ExcelServerLock.SavedLockInfo info)
	{
		LockNode value = null;
		m_hash.TryGetValue(info, out value);
		return value;
	}

	internal void FindCircularLocks()
	{
		m_visitedNodes = new Dictionary<LockNode, LockNode>();
		m_loopSearchList = new List<LockNode>();
		m_deepestCompoundLockPattern = 0;
		FindCircularLocks(Root);
		ULS.SendTraceTag(5276615u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LockAnalysisTree.FindCircularLocks: Deepest compound lock pattern was {0} locks deep.", m_deepestCompoundLockPattern);
	}

	private void FindCircularLocks(LockNode node)
	{
		if (m_loopSearchList.Count > 0)
		{
			LockNode lockNode = m_loopSearchList[m_loopSearchList.Count - 1];
			foreach (LockNode loopSearch in m_loopSearchList)
			{
				if (lockNode != null && loopSearch.Equals(node) && !m_foundLoops.ContainsKey(node))
				{
					ULS.SendTraceTag(5276616u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Found circular lock pattern. Caller lock ID was {0} and calee lock ID was {1}. Dumping callstacks for both (may not be of same call)", lockNode.Info.Id, node.Info.Id);
					ULS.SendTraceTag(5276617u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Caller lock callstack was: {0}", lockNode.Info.StackTrace);
					ULS.SendTraceTag(5276618u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Callee lock callstack was: {0}", node.Info.StackTrace);
					m_foundLoops.Add(node, node);
					return;
				}
			}
		}
		m_loopSearchList.Add(node);
		if (m_deepestCompoundLockPattern < m_loopSearchList.Count - 1)
		{
			m_deepestCompoundLockPattern = m_loopSearchList.Count - 1;
		}
		foreach (LockNode child in node.ChildList)
		{
			if (!m_visitedNodes.ContainsKey(child))
			{
				FindCircularLocks(child);
			}
		}
		m_loopSearchList.RemoveAt(m_loopSearchList.Count - 1);
		if (!m_visitedNodes.ContainsKey(node))
		{
			m_visitedNodes.Add(node, node);
		}
	}
}
