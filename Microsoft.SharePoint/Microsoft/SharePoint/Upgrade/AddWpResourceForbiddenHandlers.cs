using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003204 RID: 12804
	[TargetSchemaVersion("4.0.21.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class AddWpResourceForbiddenHandlers : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D8D RID: 40333
		// (get) Token: 0x0601E7FE RID: 124926 RVA: 0x00A815E8 File Offset: 0x00A7F7E8
		public override string Description
		{
			get
			{
				return "Adds the forbidden handlers to the system.webServer section of the wpResources web.config";
			}
		}

		// Token: 0x0601E7FF RID: 124927 RVA: 0x00A815F0 File Offset: 0x00A7F7F0
		public override void Upgrade()
		{
			this.EnsureForbiddenHandler("AsaxForbiddenHandler", "*.asax");
			this.EnsureForbiddenHandler("AscxForbiddenHandler", "*.ascx");
			this.EnsureForbiddenHandler("AshxForbiddenHandler", "*.ashx");
			this.EnsureForbiddenHandler("AsmxForbiddenHandler", "*.asmx");
			this.EnsureForbiddenHandler("AspxForbiddenHandler", "*.aspx");
		}

		// Token: 0x0601E800 RID: 124928 RVA: 0x00A81650 File Offset: 0x00A7F850
		private void EnsureForbiddenHandler(string name, string path)
		{
			if (SPAspConfigurationFile.EnsureElement(base.AppWPResourcesWebConfig, AddWpResourceForbiddenHandlers.s_parentNodes, "add", new Dictionary<string, string> { { "name", name } }, new Dictionary<string, string>
			{
				{ "verb", "*" },
				{ "path", path },
				{ "type", "System.Web.HttpForbiddenHandler, System.Web, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" }
			}))
			{
				base.Log.InfoTag(2467225U, string.Format(CultureInfo.InvariantCulture, "Added the {0} handler.", new object[] { name }));
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0401933B RID: 103227
		private const string ForbiddenHandlerType = "System.Web.HttpForbiddenHandler, System.Web, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x0401933C RID: 103228
		private static string[] s_parentNodes = new string[] { "configuration", "system.webServer", "handlers" };
	}
}
