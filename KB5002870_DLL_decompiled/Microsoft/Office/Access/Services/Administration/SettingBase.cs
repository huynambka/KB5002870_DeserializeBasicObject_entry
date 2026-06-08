using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal abstract class SettingBase
{
	private object[] m_attributes;

	private bool m_isDirty;

	private AccessServicesWebServiceApplication m_applicationObject;

	private string m_propertyAccessor;

	internal bool IsDirty => m_isDirty;

	internal string ArgumentName
	{
		get
		{
			SettingAttribute attribute = GetAttribute<SettingAttribute>();
			return attribute.ArgumentName;
		}
	}

	internal string GroupName
	{
		get
		{
			SettingAttribute attribute = GetAttribute<SettingAttribute>();
			return attribute.GroupName;
		}
	}

	internal string CommandName
	{
		get
		{
			SettingAttribute attribute = GetAttribute<SettingAttribute>();
			return attribute.CommandName;
		}
	}

	internal string HelpText
	{
		get
		{
			SettingAttribute attribute = GetAttribute<SettingAttribute>();
			return attribute.HelpText;
		}
	}

	internal string Id
	{
		get
		{
			SettingAttribute attribute = GetAttribute<SettingAttribute>();
			return attribute.Id;
		}
	}

	internal AccessServicesWebServiceApplication ApplicationObject
	{
		get
		{
			return m_applicationObject;
		}
		set
		{
			m_applicationObject = value;
		}
	}

	internal string PropertyAccessor
	{
		get
		{
			return m_propertyAccessor;
		}
		set
		{
			m_propertyAccessor = value;
		}
	}

	internal SettingBase()
	{
	}

	internal SettingBase(AccessServicesWebServiceApplication applicationObject)
	{
		m_applicationObject = applicationObject;
	}

	internal static T GetAttribute<T>(FieldInfo field) where T : class
	{
		if (!TryGetAttribute<T>(field, out var attribute))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Expecting an associated {0} attribute with setting", new object[1] { typeof(T).Name }));
		}
		return attribute;
	}

	internal static Type GetAccessServerEnumType(Type settingType)
	{
		if (settingType.IsGenericType && settingType.GetGenericArguments()[0].IsEnum)
		{
			return settingType.GetGenericArguments()[0];
		}
		if (settingType.BaseType != null)
		{
			return GetAccessServerEnumType(settingType.BaseType);
		}
		return null;
	}

	internal static bool TryGetAttribute<T>(FieldInfo field, out T attribute) where T : class
	{
		object[] customAttributes = field.GetCustomAttributes(inherit: false);
		return TryGetAttribute<T>(customAttributes, out attribute);
	}

	internal abstract void SetDefaultValue();

	internal abstract void ReportToSqm();

	internal virtual void SetAttributes(object[] attributes)
	{
		m_attributes = attributes;
		if (TryGetAttribute<SettingAttribute>(out var attribute))
		{
			m_propertyAccessor = attribute.ArgumentName;
		}
	}

	internal void LogChange(string userName)
	{
		ULSEvent.eventAccSrvConfigDbPropertySet_sssss.Send(BrandStrings.AccessServices, BrandStrings.OfficeServerSharedServicesDatabase, GroupName, ArgumentName, StringUtilities.ToScrubString(userName));
	}

	internal bool TryGetAttribute<T>(out T attribute) where T : class
	{
		return TryGetAttribute<T>(m_attributes, out attribute);
	}

	internal object ObtainValue()
	{
		if ((SPPersistedObject)(object)ApplicationObject == (SPPersistedObject)null)
		{
			return null;
		}
		if (PropertyAccessor == null)
		{
			return null;
		}
		return ((object)ApplicationObject).GetType().InvokeMember(PropertyAccessor, BindingFlags.GetProperty, null, ApplicationObject, null, CultureInfo.InvariantCulture);
	}

	protected void SetDirty()
	{
		m_isDirty = true;
	}

	protected void ClearDirty()
	{
		m_isDirty = false;
	}

	protected T GetAttribute<T>() where T : class
	{
		if (TryGetAttribute<T>(out var attribute))
		{
			return attribute;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Expecting an associated {0} attribute with setting", new object[1] { typeof(T).Name }));
	}

	private static bool TryGetAttribute<T>(object[] attributes, out T attribute) where T : class
	{
		attribute = null;
		foreach (object obj in attributes)
		{
			attribute = obj as T;
			if (attribute != null)
			{
				return true;
			}
		}
		return false;
	}
}
