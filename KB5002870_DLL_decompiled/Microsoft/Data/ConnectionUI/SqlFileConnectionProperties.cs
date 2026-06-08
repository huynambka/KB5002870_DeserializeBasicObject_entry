using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Win32;

namespace Microsoft.Data.ConnectionUI;

public class SqlFileConnectionProperties : SqlConnectionProperties
{
	private class DataSourceConverter : StringConverter
	{
		private StandardValuesCollection _standardValues;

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
			if (_standardValues == null)
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Microsoft SQL Server\\Instance Names\\SQL");
				if (registryKey != null)
				{
					string[] array = null;
					using (registryKey)
					{
						array = registryKey.GetValueNames();
					}
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = ".\\" + array[i];
					}
					_standardValues = new StandardValuesCollection(array);
				}
				else
				{
					_standardValues = new StandardValuesCollection(new string[0]);
				}
			}
			return _standardValues;
		}
	}

	private string _defaultDataSource;

	public override bool IsComplete
	{
		get
		{
			if (!base.IsComplete)
			{
				return false;
			}
			if (!(base.ConnectionStringBuilder["AttachDbFilename"] is string) || (base.ConnectionStringBuilder["AttachDbFilename"] as string).Length == 0)
			{
				return false;
			}
			return true;
		}
	}

	public SqlFileConnectionProperties()
		: this(null)
	{
	}

	public SqlFileConnectionProperties(string defaultInstanceName)
	{
		_defaultDataSource = ".";
		if (defaultInstanceName != null && defaultInstanceName.Length > 0)
		{
			_defaultDataSource = _defaultDataSource + "\\" + defaultInstanceName;
		}
		LocalReset();
	}

	public override void Reset()
	{
		base.Reset();
		LocalReset();
	}

	public override void Test()
	{
		string text = base.ConnectionStringBuilder["AttachDbFilename"] as string;
		try
		{
			if (text == null || text.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("SqlFileConnectionProperties_NoFileSpecified"));
			}
			base.ConnectionStringBuilder["AttachDbFilename"] = Path.GetFullPath(text);
			if (!File.Exists(base.ConnectionStringBuilder["AttachDbFilename"] as string))
			{
				throw new InvalidOperationException(SR.GetString("SqlFileConnectionProperties_CannotTestNonExistentMdf"));
			}
			base.Test();
		}
		catch (SqlException ex)
		{
			if (ex.Number == -2)
			{
				throw new ApplicationException(ex.Errors[0].Message + Environment.NewLine + SR.GetString("SqlFileConnectionProperties_TimeoutReasons"));
			}
			throw;
		}
		finally
		{
			if (text != null && text.Length > 0)
			{
				base.ConnectionStringBuilder["AttachDbFilename"] = text;
			}
		}
	}

	protected override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		PropertyDescriptorCollection propertyDescriptorCollection = base.GetProperties(attributes);
		PropertyDescriptor propertyDescriptor = propertyDescriptorCollection.Find("DataSource", ignoreCase: true);
		if (propertyDescriptor != null)
		{
			int num = propertyDescriptorCollection.IndexOf(propertyDescriptor);
			PropertyDescriptor[] array = new PropertyDescriptor[propertyDescriptorCollection.Count];
			propertyDescriptorCollection.CopyTo(array, 0);
			array[num] = new DynamicPropertyDescriptor(propertyDescriptor, new TypeConverterAttribute(typeof(DataSourceConverter)));
			(array[num] as DynamicPropertyDescriptor).CanResetValueHandler = CanResetDataSource;
			(array[num] as DynamicPropertyDescriptor).ResetValueHandler = ResetDataSource;
			propertyDescriptorCollection = new PropertyDescriptorCollection(array, readOnly: true);
		}
		return propertyDescriptorCollection;
	}

	private void LocalReset()
	{
		this["Data Source"] = _defaultDataSource;
		this["User Instance"] = true;
		this["Connection Timeout"] = 30;
	}

	private bool CanResetDataSource(object component)
	{
		if (this["Data Source"] is string)
		{
			return !(this["Data Source"] as string).Equals(_defaultDataSource, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void ResetDataSource(object component)
	{
		this["Data Source"] = _defaultDataSource;
	}
}
