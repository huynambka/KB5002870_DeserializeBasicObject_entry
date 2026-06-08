using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Segment
{
	private Waypoint waypointField;

	private Direction[] directionsField;

	private long tripTimeField;

	private long drivingTimeField;

	private double distanceField;

	private MapViewRepresentations viewField;

	public Waypoint Waypoint
	{
		get
		{
			return waypointField;
		}
		set
		{
			waypointField = value;
		}
	}

	public Direction[] Directions
	{
		get
		{
			return directionsField;
		}
		set
		{
			directionsField = value;
		}
	}

	public long TripTime
	{
		get
		{
			return tripTimeField;
		}
		set
		{
			tripTimeField = value;
		}
	}

	public long DrivingTime
	{
		get
		{
			return drivingTimeField;
		}
		set
		{
			drivingTimeField = value;
		}
	}

	public double Distance
	{
		get
		{
			return distanceField;
		}
		set
		{
			distanceField = value;
		}
	}

	public MapViewRepresentations View
	{
		get
		{
			return viewField;
		}
		set
		{
			viewField = value;
		}
	}
}
