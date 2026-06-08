using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BA9 RID: 2985
	public sealed class SPLogEventUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x170024D4 RID: 9428
		// (get) Token: 0x06007E68 RID: 32360 RVA: 0x0039AA56 File Offset: 0x00398C56
		public Dictionary<string, object> CustomProperties
		{
			get
			{
				return this.eventCustomProperties;
			}
		}

		// Token: 0x170024D5 RID: 9429
		// (get) Token: 0x06007E69 RID: 32361 RVA: 0x0039AA5E File Offset: 0x00398C5E
		public override Type ParentType
		{
			get
			{
				return typeof(SPSimpleUsageEventLog);
			}
		}

		// Token: 0x06007E6A RID: 32362 RVA: 0x0039AA6A File Offset: 0x00398C6A
		public SPLogEventUsageEntry(string eventName)
		{
			this.Initialize(eventName, true, null);
		}

		// Token: 0x06007E6B RID: 32363 RVA: 0x0039AA7B File Offset: 0x00398C7B
		public SPLogEventUsageEntry(string eventName, Dictionary<string, object> customProperties)
		{
			this.Initialize(eventName, true, customProperties);
		}

		// Token: 0x06007E6C RID: 32364 RVA: 0x0039AA8C File Offset: 0x00398C8C
		public SPLogEventUsageEntry(string eventName, Dictionary<string, object> customProperties, Guid correlationId)
		{
			this.Initialize(eventName, false, customProperties);
			base.PersistEmptyCorrelationId = true;
			this.CorrelationId = correlationId;
		}

		// Token: 0x06007E6D RID: 32365 RVA: 0x0039AAAB File Offset: 0x00398CAB
		public SPLogEventUsageEntry(object[] values)
			: base(values)
		{
		}

		// Token: 0x06007E6E RID: 32366 RVA: 0x0039AAB4 File Offset: 0x00398CB4
		public SPLogEventUsageEntry(string eventName, bool validateData, object[] values, IList<SPColumnDefinition> columns)
			: base(values)
		{
			this.Initialize(eventName, validateData, values, SPUsageEntry.CommonColumnCount, columns);
		}

		// Token: 0x06007E6F RID: 32367 RVA: 0x0039AAD0 File Offset: 0x00398CD0
		public void GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			if (info == null)
			{
				string text = "GetObjectData has no info to serialize";
				ULS.SendTraceTag(3539545U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
				throw new ArgumentException(text, "info");
			}
			if (this.CustomProperties != null)
			{
				foreach (string text2 in this.CustomProperties.Keys)
				{
					info.AddValue(text2, this.CustomProperties[text2]);
				}
			}
		}

		// Token: 0x06007E70 RID: 32368 RVA: 0x0039AB64 File Offset: 0x00398D64
		private void Initialize(string eventName, bool isServer, Dictionary<string, object> properties = null)
		{
			this.ParentInstanceName = eventName;
			base.PersistEmptyCorrelationId = false;
			string empty = string.Empty;
			using (new SPMonitoredScope("SPSimpleUsageEventLog.Initialize"))
			{
				if (!this.ValidateAndUpdateCustomProperties(eventName, properties, isServer, out empty))
				{
					ULS.SendTraceTag(3539546U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, empty);
				}
			}
		}

		// Token: 0x06007E71 RID: 32369 RVA: 0x0039ABCC File Offset: 0x00398DCC
		private bool ValidateAndUpdateCustomProperties(string eventName, Dictionary<string, object> properties, bool isServer, out string errorMessage)
		{
			object obj = null;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			errorMessage = string.Empty;
			if (!SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition.ContainsKey(eventName))
			{
				errorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Event Name: {0}", new object[] { eventName });
				return false;
			}
			if (properties != null)
			{
				Dictionary<string, SPPersistedColumnDefinition> dictionary2 = SPSimpleUsageEventLogConfiguration.Instance.EventsSchemaDefinition[eventName];
				foreach (string text in dictionary2.Keys)
				{
					if (isServer)
					{
						if (!properties.ContainsKey(text))
						{
							errorMessage = string.Format(CultureInfo.InvariantCulture, "Not all event properties are defined. Missing property name: {0}", new object[] { text });
							return false;
						}
						obj = properties[text];
						if (obj == null || string.IsNullOrEmpty(obj.ToString()))
						{
							dictionary.Add(text, "\t");
							continue;
						}
						if (!this.IsValidPropertyTypeServerValidation(obj, text, dictionary2, out errorMessage))
						{
							return false;
						}
					}
					else
					{
						if (!properties.ContainsKey(text))
						{
							continue;
						}
						obj = properties[text];
						if (!this.IsValidPropertyTypeClientValidation(ref obj, text, dictionary2, out errorMessage))
						{
							return false;
						}
					}
					dictionary.Add(text, obj);
				}
				this.eventCustomProperties = dictionary;
				return true;
			}
			return true;
		}

		// Token: 0x06007E72 RID: 32370 RVA: 0x0039AD20 File Offset: 0x00398F20
		private bool IsValidPropertyTypeClientValidation(ref object propertyValue, string property, Dictionary<string, SPPersistedColumnDefinition> eventSchema, out string errorMessage)
		{
			errorMessage = string.Empty;
			if (propertyValue != null)
			{
				try
				{
					if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(double) && propertyValue.GetType().Equals(typeof(decimal)))
					{
						propertyValue = (double)((decimal)propertyValue);
					}
					else if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(long) && propertyValue.GetType().Equals(typeof(int)))
					{
						propertyValue = (long)((int)propertyValue);
					}
					else if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(DateTime) && propertyValue.GetType().Equals(typeof(long)))
					{
						DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
						DateTime dateTime2 = new DateTime(dateTime.Ticks + (long)propertyValue * 10000L, DateTimeKind.Utc);
						propertyValue = dateTime2;
					}
					else if (SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type) == typeof(Guid) && propertyValue.GetType().Equals(typeof(string)))
					{
						propertyValue = new Guid((string)propertyValue);
					}
					else if (!this.IsValidPropertyTypeServerValidation(propertyValue, property, eventSchema, out errorMessage))
					{
						return false;
					}
				}
				catch (Exception)
				{
					errorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Data Type for property {0}", new object[] { property });
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x06007E73 RID: 32371 RVA: 0x0039AEF8 File Offset: 0x003990F8
		private bool IsValidPropertyTypeServerValidation(object propertyValue, string property, Dictionary<string, SPPersistedColumnDefinition> eventSchema, out string errorMessage)
		{
			errorMessage = string.Empty;
			if (propertyValue.GetType() != SPSimpleUsageEventDataAccess.GetPropertyType(eventSchema[property].Type))
			{
				errorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Data Type for property {0}", new object[] { property });
				return false;
			}
			if (eventSchema[property].MaxValue > -1)
			{
				if (propertyValue.GetType() != typeof(int))
				{
					errorMessage = "Enum property type should be integer";
					return false;
				}
				if ((int)propertyValue < 0 || (int)propertyValue > eventSchema[property].MaxValue)
				{
					errorMessage = "Property value is either less than zero or more than maxrange for the enum";
					return false;
				}
			}
			return true;
		}

		// Token: 0x06007E74 RID: 32372 RVA: 0x0039AFA3 File Offset: 0x003991A3
		private void Initialize(string eventName, bool validateData, object[] values, int offset, IList<SPColumnDefinition> columns)
		{
			this.eventCustomProperties = SPLogEventUsageEntry.ParseCustomProperties(values, offset, columns);
			if (validateData)
			{
				this.Initialize(eventName, true, this.eventCustomProperties);
			}
		}

		// Token: 0x06007E75 RID: 32373 RVA: 0x0039AFC8 File Offset: 0x003991C8
		private static Dictionary<string, object> ParseCustomProperties(object[] values, int startIndex, IList<SPColumnDefinition> columns)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			try
			{
				for (int i = 0; i < columns.Count; i++)
				{
					dictionary.Add(columns[i].Name, values[startIndex + i]);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7659848U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPLogEventUsageEntry : Failed to extract columns : {0}", new object[] { ex.ToString() });
			}
			return dictionary;
		}

		// Token: 0x04004782 RID: 18306
		private const string EmptyPropertyValue = "\t";

		// Token: 0x04004783 RID: 18307
		private Dictionary<string, object> eventCustomProperties;
	}
}
