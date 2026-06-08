using System;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class WebStructureSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
		XmlReader xmlReader = importStreamingContext.XmlReader;
		_ = importStreamingContext.Site;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		if (xmlReader.Name == "WebStructure")
		{
			Guid objectId = Guid.Empty;
			bool useShared = false;
			if (xmlReader.MoveToFirstAttribute())
			{
				do
				{
					if (xmlReader.Name == "WebId")
					{
						objectId = new Guid((string)xmlReader.ReadContentAsObject());
					}
					else if (xmlReader.Name == "WebUrl")
					{
						_ = (string)xmlReader.ReadContentAsObject();
					}
					else if (xmlReader.Name == "UseSharedNavigation")
					{
						useShared = (bool)xmlReader.ReadContentAsObject();
					}
				}
				while (xmlReader.MoveToNextAttribute());
				xmlReader.Read();
			}
			if (!xmlReader.IsEmptyElement)
			{
				Guid targetId = importStreamingContext.ObjectManager.GetTargetId(objectId);
				SPWeb web = importStreamingContext.ObjectManager.GetWeb(targetId);
				if (web != null)
				{
					if (!SecurityCheck.OnWebStructureImport(importStreamingContext, web))
					{
						return null;
					}
					if (!importStreamingContext.ObjectManager.WebStructureMap.ContainsKey(web.ID))
					{
						importStreamingContext.ObjectManager.WebStructureMap.Add(web.ID, new ImportObjectManager.WebStructureMapEntry(useShared, xmlReader, objectManager));
					}
				}
			}
			xmlReader.Read();
		}
		return null;
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		InitializeExport(info, context.Context as ExportStreamingContext);
		SPWeb sPWeb = null;
		string bstrNavXml = null;
		sPWeb = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		if (sPWeb == null || !SecurityCheck.OnWebStructureExport(base.ExportContext, sPWeb))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		try
		{
			sPWeb.Request.ExportNavigationXml(sPWeb.Url, out bstrNavXml);
		}
		catch (SPException exception)
		{
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
			exportObject.IgnoreForExport = true;
			return;
		}
		info.AddValue("WebId", sPWeb.ID);
		info.AddValue("WebUrl", sPWeb.ServerRelativeUrl);
		info.AddValue("UseSharedNavigation", sPWeb.Navigation.UseShared);
		info.AddValue("Data", new XmlString(bstrNavXml, XmlStringType.Fragment));
	}
}
