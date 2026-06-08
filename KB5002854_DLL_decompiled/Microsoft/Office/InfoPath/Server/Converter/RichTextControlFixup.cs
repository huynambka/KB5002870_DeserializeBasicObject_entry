using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class RichTextControlFixup : XslDepthFirstWalkingVisitor
{
	internal RichTextControlFixup()
	{
	}

	internal static XslElement CopyRichTextElement(XslElement element)
	{
		XslElement xslElement = new XslElement(element);
		xslElement.Name = new XmlQualifiedName("span");
		xslElement.LogLocation = element.LogLocation;
		xslElement.NamespaceManager = element.NamespaceManager;
		CopyAttributes(element, xslElement);
		foreach (XslInstruction childInstruction in element.ChildInstructions)
		{
			xslElement.ChildInstructions.Add(childInstruction);
		}
		return xslElement;
	}

	internal static void CopyAttributes(XslElement element, XslElement newElement)
	{
		foreach (XslAttribute attribute in element.Attributes)
		{
			XslAttribute xslAttribute = new XslAttribute(newElement);
			xslAttribute.Name = attribute.Name;
			xslAttribute.SetValue(attribute.GetValue());
			List<XslInstruction> list = new List<XslInstruction>();
			foreach (XslInstruction childInstruction in attribute.ChildInstructions)
			{
				if (!(childInstruction is XslText))
				{
					xslAttribute.ChildInstructions.Add(childInstruction);
					if (childInstruction is XslChoose)
					{
						list.Add(childInstruction);
					}
				}
			}
			foreach (XslInstruction item in list)
			{
				attribute.ChildInstructions.Remove(item);
			}
			xslAttribute.Namespace = attribute.Namespace;
			xslAttribute.NamespaceManager = attribute.NamespaceManager;
			newElement.Attributes.Add(xslAttribute);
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
				if (value.Contains("xdRichTextBox"))
				{
					AlterHeight(element);
					DetectAndRemovePlaceHolderText(element);
					DetectAndRemoveGridSettings(element);
					XslElement xslElement = CopyRichTextElement(element);
					if (element.Attributes.Contains("xctname", "http://schemas.microsoft.com/office/infopath/2003"))
					{
						XslAttribute xslAttribute2 = element.Attributes["xctname", "http://schemas.microsoft.com/office/infopath/2003"];
						xslAttribute2.SetValue("RichTextCollection");
					}
					if (AlterBindingOfRichTextLeafControl(xslElement))
					{
						element.ChildInstructions.RemoveAt(0);
						element.ChildInstructions.Add(xslElement);
					}
					return;
				}
			}
		}
		base.VisitElement(element);
	}

	private static void DetectAndRemoveGridSettings(XslElement element)
	{
		if (!(element.ParentNode is XslLiteralElement xslLiteralElement) || !xslLiteralElement.Attributes.Contains("style", string.Empty))
		{
			return;
		}
		XslAttribute xslAttribute = xslLiteralElement.Attributes["style", string.Empty];
		string value = xslAttribute.GetValue();
		int num = value.IndexOf("LAYOUT-GRID", StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			int num2 = value.IndexOf(";", num, StringComparison.OrdinalIgnoreCase);
			if (num2 == -1)
			{
				num2 = value.Length;
			}
			value = value.Remove(num, num2 - num);
			xslAttribute.SetValue(value);
		}
	}

	private static void DetectAndRemovePlaceHolderText(XslElement element)
	{
		XslInstruction[] array = element.ChildInstructions.ToArray();
		XslInstruction[] array2 = array;
		foreach (XslInstruction xslInstruction in array2)
		{
			if (!(xslInstruction is XslChoose xslChoose) || xslChoose.Conditions.Count <= 0)
			{
				continue;
			}
			XslWhen xslWhen = xslChoose.Conditions[0];
			if (xslWhen == null || xslWhen.ChildInstructions.Count <= 0)
			{
				continue;
			}
			XslAttribute xslAttribute = xslWhen.ChildInstructions[0] as XslAttribute;
			if (!(xslAttribute.Name.Name == "ghosted") || !(xslAttribute.Name.Namespace == "http://schemas.microsoft.com/office/infopath/2003"))
			{
				continue;
			}
			XslOtherwise otherwise = xslChoose.Otherwise;
			if (otherwise == null || otherwise.ChildInstructions.Count <= 0 || !(otherwise.ChildInstructions[0] is XslCopyOf xslCopyOf))
			{
				continue;
			}
			XslCopyOf xslCopyOf2 = new XslCopyOf(element);
			xslCopyOf2.SelectXPath = xslCopyOf.SelectXPath;
			int index = element.ChildInstructions.IndexOf(xslChoose);
			element.ChildInstructions.Remove(xslChoose);
			element.ChildInstructions.Insert(index, xslCopyOf2);
			if (element.Attributes.Contains("style", ""))
			{
				string value = element.Attributes["style", ""].GetValue();
				string text = "overflow-x: visible";
				int num = value.IndexOf(text, StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					value = value.Remove(num, text.Length).Trim();
					element.Attributes["style", ""].SetValue(value);
				}
			}
			break;
		}
	}

	private static void AlterHeight(XslElement element)
	{
		if (element.Attributes.Contains("style", ""))
		{
			string value = element.Attributes["style", ""].GetValue();
			if (!value.ToUpperInvariant().Contains("height".ToUpperInvariant()))
			{
				value += "; height: 18px;";
				element.Attributes["style", ""].SetValue(value);
			}
		}
		else
		{
			XslAttribute xslAttribute = new XslAttribute(element);
			xslAttribute.Name = new XmlQualifiedName("style");
			xslAttribute.SetValue("height: 18px");
			element.Attributes.Add(xslAttribute);
		}
	}

	private static bool AlterBindingOfRichTextLeafControl(XslElement element)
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
