using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Xml;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class XLPackage : IXLPackage, IDisposable
{
	public enum Parts
	{
		CoreProperties,
		ExtendedProperties,
		Workbook,
		DataConnections
	}

	public static class Const
	{
		public static class OdcAttributes
		{
			public const string OdcFile = "odcFile";

			public const string RefreshOnOpen = "refreshOnLoad";

			public const string AlwaysUseConnectionFile = "onlyUseConnectionFile";

			public const string Name = "name";

			public const string Description = "description";

			public const string AllowBackgroundRefresh = "background";

			public const string CacheData = "saveData";

			public const string Credentials = "credentials";

			public const string SourceFile = "sourceFile";

			public const string Command = "<Command>";

			public const string ConnectionString = "<ConnectionString>";

			public const string AuthenticationNone = "<AuthenticationNone>";

			public const string AuthenticationSSO = "<AuthenticationSSO>";
		}
	}

	protected class XlPackagePart
	{
		protected class Namespaces
		{
			public const string ExtendedPropertiesDefault = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties";

			public const string WorkbookDefault = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

			public const string VT = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes";

			public const string CP = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";

			public const string DC = "http://purl.org/dc/elements/1.1/";

			public const string DCTERMS = "http://purl.org/dc/terms/";

			public const string DCMITYPE = "http://purl.org/dc/dcmitype/";

			public const string XSI = "http://www.w3.org/2001/XMLSchema-instance";

			public const string R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

			public const string X15 = "http://schemas.microsoft.com/office/spreadsheetml/2010/11/main";
		}

		protected PackagePart ThePart;

		public XmlDocument Body;

		public XmlNamespaceManager NSMgr;

		public virtual PackagePart Part => ThePart;

		public XlPackagePart(Package thePackage, Parts part)
		{
			ThePart = thePackage.GetPart(PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), GetGenericPartUri(part)));
			Body = new XmlDocument();
			using (Stream stream = ThePart.GetStream())
			{
				if (stream == null || !stream.CanRead)
				{
					throw new FileFormatException("Invalid file format");
				}
				using XmlReader reader = XmlReader.Create(stream);
				Body.Load(reader);
			}
			NSMgr = new XmlNamespaceManager(new NameTable());
			switch (part)
			{
			case Parts.CoreProperties:
				NSMgr.AddNamespace("cp", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
				NSMgr.AddNamespace("dc", "http://purl.org/dc/elements/1.1/");
				NSMgr.AddNamespace("dcterms", "http://purl.org/dc/terms/");
				NSMgr.AddNamespace("dcmitype", "http://purl.org/dc/dcmitype/");
				NSMgr.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
				break;
			case Parts.ExtendedProperties:
				NSMgr.AddNamespace("d", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties");
				NSMgr.AddNamespace("vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
				break;
			case Parts.Workbook:
				NSMgr.AddNamespace("d", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
				NSMgr.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
				break;
			case Parts.DataConnections:
				NSMgr.AddNamespace("d", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
				NSMgr.AddNamespace("x15", "http://schemas.microsoft.com/office/spreadsheetml/2010/11/main");
				break;
			}
		}

		public virtual void Flush()
		{
			using Stream stream = ThePart.GetStream(FileMode.OpenOrCreate, FileAccess.Write);
			Body.Save(stream);
			stream.SetLength(stream.Position);
			stream.Flush();
		}

		protected Uri GetGenericPartUri(Parts part)
		{
			return part switch
			{
				Parts.ExtendedProperties => new Uri("docProps/app.xml", UriKind.Relative), 
				Parts.CoreProperties => new Uri("docProps/core.xml", UriKind.Relative), 
				Parts.Workbook => new Uri("xl/workbook.xml", UriKind.Relative), 
				Parts.DataConnections => new Uri("xl/connections.xml", UriKind.Relative), 
				_ => null, 
			};
		}

		protected virtual void CheckParentNode(ref XmlNode parentNode)
		{
			if (parentNode != null)
			{
				return;
			}
			for (int i = 0; i < Body.ChildNodes.Count; i++)
			{
				if (Body.ChildNodes[i].NodeType == XmlNodeType.Element)
				{
					parentNode = Body.ChildNodes[i];
					break;
				}
			}
		}

		public virtual XmlNodeList SelectNodes(string xpath, XmlNode parentNode)
		{
			CheckParentNode(ref parentNode);
			return parentNode?.SelectNodes(xpath, NSMgr);
		}

		public virtual XmlNode SelectSingleNode(string xpath, XmlNode parentNode)
		{
			CheckParentNode(ref parentNode);
			return parentNode?.SelectSingleNode(xpath, NSMgr);
		}

		public virtual XmlAttribute CreateAttribute(string prefix, string attributeName, XmlNode parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentException("Cannot create a new attribute for a null Xml node");
			}
			XmlAttribute xmlAttribute;
			if (string.IsNullOrEmpty(prefix))
			{
				xmlAttribute = Body.CreateAttribute(attributeName);
			}
			else
			{
				string namespaceURI = NSMgr.LookupNamespace(prefix);
				xmlAttribute = Body.CreateAttribute(prefix, attributeName, namespaceURI);
			}
			parentNode.Attributes.Append(xmlAttribute);
			return xmlAttribute;
		}

		public virtual XmlNode CreateNode(string prefix, string nodeName, XmlNode parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentException("Cannot create a new node without a parent");
			}
			string namespaceURI = NSMgr.LookupNamespace(string.IsNullOrEmpty(prefix) ? "d" : prefix);
			XmlNode xmlNode = Body.CreateElement((prefix == null || prefix.Equals("d", StringComparison.OrdinalIgnoreCase)) ? "d" : prefix, nodeName, namespaceURI);
			parentNode.AppendChild(xmlNode);
			return xmlNode;
		}
	}

	private bool _disposed;

	protected Package ThePackage;

	protected bool ReadOnlyContents;

	protected XlPackagePart DataConnections;

	protected FileInfo file;

	public virtual string FileName
	{
		get
		{
			if (file != null)
			{
				return file.Name;
			}
			return string.Empty;
		}
	}

	public virtual string FullFileName
	{
		get
		{
			if (file != null)
			{
				return file.FullName;
			}
			return string.Empty;
		}
	}

	public XLPackage(Stream packageStream, string fullFileName, bool readOnly)
	{
		ReadOnlyContents = readOnly;
		file = ((fullFileName == null) ? null : new FileInfo(fullFileName));
		ThePackage = Package.Open(packageStream, FileMode.Open, ReadOnlyContents ? FileAccess.Read : FileAccess.ReadWrite);
		Initialize();
	}

	public XLPackage(string packageFileName, bool readOnly)
	{
		ReadOnlyContents = readOnly;
		file = new FileInfo(packageFileName);
		ThePackage = Package.Open(packageFileName, FileMode.Open, ReadOnlyContents ? FileAccess.Read : FileAccess.ReadWrite);
		Initialize();
	}

	public XLPackage(string packageFileName)
		: this(packageFileName, readOnly: true)
	{
	}

	protected void Initialize()
	{
		DataConnections = null;
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && ThePackage != null)
			{
				((IDisposable)ThePackage).Dispose();
				ThePackage = null;
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual Dictionary<string, string> GetDataConnectionsODCs()
	{
		EnsureDataConnections();
		XmlNodeList xmlNodeList = DataConnections.SelectNodes("d:connection", null);
		if (xmlNodeList == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(xmlNodeList.Count);
		for (int i = 0; i < xmlNodeList.Count; i++)
		{
			dictionary.Add(GetDataConnectionId(xmlNodeList[i].Attributes["id"]), GetDataConnectionODC(xmlNodeList[i].Attributes["odcFile"]));
		}
		return dictionary;
	}

	public virtual void SetDataConnectionProperties(string connectionId, string connectionString, string commandText, string sourceFile, MetadataXmlHelper.AuthenticationType authType, string ssoId, Dictionary<string, string> attributesValues, bool IsOdataSource)
	{
		if (ReadOnlyContents)
		{
			throw new InvalidOperationException("The file is open as read only");
		}
		EnsureDataConnections();
		if (string.IsNullOrEmpty(connectionId))
		{
			throw new ArgumentException("Invalid connection id specified");
		}
		XmlNode xmlNode = DataConnections.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "d:connection[@id='{0}']", new object[1] { connectionId }), null);
		if (xmlNode == null)
		{
			throw new ArgumentException("No connection with the specified id was found");
		}
		if (!IsOdataSource)
		{
			SetDatabasePropertiesInternal(connectionString, commandText, xmlNode);
			SetAuthTypeInternal(authType, xmlNode, ssoId);
		}
		else
		{
			SetSourceFileAttributeForOdata(sourceFile, xmlNode);
			SetConnectionPropertiesForOdata(connectionString, xmlNode, commandText);
		}
		SetConnectionAttributes(attributesValues, xmlNode);
		if (IsOdataSource)
		{
			UpdateConnectionPropertiesForOData(xmlNode);
		}
	}

	private void UpdateConnectionPropertiesForOData(XmlNode Connection)
	{
		XmlAttribute xmlAttribute = Connection.Attributes["onlyUseConnectionFile"];
		if (xmlAttribute == null)
		{
			xmlAttribute = DataConnections.CreateAttribute(null, "onlyUseConnectionFile", Connection);
		}
		xmlAttribute.InnerText = "0";
		xmlAttribute = Connection.Attributes["refreshOnLoad"];
		if (xmlAttribute == null)
		{
			xmlAttribute = DataConnections.CreateAttribute(null, "refreshOnLoad", Connection);
		}
		xmlAttribute.InnerText = "0";
	}

	private void SetConnectionPropertiesForOdata(string connectionString, XmlNode Connection, string commandText)
	{
		if (connectionString != null)
		{
			XmlNode xmlNode = DataConnections.SelectSingleNode("d:extLst/d:ext/x15:connection", Connection);
			XmlAttribute xmlAttribute = xmlNode.Attributes["autoDelete"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "autoDelete", xmlNode);
			}
			xmlAttribute.InnerText = "1";
			XmlNode xmlNode2 = DataConnections.SelectSingleNode("x15:dataFeedPr", xmlNode);
			if (xmlNode2 == null)
			{
				xmlNode2 = DataConnections.CreateNode("x15", "dataFeedPr", xmlNode);
			}
			xmlAttribute = xmlNode2.Attributes["connection"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "connection", xmlNode2);
			}
			xmlAttribute.InnerText = connectionString;
			XmlNode xmlNode3 = DataConnections.SelectSingleNode("x15:dbTables", xmlNode2);
			if (xmlNode3 == null)
			{
				xmlNode3 = DataConnections.CreateNode("x15", "dbTables", xmlNode2);
			}
			XmlNode xmlNode4 = DataConnections.SelectSingleNode("x15:dbTable", xmlNode3);
			if (xmlNode4 == null)
			{
				xmlNode4 = DataConnections.CreateNode("x15", "dbTable", xmlNode3);
			}
			xmlAttribute = xmlNode4.Attributes["name"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "name", xmlNode4);
			}
			xmlAttribute.InnerText = commandText;
		}
	}

	private void SetSourceFileAttributeForOdata(string connectionString, XmlNode Connection)
	{
		XmlAttribute xmlAttribute = Connection.Attributes["sourceFile"];
		if (xmlAttribute == null)
		{
			xmlAttribute = DataConnections.CreateAttribute(null, "sourceFile", Connection);
		}
		xmlAttribute.InnerText = connectionString;
	}

	private void SetConnectionAttributes(Dictionary<string, string> attributesValues, XmlNode Connection)
	{
		if (attributesValues == null)
		{
			return;
		}
		foreach (string key in attributesValues.Keys)
		{
			XmlAttribute xmlAttribute = Connection.Attributes[key];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, key, Connection);
			}
			xmlAttribute.InnerText = attributesValues[key];
		}
	}

	private void SetAuthTypeInternal(MetadataXmlHelper.AuthenticationType authType, XmlNode Connection, string ssoId)
	{
		switch (authType)
		{
		case MetadataXmlHelper.AuthenticationType.None:
		{
			XmlAttribute xmlAttribute = Connection.Attributes["credentials"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "credentials", Connection);
			}
			xmlAttribute.InnerText = "none";
			xmlAttribute = Connection.Attributes["singleSignOnId"];
			xmlAttribute?.ParentNode.RemoveChild(xmlAttribute);
			break;
		}
		case MetadataXmlHelper.AuthenticationType.SingleSignOn:
		{
			XmlAttribute xmlAttribute = Connection.Attributes["credentials"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "credentials", Connection);
			}
			xmlAttribute.InnerText = "stored";
			xmlAttribute = Connection.Attributes["singleSignOnId"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "singleSignOnId", Connection);
			}
			xmlAttribute.InnerText = ssoId;
			break;
		}
		case MetadataXmlHelper.AuthenticationType.Windows:
		{
			XmlAttribute xmlAttribute = Connection.Attributes["credentials"];
			xmlAttribute?.ParentNode.RemoveChild(xmlAttribute);
			xmlAttribute = Connection.Attributes["singleSignOnId"];
			xmlAttribute?.ParentNode.RemoveChild(xmlAttribute);
			break;
		}
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no code to handle authentication type: {0}", new object[1] { authType }));
		}
	}

	private void SetDatabasePropertiesInternal(string connectionString, string commandText, XmlNode Connection)
	{
		if (connectionString == null && commandText == null)
		{
			return;
		}
		XmlNode xmlNode = DataConnections.SelectSingleNode("d:dbPr", Connection);
		if (xmlNode == null)
		{
			xmlNode = DataConnections.CreateNode(null, "dbPr", Connection);
		}
		if (connectionString != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["connection"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "connection", xmlNode);
			}
			xmlAttribute.InnerText = connectionString;
		}
		if (commandText != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["command"];
			if (xmlAttribute == null)
			{
				xmlAttribute = DataConnections.CreateAttribute(null, "command", xmlNode);
			}
			xmlAttribute.InnerText = commandText;
		}
	}

	public virtual void EnsureDataConnections()
	{
		if (DataConnections == null)
		{
			DataConnections = new XlPackagePart(ThePackage, Parts.DataConnections);
		}
	}

	protected virtual string GetDataConnectionId(XmlNode idAttribute)
	{
		string text = idAttribute?.InnerText;
		if (string.IsNullOrEmpty(text))
		{
			throw new FileFormatException("Invalid file format: At least one connection doesn't have a valid id.");
		}
		return text;
	}

	protected virtual string GetDataConnectionODC(XmlNode odcAttribute)
	{
		if (ReadOnlyContents)
		{
			throw new InvalidOperationException("The file is open as read only");
		}
		if (odcAttribute == null)
		{
			return string.Empty;
		}
		return odcAttribute.InnerText;
	}

	public virtual void Update()
	{
		if (DataConnections != null)
		{
			DataConnections.Flush();
		}
		ThePackage.Close();
	}
}
