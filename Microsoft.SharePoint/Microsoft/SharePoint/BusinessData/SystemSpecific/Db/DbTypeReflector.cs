using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200376D RID: 14189
	internal class DbTypeReflector : DotNetTypeReflector
	{
		// Token: 0x06020DC0 RID: 134592 RVA: 0x00B620F4 File Offset: 0x00B602F4
		protected DbTypeReflector()
		{
		}

		// Token: 0x1700A734 RID: 42804
		// (get) Token: 0x06020DC1 RID: 134593 RVA: 0x00B620FC File Offset: 0x00B602FC
		public new static ITypeReflector Instance
		{
			get
			{
				if (DbTypeReflector.instance == null)
				{
					lock (DbTypeReflector.sync)
					{
						if (DbTypeReflector.instance == null)
						{
							DbTypeReflector.instance = new DbTypeReflector();
						}
					}
				}
				return DbTypeReflector.instance;
			}
		}

		// Token: 0x06020DC2 RID: 134594 RVA: 0x00B62154 File Offset: 0x00B60354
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
			ITypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
			ITypeDescriptor typeDescriptor3 = null;
			if (typeDescriptor2 != null)
			{
				typeDescriptor3 = (typeDescriptor2.IsRoot() ? null : typeDescriptor2.GetParentTypeDescriptor());
			}
			GenericAdapterObject genericAdapterObject = instance as GenericAdapterObject;
			IDbDataParameter dbDataParameter = ((genericAdapterObject == null) ? (instance as IDbDataParameter) : null);
			if (genericAdapterObject != null && ((typeDescriptor2 != null && typeDescriptor2.Id == instanceRootTypeDescriptor.Id) || (typeDescriptor3 != null && typeDescriptor3.Id == instanceRootTypeDescriptor.Id)))
			{
				return genericAdapterObject[typeDescriptor.LobName];
			}
			if (dbDataParameter != null)
			{
				return base.Get(typeDescriptor, instanceRootTypeDescriptor, dbDataParameter.Value);
			}
			return base.Get(typeDescriptor, instanceRootTypeDescriptor, instance);
		}

		// Token: 0x06020DC3 RID: 134595 RVA: 0x00B62208 File Offset: 0x00B60408
		protected override object GetValueFromInstanceUsingChildTypeDescriptor(object instance, ITypeDescriptor typeDescriptor)
		{
			double num = 0.0;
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
			SPBandwidthUsageMonitoredScope spbandwidthUsageMonitoredScope;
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
						SPBandwidthUsageMonitoredScope spbandwidthUsageMonitoredScope2;
						spbandwidthUsageMonitoredScope = (spbandwidthUsageMonitoredScope2 = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null));
						try
						{
							spbandwidthUsageMonitoredScope.RequestContentLen = 0;
							spbandwidthUsageMonitoredScope.ResponseContentLen = (int)num;
							spbandwidthUsageMonitoredScope.Result = 200;
						}
						finally
						{
							if (spbandwidthUsageMonitoredScope2 != null)
							{
								((IDisposable)spbandwidthUsageMonitoredScope2).Dispose();
							}
						}
					}
					dataReader.Close();
				}
			}
			if (dataRecord != null)
			{
				obj = dataRecord[typeDescriptor.LobName];
			}
			else if (dbDataParameter != null)
			{
				obj = base.GetValueFromInstanceUsingChildTypeDescriptor(dbDataParameter.Value, typeDescriptor);
			}
			else
			{
				obj = base.GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor);
			}
			int num3 = (int)SPUtility.GetObjectSize(obj);
			if (num3 > 0)
			{
				num = (double)num3;
			}
			SPBandwidthUsageMonitoredScope spbandwidthUsageMonitoredScope3;
			spbandwidthUsageMonitoredScope = (spbandwidthUsageMonitoredScope3 = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null));
			try
			{
				spbandwidthUsageMonitoredScope.RequestContentLen = 0;
				spbandwidthUsageMonitoredScope.ResponseContentLen = (int)num;
				spbandwidthUsageMonitoredScope.Result = 200;
			}
			finally
			{
				if (spbandwidthUsageMonitoredScope3 != null)
				{
					((IDisposable)spbandwidthUsageMonitoredScope3).Dispose();
				}
			}
			return obj;
		}

		// Token: 0x06020DC4 RID: 134596 RVA: 0x00B623BC File Offset: 0x00B605BC
		protected override object InstantiateType(Type type, ITypeDescriptor typeDescriptor)
		{
			if (typeof(IDataRecord).IsAssignableFrom(type))
			{
				return new GenericAdapterObject(typeDescriptor.GetChildTypeDescriptors().Count);
			}
			return base.InstantiateType(type, typeDescriptor);
		}

		// Token: 0x06020DC5 RID: 134597 RVA: 0x00B623EC File Offset: 0x00B605EC
		public override object Instantiate(ITypeDescriptor typeDescriptor)
		{
			Type dotNetType = this.GetDotNetType(typeDescriptor);
			return this.InstantiateType(dotNetType, typeDescriptor);
		}

		// Token: 0x06020DC6 RID: 134598 RVA: 0x00B6240C File Offset: 0x00B6060C
		protected override void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, ITypeDescriptor typeDescriptor)
		{
			GenericAdapterObject genericAdapterObject = instance as GenericAdapterObject;
			if (genericAdapterObject != null)
			{
				genericAdapterObject[typeDescriptor.LobName] = value;
				return;
			}
			base.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
		}

		// Token: 0x06020DC7 RID: 134599 RVA: 0x00B6243C File Offset: 0x00B6063C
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
			Type type;
			try
			{
				type = Type.GetType(abstractTypeName, true);
			}
			catch (ArgumentException)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InvalidTypeName"), new object[] { abstractTypeName }));
			}
			return type;
		}

		// Token: 0x0401AB2A RID: 109354
		private static object sync = new object();

		// Token: 0x0401AB2B RID: 109355
		private static DbTypeReflector instance;
	}
}
