using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.3.0")]
internal class EnsureImageParserAdded : SPWebServiceAction
{
	public override string Description => "Ensure new image parser is registered";

	public override void Upgrade()
	{
		string[] array = new string[13]
		{
			"gif", "jpeg", "jpg", "jpe", "jfif", "bmp", "dib", "png", "tif", "tiff",
			"ico", "wdp", "hdp"
		};
		try
		{
			SPWebService webService = base.WebService;
			base.Log.InfoTag(2458631u, "Registering new parseable image extensions for WebService: " + webService.Name + " ...\n");
			string[] array2 = array;
			foreach (string text in array2)
			{
				SPDocumentParser value = new SPDocumentParser("SharePoint.SPDocumentParser.ImageParser", text);
				webService.PluggableParsers.Add(text, value);
			}
			base.Log.InfoTag(2458632u, "\tCommitting new info to DB...\n");
			webService.Update();
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2458633u, "\tAn error occurred: " + ex.Message);
		}
	}
}
