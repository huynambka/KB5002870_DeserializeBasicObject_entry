using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Route
{
	private RouteSpecification specificationField;

	private RouteItinerary itineraryField;

	private CalculatedRouteRepresentation calculatedRepresentationField;

	public RouteSpecification Specification
	{
		get
		{
			return specificationField;
		}
		set
		{
			specificationField = value;
		}
	}

	public RouteItinerary Itinerary
	{
		get
		{
			return itineraryField;
		}
		set
		{
			itineraryField = value;
		}
	}

	public CalculatedRouteRepresentation CalculatedRepresentation
	{
		get
		{
			return calculatedRepresentationField;
		}
		set
		{
			calculatedRepresentationField = value;
		}
	}
}
