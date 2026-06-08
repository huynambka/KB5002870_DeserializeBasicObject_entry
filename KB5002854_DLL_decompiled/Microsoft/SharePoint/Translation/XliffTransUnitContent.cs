using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class XliffTransUnitContent : XliffElement
{
	internal const string IdXmlName = "id";

	internal int Id { get; private set; }

	internal string TagContent { get; private set; }

	internal ICollection<SgmlAttribute> Attributes { get; private set; }

	internal int AttributeStartPosition { get; private set; }

	internal int AttributeLimPosition { get; private set; }

	internal XliffTransUnitSubElement Parent { get; private set; }

	protected abstract string XliffTagName { get; }

	internal XliffTransUnitContent()
	{
	}

	internal XliffTransUnitContent(int id, string tagContent, int attributeStartPosition = -1, int attributeLimPosition = -1, ICollection<SgmlAttribute> attributes = null)
	{
		Id = id;
		TagContent = tagContent;
		Attributes = ((attributes == null) ? new List<SgmlAttribute>() : attributes);
		AttributeStartPosition = attributeStartPosition;
		AttributeLimPosition = attributeLimPosition;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		throw new InvalidOperationException();
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffTransUnitSubElement);
	}

	internal virtual void Serialize(XmlWriter writer, XliffTransUnitSubElement parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		EnsureValidParent(parent);
		EnsureValidForExport();
		writer.WriteStartElement(XliffTagName);
		writer.WriteStartAttribute("id");
		writer.WriteValue(Id);
		writer.WriteEndAttribute();
		checked
		{
			if (Attributes.Count != 0 && AttributeStartPosition != -1 && AttributeLimPosition != -1)
			{
				writer.WriteString(TagContent.Substring(0, AttributeStartPosition));
				foreach (SgmlAttribute attribute in Attributes)
				{
					if (attribute.IsTranslatable && attribute.ValueStartPosition != -1)
					{
						char c = attribute.Content[attribute.ValueStartPosition];
						bool flag = c == '"' || c == '\'';
						string empty = string.Empty;
						string empty2 = string.Empty;
						if (flag)
						{
							empty = attribute.Content.Substring(0, attribute.ValueStartPosition + 1);
							empty2 = attribute.Content.Substring(attribute.ValueStartPosition + 1, attribute.Content.Length - attribute.ValueStartPosition - 2);
						}
						else
						{
							empty = attribute.Content.Substring(0, attribute.ValueStartPosition);
							empty2 = attribute.Content.Substring(attribute.ValueStartPosition);
						}
						writer.WriteString(empty);
						if (!string.IsNullOrEmpty(empty2) || flag)
						{
							XliffSub xliffSub = new XliffSub(empty2);
							xliffSub.Serialize(writer, this);
							if (flag)
							{
								writer.WriteString(c.ToString());
							}
						}
					}
					else
					{
						writer.WriteString(attribute.Content);
					}
				}
				writer.WriteString(TagContent.Substring(AttributeLimPosition));
			}
			else
			{
				writer.WriteString(TagContent);
			}
			writer.WriteEndElement();
		}
	}

	internal override void EnsureValidForExport()
	{
		if (string.IsNullOrEmpty(TagContent))
		{
			throw new InvalidOperationException();
		}
		if (Id == -1)
		{
			throw new InvalidOperationException();
		}
		if ((AttributeStartPosition == -1 || AttributeLimPosition == -1) && (Attributes == null || Attributes.Count != 0))
		{
			throw new InvalidOperationException();
		}
	}

	internal override bool IsImportable()
	{
		return !string.IsNullOrWhiteSpace(TagContent);
	}

	protected void EnsureValidParent(XliffTransUnitSubElement parent)
	{
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
	}
}
