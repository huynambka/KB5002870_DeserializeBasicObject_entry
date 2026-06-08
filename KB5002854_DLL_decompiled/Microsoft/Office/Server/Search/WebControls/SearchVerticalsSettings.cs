using System;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

public class SearchVerticalsSettings
{
	public bool Inherit { get; set; }

	public SearchVerticalsSettings()
	{
		Inherit = false;
	}

	public SearchVerticalsSettings(bool inherit)
	{
		Inherit = inherit;
	}

	public string Serialize()
	{
		return new JavaScriptSerializer().Serialize(this);
	}

	public static SearchVerticalsSettings Deserialize(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		try
		{
			return new JavaScriptSerializer().Deserialize<SearchVerticalsSettings>(str);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19445254u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Error deserializing SearchVerticalsSettings from value '{0}': {1}", str, ex);
			return null;
		}
	}
}
