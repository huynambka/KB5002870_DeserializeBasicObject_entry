using System;
using System.Xml;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003431 RID: 13361
	internal class CollabVectorClockXmlBuilder : XmlBuilderBase<CollabVectorClockResult>
	{
		// Token: 0x0601F2BD RID: 127677 RVA: 0x00AB879F File Offset: 0x00AB699F
		internal CollabVectorClockXmlBuilder()
		{
			this._syncXmlBuilder = new SyncXmlBuilder();
		}

		// Token: 0x0601F2BE RID: 127678 RVA: 0x00AB87B4 File Offset: 0x00AB69B4
		protected override XmlDocument BuildXml(CollabVectorClockResult collabVectorClockResult)
		{
			XmlDocument xmlDocument = this._syncXmlBuilder.BuildXmlDocument(collabVectorClockResult);
			XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("Document");
			XmlElement xmlElement2 = SyncUtils.AddChildElement(xmlDocument, xmlElement, "officecollab.xschema.storage.live.com", null, false);
			SyncUtils.AddChildElement(xmlDocument, xmlElement2, "ClockVectorVersion", "1", false);
			SyncUtils.AddChildElement(xmlDocument, xmlElement2, "ClockVector", collabVectorClockResult.CollabVectorClock, false);
			return xmlDocument;
		}

		// Token: 0x04019A76 RID: 105078
		private readonly SyncXmlBuilder _syncXmlBuilder;
	}
}
