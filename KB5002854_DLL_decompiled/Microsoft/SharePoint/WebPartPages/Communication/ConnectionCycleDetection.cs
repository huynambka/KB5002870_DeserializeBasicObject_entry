using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class ConnectionCycleDetection
{
	internal enum VertexColor
	{
		White,
		Gray,
		Black
	}

	internal class WebPartVertex
	{
		internal VertexColor Color;

		internal List<ConnectionEdge> OutgoingEdges;

		internal WebPartVertex()
		{
			Color = VertexColor.White;
			OutgoingEdges = new List<ConnectionEdge>();
		}
	}

	internal class ConnectionEdge
	{
		internal InterfaceGroup SourceGroup;

		internal InterfaceGroup TargetGroup;

		internal WPCompatibility TargetWebPart;
	}

	private Dictionary<WPCompatibility, WebPartVertex> m_webPartVertices;

	private bool m_cycleDetected;

	private ConnectionDesigner m_connectionDesigner;

	private List<Pair> m_groupsToRemove;

	internal ConnectionCycleDetection(ConnectionDesigner connectionDesigner)
	{
		m_connectionDesigner = connectionDesigner;
		m_webPartVertices = new Dictionary<WPCompatibility, WebPartVertex>();
		m_groupsToRemove = new List<Pair>();
		BuildAdjacencyListFromConnectionDesigner();
	}

	internal void RemoveCyclesInSpecificGroups(Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> affectedGroups)
	{
		foreach (GroupCompatibility key in affectedGroups.Keys)
		{
			foreach (GroupCompatibility key2 in affectedGroups[key].Keys)
			{
				ConnectionEdge connectionEdge = new ConnectionEdge();
				connectionEdge.SourceGroup = key.Group;
				connectionEdge.TargetGroup = key2.Group;
				connectionEdge.TargetWebPart = key2.Parent;
				WPCompatibility parent = key.Parent;
				m_webPartVertices[parent].OutgoingEdges.Add(connectionEdge);
				RunCycleDetection();
				if (m_cycleDetected)
				{
					Pair pair = new Pair();
					pair.First = key;
					pair.Second = key2;
					m_groupsToRemove.Add(pair);
				}
				m_webPartVertices[parent].OutgoingEdges.Remove(connectionEdge);
				ResetCycleDetection();
			}
		}
		if (m_groupsToRemove.Count > 0)
		{
			RemoveConnectionsFromList();
		}
	}

	internal void RemoveCyclesIfAny()
	{
		foreach (WPCompatibility sPPossibleConnection in m_connectionDesigner.SPPossibleConnections)
		{
			foreach (GroupCompatibility value in sPPossibleConnection.CompatibleGroupHash.Values)
			{
				if (value.ConnectionType != ConnectionType.Provider)
				{
					continue;
				}
				foreach (Hashtable value2 in value.TargetGroupsHash.Values)
				{
					foreach (GroupCompatibility value3 in value2.Values)
					{
						if (!value.ConnectedToList.Contains(value3))
						{
							ConnectionEdge connectionEdge = new ConnectionEdge();
							connectionEdge.SourceGroup = value.Group;
							connectionEdge.TargetGroup = value3.Group;
							connectionEdge.TargetWebPart = value3.Parent;
							m_webPartVertices[sPPossibleConnection].OutgoingEdges.Add(connectionEdge);
							RunCycleDetection();
							if (m_cycleDetected)
							{
								Pair pair = new Pair();
								pair.First = value;
								pair.Second = value3;
								m_groupsToRemove.Add(pair);
							}
							m_webPartVertices[sPPossibleConnection].OutgoingEdges.Remove(connectionEdge);
							ResetCycleDetection();
						}
					}
				}
			}
		}
		if (m_groupsToRemove.Count > 0)
		{
			RemoveConnectionsFromList();
		}
	}

	private void BuildAdjacencyListFromConnectionDesigner()
	{
		foreach (WPCompatibility sPPossibleConnection in m_connectionDesigner.SPPossibleConnections)
		{
			m_webPartVertices.Add(sPPossibleConnection, new WebPartVertex());
			foreach (GroupCompatibility value in sPPossibleConnection.CompatibleGroupHash.Values)
			{
				if (value.ConnectionType != ConnectionType.Provider)
				{
					continue;
				}
				foreach (GroupCompatibility key in value.ConnectedToList.Keys)
				{
					ConnectionEdge connectionEdge = new ConnectionEdge();
					connectionEdge.SourceGroup = value.Group;
					connectionEdge.TargetGroup = key.Group;
					connectionEdge.TargetWebPart = key.Parent;
					m_webPartVertices[sPPossibleConnection].OutgoingEdges.Add(connectionEdge);
				}
			}
		}
	}

	private void RunCycleDetection()
	{
		foreach (WPCompatibility key in m_webPartVertices.Keys)
		{
			WebPartVertex webPartVertex = m_webPartVertices[key];
			if (webPartVertex.Color == VertexColor.White && !DFSVisit(webPartVertex))
			{
				break;
			}
		}
	}

	private void ResetCycleDetection()
	{
		m_cycleDetected = false;
		foreach (WPCompatibility key in m_webPartVertices.Keys)
		{
			WebPartVertex webPartVertex = m_webPartVertices[key];
			webPartVertex.Color = VertexColor.White;
		}
	}

	private bool DFSVisit(WebPartVertex providerWebPartVertex)
	{
		providerWebPartVertex.Color = VertexColor.Gray;
		foreach (ConnectionEdge outgoingEdge in providerWebPartVertex.OutgoingEdges)
		{
			WebPartVertex webPartVertex = m_webPartVertices[outgoingEdge.TargetWebPart];
			if (webPartVertex.Color == VertexColor.Gray)
			{
				m_cycleDetected = true;
				return false;
			}
			if (webPartVertex.Color == VertexColor.White && !DFSVisit(webPartVertex))
			{
				return false;
			}
		}
		providerWebPartVertex.Color = VertexColor.Black;
		return true;
	}

	private void RemoveConnectionsFromList()
	{
		foreach (Pair item in m_groupsToRemove)
		{
			GroupCompatibility groupCompatibility = (GroupCompatibility)item.First;
			GroupCompatibility groupCompatibility2 = (GroupCompatibility)item.Second;
			groupCompatibility.CycleCausingTargets.Add(groupCompatibility2, null);
			groupCompatibility2.CycleCausingTargets.Add(groupCompatibility, null);
		}
	}
}
