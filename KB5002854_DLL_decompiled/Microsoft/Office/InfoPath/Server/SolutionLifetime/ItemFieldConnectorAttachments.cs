using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorAttachments : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		DataAdapterSharepointListQuery.AttachmentCollection attachments = listItem.GetAttachments();
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		if (attachments != null)
		{
			for (int i = 0; i < attachments.Count; i++)
			{
				string path = attachments[i];
				string value = Path.Combine(attachments.UrlPrefix, path);
				resultWriter.WriteStartElement(string.Empty, "attachmentURL", string.Empty);
				resultWriter.WriteValue(value);
				resultWriter.WriteEndElement();
			}
		}
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			DeleteFilesFromSPAttachmentCollection(listItem, node);
			AddFilesToSPAttachmentCollection(listItem, node, document);
		}
	}

	private static void AddFilesToSPAttachmentCollection(SPListItem listItem, XPathNavigator node, Document document)
	{
		//IL_00c3: Expected O, but got Unknown
		byte[] array = null;
		XPathNodeIterator xPathNodeIterator = node.Select("attachmentURL");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string text = null;
			bool flag = false;
			InfoPathNodeMetadata infoPathNodeMetadata = ((!(item is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
			if (infoPathNodeMetadata != null)
			{
				flag = infoPathNodeMetadata.SPFileAttachmentIsServerUrl;
				text = infoPathNodeMetadata.SPFileAttachmentSessionStateKey;
			}
			if (flag)
			{
				continue;
			}
			string value = item.Value;
			string fileName = Path.GetFileName(value);
			if (text == null)
			{
				ULS.SendTraceTag(1831955046u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Session State Key should not be null for attached file {0}. Please check that Attachment node was not inserted from the Fields pane as Repeating table or Repeating section.", value);
			}
			else if (!string.IsNullOrEmpty(fileName))
			{
				array = DocumentChildState.GetChildState(document, text);
				if (array == null)
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
				}
				try
				{
					listItem.Attachments.Add(fileName, array);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					string message = fileName + " : " + ((Exception)(object)ex2).Message;
					throw new DataAdapterException(document.Solution.DataAdapters.MainSubmitAdapter, DataAdapterExceptionType.UserReadable, null, message);
				}
			}
		}
	}

	private static void DeleteFilesFromSPAttachmentCollection(SPListItem listItem, XPathNavigator node)
	{
		XPathNavigator xPathNavigator = node.SelectSingleNode("/*[local-name()='myFields']/*[local-name()='trackingData']");
		if (xPathNavigator == null)
		{
			return;
		}
		string xpath = string.Format(CultureInfo.InvariantCulture, "*[local-name()='diffAttachItem' and @ID='{0}']", new object[1] { ((SPItem)listItem).ID });
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(xpath);
		bool recycleBinEnabled = listItem.ParentList.ParentWeb.RecycleBinEnabled;
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string value = item.Value;
			string fileName = Path.GetFileName(value);
			if (recycleBinEnabled)
			{
				listItem.Attachments.Recycle(fileName);
			}
			else
			{
				listItem.Attachments.Delete(fileName);
			}
		}
	}

	internal override bool CanUseInOutputP2P()
	{
		return false;
	}

	internal override bool CanUseInInputP2P()
	{
		return false;
	}
}
