using System;
using System.ComponentModel;
using Microsoft.Win32;

namespace Microsoft.Data.ConnectionUI;

public class OleDBSqlConnectionProperties : OleDBSpecializedConnectionProperties
{
	private class SqlProviderConverter : StringConverter
	{
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			return new StandardValuesCollection(new string[2] { "SQLOLEDB", "SQLNCLI" });
		}
	}

	private static bool _sqlNativeClientRegistered;

	private static bool _gotSqlNativeClientRegistered;

	public override bool IsComplete
	{
		get
		{
			if (!base.IsComplete)
			{
				return false;
			}
			if (!(base.ConnectionStringBuilder["Data Source"] is string) || (base.ConnectionStringBuilder["Data Source"] as string).Length == 0)
			{
				return false;
			}
			if ((base.ConnectionStringBuilder["Integrated Security"] == null || !base.ConnectionStringBuilder["Integrated Security"].ToString().Equals("SSPI", StringComparison.OrdinalIgnoreCase)) && (!(base.ConnectionStringBuilder["User ID"] is string) || (base.ConnectionStringBuilder["User ID"] as string).Length == 0))
			{
				return false;
			}
			return true;
		}
	}

	private static bool SqlNativeClientRegistered
	{
		get
		{
			if (!_gotSqlNativeClientRegistered)
			{
				RegistryKey registryKey = null;
				try
				{
					registryKey = Registry.ClassesRoot.OpenSubKey("SQLNCLI");
					_sqlNativeClientRegistered = registryKey != null;
				}
				finally
				{
					registryKey?.Close();
				}
				_gotSqlNativeClientRegistered = true;
			}
			return _sqlNativeClientRegistered;
		}
	}

	public OleDBSqlConnectionProperties()
		: base("SQLOLEDB")
	{
		LocalReset();
	}

	public override void Reset()
	{
		base.Reset();
		LocalReset();
	}

	protected override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		PropertyDescriptorCollection properties = base.GetProperties(attributes);
		if (SqlNativeClientRegistered && properties.Find("Provider", ignoreCase: true) is DynamicPropertyDescriptor dynamicPropertyDescriptor)
		{
			if (!base.DisableProviderSelection)
			{
				dynamicPropertyDescriptor.SetIsReadOnly(value: false);
			}
			dynamicPropertyDescriptor.SetConverterType(typeof(SqlProviderConverter));
		}
		return properties;
	}

	private void LocalReset()
	{
		this["Integrated Security"] = "SSPI";
	}
}
