using System;
using System.IO;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class InlinePicture : PictureControl
{
	private enum RenderMode
	{
		None,
		Normal,
		ReadOnly,
		Disabled
	}

	internal static ControlManifest InlinePictureControlManifest = ControlManifest.GetControlManifest("InlinePicture");

	internal override ControlManifest ControlManifest => InlinePictureControlManifest;

	internal InlinePicture(Solution solution, XslElement element)
		: base(solution, element)
	{
	}

	protected override string GenerateValueForProcessing(ControlViewData controlViewData)
	{
		if (GetAttachmentInfo(controlViewData.SelectedValue, out var _))
		{
			return "FileData";
		}
		return string.Empty;
	}

	internal override ControlViewData GetControlViewData(XPathNavigator context, IRenderContext renderContext)
	{
		ControlViewData controlViewData = base.GetControlViewData(context, renderContext);
		if (string.IsNullOrEmpty(controlViewData.UnformattedValue))
		{
			controlViewData.UnformattedValue = "";
			controlViewData.FormattedValue = "";
		}
		else
		{
			controlViewData.UnformattedValue = "FileData";
			controlViewData.FormattedValue = "FileData";
		}
		return controlViewData;
	}

	protected override void RenderClientViewDataLeafContent(XPathNavigator context, IRenderContext renderContext, ControlViewData controlViewData, ScriptWriter writer)
	{
		Document document = renderContext as Document;
		RenderMode renderMode = RenderMode.None;
		bool flag = false;
		string value = string.Empty;
		if (document != null)
		{
			renderMode = ((!ReadOnly(renderContext)) ? RenderMode.Normal : RenderMode.ReadOnly);
			XPathNodeIterator xPathNodeIterator = context.Select(base.SnippetElement.BindingXPath.ExpressionClone);
			if (xPathNodeIterator != null && xPathNodeIterator.MoveNext())
			{
				flag = GetAttachmentInfo(xPathNodeIterator.Current, out var Base64DataId);
				if (flag)
				{
					DocumentChildState.StateInfo stateInfo = DocumentChildState.GetStateInfo(document, Base64DataId.AsString());
					if (stateInfo == null)
					{
						flag = false;
					}
					else
					{
						Base64DataStorage.Base64DataItem item = document.Base64DataStorage.GetItem(Base64DataId);
						value = StreamUtils.SerializeObjectsToString(delegate(EnhancedBinaryWriter binaryWriter)
						{
							binaryWriter.Write(item);
							binaryWriter.Write(stateInfo);
						});
					}
				}
			}
		}
		else
		{
			renderMode = RenderMode.Normal;
		}
		writer.WriteStartArray();
		XmlToEdit.FileAttachmentAction fileAttachmentAction = XmlToEdit.FileAttachmentAction.None;
		if (base.SnippetElement.XmlToEdit.Length == 1)
		{
			fileAttachmentAction = base.SnippetElement.XmlToEdit[0].FileAttachmentActions;
		}
		writer.WriteValue(renderMode.ToString());
		writer.WriteValue(renderMode != RenderMode.Disabled && (fileAttachmentAction & XmlToEdit.FileAttachmentAction.AllowAttach) == 0 && !base.DisableEditing);
		writer.WriteValue(renderMode != RenderMode.Disabled && (fileAttachmentAction & XmlToEdit.FileAttachmentAction.AllowRemove) == 0 && !base.DisableEditing);
		writer.WriteValue(flag);
		writer.WriteValue(value);
		writer.WriteEndArray();
	}

	internal static bool GetAttachmentInfo(XPathNavigator node, out Base64SerializationId Base64DataId)
	{
		Base64DataId = null;
		InfoPathNodeMetadata infoPathNodeMetadata = ((!(node is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
		if (infoPathNodeMetadata != null && infoPathNodeMetadata.HasBase64DataId)
		{
			Base64DataId = infoPathNodeMetadata.Base64DataId;
			return true;
		}
		return false;
	}

	internal static bool ReadInfoFromStream(BinaryWriter fileDataStream, Stream stream)
	{
		try
		{
			using (new BinaryReader(stream))
			{
				StreamUtils.CopyBinaryStream(stream, fileDataStream.BaseStream);
			}
			return true;
		}
		catch (EndOfStreamException)
		{
			ULS.ShipAssertTag(1819963445u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected EndOfStream exception while reading inline picture.");
		}
		catch (FormatException)
		{
			ULS.ShipAssertTag(1819963446u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected FormatException while reading inline picture.");
		}
		catch (InvalidDataException)
		{
			ULS.ShipAssertTag(1819963447u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected InvalidDataException while reading inline picture.");
		}
		return false;
	}

	internal override bool SetAttachment(byte[] fileBuffer, string fileName, XPathNavigator node)
	{
		string value = Convert.ToBase64String(fileBuffer);
		node.SetValue(value);
		return true;
	}

	internal override bool HasBase64Data()
	{
		return true;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		InlinePicture inlinePicture = new InlinePicture(solution, element);
		inlinePicture.Initialize(element, currentView, solution);
		return inlinePicture;
	}
}
