using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200322B RID: 12843
	[TargetSchemaVersion("16.0.26.2", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class UpdateCompilationSettingsConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB6 RID: 40374
		// (get) Token: 0x0601E892 RID: 125074 RVA: 0x00A8400E File Offset: 0x00A8220E
		public override string Description
		{
			get
			{
				return "Add controlBuilderInterceptorType in compilation";
			}
		}

		// Token: 0x0601E893 RID: 125075 RVA: 0x00A84018 File Offset: 0x00A82218
		public override void Upgrade()
		{
			base.Log.InfoTag(593298145U, string.Format(CultureInfo.InvariantCulture, this.Description + " {0}", new object[] { base.AppWebConfigPath }));
			if (this.PerformUpgrade())
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E894 RID: 125076 RVA: 0x00A84070 File Offset: 0x00A82270
		public bool PerformUpgrade()
		{
			bool flag = false;
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web/compilation");
			if (xmlNode != null)
			{
				if (xmlNode.Attributes["controlBuilderInterceptorType"] == null)
				{
					XmlAttribute xmlAttribute = base.AppWebConfig.CreateAttribute("controlBuilderInterceptorType");
					xmlAttribute.Value = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.ApplicationRuntime.SPPageControlBuilderInterceptor, Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSCurrentStartBuildVersion.ToString(),
						"71e9bce111e9429c"
					});
					xmlNode.Attributes.Append(xmlAttribute);
					flag = true;
				}
				else
				{
					base.Log.InfoTag(593298144U, "Control Builder Interceptor Type already existed");
				}
			}
			else
			{
				base.Log.InfoTag(593298143U, "Compilation node does not exist so control builder interceptor type not added");
			}
			return flag;
		}
	}
}
