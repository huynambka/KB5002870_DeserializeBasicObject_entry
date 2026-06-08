using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public enum DirectionAction
{
	Other,
	Depart,
	Arrive,
	TurnLeft,
	TurnRight,
	BearLeft,
	BearRight,
	Merge,
	Continue,
	TurnBack,
	TakeRoundabout,
	ConstructionDelay,
	ConstructionStop,
	NameChange,
	LeftLeft,
	LeftRight,
	RightLeft,
	RightRight,
	TakeRamp,
	TakeRampLeft,
	TakeRampRight,
	KeepStraight,
	KeepLeft,
	KeepRight
}
