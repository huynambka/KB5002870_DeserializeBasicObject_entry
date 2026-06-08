using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class FileAttachmentFixup : XslDepthFirstWalkingVisitor
{
	internal const string FileAttachmentCollectionCtxName = "fileattachmentcollection";

	internal static XslElement CreateFileAttachmentElement(XslElement element)
	{
		XslElement xslElement = new XslElement(element);
		xslElement.Name = new XmlQualifiedName("div");
		xslElement.LogLocation = element.LogLocation;
		xslElement.NamespaceManager = element.NamespaceManager;
		ProcessAttributes(element, xslElement);
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			xslElement.ChildInstructions.Add(childInstruction);
			childInstruction.ParentNode = xslElement;
		}
		return xslElement;
	}

	internal static void ProcessAttributes(XslElement element, XslElement newElement)
	{
		XslAttribute xslAttribute = null;
		foreach (XslAttribute attribute in element.Attributes)
		{
			if (!attribute.Name.Name.Equals("class"))
			{
				XslAttribute xslAttribute2 = new XslAttribute(newElement);
				xslAttribute2.Name = attribute.Name;
				xslAttribute2.Namespace = attribute.Namespace;
				xslAttribute2.NamespaceManager = attribute.NamespaceManager;
				xslAttribute2.LogLocation = attribute.LogLocation;
				xslAttribute2.SetValue(attribute.GetValue());
				newElement.Attributes.Add(xslAttribute2);
			}
			if (attribute.Name.Name.Equals("disableEditing"))
			{
				xslAttribute = attribute;
			}
		}
		if (xslAttribute != null)
		{
			element.Attributes.Remove(xslAttribute);
		}
	}

	internal override void VisitElement(XslElement element)
	{
		if (element.Name.Name == "span" && element.Attributes.Contains("class", ""))
		{
			XslAttribute xslAttribute = element.Attributes["class", ""];
			if (xslAttribute != null)
			{
				string value = xslAttribute.GetValue();
				if (value.Contains("xdFileAttachment"))
				{
					XslElement xslElement = CreateFileAttachmentElement(element);
					if (element.Attributes.Contains("xctname", "http://schemas.microsoft.com/office/infopath/2003"))
					{
						XslAttribute xslAttribute2 = element.Attributes["xctname", "http://schemas.microsoft.com/office/infopath/2003"];
						xslAttribute2.SetValue("fileattachmentcollection");
					}
					if (AlterBindingOfFileAttachmentLeafControl(xslElement))
					{
						element.ChildInstructions.RemoveAt(0);
						element.ChildInstructions.Add(xslElement);
						xslElement.ParentNode = element;
					}
					return;
				}
			}
		}
		base.VisitElement(element);
	}

	private static bool AlterBindingOfFileAttachmentLeafControl(XslElement element)
	{
		if (element.Attributes.Contains("binding", "http://schemas.microsoft.com/office/infopath/2003"))
		{
			XslAttribute xslAttribute = element.Attributes["binding", "http://schemas.microsoft.com/office/infopath/2003"];
			xslAttribute.SetValue(".");
			return true;
		}
		return false;
	}
}
