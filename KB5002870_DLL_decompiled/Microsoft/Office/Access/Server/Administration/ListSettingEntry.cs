using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Administration;

internal abstract class ListSettingEntry
{
	internal enum EventLogCode
	{
		Add,
		Remove,
		Update
	}

	private bool m_initializedAttributes;

	private List<FieldInfo> m_fieldInfos;

	private List<FieldInfo> m_keys;

	private List<ValueSetting> m_settings;

	private bool m_isDirty;

	private EventLogCode m_eventLogCode;

	private string m_groupName;

	internal string GroupName
	{
		get
		{
			return m_groupName;
		}
		set
		{
			m_groupName = value;
		}
	}

	internal bool IsDirty => m_isDirty;

	internal List<FieldInfo> Keys
	{
		get
		{
			if (m_keys == null)
			{
				List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
				List<FieldInfo> list = new List<FieldInfo>();
				foreach (FieldInfo item in settingsFieldInfos)
				{
					if (SettingBase.TryGetAttribute<SettingKeyAttribute>(item, out var _))
					{
						list.Add(item);
					}
				}
				m_keys = list;
			}
			return m_keys;
		}
	}

	internal string UniqueKey
	{
		get
		{
			List<FieldInfo> keys = Keys;
			string[] array = new string[keys.Count * 2];
			int num = 0;
			foreach (FieldInfo item in keys)
			{
				SettingBase setting = GetSetting(item);
				string argumentName = setting.ArgumentName;
				string text = setting.ToString();
				array[num++] = argumentName;
				array[num++] = text;
			}
			return HelperMethods.LengthEncodeStrings(array);
		}
	}

	protected ListSettingEntry(SettingAttribute.Group group)
	{
		SetAttributes(SettingAttribute.GroupAttribute.GetGroupAttribute(group).GroupName);
		List<ValueSetting> settings = GetSettings();
		foreach (ValueSetting item in settings)
		{
			item.SetDefaultValue();
		}
	}

	public override bool Equals(object obj)
	{
		ListSettingEntry comparand = obj as ListSettingEntry;
		if (object.ReferenceEquals(obj, null))
		{
			return false;
		}
		return Equals(comparand);
	}

	public override int GetHashCode()
	{
		int num = base.GetHashCode();
		bool flag = false;
		foreach (FieldInfo key in Keys)
		{
			ValueSetting valueSetting = (ValueSetting)key.GetValue(this);
			if (!flag)
			{
				flag = true;
				num = valueSetting.GetHashCode();
			}
			else
			{
				num ^= valueSetting.GetHashCode();
			}
		}
		return num;
	}

	internal static T Create<T>(StringDictionary argumentsAndValues) where T : ListSettingEntry, new()
	{
		T result = new T();
		foreach (DictionaryEntry argumentsAndValue in argumentsAndValues)
		{
			ValueSetting setting = result.GetSetting(argumentsAndValue.Key.ToString());
			setting.SetValue(argumentsAndValue.Value.ToString());
		}
		return result;
	}

	internal static bool ValidateKey<T>(StringDictionary argumentAndValues) where T : ListSettingEntry, new()
	{
		T val = new T();
		List<FieldInfo> keys = val.Keys;
		foreach (FieldInfo item in keys)
		{
			SettingAttribute attribute = SettingBase.GetAttribute<SettingAttribute>(item);
			if (!argumentAndValues.ContainsKey(attribute.ArgumentName))
			{
				return false;
			}
		}
		return true;
	}

