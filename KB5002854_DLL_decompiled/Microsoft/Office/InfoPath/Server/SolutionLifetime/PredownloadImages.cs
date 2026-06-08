using System.Collections.Generic;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class PredownloadImages : ISolutionComponent, IBinarySerializable
{
	private List<ServerFile> _images;

	internal List<ServerFile> Images => _images;

	internal PredownloadImages()
	{
		_images = new List<ServerFile>();
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectList(_images, delegate(EnhancedBinaryWriter innerWriter, ServerFile item)
		{
			innerWriter.Write((int)item);
		});
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		reader.ReadObjectList(_images, delegate(EnhancedBinaryReader innerReader, out ServerFile newObject)
		{
			newObject = (ServerFile)innerReader.ReadInt32();
		});
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal void AddImage(ServerFile image)
	{
		if (!_images.Contains(image))
		{
			Images.Add(image);
		}
	}

	internal static void Render(HtmlTextWriter writer, Document document)
	{
		PredownloadImages predownloadImages = document.CurrentView.PredownloadImages;
		foreach (ServerFile image in predownloadImages.Images)
		{
			writer.Write("\n<img src=\"");
			writer.Write(HttpEncodingUtility.HtmlAttributeEncode(UrlManager.GetFilePath(image)));
			writer.Write("\" alt=\"\" style=\"display:none\" />");
		}
	}
}
