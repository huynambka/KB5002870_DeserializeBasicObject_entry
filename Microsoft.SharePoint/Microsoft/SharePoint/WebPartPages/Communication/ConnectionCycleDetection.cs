using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D8B RID: 11659
	internal class ConnectionCycleDetection
	{
		// Token: 0x0601C496 RID: 115862 RVA: 0x009A2625 File Offset: 0x009A0825
		internal ConnectionCycleDetection(ConnectionDesigner connectionDesigner)
		{
			this.m_connectionDesigner = connectionDesigner;
			this.m_webPartVertices = new Dictionary<WPCompatibility, ConnectionCycleDetection.WebPartVertex>();
			this.m_groupsToRemove = new List<Pair>();
			this.BuildAdjacencyListFromConnectionDesigner();
		}

		// Token: 0x0601C497 RID: 115863 RVA: 0x009A2650 File Offset: 0x009A0850
		internal void RemoveCyclesInSpecificGroups(Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> affectedGroups)
		{
			foreach (GroupCompatibility groupCompatibility in affectedGroups.Keys)
			{
				foreach (GroupCompatibility groupCompatibility2 in affectedGroups[groupCompatibility].Keys)
				{
					ConnectionCycleDetection.ConnectionEdge connectionEdge = new ConnectionCycleDetection.ConnectionEdge();
					connectionEdge.SourceGroup = groupCompatibility.Group;
					connectionEdge.TargetGroup = groupCompatibility2.Group;
					connectionEdge.TargetWebPart = groupCompatibility2.Parent;
					WPCompatibility parent = groupCompatibility.Parent;
					this.m_webPartVertices[parent].OutgoingEdges.Add(connectionEdge);
					this.RunCycleDetection();
					if (this.m_cycleDetected)
					{
						Pair pair = new Pair();
						pair.First = groupCompatibility;
						pair.Second = groupCompatibility2;
						this.m_groupsToRemove.Add(pair);
					}
					this.m_webPartVertices[parent].OutgoingEdges.Remove(connectionEdge);
					this.ResetCycleDetection();
				}
			}
			if (this.m_groupsToRemove.Count > 0)
			{
				this.RemoveConnectionsFromList();
			}
		}

		// Token: 0x0601C498 RID: 115864 RVA: 0x009A2798 File Offset: 0x009A0998
		internal void RemoveCyclesIfAny()
		{
			foreach (object obj in this.m_connectionDesigner.SPPossibleConnections)
			{
				WPCompatibility wpcompatibility = (WPCompatibility)obj;
				foreach (object obj2 in wpcompatibility.CompatibleGroupHash.Values)
				{
					GroupCompatibility groupCompatibility = (GroupCompatibility)obj2;
					if (groupCompatibility.ConnectionType == ConnectionType.Provider)
					{
						foreach (object obj3 in groupCompatibility.TargetGroupsHash.Values)
						{
							Hashtable hashtable = (Hashtable)obj3;
							foreach (object obj4 in hashtable.Values)
							{
								GroupCompatibility groupCompatibility2 = (GroupCompatibility)obj4;
								if (!groupCompatibility.ConnectedToList.Contains(groupCompatibility2))
								{
									ConnectionCycleDetection.ConnectionEdge connectionEdge = new ConnectionCycleDetection.ConnectionEdge();
									connectionEdge.SourceGroup = groupCompatibility.Group;
									connectionEdge.TargetGroup = groupCompatibility2.Group;
									connectionEdge.TargetWebPart = groupCompatibility2.Parent;
									this.m_webPartVertices[wpcompatibility].OutgoingEdges.Add(connectionEdge);
									this.RunCycleDetection();
									if (this.m_cycleDetected)
									{
										Pair pair = new Pair();
										pair.First = groupCompatibility;
										pair.Second = groupCompatibility2;
										this.m_groupsToRemove.Add(pair);
									}
									this.m_webPartVertices[wpcompatibility].OutgoingEdges.Remove(connectionEdge);
									this.ResetCycleDetection();
								}
							}
						}
					}
				}
			}
			if (this.m_groupsToRemove.Count > 0)
			{
				this.RemoveConnectionsFromList();
			}
		}

		// Token: 0x0601C499 RID: 115865 RVA: 0x009A29E8 File Offset: 0x009A0BE8
		private void BuildAdjacencyListFromConnectionDesigner()
		{
			foreach (object obj in this.m_connectionDesigner.SPPossibleConnections)
			{
				WPCompatibility wpcompatibility = (WPCompatibility)obj;
				this.m_webPartVertices.Add(wpcompatibility, new ConnectionCycleDetection.WebPartVertex());
				foreach (object obj2 in wpcompatibility.CompatibleGroupHash.Values)
				{
					GroupCompatibility groupCompatibility = (GroupCompatibility)obj2;
					if (groupCompatibility.ConnectionType == ConnectionType.Provider)
					{
						foreach (object obj3 in groupCompatibility.ConnectedToList.Keys)
						{
							GroupCompatibility groupCompatibility2 = (GroupCompatibility)obj3;
							ConnectionCycleDetection.ConnectionEdge connectionEdge = new ConnectionCycleDetection.ConnectionEdge();
							connectionEdge.SourceGroup = groupCompatibility.Group;
							connectionEdge.TargetGroup = groupCompatibility2.Group;
							connectionEdge.TargetWebPart = groupCompatibility2.Parent;
							this.m_webPartVertices[wpcompatibility].OutgoingEdges.Add(connectionEdge);
						}
					}
				}
			}
		}

		// Token: 0x0601C49A RID: 115866 RVA: 0x009A2B70 File Offset: 0x009A0D70
		private void RunCycleDetection()
		{
			foreach (WPCompatibility wpcompatibility in this.m_webPartVertices.Keys)
			{
				ConnectionCycleDetection.WebPartVertex webPartVertex = this.m_webPartVertices[wpcompatibility];
				if (webPartVertex.Color == ConnectionCycleDetection.VertexColor.White)
				{
					bool flag = this.DFSVisit(webPartVertex);
					if (!flag)
					{
						break;
					}
				}
			}
		}

		// Token: 0x0601C49B RID: 115867 RVA: 0x009A2BE4 File Offset: 0x009A0DE4
		private void ResetCycleDetection()
		{
			this.m_cycleDetected = false;
			foreach (WPCompatibility wpcompatibility in this.m_webPartVertices.Keys)
			{
				ConnectionCycleDetection.WebPartVertex webPartVertex = this.m_webPartVertices[wpcompatibility];
				webPartVertex.Color = ConnectionCycleDetection.VertexColor.White;
			}
		}

		// Token: 0x0601C49C RID: 115868 RVA: 0x009A2C50 File Offset: 0x009A0E50
		private bool DFSVisit(ConnectionCycleDetection.WebPartVertex providerWebPartVertex)
		{
			providerWebPartVertex.Color = ConnectionCycleDetection.VertexColor.Gray;
			foreach (ConnectionCycleDetection.ConnectionEdge connectionEdge in providerWebPartVertex.OutgoingEdges)
			{
				ConnectionCycleDetection.WebPartVertex webPartVertex = this.m_webPartVertices[connectionEdge.TargetWebPart];
				if (webPartVertex.Color == ConnectionCycleDetection.VertexColor.Gray)
				{
					this.m_cycleDetected = true;
					return false;
				}
				if (webPartVertex.Color == ConnectionCycleDetection.VertexColor.White && !this.DFSVisit(webPartVertex))
				{
					return false;
				}
			}
			providerWebPartVertex.Color = ConnectionCycleDetection.VertexColor.Black;
			return true;
		}

		// Token: 0x0601C49D RID: 115869 RVA: 0x009A2CEC File Offset: 0x009A0EEC
		private void RemoveConnectionsFromList()
		{
			foreach (Pair pair in this.m_groupsToRemove)
			{
				GroupCompatibility groupCompatibility = (GroupCompatibility)pair.First;
				GroupCompatibility groupCompatibility2 = (GroupCompatibility)pair.Second;
				groupCompatibility.CycleCausingTargets.Add(groupCompatibility2, null);
				groupCompatibility2.CycleCausingTargets.Add(groupCompatibility, null);
			}
		}

		// Token: 0x040178AB RID: 96427
		private Dictionary<WPCompatibility, ConnectionCycleDetection.WebPartVertex> m_webPartVertices;

		// Token: 0x040178AC RID: 96428
		private bool m_cycleDetected;

		// Token: 0x040178AD RID: 96429
		private ConnectionDesigner m_connectionDesigner;

		// Token: 0x040178AE RID: 96430
		private List<Pair> m_groupsToRemove;

		// Token: 0x02002D8C RID: 11660
		internal enum VertexColor
		{
			// Token: 0x040178B0 RID: 96432
			White,
			// Token: 0x040178B1 RID: 96433
			Gray,
			// Token: 0x040178B2 RID: 96434
			Black
		}

		// Token: 0x02002D8D RID: 11661
		internal class WebPartVertex
		{
			// Token: 0x0601C49E RID: 115870 RVA: 0x009A2D6C File Offset: 0x009A0F6C
			internal WebPartVertex()
			{
				this.Color = ConnectionCycleDetection.VertexColor.White;
				this.OutgoingEdges = new List<ConnectionCycleDetection.ConnectionEdge>();
			}

			// Token: 0x040178B3 RID: 96435
			internal ConnectionCycleDetection.VertexColor Color;

			// Token: 0x040178B4 RID: 96436
			internal List<ConnectionCycleDetection.ConnectionEdge> OutgoingEdges;
		}

		// Token: 0x02002D8E RID: 11662
		internal class ConnectionEdge
		{
			// Token: 0x040178B5 RID: 96437
			internal InterfaceGroup SourceGroup;

			// Token: 0x040178B6 RID: 96438
			internal InterfaceGroup TargetGroup;

			// Token: 0x040178B7 RID: 96439
			internal WPCompatibility TargetWebPart;
		}
	}
}
