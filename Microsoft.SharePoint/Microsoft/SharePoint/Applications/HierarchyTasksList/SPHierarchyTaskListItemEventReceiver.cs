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

namespace Microsoft.SharePoint.Applications.HierarchyTasksList
{
	// Token: 0x02001AF5 RID: 6901
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPHierarchyTaskListItemEventReceiver : SPItemEventReceiver
	{
		// Token: 0x060112CB RID: 70347 RVA: 0x006A9AB0 File Offset: 0x006A7CB0
		public override void ItemAdding(SPItemEventProperties properties)
		{
			base.ItemAdding(properties);
			this.SyncStatusAndPercentComplete(properties);
			this.SetOrderValue(properties);
		}

		// Token: 0x060112CC RID: 70348 RVA: 0x006A9AC7 File Offset: 0x006A7CC7
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			base.ItemUpdating(properties);
			if (properties.ListItemId == 0)
			{
				return;
			}
			if (this.HasInterestingPropertiesForStatusAndPercentComplete(properties))
			{
				this.SyncStatusAndPercentComplete(properties);
			}
			if (this.HasInterestingChangesForPreviouslyAssignedTo(properties))
			{
				this.UpdatePreviouslyAssigned(properties);
			}
		}

		// Token: 0x060112CD RID: 70349 RVA: 0x006A9AFC File Offset: 0x006A7CFC
		private bool HasInterestingChangesForPreviouslyAssignedTo(SPItemEventProperties properties)
		{
			if (properties.AfterProperties != null)
			{
				Hashtable properties2 = properties.AfterProperties.Properties;
				return properties2.ContainsKey("AssignedTo") || properties2.ContainsKey(SPBuiltInFieldId.AssignedTo);
			}
			return false;
		}

		// Token: 0x060112CE RID: 70350 RVA: 0x006A9B40 File Offset: 0x006A7D40
		private bool HasInterestingPropertiesForStatusAndPercentComplete(SPItemEventProperties properties)
		{
			if (properties.AfterProperties != null)
			{
				Hashtable properties2 = properties.AfterProperties.Properties;
				return properties2.ContainsKey("Status") || properties2.ContainsKey(SPBuiltInFieldId.TaskStatus) || properties2.ContainsKey("PercentComplete") || properties2.ContainsKey(SPBuiltInFieldId.PercentComplete);
			}
			return false;
		}

