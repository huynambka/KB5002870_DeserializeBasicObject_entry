using System;
using System.IO;
using System.Web;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventSharePointFileAttachmentAdd : Event
{
	private enum Arguments
	{
		ControlId = 0,
		ArgumentCount = 3
	}

	protected string _controlId;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.SharePointFileAttachmentAdd;

	internal override bool ChangesDocument => true;

	internal EventSharePointFileAttachmentAdd()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 0)
		{
			_controlId = argument;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		if (HttpContext.Current == null || HttpContext.Current.Request == null)
		{
			return;
		}
		HttpRequest request = HttpContext.Current.Request;
		if (request.Files == null || request.Files.Count == 0)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentAttachingError));
			return;
		}
		HttpPostedFile httpPostedFile = request.Files["FileAttachmentUpload"];
		if (httpPostedFile == null || httpPostedFile.ContentLength <= 0)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentUploadFileMissingOrZeroByteError));
		}
		else if (EventFileAttachment.ValidateUploadedFile(httpPostedFile.FileName, document))
		{
			if (!ValidateFileSize(httpPostedFile))
			{
				document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentUploadFileSizeError));
			}
			else
			{
				SetAttachment(document, bindingServices, httpPostedFile);
			}
		}
	}

	private void SetAttachment(Document document, BindingServices bindingServices, HttpPostedFile file)
	{
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(_controlId);
		if (snippetElementById == null || !(snippetElementById.BaseControl is SharePointFileAttachmentCollection))
		{
			return;
		}
		SharePointFileAttachmentCollection sharePointFileAttachmentCollection = snippetElementById.BaseControl as SharePointFileAttachmentCollection;
		ParsedXPath parentXPath = sharePointFileAttachmentCollection.ParentXPath;
		string prefix = sharePointFileAttachmentCollection.Prefix;
		string localName = sharePointFileAttachmentCollection.LocalName;
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		XPathNavigator xPathNavigator = nodeById.SelectSingleNode(parentXPath.ExpressionClone);
		if (xPathNavigator == null)
		{
			return;
		}
		string text = file.FileName.Trim();
		string fileName = Path.GetFileName(text);
		if (IsExistingFileName(xPathNavigator, fileName, localName))
		{
			ULS.SendTraceTag(1831892532u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Error adding file {0}. A file already exists in the Attachments collection of this item with the same name", text);
			return;
		}
		xPathNavigator.AppendChildElement(prefix, localName, parentXPath.NamespaceManager.LookupNamespace(prefix), fileName);
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("node()[last()]");
		if (!UpdateMetadataAndAddToSessionState(document, file, xPathNavigator2))
		{
			xPathNavigator2.DeleteSelf();
		}
	}

	private static bool UpdateMetadataAndAddToSessionState(Document document, HttpPostedFile file, XPathNavigator newNode)
	{
		string fileName = file.FileName;
		string fileName2 = Path.GetFileName(fileName);
		byte[] array = null;
		using (Stream stream = file.InputStream)
		{
			array = new byte[stream.Length];
			stream.Read(array, 0, (int)stream.Length);
		}
		if (array != null)
		{
			string text = GenerateSessionStateKey(fileName2);
			InfoPathNodeMetadata infoPathNodeMetadata = ((!(newNode is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
			if (infoPathNodeMetadata != null)
			{
				infoPathNodeMetadata.SPFileAttachmentIsServerUrl = false;
				infoPathNodeMetadata.SPFileAttachmentSessionStateKey = text;
				DocumentChildState.SetChildState(document, text, array);
			}
			return true;
		}
		return false;
	}

	private static string GenerateSessionStateKey(string filename)
	{
		return filename + "_" + Guid.NewGuid().ToString();
	}

	private static bool IsExistingFileName(XPathNavigator attachmentsNode, string newFileName, string attachItemNodeName)
	{
		XPathNodeIterator xPathNodeIterator = attachmentsNode.Select("*[local-name()='" + attachItemNodeName + "']");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string value = item.Value;
			string fileName = Path.GetFileName(value);
			if (fileName.Equals(newFileName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool ValidateFileSize(HttpPostedFile file)
	{
		SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
		double num = (double)file.ContentLength / 1048576.0;
		if (num > (double)webApplication.MaximumFileSize)
		{
			return false;
		}
		return true;
	}
}
