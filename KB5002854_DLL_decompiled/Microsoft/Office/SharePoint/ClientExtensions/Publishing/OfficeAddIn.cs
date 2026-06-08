using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class OfficeAddIn
{
	private int loadBehavior = 3;

	private string officeApplication;

	private string friendlyName;

	private string description;

	private string keyName;

	public string OfficeApplication
	{
		get
		{
			return officeApplication;
		}
		set
		{
			officeApplication = value;
		}
	}

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			friendlyName = value;
		}
	}

	public string KeyName
	{
		get
		{
			return keyName;
		}
		set
		{
			keyName = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public int LoadBehavior
	{
		get
		{
			return loadBehavior;
		}
		set
		{
			loadBehavior = value;
		}
	}

	public OfficeAddIn(string officeApplication, string friendlyName, string keyName, string description, int loadBehavior)
	{
		if (string.IsNullOrEmpty(officeApplication))
		{
			throw new ArgumentException("officeApplication");
		}
		if (string.IsNullOrEmpty(keyName))
		{
			throw new ArgumentException("keyName");
		}
		if (string.IsNullOrEmpty(friendlyName))
		{
			throw new ArgumentException("friendlyName");
		}
		if (string.IsNullOrEmpty(description))
		{
			throw new ArgumentException("description");
		}
		if (loadBehavior < 0)
		{
			throw new ArgumentException("loadBehavior");
		}
		this.officeApplication = officeApplication;
		this.keyName = keyName;
		this.friendlyName = friendlyName;
		this.description = description;
		this.loadBehavior = loadBehavior;
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstov4", "appAddIn", "urn:schemas-microsoft-com:vsto.v4");
		writer.WriteAttributeString("application", officeApplication);
		writer.WriteAttributeString("loadBehavior", loadBehavior.ToString(CultureInfo.InvariantCulture));
		writer.WriteAttributeString("keyName", keyName);
		writer.WriteElementString("vstov4", "friendlyName", "urn:schemas-microsoft-com:vsto.v4", friendlyName);
		writer.WriteElementString("vstov4", "description", "urn:schemas-microsoft-com:vsto.v4", description);
		writer.WriteEndElement();
	}
}
