using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataSourceHost : DataSource
{
	private DataConnectionCollectionHost _dataAdaptersWrapper;

	private DataObject _dataObject;

	public override string Name => _dataObject.Name;

	public override bool ReadOnly => _dataObject.Xml.IsReadOnly;

	public override DataConnection QueryConnection
	{
		get
		{
			XmlFormHost.EnsureDocumentIsNotHostRestricted(_dataObject.Document);
			DataAdapter dataAdapter = null;
			OMSecurityContext.ExecuteOMCall(_dataObject.Document.Solution, SecurityLevel.Domain, delegate
			{
				try
				{
					dataAdapter = _dataObject.QueryAdapter;
				}
				catch (KeyNotFoundException)
				{
					dataAdapter = null;
				}
			});
			if (dataAdapter != null)
			{
				return _dataAdaptersWrapper.WrapAdapter(dataAdapter);
			}
			return null;
		}
	}

	internal DataSourceHost(DataObject dataObject, DataConnectionCollectionHost dataAdaptersWrapper)
	{
		_dataObject = dataObject;
		_dataAdaptersWrapper = dataAdaptersWrapper;
	}

	public override XPathNavigator CreateNavigator()
	{
		return XPathNavigatorHost.Wrap(_dataObject.Xml.CreateNavigator(), _dataObject.Document.Solution);
	}

	public override string GetNamedNodeProperty(XPathNavigator xmlNode, string name)
	{
		string propertyValue = null;
		XmlFormHost.EnsureDocumentIsNotHostRestricted(_dataObject.Document);
		XPathNavigator internalNavigator = XPathNavigatorHost.UnWrap(xmlNode);
		OMSecurityContext.ExecuteOMCall(_dataObject.Document.Solution, SecurityLevel.Domain, delegate
		{
			if (internalNavigator == null || internalNavigator.NodeType == XPathNodeType.Attribute || string.IsNullOrEmpty(name))
			{
				string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SetNamedNodePropertyInvalidArgument);
				throw new ArgumentException(message);
			}
			if (!IsValidPropertyName(name))
			{
				string message2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SetNamedNodePropertyInvalidName);
				throw new ArgumentException(message2);
			}
			if (_dataObject.IsAuxDom)
			{
				throw new NotSupportedException();
			}
			InfoPathNodeMetadata.GetNamedProperties(internalNavigator, forceCreate: false)?.TryGetValue(name, out propertyValue);
		});
		return propertyValue;
	}

	public override void SetNamedNodeProperty(XPathNavigator xmlNode, string name, string value)
	{
		XmlFormHost.EnsureDocumentIsNotHostRestricted(_dataObject.Document);
		XPathNavigator internalNavigator = XPathNavigatorHost.UnWrap(xmlNode);
		OMSecurityContext.ExecuteOMCall(_dataObject.Document.Solution, SecurityLevel.Domain, delegate
		{
			if (internalNavigator == null || internalNavigator.NodeType == XPathNodeType.Attribute || string.IsNullOrEmpty(name) || !internalNavigator.CanEdit)
			{
				string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SetNamedNodePropertyInvalidArgument);
				throw new ArgumentException(message);
			}
			if (IsReadOnlyProperty(name))
			{
				string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SetNamedNodePropertyReadOnly, InfoPathResourceManager.Conversion.ConvertToManaged);
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { name }));
			}
			if (!IsValidPropertyName(name))
			{
				string message2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SetNamedNodePropertyInvalidName);
				throw new ArgumentException(message2);
			}
			if (_dataObject.IsAuxDom)
			{
				throw new NotSupportedException();
			}
			try
			{
				Dictionary<string, string> namedProperties = InfoPathNodeMetadata.GetNamedProperties(internalNavigator, forceCreate: true);
				namedProperties[name] = value;
			}
			catch (ArgumentException)
			{
				string message3 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SetNamedNodePropertyInvalidNode);
				throw new ArgumentException(message3);
			}
		});
	}

	private static bool IsReadOnlyProperty(string property)
	{
		switch (property)
		{
		case "SignedBy":
		case "SignedOn":
		case "CanAddSignature":
		case "IsSigned":
		case "IsValidSignature":
			return true;
		default:
			return false;
		}
	}

	private static bool IsValidPropertyName(string name)
	{
		if (!char.IsLetter(name, 0))
		{
			return false;
		}
		for (int i = 1; i < name.Length; i++)
		{
			if (name[i] != '_' && !char.IsLetterOrDigit(name[i]))
			{
				return false;
			}
		}
		return true;
	}
}