	internal static List<FieldInfo> GetSettingsFieldInfos(Type type)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		List<FieldInfo> list = new List<FieldInfo>(fields.Length);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			if (fieldType.IsSubclassOf(typeof(ValueSetting)))
			{
				list.Add(fieldInfo);
			}
		}
		return list;
	}

	internal virtual string Serialize()
	{
		try
		{
			List<ValueSetting> settings = GetSettings();
			string[] array = new string[settings.Count * 2];
			int num = 0;
			foreach (ValueSetting item in settings)
			{
				array[num++] = item.Id;
				string text = item.Serialize();
				array[num++] = text;
			}
			return HelperMethods.LengthEncodeStrings(array);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5276447u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ListSettingEntry.Serialize: Serialization failed. The following unexpected exception was caught: {0}", ex);
			throw;
		}
	}

	internal virtual bool Deserialize(string serializedEntry)
	{
		bool result = false;
		try
		{
			if (serializedEntry.StartsWith("<", StringComparison.InvariantCulture))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader reader = XmlReader.Create(serializedEntry))
				{
					xmlDocument.Load(reader);
				}
				foreach (XmlElement childNode in xmlDocument.DocumentElement.ChildNodes)
				{
					string name = childNode.Name;
					string innerText = childNode.InnerText;
					ValueSetting setting = GetSetting(name);
					setting.Deserialize(innerText);
				}
			}
			else
			{
				if (!HelperMethods.TryDecodeLengthEncodedString(serializedEntry, allowEmpty: true, out var decodedElements))
				{
					ULS.SendTraceTag(5276449u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ListSettingEntry.Deserialize: Failed to decode '{0}'.", serializedEntry);
					throw new InvalidOperationException();
				}
				int num = 0;
				while (num < decodedElements.Length)
				{
					string text = decodedElements[num++];
					string context = decodedElements[num++];
					bool upgraded;
					ValueSetting settingByIdOrUpgradedId = GetSettingByIdOrUpgradedId(text, out upgraded);
					if (settingByIdOrUpgradedId == null)
					{
						ULS.SendTraceTag(5276450u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerListSettingsEntry.Deserialize: The setting {0} is no longer a member of the list and was omitted", text);
					}
					else
					{
						settingByIdOrUpgradedId.Deserialize(context);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5276451u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ListSettingEntry.Deserialize: Deserialization failed. Serialization context is: {0}. The following unexpected exception was caught: {1}", serializedEntry, ex);
			throw;
		}
		return result;
	}

	internal ListSettingEntry Clone()
	{
		Type type = GetType();
		ConstructorInfo constructor = type.GetConstructor(new Type[0]);
		ListSettingEntry listSettingEntry = (ListSettingEntry)constructor.Invoke(new object[0]);
		listSettingEntry.SetAttributes(GroupName);
		List<ValueSetting> settings = GetSettings();
		List<ValueSetting> settings2 = listSettingEntry.GetSettings();
		for (int i = 0; i < settings.Count; i++)
		{
			ValueSetting valueSetting = settings[i];
			ValueSetting valueSetting2 = settings2[i];
			valueSetting2.SetValueDirect(valueSetting.ValueAsObject);
		}
		return listSettingEntry;
	}

	internal void LogChange(string userName)
	{
		switch (m_eventLogCode)
		{
		case EventLogCode.Remove:
			if (Keys.Count == 2)
			{
				SettingBase[] array5 = new SettingBase[2]
				{
					GetSetting(Keys[0]),
					GetSetting(Keys[1])
				};
				ULSEvent.eventAccSrv14ConfigDbListEntryRemoved_ssssss.Send(GroupName, array5[0].ArgumentName, array5[0].ToString(), array5[1].ArgumentName, array5[1].ToString(), userName);
			}
			else
			{
				SettingBase[] array6 = new SettingBase[1] { GetSetting(Keys[0]) };
				ULSEvent.eventAccSrv14ConfigDbListEntryRemoved_ssss.Send(GroupName, array6[0].ArgumentName, array6[0].ToString(), userName);
			}
			break;
		case EventLogCode.Add:
			if (Keys.Count == 2)
			{
				SettingBase[] array3 = new SettingBase[2]
				{
					GetSetting(Keys[0]),
					GetSetting(Keys[1])
				};
				ULSEvent.eventAccSrv14ConfigDbListEntryAdded_ssssss.Send(GroupName, array3[0].ArgumentName, array3[0].ToString(), array3[1].ArgumentName, array3[1].ToString(), userName);
			}
			else
			{
				SettingBase[] array4 = new SettingBase[1] { GetSetting(Keys[0]) };
				ULSEvent.eventAccSrv14ConfigDbListEntryAdded_ssss.Send(GroupName, array4[0].ArgumentName, array4[0].ToString(), userName);
			}
			break;
		case EventLogCode.Update:
			if (Keys.Count == 2)
			{
				SettingBase[] array = new SettingBase[2]
				{
					GetSetting(Keys[0]),
					GetSetting(Keys[1])
				};
				ULSEvent.eventAccSrv14ConfigDbListEntryModified_ssssss.Send(GroupName, array[0].ArgumentName, array[0].ToString(), array[1].ArgumentName, array[1].ToString(), userName);
			}
			else
			{
				SettingBase[] array2 = new SettingBase[1] { GetSetting(Keys[0]) };
				ULSEvent.eventAccSrv14ConfigDbListEntryModified_ssss.Send(GroupName, array2[0].ArgumentName, array2[0].ToString(), userName);
			}
			break;
		}
	}

	internal void SetDirty(EventLogCode eventLogCode)
	{
		m_eventLogCode = eventLogCode;
		m_isDirty = true;
	}

	internal void SetAttributes(string groupName)
	{
		if (m_initializedAttributes)
		{
			return;
		}
		GroupName = groupName;
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			ValueSetting valueSetting = GetSetting(item) as ValueSetting;
			valueSetting.SetAttributes(item.GetCustomAttributes(inherit: false));
		}
		m_initializedAttributes = true;
	}

	internal bool Equals(ListSettingEntry comparand)
	{
		if (object.ReferenceEquals(comparand, null))
		{
			return false;
		}
		if (object.ReferenceEquals(comparand, this))
		{
			return true;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (FieldInfo key in Keys)
		{
			ValueSetting obj = (ValueSetting)key.GetValue(this);
			ValueSetting valueSetting = (ValueSetting)key.GetValue(comparand);
			bool flag3 = valueSetting.Equals(obj);
			if (!flag2)
			{
				flag2 = true;
				flag = flag3;
			}
			else
			{
				flag = flag && flag3;
			}
		}
		return flag;
	}

	internal virtual void Validate()
	{
	}

	internal SettingBase GetSetting(FieldInfo fi)
	{
		return fi.GetValue(this) as SettingBase;
	}

	internal ValueSetting GetSetting(string argumentName)
	{
		if (!TryGetSetting(argumentName, out var result))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "A setting for argument {0} is not defined.", new object[1] { argumentName }), "argumentName");
		}
		return result;
	}

	internal bool TryGetSetting(string argumentName, out ValueSetting result)
	{
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			ValueSetting valueSetting = (ValueSetting)item.GetValue(this);
			if (string.Compare(valueSetting.ArgumentName.ToString(), argumentName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				result = valueSetting;
				return true;
			}
		}
		result = null;
		return false;
	}

	internal bool ContainsSetting(string argumentName)
	{
		ValueSetting result;
		return TryGetSetting(argumentName, out result);
	}

	internal void CopySettingsValuesToDictionary(StringDictionary dict)
	{
		dict.Clear();
		List<ValueSetting> settings = GetSettings();
		foreach (ValueSetting item in settings)
		{
			string argumentName = item.ArgumentName;
			dict.Add(argumentName, item.ToString());
		}
	}

	internal void ReportToSqm(ValueSetting.SqmOperation sqmOperation)
	{
		List<ValueSetting> settings = GetSettings();
		foreach (ValueSetting item in settings)
		{
			item.ReportToSqm(sqmOperation);
		}
	}

	private ValueSetting GetSettingByIdOrUpgradedId(string id, out bool upgraded)
	{
		upgraded = true;
		return null;
	}

	private List<ValueSetting> GetSettings()
	{
		if (m_settings == null)
		{
			List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
			List<ValueSetting> list = new List<ValueSetting>(settingsFieldInfos.Count);
			foreach (FieldInfo item in settingsFieldInfos)
			{
				list.Add(item.GetValue(this) as ValueSetting);
			}
			m_settings = list;
		}
		return m_settings;
	}

	private List<FieldInfo> GetSettingsFieldInfos()
	{
		if (m_fieldInfos == null)
		{
			m_fieldInfos = GetSettingsFieldInfos(GetType());
		}
		return m_fieldInfos;
	}
}
