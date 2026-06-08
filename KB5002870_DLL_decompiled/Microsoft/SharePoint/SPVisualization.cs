using System;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "E19FE976-FCF7-4E2B-A738-AE521F941767", ValueObject = true, IsBeta = true, Name = "Visualization")]
internal class SPVisualization
{
	[ClientCallable]
	public SPVisualizationType VisualizationType { get; set; }

	[ClientCallable]
	public SPVisualizationAppInfo VisualizationAppInfo { get; set; }

	[ClientCallable]
	public SPVisualizationStyleSet SmallScreen { get; set; }

	[ClientCallable]
	public SPVisualizationStyleSet MediumScreen { get; set; }

	[ClientCallable]
	public SPVisualizationStyleSet DefaultScreen { get; set; }

	[ClientCallable]
	public SPVisualizationStyleSet DetailView { get; set; }

	public override string ToString()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(this);
	}

	internal static SPVisualization FromString(string serialized)
	{
		if (serialized == null)
		{
			return null;
		}
		SPVisualization sPVisualization = null;
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<SPVisualization>(serialized);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(17642240u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPVisualization.FromString: Invalid JSON. Should be serialized SPVisualization Instance: {0}", ex.ToString());
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(17642241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPVisualization.FromString: Invalid metadata: {0}", ex2.ToString());
		}
		return null;
	}
}
