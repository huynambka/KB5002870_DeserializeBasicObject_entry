using System;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

public class SharedSearchBoxSettings
{
	public bool Inherit { get; set; }

	public string ResultsPageAddress { get; set; }

	public bool ShowNavigation { get; set; }

	public SharedSearchBoxSettings()
	{
		Inherit = true;
		ResultsPageAddress = null;
		ShowNavigation = true;
	}

	public SharedSearchBoxSettings(bool inherit, string resultsPageAddress, bool showNavigation)
	{
		Inherit = inherit;
		ResultsPageAddress = resultsPageAddress;
		ShowNavigation = showNavigation;
	}

	public string Serialize()
	{
		return new JavaScriptSerializer().Serialize(this);
	}

	public static SharedSearchBoxSettings Deserialize(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		try
		{
			return new JavaScriptSerializer().Deserialize<SharedSearchBoxSettings>(str);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4588255u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Error deserializing SharedSearchBoxSettings from value '{0}': {1}", str, ex.GetType());
			return null;
		}
	}
}
