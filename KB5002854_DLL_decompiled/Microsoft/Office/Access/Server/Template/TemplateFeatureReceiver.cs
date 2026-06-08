using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server.Template;

[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TemplateFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (properties == null)
		{
			ULS.SendTraceTag(1647654758u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "TemplateFeatureReceiver.FeatureActivated: Invalid properties.");
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		SPWeb val = (SPWeb)feature.Parent;
		SPFeaturePropertyCollection properties2 = feature.Properties;
		Guid guid = new Guid(properties2["AccSrvTemplateFeatureId"].Value);
		SPFeatureDefinition val2 = val.Site.FeatureDefinitions[guid];
		string value = properties2["AccSrvTemplateFileName"].Value;
		using Stream stream = val2.GetFile("template.accdt");
		ApplicationCreator.Create(val, stream, value, isUploadedTemplate: true);
	}
}
