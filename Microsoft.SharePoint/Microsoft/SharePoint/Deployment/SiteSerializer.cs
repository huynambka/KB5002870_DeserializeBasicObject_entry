using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017FB RID: 6139
	internal class SiteSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FD8B RID: 64907 RVA: 0x0063CE08 File Offset: 0x0063B008
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603060U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			SiteSerializer.UpdateUserCustomActions("UserCustomActions", base.ImportObjectManager.Site, base.InfoHelper, context, selector);
			return null;
		}

		// Token: 0x0600FD8C RID: 64908 RVA: 0x0063CE68 File Offset: 0x0063B068
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			SPSite site = exportStreamingContext.Site;
			info.AddValue("Id", site.ID);
			info.AddValue("UserCustomActions", site.UserCustomActions, typeof(SPUserCustomActionCollection));
		}

		// Token: 0x0600FD8D RID: 64909 RVA: 0x0063CEBC File Offset: 0x0063B0BC
		private static void UpdateUserCustomActions(string tagUserCustomActions, SPSite site, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
		{
			if (string.IsNullOrEmpty(tagUserCustomActions))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603061U, ULSCat.msoulscat_WSS_Topology, "tagUserCustomActions", typeof(ArgumentNullException));
			}
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603062U, ULSCat.msoulscat_WSS_Topology, "site", typeof(ArgumentNullException));
			}
			if (infoHelper == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603063U, ULSCat.msoulscat_WSS_Topology, "infoHelper", typeof(ArgumentNullException));
			}
			if (infoHelper.Contains(tagUserCustomActions))
			{
				string @string = infoHelper.Info.GetString(tagUserCustomActions);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				UserCustomActionSerializer userCustomActionSerializer = new UserCustomActionSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("UserCustomAction", xmlElement);
					userCustomActionSerializer.SetObjectData(site, serializationInfo, context, selector);
				}
			}
		}
	}
}
