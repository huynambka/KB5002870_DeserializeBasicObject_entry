using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class Connects
{
	private readonly List<Connect> connectList;

	private readonly HashSet<long> connectedShapes;

	public int Count => connectList.Count;

	public Connect this[int index] => connectList[index];

	private Connects()
	{
		connectList = new List<Connect>();
		connectedShapes = new HashSet<long>();
	}

	public static Connects Create()
	{
		return new Connects();
	}

	public bool IsConnected(long shapeID)
	{
		return connectedShapes.Contains(shapeID);
	}

	public void Add(Connect connect)
	{
		connectList.Add(connect);
		connectedShapes.Add(connect.FromShapeID);
		connectedShapes.Add(connect.ToShapeID);
	}
}
