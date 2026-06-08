using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class DbTypeReflector : DotNetTypeReflector
{
	private static object sync = new object();

	private static DbTypeReflector instance;

	public new static ITypeReflector Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new DbTypeReflector();
					}
				}
			}
			return (ITypeReflector)(object)instance;
		}
	}

	protected DbTypeReflector()
	{
	}

	public override object Get(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootTypeDescriptor");
		}
		ITypeDescriptor val = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
		ITypeDescriptor val2 = null;
		if (val != null)
		{
			val2 = (val.IsRoot() ? null : val.GetParentTypeDescriptor());
		}
		GenericAdapterObject genericAdapterObject = instance as GenericAdapterObject;
		IDbDataParameter dbDataParameter = ((genericAdapterObject == null) ? (instance as IDbDataParameter) : null);
		if (genericAdapterObject != null && ((val != null && ((IMetadataStruct)val).Id == ((IMetadataStruct)instanceRootTypeDescriptor).Id) || (val2 != null && ((IMetadataStruct)val2).Id == ((IMetadataStruct)instanceRootTypeDescriptor).Id)))
		{
			return genericAdapterObject[typeDescriptor.LobName];
		}
		if (dbDataParameter != null)
		{
			return base.Get(typeDescriptor, instanceRootTypeDescriptor, dbDataParameter.Value);
		}
		return base.Get(typeDescriptor, instanceRootTypeDescriptor, instance);
	}

	protected override object GetValueFromInstanceUsingChildTypeDescriptor(object instance, ITypeDescriptor typeDescriptor)
	{
		double num = 0.0;
		SPBandwidthUsageMonitoredScope sPBandwidthUsageMonitoredScope = null;
		object obj = null;
		if (instance == null)
		{
			return null;
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		IDataRecord dataRecord = instance as IDataRecord;
		IDataReader dataReader = instance as IDataReader;
		IDbDataParameter dbDataParameter = instance as IDbDataParameter;
		if (dataReader != null)
		{
			try
			{
				if (dataReader.Read())
				{
					GenericAdapterObject genericAdapterObject = new GenericAdapterObject(dataReader.FieldCount);
					for (int i = 0; i < dataReader.FieldCount; i++)
					{
						object obj2 = dataReader[i];
						if (obj2 == DBNull.Value)
						{
							obj2 = null;
						}
						int num2 = (int)SPUtility.GetObjectSize(obj2);
						if (num2 > 0)
						{
							num += (double)num2;
						}
						genericAdapterObject[dataReader.GetName(i)] = obj2;
					}
					return genericAdapterObject;
				}
				return null;
			}
			finally
			{
				if (num > 0.0)
				{
					using (sPBandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null))
					{
						sPBandwidthUsageMonitoredScope.RequestContentLen = 0;
						sPBandwidthUsageMonitoredScope.ResponseContentLen = (int)num;
						sPBandwidthUsageMonitoredScope.Result = 200;
					}
				}
				dataReader.Close();
			}
		}
		obj = ((dataRecord != null) ? dataRecord[typeDescriptor.LobName] : ((dbDataParameter == null) ? base.GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor) : base.GetValueFromInstanceUsingChildTypeDescriptor(dbDataParameter.Value, typeDescriptor)));
		int num3 = (int)SPUtility.GetObjectSize(obj);
		if (num3 > 0)
		{
			num = num3;
		}
		using (sPBandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null))
		{
			sPBandwidthUsageMonitoredScope.RequestContentLen = 0;
			sPBandwidthUsageMonitoredScope.ResponseContentLen = (int)num;
			sPBandwidthUsageMonitoredScope.Result = 200;
			return obj;
		}
	}

	protected override object InstantiateType(Type type, ITypeDescriptor typeDescriptor)
	{
		if (typeof(IDataRecord).IsAssignableFrom(type))
		{
			return new GenericAdapterObject(((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptor.GetChildTypeDescriptors()).Count);
		}
		return base.InstantiateType(type, typeDescriptor);
	}

	public override object Instantiate(ITypeDescriptor typeDescriptor)
	{
		Type dotNetType = GetDotNetType(typeDescriptor);
		return InstantiateType(dotNetType, typeDescriptor);
	}

	protected override void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, ITypeDescriptor typeDescriptor)
	{
		if (instance is GenericAdapterObject genericAdapterObject)
		{
			genericAdapterObject[typeDescriptor.LobName] = value;
		}
		else
		{
			base.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
		}
	}

	public override Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
	{
		if (string.IsNullOrEmpty(abstractTypeName))
		{
			throw new ArgumentNullException("abstractTypeName");
		}
		if (abstractTypeName.Length < 15)
		{
			return base.ResolveDotNetType(abstractTypeName, lobSystemStruct);
		}
		try
		{
			return Type.GetType(abstractTypeName, throwOnError: true);
		}
		catch (ArgumentException)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InvalidTypeName"), new object[1] { abstractTypeName }));
		}
	}
}