		// Token: 0x060112CF RID: 70351 RVA: 0x006A9BA4 File Offset: 0x006A7DA4
		private void SyncStatusAndPercentComplete(SPItemEventProperties properties)
		{
			if (!properties.List.Fields.Contains(SPBuiltInFieldId.TaskStatus))
			{
				return;
			}
			if (!properties.List.Fields.Contains(SPBuiltInFieldId.PercentComplete))
			{
				return;
			}
			SPEventReceiverType eventType = properties.EventType;
			SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)properties.List.Fields[SPBuiltInFieldId.TaskStatus];
			SPFieldNumber spfieldNumber = (SPFieldNumber)properties.List.Fields[SPBuiltInFieldId.PercentComplete];
			if (string.IsNullOrEmpty(spfieldMultiChoice.MappingsLocalized))
			{
				return;
			}
			double num;
			double num2;
			bool flag = this.DidDoubleChange(properties, spfieldNumber, out num, out num2);
			string defaultValue;
			string text;
			bool flag2 = this.DidStringChange(properties, spfieldMultiChoice, out defaultValue, out text);
			if (eventType == SPEventReceiverType.ItemAdding)
			{
				defaultValue = spfieldMultiChoice.DefaultValue;
				flag2 = text != null && string.CompareOrdinal(defaultValue, text) != 0;
			}
			if (flag == flag2)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(spfieldMultiChoice.MappingsLocalized)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (flag)
			{
				if (!flag2)
				{
					string text2 = this.StatusMappingStringFromPercentComplete(num2, defaultValue, xmlDocument, spfieldMultiChoice);
					if (text2 == null)
					{
						return;
					}
					properties.AfterProperties[spfieldMultiChoice.InternalName] = text2;
				}
				return;
			}
			if (flag2)
			{
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(spfieldMultiChoice.MappingsLocalized)))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader2);
				}
				double? num3 = this.PercentCompleteFromStatusValue(text, num, xmlDocument);
				if (num3 != null)
				{
					properties.AfterProperties[spfieldNumber.InternalName] = num3.Value.ToString(CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x060112D0 RID: 70352 RVA: 0x006A9D6C File Offset: 0x006A7F6C
		private bool DidDoubleChange(SPItemEventProperties properties, SPField field, out double oldValue, out double newValue)
		{
			oldValue = 0.0;
			newValue = 0.0;
			object obj;
			object obj2;
			bool values = this.GetValues(properties, field, out obj, out obj2);
			if (obj != null)
			{
				oldValue = SPHierarchyTaskListItemEventReceiver.DoubleFromObj(obj);
			}
			if (obj2 != null)
			{
				newValue = SPHierarchyTaskListItemEventReceiver.DoubleFromObj(obj2);
			}
			if (properties.EventType == SPEventReceiverType.ItemAdding)
			{
				if (obj2 == null)
				{
					return false;
				}
				if (obj2.GetType().IsAssignableFrom(typeof(string)))
				{
					string text = obj2 as string;
					if (string.IsNullOrWhiteSpace(text))
					{
						return false;
					}
				}
			}
			return !values && oldValue != newValue;
		}

		// Token: 0x060112D1 RID: 70353 RVA: 0x006A9DFC File Offset: 0x006A7FFC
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
				string text = origObj as string;
				if (string.IsNullOrWhiteSpace(text))
				{
					return 0.0;
				}
			}
			return Convert.ToDouble(origObj, CultureInfo.InvariantCulture);
		}

		// Token: 0x060112D2 RID: 70354 RVA: 0x006A9E60 File Offset: 0x006A8060
		private bool DidStringChange(SPItemEventProperties properties, SPField field, out string oldValue, out string newValue)
		{
			oldValue = null;
			newValue = null;
			object obj;
			object obj2;
			bool values = this.GetValues(properties, field, out obj, out obj2);
			if (obj != null)
			{
				oldValue = obj.ToString();
			}
			if (obj2 != null)
			{
				newValue = obj2.ToString();
			}
			return !values && !(oldValue == newValue);
		}

		// Token: 0x060112D3 RID: 70355 RVA: 0x006A9EAC File Offset: 0x006A80AC
		private bool GetValues(SPItemEventProperties properties, SPField field, out object beforeObj, out object afterObj)
		{
			beforeObj = ((properties.ListItem != null) ? properties.ListItem[field.InternalName] : null);
			afterObj = properties.AfterProperties[field.InternalName];
			return properties.AfterProperties.Properties == null || !properties.AfterProperties.Properties.ContainsKey(field.InternalName);
		}

		// Token: 0x060112D4 RID: 70356 RVA: 0x006A9F14 File Offset: 0x006A8114
		private string StatusMappingStringFromPercentComplete(double newPercentComplete, string oldStatusValue, XmlDocument loadedStatusMappings, SPFieldMultiChoice statusField)
		{
			if (newPercentComplete <= 0.0)
			{
				return this.StatusMappingStringFromStatusValue(1, loadedStatusMappings, statusField);
			}
			if (newPercentComplete >= 1.0)
			{
				return this.StatusMappingStringFromStatusValue(3, loadedStatusMappings, statusField);
			}
			string text;
			if ((text = this.StatusMappingValueFromStatusMappingString(oldStatusValue, loadedStatusMappings)) != null && (text == "1" || text == "3"))
			{
				return this.StatusMappingStringFromStatusValue(2, loadedStatusMappings, statusField);
			}
			return oldStatusValue;
		}

		// Token: 0x060112D5 RID: 70357 RVA: 0x006A9F84 File Offset: 0x006A8184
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
			string text = string.Format(CultureInfo.InvariantCulture, "/MAPPINGS/MAPPING[@Value='{0}']", new object[] { statusValue });
			XmlElement xmlElement = loadedStatusMappings.SelectSingleNode(text) as XmlElement;
			if (xmlElement != null)
			{
				return xmlElement.InnerText;
			}
			return null;
		}

		// Token: 0x060112D6 RID: 70358 RVA: 0x006AA00C File Offset: 0x006A820C
		private string StatusMappingValueFromStatusMappingString(string statusValue, XmlDocument loadedStatusMappings)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "/MAPPINGS/MAPPING[text() = '{0}']", new object[] { statusValue });
			XmlElement xmlElement = loadedStatusMappings.SelectSingleNode(text) as XmlElement;
			if (xmlElement != null)
			{
				return xmlElement.GetAttribute("Value");
			}
			return null;
		}

		// Token: 0x060112D7 RID: 70359 RVA: 0x006AA054 File Offset: 0x006A8254
		private double? PercentCompleteFromStatusValue(string newStatus, double oldPercentComplete, XmlDocument loadedStatusMappings)
		{
			string text;
			if ((text = this.StatusMappingValueFromStatusMappingString(newStatus, loadedStatusMappings)) != null)
			{
				if (text == "1")
				{
					return new double?(0.0);
				}
				if (text == "3")
				{
					return new double?(1.0);
				}
				if (text == "5")
				{
					return null;
				}
			}
			if (oldPercentComplete >= 1.0 || oldPercentComplete <= 0.0)
			{
				return new double?(0.5);
			}
			return null;
		}

		// Token: 0x060112D8 RID: 70360 RVA: 0x006AA104 File Offset: 0x006A8304
		private void UpdatePreviouslyAssigned(SPItemEventProperties properties)
		{
			if (properties.List.Fields.Contains(SPBuiltInFieldId.AssignedTo))
			{
				if (properties.AfterProperties.OfType<DictionaryEntry>().Any<DictionaryEntry>((DictionaryEntry property) => property.Key.Equals("AssignedTo")))
				{
					SPFieldUserValueCollection spfieldUserValueCollection = properties.ListItem[SPBuiltInFieldId.AssignedTo] as SPFieldUserValueCollection;
					if (spfieldUserValueCollection == null)
					{
						string text = properties.ListItem[SPBuiltInFieldId.AssignedTo] as string;
						if (!string.IsNullOrEmpty(text))
						{
							spfieldUserValueCollection = new SPFieldUserValueCollection(properties.ListItem.ParentList.ParentWeb, text);
						}
					}
					if (spfieldUserValueCollection == null)
					{
						spfieldUserValueCollection = new SPFieldUserValueCollection();
					}
					properties.AfterProperties["PreviouslyAssignedTo"] = spfieldUserValueCollection.ToString();
				}
			}
		}

		// Token: 0x060112D9 RID: 70361 RVA: 0x006AA1C8 File Offset: 0x006A83C8
		private void SetOrderValue(SPItemEventProperties properties)
		{
			if (properties.AfterProperties.Properties.ContainsKey("Order"))
			{
				return;
			}
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = 1U;
			spquery.ViewFields = "<FieldRef Name=\"Order\"/>";
			spquery.Query = "<OrderBy><FieldRef Name=\"Order\" Ascending=\"False\"/></OrderBy>";
			SPListItemCollection items = properties.List.GetItems(spquery);
			if (items.Count > 0)
			{
				properties.AfterProperties.ChangedProperties.Add("Order", (double)items[0]["Order"] + 100.0);
			}
		}
	}
}
