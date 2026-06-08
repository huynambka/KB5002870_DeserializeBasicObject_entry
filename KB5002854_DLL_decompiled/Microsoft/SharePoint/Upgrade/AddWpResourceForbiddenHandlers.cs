using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.21.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class AddWpResourceForbiddenHandlers : SPWebConfigIisSiteAction
{
	private const string ForbiddenHandlerType = "System.Web.HttpForbiddenHandler, System.Web, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

	private static string[] s_parentNodes = new string[3] { "configuration", "system.webServer", "handlers" };

	public override string Description => "Adds the forbidden handlers to the system.webServer section of the wpResources web.config";

	public override void Upgrade()
	{
		EnsureForbiddenHandler("AsaxForbiddenHandler", "*.asax");
		EnsureForbiddenHandler("AscxForbiddenHandler", "*.ascx");
		EnsureForbiddenHandler("AshxForbiddenHandler", "*.ashx");
		EnsureForbiddenHandler("AsmxForbiddenHandler", "*.asmx");
		EnsureForbiddenHandler("AspxForbiddenHandler", "*.aspx");
	}

	private void EnsureForbiddenHandler(string name, string path)
	{
		if (SPAspConfigurationFile.EnsureElement(base.AppWPResourcesWebConfig, s_parentNodes, "add", new Dictionary<string, string> { { "name", name } }, new Dictionary<string, string>
		{
			{ "verb", "*" },
			{ "path", path },
			{ "type", "System.Web.HttpForbiddenHandler, System.Web, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" }
		}))
		{
			base.Log.InfoTag(2467225u, string.Format(CultureInfo.InvariantCulture, "Added the {0} handler.", new object[1] { name }));
			base.AppWebConfigModified = true;
		}
	}
}
