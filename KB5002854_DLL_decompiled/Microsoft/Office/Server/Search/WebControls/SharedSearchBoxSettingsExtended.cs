using System;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

public class SharedSearchBoxSettingsExtended : SharedSearchBoxSettings
{
	public bool FurtherSharedSearchBoxSettingsCheckNeeded { get; set; }

	public new static SharedSearchBoxSettingsExtended Deserialize(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		try
		{
			return new JavaScriptSerializer().Deserialize<SharedSearchBoxSettingsExtended>(str);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1922390u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Error deserializing SharedSearchBoxSettings from value '{0}': {1}", str, ex.GetType());
			return null;
		}
	}
}
