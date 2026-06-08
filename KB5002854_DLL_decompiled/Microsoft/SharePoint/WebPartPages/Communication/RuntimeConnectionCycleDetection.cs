using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class RuntimeConnectionCycleDetection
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
		internal bool ToBeDeleted;

		internal SPWebPartConnection WebPartConnection;
	}

	private List<SPWebPartConnection> m_connectionsToActivate;

	private List<ConnectionEdge> m_connectionEdges;

	private Dictionary<string, WebPartVertex> m_webPartVertices;

	private bool m_cyclesDetected;

	private int m_numberofNodesVisited;

	internal RuntimeConnectionCycleDetection(List<SPWebPartConnection> connectionsToActivate)
	{
		m_connectionsToActivate = connectionsToActivate;
		m_connectionEdges = new List<ConnectionEdge>();
		m_webPartVertices = new Dictionary<string, WebPartVertex>(StringComparer.OrdinalIgnoreCase);
		BuildAdjacencyListFromConnections();
	}

	internal void ThrowIfCyclePresent()
	{
		RunCycleDetection();
		if (m_cyclesDetected)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("ConnectionCycleDetected"));
		}
	}

	private void BuildAdjacencyListFromConnections()
	{
		foreach (SPWebPartConnection item in m_connectionsToActivate)
		{
			ConnectionEdge connectionEdge = new ConnectionEdge();
			connectionEdge.ToBeDeleted = false;
			connectionEdge.WebPartConnection = item;
			m_connectionEdges.Add(connectionEdge);
			WebPartVertex webPartVertex = null;
			if (!m_webPartVertices.ContainsKey(connectionEdge.WebPartConnection.ProviderID))
			{
				webPartVertex = new WebPartVertex();
				m_webPartVertices.Add(connectionEdge.WebPartConnection.ProviderID, webPartVertex);
			}
			else
			{
				webPartVertex = m_webPartVertices[connectionEdge.WebPartConnection.ProviderID];
			}
			webPartVertex.OutgoingEdges.Add(connectionEdge);
		}
	}

	private void RunCycleDetection()
	{
		foreach (WebPartVertex value in m_webPartVertices.Values)
		{
			if (value.Color == VertexColor.White && !DFSVisit(value))
			{
				break;
			}
		}
	}

	private bool DFSVisit(WebPartVertex providerWebPartVertex)
	{
		m_numberofNodesVisited++;
		if (m_numberofNodesVisited > m_connectionEdges.Count)
		{
			ULS.SendTraceTag(1731539001u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "We called DFSVisit more than the number of connections. This is a bug.");
			return false;
		}
		providerWebPartVertex.Color = VertexColor.Gray;
		foreach (ConnectionEdge outgoingEdge in providerWebPartVertex.OutgoingEdges)
		{
			if (m_webPartVertices.ContainsKey(outgoingEdge.WebPartConnection.ConsumerID))
			{
				WebPartVertex webPartVertex = m_webPartVertices[outgoingEdge.WebPartConnection.ConsumerID];
				if (webPartVertex.Color == VertexColor.Gray)
				{
					ULS.SendTraceTag(1731539042u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A cycle was detected in connections between Web Parts.");
					outgoingEdge.ToBeDeleted = true;
					m_cyclesDetected = true;
				}
				else if (webPartVertex.Color == VertexColor.White && !DFSVisit(webPartVertex))
				{
					return false;
				}
			}
		}
		providerWebPartVertex.Color = VertexColor.Black;
		return true;
	}
}
