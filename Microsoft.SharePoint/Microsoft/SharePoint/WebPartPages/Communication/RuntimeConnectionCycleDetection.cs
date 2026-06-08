using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D8F RID: 11663
	internal class RuntimeConnectionCycleDetection
	{
		// Token: 0x0601C4A0 RID: 115872 RVA: 0x009A2D8E File Offset: 0x009A0F8E
		internal RuntimeConnectionCycleDetection(List<SPWebPartConnection> connectionsToActivate)
		{
			this.m_connectionsToActivate = connectionsToActivate;
			this.m_connectionEdges = new List<RuntimeConnectionCycleDetection.ConnectionEdge>();
			this.m_webPartVertices = new Dictionary<string, RuntimeConnectionCycleDetection.WebPartVertex>(StringComparer.OrdinalIgnoreCase);
			this.BuildAdjacencyListFromConnections();
		}

		// Token: 0x0601C4A1 RID: 115873 RVA: 0x009A2DBE File Offset: 0x009A0FBE
		internal void ThrowIfCyclePresent()
		{
			this.RunCycleDetection();
			if (this.m_cyclesDetected)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ConnectionCycleDetected"));
			}
		}

		// Token: 0x0601C4A2 RID: 115874 RVA: 0x009A2DE0 File Offset: 0x009A0FE0
		private void BuildAdjacencyListFromConnections()
		{
			foreach (SPWebPartConnection spwebPartConnection in this.m_connectionsToActivate)
			{
				RuntimeConnectionCycleDetection.ConnectionEdge connectionEdge = new RuntimeConnectionCycleDetection.ConnectionEdge();
				connectionEdge.ToBeDeleted = false;
				connectionEdge.WebPartConnection = spwebPartConnection;
				this.m_connectionEdges.Add(connectionEdge);
				RuntimeConnectionCycleDetection.WebPartVertex webPartVertex;
				if (!this.m_webPartVertices.ContainsKey(connectionEdge.WebPartConnection.ProviderID))
				{
					webPartVertex = new RuntimeConnectionCycleDetection.WebPartVertex();
					this.m_webPartVertices.Add(connectionEdge.WebPartConnection.ProviderID, webPartVertex);
				}
				else
				{
					webPartVertex = this.m_webPartVertices[connectionEdge.WebPartConnection.ProviderID];
				}
				webPartVertex.OutgoingEdges.Add(connectionEdge);
			}
		}

		// Token: 0x0601C4A3 RID: 115875 RVA: 0x009A2EB0 File Offset: 0x009A10B0
		private void RunCycleDetection()
		{
			foreach (RuntimeConnectionCycleDetection.WebPartVertex webPartVertex in this.m_webPartVertices.Values)
			{
				if (webPartVertex.Color == RuntimeConnectionCycleDetection.VertexColor.White)
				{
					bool flag = this.DFSVisit(webPartVertex);
					if (!flag)
					{
						break;
					}
				}
			}
		}

		// Token: 0x0601C4A4 RID: 115876 RVA: 0x009A2F14 File Offset: 0x009A1114
		private bool DFSVisit(RuntimeConnectionCycleDetection.WebPartVertex providerWebPartVertex)
		{
			this.m_numberofNodesVisited++;
			if (this.m_numberofNodesVisited > this.m_connectionEdges.Count)
			{
				ULS.SendTraceTag(1731539001U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "We called DFSVisit more than the number of connections. This is a bug.");
				return false;
			}
			providerWebPartVertex.Color = RuntimeConnectionCycleDetection.VertexColor.Gray;
			foreach (RuntimeConnectionCycleDetection.ConnectionEdge connectionEdge in providerWebPartVertex.OutgoingEdges)
			{
				if (this.m_webPartVertices.ContainsKey(connectionEdge.WebPartConnection.ConsumerID))
				{
					RuntimeConnectionCycleDetection.WebPartVertex webPartVertex = this.m_webPartVertices[connectionEdge.WebPartConnection.ConsumerID];
					if (webPartVertex.Color == RuntimeConnectionCycleDetection.VertexColor.Gray)
					{
						ULS.SendTraceTag(1731539042U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A cycle was detected in connections between Web Parts.");
						connectionEdge.ToBeDeleted = true;
						this.m_cyclesDetected = true;
					}
					else if (webPartVertex.Color == RuntimeConnectionCycleDetection.VertexColor.White && !this.DFSVisit(webPartVertex))
					{
						return false;
					}
				}
			}
			providerWebPartVertex.Color = RuntimeConnectionCycleDetection.VertexColor.Black;
			return true;
		}

		// Token: 0x040178B8 RID: 96440
		private List<SPWebPartConnection> m_connectionsToActivate;

		// Token: 0x040178B9 RID: 96441
		private List<RuntimeConnectionCycleDetection.ConnectionEdge> m_connectionEdges;

		// Token: 0x040178BA RID: 96442
		private Dictionary<string, RuntimeConnectionCycleDetection.WebPartVertex> m_webPartVertices;

		// Token: 0x040178BB RID: 96443
		private bool m_cyclesDetected;

		// Token: 0x040178BC RID: 96444
		private int m_numberofNodesVisited;

		// Token: 0x02002D90 RID: 11664
		internal enum VertexColor
		{
			// Token: 0x040178BE RID: 96446
			White,
			// Token: 0x040178BF RID: 96447
			Gray,
			// Token: 0x040178C0 RID: 96448
			Black
		}

		// Token: 0x02002D91 RID: 11665
		internal class WebPartVertex
		{
			// Token: 0x0601C4A5 RID: 115877 RVA: 0x009A3024 File Offset: 0x009A1224
			internal WebPartVertex()
			{
				this.Color = RuntimeConnectionCycleDetection.VertexColor.White;
				this.OutgoingEdges = new List<RuntimeConnectionCycleDetection.ConnectionEdge>();
			}

			// Token: 0x040178C1 RID: 96449
			internal RuntimeConnectionCycleDetection.VertexColor Color;

			// Token: 0x040178C2 RID: 96450
			internal List<RuntimeConnectionCycleDetection.ConnectionEdge> OutgoingEdges;
		}

		// Token: 0x02002D92 RID: 11666
		internal class ConnectionEdge
		{
			// Token: 0x040178C3 RID: 96451
			internal bool ToBeDeleted;

			// Token: 0x040178C4 RID: 96452
			internal SPWebPartConnection WebPartConnection;
		}
	}
}
