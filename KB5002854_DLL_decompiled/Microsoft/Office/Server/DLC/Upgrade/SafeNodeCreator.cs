using System;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal class SafeNodeCreator
{
	private string _safeNodeName;

	private string _assemblyName;

	private string _namespaceName;

	private string _typeName;

	private string _safeAttributeName;

	private SPLog _log;

	internal string SafeNodeName
	{
		get
		{
			return _safeNodeName;
		}
		set
		{
			_safeNodeName = value;
		}
	}

	internal string AssemblyName
	{
		get
		{
			return _assemblyName;
		}
		set
		{
			_assemblyName = value;
		}
	}

	internal string NamespaceName
	{
		get
		{
			return _namespaceName;
		}
		set
		{
			_namespaceName = value;
		}
	}

	internal string TypeName
	{
		get
		{
			return _typeName;
		}
		set
		{
			_typeName = value;
		}
	}

	internal string SafeAttributeName
	{
		get
		{
			return _safeAttributeName;
		}
		set
		{
			_safeAttributeName = value;
		}
	}

	internal SPLog Log
	{
		get
		{
			return _log;
		}
		set
		{
			_log = value;
		}
	}

	internal void EnsureSafeTypes(XmlDocument xDoc, XmlNode xSafeControls, ref bool fModified)
	{
		string text = AssemblyName + ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		string namespaceName = NamespaceName;
		string typeName = TypeName;
		try
		{
			XmlNode safeEntry = GetSafeEntry(text, namespaceName, typeName, xSafeControls);
			if (safeEntry == null)
			{
				Log.DebugTag(2467480u, string.Format(CultureInfo.CurrentCulture, "[Assembly, NameSpace, TypeName] entry [{0}, {1}, {2}] not present in collection section. Adding it ...", new object[3] { text, namespaceName, typeName }));
				AddSafeEntry(text, namespaceName, typeName, xDoc, xSafeControls);
				fModified = true;
			}
			else
			{
				EnsureSafeAttribute(xDoc, safeEntry, ref fModified);
			}
		}
		catch (Exception ex)
		{
			string text2 = string.Format(CultureInfo.CurrentCulture, "Exception in EnsureSafeTypes. Exception={0}, StackTrace={1}.", new object[2] { ex.Message, ex.StackTrace });
			Log.DebugTag(2467481u, text2);
			throw;
		}
	}

	private XmlNode GetSafeEntry(string strAssembly, string strNamespace, string strTypeName, XmlNode xSafeControls)
	{
		try
		{
			for (XmlNode xmlNode = xSafeControls.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (attributes["Assembly"] != null && StringSupport.StringCompareInvariantCulture(attributes["Assembly"].Value, strAssembly, ignoreCase: true) == 0 && attributes["Namespace"] != null && StringSupport.StringCompareInvariantCulture(attributes["Namespace"].Value, strNamespace, ignoreCase: true) == 0 && attributes["TypeName"] != null && StringSupport.StringCompareInvariantCulture(attributes["TypeName"].Value, strTypeName, ignoreCase: true) == 0)
				{
					return xmlNode;
				}
			}
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.CurrentCulture, "Exception in GetSafeEntry. Assembly={0}, Namespace={1}, TypeName={2}, Exception={3}, StackTrace={4}.", strAssembly, strNamespace, strTypeName, ex.Message, ex.StackTrace);
			Log.DebugTag(2467482u, text);
			return null;
		}
		return null;
	}

	private void AddSafeEntry(string strAssembly, string strNamespace, string strTypeName, XmlDocument xDoc, XmlNode xSafeControls)
	{
		XmlNode xmlNode = xDoc.CreateElement(SafeNodeName);
		XmlAttribute xmlAttribute = xDoc.CreateAttribute("Assembly");
		xmlAttribute.Value = strAssembly;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute = xDoc.CreateAttribute("Namespace");
		xmlAttribute.Value = strNamespace;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute = xDoc.CreateAttribute("TypeName");
		xmlAttribute.Value = strTypeName;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute = xDoc.CreateAttribute(SafeAttributeName);
		xmlAttribute.Value = "True";
		xmlNode.Attributes.Append(xmlAttribute);
		xSafeControls.AppendChild(xmlNode);
	}

	private void EnsureSafeAttribute(XmlDocument xDoc, XmlNode xSafeControl, ref bool fModified)
	{
		if (xSafeControl.Attributes[SafeAttributeName] == null)
		{
			XmlAttribute xmlAttribute = xDoc.CreateAttribute("Safe");
			xmlAttribute.Value = "True";
			xSafeControl.Attributes.Append(xmlAttribute);
			fModified = true;
		}
	}
}
