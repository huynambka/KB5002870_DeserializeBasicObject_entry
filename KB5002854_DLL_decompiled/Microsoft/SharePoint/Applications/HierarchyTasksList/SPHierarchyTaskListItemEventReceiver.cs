using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.HierarchyTasksList;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPHierarchyTaskListItemEventReceiver : SPItemEventReceiver
{
	public override void ItemAdding(SPItemEventProperties properties)
	{
		base.ItemAdding(properties);
		SyncStatusAndPercentComplete(properties);
		SetOrderValue(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		base.ItemUpdating(properties);
		if (properties.ListItemId != 0)
		{
			if (HasInterestingPropertiesForStatusAndPercentComplete(properties))
			{
				SyncStatusAndPercentComplete(properties);
			}
			if (HasInterestingChangesForPreviouslyAssignedTo(properties))
			{
				UpdatePreviouslyAssigned(properties);
			}
		}
	}

	private bool HasInterestingChangesForPreviouslyAssignedTo(SPItemEventProperties properties)
	{
		if (properties.AfterProperties != null)
		{
			Hashtable properties2 = properties.AfterProperties.Properties;
			if (!properties2.ContainsKey("AssignedTo"))
			{
				return properties2.ContainsKey(SPBuiltInFieldId.AssignedTo);
			}
			return true;
		}
		return false;
	}

	private bool HasInterestingPropertiesForStatusAndPercentComplete(SPItemEventProperties properties)
	{
		if (properties.AfterProperties != null)
		{
			Hashtable properties2 = properties.AfterProperties.Properties;
			if (!properties2.ContainsKey("Status") && !properties2.ContainsKey(SPBuiltInFieldId.TaskStatus) && !properties2.ContainsKey("PercentComplete"))
			{
				return properties2.ContainsKey(SPBuiltInFieldId.PercentComplete);
			}
			return true;
		}
		return false;
	}

	private void SyncStatusAndPercentComplete(SPItemEventProperties properties)
	{
		if (!properties.List.Fields.Contains(SPBuiltInFieldId.TaskStatus) || !properties.List.Fields.Contains(SPBuiltInFieldId.PercentComplete))
		{
			return;
		}
		SPEventReceiverType eventType = properties.EventType;
		SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)properties.List.Fields[SPBuiltInFieldId.TaskStatus];
		SPFieldNumber sPFieldNumber = (SPFieldNumber)properties.List.Fields[SPBuiltInFieldId.PercentComplete];
		if (string.IsNullOrEmpty(sPFieldMultiChoice.MappingsLocalized))
		{
			return;
		}
		double oldValue;
		double newValue;
		bool flag = DidDoubleChange(properties, sPFieldNumber, out oldValue, out newValue);
		string oldValue2;
		string newValue2;
		bool flag2 = DidStringChange(properties, sPFieldMultiChoice, out oldValue2, out newValue2);
		if (eventType == SPEventReceiverType.ItemAdding)
		{
			oldValue2 = sPFieldMultiChoice.DefaultValue;
			flag2 = newValue2 != null && string.CompareOrdinal(oldValue2, newValue2) != 0;
		}
		if (flag == flag2)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sPFieldMultiChoice.MappingsLocalized)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		if (flag)
		{
			if (!flag2)
			{
				string text = StatusMappingStringFromPercentComplete(newValue, oldValue2, xmlDocument, sPFieldMultiChoice);
				if (text != null)
				{
					properties.AfterProperties[sPFieldMultiChoice.InternalName] = text;
				}
			}
		}
		else if (flag2)
		{
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(sPFieldMultiChoice.MappingsLocalized)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader2);
			}
			double? num = PercentCompleteFromStatusValue(newValue2, oldValue, xmlDocument);
			if (num.HasValue)
			{
				properties.AfterProperties[sPFieldNumber.InternalName] = num.Value.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private bool DidDoubleChange(SPItemEventProperties properties, SPField field, out double oldValue, out double newValue)
	{
		oldValue = 0.0;
		newValue = 0.0;
		object beforeObj;
		object afterObj;
		bool values = GetValues(properties, field, out beforeObj, out afterObj);
		if (beforeObj != null)
		{
			oldValue = DoubleFromObj(beforeObj);
		}
		if (afterObj != null)
		{
			newValue = DoubleFromObj(afterObj);
		}
		if (properties.EventType == SPEventReceiverType.ItemAdding)
		{
			if (afterObj == null)
			{
				return false;
			}
			if (afterObj.GetType().IsAssignableFrom(typeof(string)))
			{
				string value = afterObj as string;
				if (string.IsNullOrWhiteSpace(value))
				{
					return false;
				}
			}
		}
		if (values)
		{
			return false;
		}
		return oldValue != newValue;
	}

	private static double DoubleFromObj(object origObj)
	{
		if (origObj == null)
		{
			return 0.0;
		}
		if (origObj is double)
		{
			return (double)origObj;
		}
		if (origObj.GetType().IsAssignableFrom(typeof(string)))
		{
			string value = origObj as string;
			if (string.IsNullOrWhiteSpace(value))
			{
				return 0.0;
			}
		}
		return Convert.ToDouble(origObj, CultureInfo.InvariantCulture);
	}

	private bool DidStringChange(SPItemEventProperties properties, SPField field, out string oldValue, out string newValue)
	{
		oldValue = null;
		newValue = null;
		object beforeObj;
		object afterObj;
		bool values = GetValues(properties, field, out beforeObj, out afterObj);
		if (beforeObj != null)
		{
			oldValue = beforeObj.ToString();
		}
		if (afterObj != null)
		{
			newValue = afterObj.ToString();
		}
		if (values)
		{
			return false;
		}
		return !(oldValue == newValue);
	}

	private bool GetValues(SPItemEventProperties properties, SPField field, out object beforeObj, out object afterObj)
	{
		beforeObj = ((properties.ListItem != null) ? properties.ListItem[field.InternalName] : null);
		afterObj = properties.AfterProperties[field.InternalName];
		if (properties.AfterProperties.Properties != null)
		{
			return !properties.AfterProperties.Properties.ContainsKey(field.InternalName);
		}
		return true;
	}

	private string StatusMappingStringFromPercentComplete(double newPercentComplete, string oldStatusValue, XmlDocument loadedStatusMappings, SPFieldMultiChoice statusField)
	{
		if (newPercentComplete <= 0.0)
		{
			return StatusMappingStringFromStatusValue(1, loadedStatusMappings, statusField);
		}
		if (newPercentComplete >= 1.0)
		{
			return StatusMappingStringFromStatusValue(3, loadedStatusMappings, statusField);
		}
		switch (StatusMappingValueFromStatusMappingString(oldStatusValue, loadedStatusMappings))
		{
		case "1":
		case "3":
			return StatusMappingStringFromStatusValue(2, loadedStatusMappings, statusField);
		default:
			return oldStatusValue;
		}
	}

	private string StatusMappingStringFromStatusValue(int statusValue, XmlDocument loadedStatusMappings, SPFieldMultiChoice statusField)
	{
		if (!SPKillSwitch.IsActivated(new Guid("B93D0FDB-9A82-4EBE-98A3-F9FB158E78AA"), "2/22/2018", "Use Custom Task Status Choices"))
		{
			StringCollection choices = statusField.Choices;
			if ((statusValue == 1 || statusValue == 3) && choices != null && choices.Count > statusValue - 1)
			{
				return choices[statusValue - 1];
			}
		}
		string xpath = string.Format(CultureInfo.InvariantCulture, "/MAPPINGS/MAPPING[@Value='{0}']", new object[1] { statusValue });
		if (loadedStatusMappings.SelectSingleNode(xpath) is XmlElement xmlElement)
		{
			return xmlElement.InnerText;
		}
		return null;
	}

	private string StatusMappingValueFromStatusMappingString(string statusValue, XmlDocument loadedStatusMappings)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "/MAPPINGS/MAPPING[text() = '{0}']", new object[1] { statusValue });
		if (loadedStatusMappings.SelectSingleNode(xpath) is XmlElement xmlElement)
		{
			return xmlElement.GetAttribute("Value");
		}
		return null;
	}

	private double? PercentCompleteFromStatusValue(string newStatus, double oldPercentComplete, XmlDocument loadedStatusMappings)
	{
		switch (StatusMappingValueFromStatusMappingString(newStatus, loadedStatusMappings))
		{
		case "1":
			return 0.0;
		case "3":
			return 1.0;
		case "5":
			return null;
		default:
			if (oldPercentComplete >= 1.0 || oldPercentComplete <= 0.0)
			{
				return 0.5;
			}
			return null;
		}
	}

	private void UpdatePreviouslyAssigned(SPItemEventProperties properties)
	{
		if (!properties.List.Fields.Contains(SPBuiltInFieldId.AssignedTo) || !properties.AfterProperties.OfType<DictionaryEntry>().Any((DictionaryEntry property) => property.Key.Equals("AssignedTo")))
		{
			return;
		}
		SPFieldUserValueCollection sPFieldUserValueCollection = properties.ListItem[SPBuiltInFieldId.AssignedTo] as SPFieldUserValueCollection;
		if (sPFieldUserValueCollection == null)
		{
			string text = properties.ListItem[SPBuiltInFieldId.AssignedTo] as string;
			if (!string.IsNullOrEmpty(text))
			{
				sPFieldUserValueCollection = new SPFieldUserValueCollection(properties.ListItem.ParentList.ParentWeb, text);
			}
		}
		if (sPFieldUserValueCollection == null)
		{
			sPFieldUserValueCollection = new SPFieldUserValueCollection();
		}
		properties.AfterProperties["PreviouslyAssignedTo"] = sPFieldUserValueCollection.ToString();
	}

	private void SetOrderValue(SPItemEventProperties properties)
	{
		if (!properties.AfterProperties.Properties.ContainsKey("Order"))
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = 1u;
			sPQuery.ViewFields = "<FieldRef Name=\"Order\"/>";
			sPQuery.Query = "<OrderBy><FieldRef Name=\"Order\" Ascending=\"False\"/></OrderBy>";
			SPListItemCollection items = properties.List.GetItems(sPQuery);
			if (items.Count > 0)
			{
				properties.AfterProperties.ChangedProperties.Add("Order", (double)items[0]["Order"] + 100.0);
			}
		}
	}
}
