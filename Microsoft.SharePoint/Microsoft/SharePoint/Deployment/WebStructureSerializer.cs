using System;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B5 RID: 6325
	internal class WebStructureSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x06010016 RID: 65558 RVA: 0x00650390 File Offset: 0x0064E590
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
			XmlReader xmlReader = importStreamingContext.XmlReader;
			SPSite site = importStreamingContext.Site;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			if (xmlReader.Name == "WebStructure")
			{
				Guid empty = Guid.Empty;
				bool flag = false;
				if (xmlReader.MoveToFirstAttribute())
				{
					do
					{
						if (xmlReader.Name == "WebId")
						{
							empty = new Guid((string)xmlReader.ReadContentAsObject());
						}
						else if (xmlReader.Name == "WebUrl")
						{
							string text = (string)xmlReader.ReadContentAsObject();
						}
						else if (xmlReader.Name == "UseSharedNavigation")
						{
							flag = (bool)xmlReader.ReadContentAsObject();
						}
					}
					while (xmlReader.MoveToNextAttribute());
					xmlReader.Read();
				}
				if (!xmlReader.IsEmptyElement)
				{
					Guid targetId = importStreamingContext.ObjectManager.GetTargetId(empty);
					SPWeb web = importStreamingContext.ObjectManager.GetWeb(targetId);
					if (web != null)
					{
						if (!SecurityCheck.OnWebStructureImport(importStreamingContext, web))
						{
							return null;
						}
						if (!importStreamingContext.ObjectManager.WebStructureMap.ContainsKey(web.ID))
						{
							importStreamingContext.ObjectManager.WebStructureMap.Add(web.ID, new ImportObjectManager.WebStructureMapEntry(flag, xmlReader, objectManager));
						}
					}
				}
				xmlReader.Read();
			}
			return null;
		}

		// Token: 0x06010017 RID: 65559 RVA: 0x006504D0 File Offset: 0x0064E6D0
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			SPWeb spweb = null;
			string text = null;
			spweb = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			if (spweb == null || !SecurityCheck.OnWebStructureExport(base.ExportContext, spweb))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			try
			{
				spweb.Request.ExportNavigationXml(spweb.Url, out text);
			}
			catch (SPException ex)
			{
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
				exportObject.IgnoreForExport = true;
				return;
			}
			info.AddValue("WebId", spweb.ID);
			info.AddValue("WebUrl", spweb.ServerRelativeUrl);
			info.AddValue("UseSharedNavigation", spweb.Navigation.UseShared);
			info.AddValue("Data", new XmlString(text, XmlStringType.Fragment));
		}
	}
}
