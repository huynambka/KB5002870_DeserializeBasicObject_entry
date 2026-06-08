using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal class RemoveVisioMetroFileParserRegistration : SPWebServiceAction
{
	public override string Description => "Remove SPDocumentParser.OfficeParser for Visio Metro files.";

	public override void Upgrade()
	{
		string[] array = new string[6] { "vsdx", "vsdm", "vstx", "vstm", "vssx", "vssm" };
		bool flag = false;
		SPWebService webService = base.WebService;
		base.Log.InfoTag(17842253u, "Unregistering Visio Metro extensions for WebService: " + webService.Name);
		string[] array2 = array;
		foreach (string key in array2)
		{
			if (webService.PluggableParsers.Remove(key))
			{
				flag = true;
			}
		}
		if (flag)
		{
			base.Log.InfoTag(17842254u, "Committing new info to DB");
			webService.Update();
		}
	}
}
