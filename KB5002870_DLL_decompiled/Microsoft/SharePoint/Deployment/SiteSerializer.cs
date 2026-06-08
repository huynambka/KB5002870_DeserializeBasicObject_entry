using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class SiteSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603060u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		UpdateUserCustomActions("UserCustomActions", base.ImportObjectManager.Site, base.InfoHelper, context, selector);
		return null;
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		SPSite site = exportStreamingContext.Site;
		info.AddValue("Id", site.ID);
		info.AddValue("UserCustomActions", site.UserCustomActions, typeof(SPUserCustomActionCollection));
	}

	private static void UpdateUserCustomActions(string tagUserCustomActions, SPSite site, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		if (string.IsNullOrEmpty(tagUserCustomActions))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603061u, ULSCat.msoulscat_WSS_Topology, "tagUserCustomActions", typeof(ArgumentNullException));
		}
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603062u, ULSCat.msoulscat_WSS_Topology, "site", typeof(ArgumentNullException));
		}
		if (infoHelper == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603063u, ULSCat.msoulscat_WSS_Topology, "infoHelper", typeof(ArgumentNullException));
		}
		if (!infoHelper.Contains(tagUserCustomActions))
		{
			return;
		}
		string s = infoHelper.Info.GetString(tagUserCustomActions);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		UserCustomActionSerializer userCustomActionSerializer = new UserCustomActionSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("UserCustomAction", value);
			userCustomActionSerializer.SetObjectData(site, serializationInfo, context, selector);
		}
	}
}
