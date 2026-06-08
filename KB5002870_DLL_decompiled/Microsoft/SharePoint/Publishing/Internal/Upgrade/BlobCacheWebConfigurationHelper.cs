using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

internal class BlobCacheWebConfigurationHelper : WebConfigurationHelper
{
	internal XmlNode blobCacheNode;

	internal string Enabled
	{
		get
		{
			return GetAttribute("enabled");
		}
		set
		{
			SetAttribute("enabled", value);
		}
	}

	internal string Location
	{
		get
		{
			return GetAttribute("location");
		}
		set
		{
			SetAttribute("location", value);
		}
	}

	internal string Path
	{
		get
		{
			return GetAttribute("path");
		}
		set
		{
			SetAttribute("path", value);
		}
	}

	internal string MaxSize
	{
		get
		{
			return GetAttribute("maxSize");
		}
		set
		{
			SetAttribute("maxSize", value);
		}
	}

	internal string ChangeCheckInterval
	{
		get
		{
			return GetAttribute("changeCheckInterval");
		}
		set
		{
			SetAttribute("changeCheckInterval", value);
		}
	}

	internal string PolicyCheckInterval
	{
		get
		{
			return GetAttribute("policyCheckInterval");
		}
		set
		{
			SetAttribute("policyCheckInterval", value);
		}
	}

	internal string WriteIndexInterval
	{
		get
		{
			return GetAttribute("writeIndexInterval");
		}
		set
		{
			SetAttribute("writeIndexInterval", value);
		}
	}

	internal string MaxAge
	{
		get
		{
			return GetAttribute("max-age");
		}
		set
		{
			SetAttribute("max-age", value);
		}
	}

	public BlobCacheWebConfigurationHelper(SPWebApplication webApp)
		: base(webApp)
	{
		blobCacheNode = BlobCache.GetBlobCacheNodeFromWebConfig(base.WebConfigurationXml);
	}

	private string GetAttribute(string attributeName)
	{
		string result = string.Empty;
		if (blobCacheNode.Attributes[attributeName] != null)
		{
			result = blobCacheNode.Attributes[attributeName].Value;
		}
		return result;
	}

	private void SetAttribute(string attributeName, string attributeValue)
	{
		if (blobCacheNode.Attributes[attributeName] != null)
		{
			blobCacheNode.Attributes[attributeName].Value = attributeValue;
			return;
		}
		XmlAttribute xmlAttribute = base.WebConfigurationXml.CreateAttribute(attributeName);
		xmlAttribute.Value = attributeValue;
		blobCacheNode.Attributes.Append(xmlAttribute);
	}
}
