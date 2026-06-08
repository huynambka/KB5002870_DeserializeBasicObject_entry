using System;
using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class AdomdClient : XmlaClient
{
	internal AdomdClient()
	{
	}

	internal override void WriteProperties(IDictionary connectionProperties, IDictionary commandProperties)
	{
		writer.WriteStartElement("Properties");
		writer.WriteStartElement("PropertyList");
		if (connectionProperties != null && connectionProperties.Count > 0)
		{
			foreach (DictionaryEntry connectionProperty in connectionProperties)
			{
				if (connectionProperty.Value != null && (commandProperties == null || commandProperties.Count <= 0 || (connectionProperty.Key is IXmlaPropertyKey && !commandProperties.Contains(connectionProperty.Key)) || (!(connectionProperty.Key is IXmlaPropertyKey) && !commandProperties.Contains(new XmlaPropertyKey((string)connectionProperty.Key, null)))))
				{
					WriteVersionSafeXmlaProperty(connectionProperty);
				}
			}
		}
		if (commandProperties != null && commandProperties.Count > 0)
		{
			foreach (DictionaryEntry commandProperty in commandProperties)
			{
				if (commandProperty.Value != null)
				{
					WriteVersionSafeXmlaProperty(commandProperty);
				}
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	internal override void WriteXmlaProperty(DictionaryEntry entry)
	{
		if (entry.Key is IXmlaPropertyKey)
		{
			IXmlaPropertyKey xmlaPropertyKey = (IXmlaPropertyKey)entry.Key;
			if (entry.Value != null && xmlaPropertyKey.Name != null && xmlaPropertyKey.Name.Length > 0)
			{
				string localName = XmlConvert.EncodeLocalName(xmlaPropertyKey.Name);
				if (xmlaPropertyKey.Namespace == null || xmlaPropertyKey.Namespace.Length == 0)
				{
					writer.WriteElementString(localName, FormattersHelpers.ConvertToXml(entry.Value));
				}
				else
				{
					writer.WriteElementString(localName, xmlaPropertyKey.Namespace, FormattersHelpers.ConvertToXml(entry.Value));
				}
			}
		}
		else
		{
			writer.WriteElementString((string)entry.Key, FormattersHelpers.ConvertToXml(entry.Value));
		}
	}

	private void WriteVersionSafeXmlaProperty(DictionaryEntry propertyEntry)
	{
		if (propertyEntry.Key is IXmlaPropertyKey)
		{
			IXmlaPropertyKey xmlaPropertyKey = (IXmlaPropertyKey)propertyEntry.Key;
			if (IsVersionSafeProperty(xmlaPropertyKey.Name))
			{
				WriteXmlaProperty(propertyEntry);
			}
		}
		else if (IsVersionSafeProperty((string)propertyEntry.Key))
		{
			WriteXmlaProperty(propertyEntry);
		}
	}

	private bool IsVersionSafeProperty(string propertyName)
	{
		if (propertyName.Equals("DbpropMsmdCurrentActivityID", StringComparison.OrdinalIgnoreCase))
		{
			if (base.SupportsCurrentActivityID)
			{
				return true;
			}
		}
		else if (propertyName.Equals("DbpropMsmdRequestID", StringComparison.OrdinalIgnoreCase))
		{
			if (base.SupportsActivityIDAndRequestID)
			{
				return true;
			}
		}
		else if (propertyName.Equals("DbpropMsmdActivityID", StringComparison.OrdinalIgnoreCase))
		{
			if (base.SupportsActivityIDAndRequestID)
			{
				return true;
			}
		}
		else
		{
			if (!propertyName.Equals("DbPropmsmdRequestMemoryLimit", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (!base.ConnectionInfo.IsOnPremFromCloudAccess)
			{
				return true;
			}
		}
		return false;
	}
}
