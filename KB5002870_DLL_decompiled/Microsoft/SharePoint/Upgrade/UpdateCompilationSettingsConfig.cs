using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.2", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class UpdateCompilationSettingsConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Add controlBuilderInterceptorType in compilation";

	public override void Upgrade()
	{
		base.Log.InfoTag(593298145u, string.Format(CultureInfo.InvariantCulture, Description + " {0}", new object[1] { base.AppWebConfigPath }));
		if (PerformUpgrade())
		{
			base.AppWebConfigModified = true;
		}
	}

	public bool PerformUpgrade()
	{
		bool result = false;
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web/compilation");
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["controlBuilderInterceptorType"];
			if (xmlAttribute == null)
			{
				xmlAttribute = base.AppWebConfig.CreateAttribute("controlBuilderInterceptorType");
				xmlAttribute.Value = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.ApplicationRuntime.SPPageControlBuilderInterceptor, Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSCurrentStartBuildVersion.ToString(),
					"71e9bce111e9429c"
				});
				xmlNode.Attributes.Append(xmlAttribute);
				result = true;
			}
			else
			{
				base.Log.InfoTag(593298144u, "Control Builder Interceptor Type already existed");
			}
		}
		else
		{
			base.Log.InfoTag(593298143u, "Compilation node does not exist so control builder interceptor type not added");
		}
		return result;
	}
}
