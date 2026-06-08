using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonMenuItem : IComparable<SPRibbonMenuItem>
{
	private string m_Text;

	private SPRibbonCommand m_Command;

	private string m_ImageUrl;

	public SPRibbonCommand Command => m_Command;

	public string Text => m_Text;

	public string ImageUrl => m_ImageUrl;

	public SPRibbonMenuItem(string text, SPRibbonCommand command, string imageUrl)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		m_Text = text;
		m_Command = command;
		m_ImageUrl = imageUrl;
	}

	internal void Render(XmlWriter writer, string menuItemId)
	{
		writer.WriteStartElement("Button");
		writer.WriteAttributeString("Id", menuItemId);
		writer.WriteAttributeString("Command", m_Command.Id);
		writer.WriteAttributeString("LabelText", m_Text);
		if (!string.IsNullOrEmpty(m_ImageUrl))
		{
			writer.WriteAttributeString("Image16by16", m_ImageUrl);
		}
		writer.WriteEndElement();
	}

	int IComparable<SPRibbonMenuItem>.CompareTo(SPRibbonMenuItem other)
	{
		return m_Text.CompareTo(other.m_Text);
	}
}
