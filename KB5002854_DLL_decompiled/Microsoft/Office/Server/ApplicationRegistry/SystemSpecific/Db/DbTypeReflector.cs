using System;
using System.Data;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DbTypeReflector : DotNetTypeReflector
{
	public override object Get(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, object instance)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootTypeDescriptor");
		}
		TypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
		TypeDescriptor typeDescriptor3 = null;
		if (typeDescriptor2 != null)
		{
			typeDescriptor3 = (typeDescriptor2.IsRoot() ? null : typeDescriptor2.GetParentTypeDescriptor());
		}
		if (instance != null && instance is DbAdapterObject && ((typeDescriptor2 != null && typeDescriptor2.Id == instanceRootTypeDescriptor.Id) || (typeDescriptor3 != null && typeDescriptor3.Id == instanceRootTypeDescriptor.Id)))
		{
			return ((DbAdapterObject)instance)[typeDescriptor.Name];
		}
		return base.Get(typeDescriptor, instanceRootTypeDescriptor, instance);
	}

	protected override object GetValueFromInstanceUsingChildTypeDescriptor(object instance, TypeDescriptor typeDescriptor)
	{
		if (instance == null)
		{
			return null;
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		IDataRecord dataRecord = instance as IDataRecord;
		if (instance is IDataReader dataReader)
		{
			try
			{
				if (dataReader.Read())
				{
					DbAdapterObject dbAdapterObject = new DbAdapterObject(dataReader.FieldCount);
					for (int i = 0; i < dataReader.FieldCount; i = checked(i + 1))
					{
						dbAdapterObject[dataReader.GetName(i)] = dataReader[i];
					}
					return dbAdapterObject;
				}
				return null;
			}
			finally
			{
				dataReader.Close();
			}
		}
		if (dataRecord != null)
		{
			return dataRecord[typeDescriptor.Name];
		}
		return base.GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor);
	}

	protected override object InstantiateType(Type type, TypeDescriptor typeDescriptor)
	{
		if (type.Equals(typeof(IDataRecord)))
		{
			return new TempDataRecord();
		}
		return base.InstantiateType(type, typeDescriptor);
	}

	protected override void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, TypeDescriptor typeDescriptor)
	{
		if (instance is TempDataRecord tempDataRecord)
		{
			tempDataRecord[typeDescriptor.Name] = value;
		}
		else
		{
			base.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
		}
	}
}
