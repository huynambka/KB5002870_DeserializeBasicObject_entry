using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

public static class CustomerActionsLoggingHelper
{
	internal static string GetCustomerAction(CustomerActionsOperation operation, AccessObjectType objectType)
	{
		return GetCustomerAction(operation, objectType, null);
	}

	internal static string GetCustomerAction(CustomerActionsOperation operation, AccessObjectType objectType, XmlNode body)
	{
		string text = string.Concat(operation, objectType);
		if (operation == CustomerActionsOperation.Create)
		{
			text += GetAdditionalInfoForCreateAccessObject(objectType, body);
		}
		return text;
	}

	internal static string GetAdditionalInfoForCreateAccessObject(AccessObjectType objectType, XmlNode body)
	{
		switch (objectType)
		{
		case AccessObjectType.Table:
		{
			XElement rootNode = XmlUtilities.ParseWithoutValidation(body.OuterXml);
			IEnumerable<XElement> elementsWithName = XmlUtilities.GetElementsWithName(rootNode, TableDefinition.AxlExtendedAttributeElement);
			foreach (XElement item in elementsWithName)
			{
				IEnumerable<XAttribute> enumerable = item.Attributes();
				foreach (XAttribute item2 in enumerable)
				{
					if (item2.Name.ToString().Equals("Name") && item2.Value.Equals("NounID"))
					{
						return "FromNoun";
					}
				}
			}
			return string.Empty;
		}
		case AccessObjectType.LinkedTable:
			return "ToSharepointList";
		default:
			return string.Empty;
		}
	}
}
