using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Direction
{
	private LatLong latLongField;

	private DirectionType directionTypeField;

	private DirectionAction actionField;

	private float bearingOutOfTurnField;

	private float bearingIntoTurnField;

	private long durationField;

	private double distanceField;

	private string towardsField;

	private string instructionField;

	private string formattedInstructionField;

	private int id;

	private MapViewRepresentations viewField;

	public LatLong LatLong
	{
		get
		{
			return latLongField;
		}
		set
		{
			latLongField = value;
		}
	}

	public DirectionType DirectionType
	{
		get
		{
			return directionTypeField;
		}
		set
		{
			directionTypeField = value;
		}
	}

	public DirectionAction Action
	{
		get
		{
			return actionField;
		}
		set
		{
			actionField = value;
		}
	}

	public float BearingOutOfTurn
	{
		get
		{
			return bearingOutOfTurnField;
		}
		set
		{
			bearingOutOfTurnField = value;
		}
	}

	public float BearingIntoTurn
	{
		get
		{
			return bearingIntoTurnField;
		}
		set
		{
			bearingIntoTurnField = value;
		}
	}

	public long Duration
	{
		get
		{
			return durationField;
		}
		set
		{
			durationField = value;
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

	public string Towards
	{
		get
		{
			return towardsField;
		}
		set
		{
			towardsField = value;
		}
	}

	public string Instruction
	{
		get
		{
			return instructionField;
		}
		set
		{
			instructionField = value;
		}
	}

	public string FormattedInstruction
	{
		get
		{
			return formattedInstructionField;
		}
		set
		{
			formattedInstructionField = value;
		}
	}

	public int ID
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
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
