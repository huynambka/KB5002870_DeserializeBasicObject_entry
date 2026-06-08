using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal static class XmlNodeExtensions
{
	internal static bool ValidateElementNode(this XmlNode node, string logPrefix, string nodeName, IEnumerable<string> requiredAttributeNames = null)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		if (node.NodeType != XmlNodeType.Element || node.Name != nodeName)
		{
			return false;
		}
		if (node.Attributes == null)
		{
			Log.ShipAssertTag(6099719u, (LogCategory)385, false, "[0] Type attributes are null for [NodeName: {1}]", logPrefix, node.Name);
			return false;
		}
		if (requiredAttributeNames != null)
		{
			foreach (string requiredAttributeName in requiredAttributeNames)
			{
				if (node.Attributes[requiredAttributeName] == null || string.IsNullOrEmpty(node.Attributes[requiredAttributeName].Value))
				{
					Log.TraceTag(6099720u, (LogCategory)385, Log.Level.Warning, "[{0}] Node is malformed [NodeName: {1}] [{2}: {3}]", logPrefix, node.Name, requiredAttributeName, (node.Attributes[requiredAttributeName] == null) ? "N/A" : node.Attributes[requiredAttributeName].Value);
					return false;
				}
			}
		}
		return true;
	}
}
