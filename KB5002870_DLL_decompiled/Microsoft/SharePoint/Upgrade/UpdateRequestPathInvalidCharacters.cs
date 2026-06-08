using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class UpdateRequestPathInvalidCharacters : SPWebConfigIisSiteAction
{
	private const string requestPathInvalidCharactersOld = ":,\\,*,?,<,>";

	private const string requestPathInvalidCharactersNew = "\\,*,?,<,>";

	private const string xaRequestPathInvalidCharacter = "requestPathInvalidCharacters";

	private const string httpRuntimeXPath = "configuration/system.web/httpRuntime";

	public override string Description => "Update requestPathInvalidCharacters to allow : in the request ";

	public override void Upgrade()
	{
		UpdateWebConfigFileToAllowColonInRequest();
	}

	private void UpdateWebConfigFileToAllowColonInRequest()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web/httpRuntime");
		if (xmlNode == null)
		{
			return;
		}
		XmlAttribute xmlAttribute = xmlNode.Attributes["requestPathInvalidCharacters"];
		if (xmlAttribute != null)
		{
			string text = xmlAttribute.Value.ToString();
			if (text.Equals(":,\\,*,?,<,>", StringComparison.OrdinalIgnoreCase))
			{
				xmlAttribute.Value = "\\,*,?,<,>";
				base.AppWebConfigModified = true;
			}
		}
	}
}
