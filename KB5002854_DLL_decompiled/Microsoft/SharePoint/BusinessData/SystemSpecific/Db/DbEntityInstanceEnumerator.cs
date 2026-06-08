using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class DbEntityInstanceEnumerator : MarshalByRefObject, IEnumerator, IDisposable, ICloseable
{
	private IDataReader dataReader;

	private ISharedEntityState sharedEntityState;

	private bool disposed;

	private GenericAdapterObject cachedCurrent;

	private long responseSize;

	public ISharedEntityState SharedEntityState => sharedEntityState;

	public virtual object Current
	{
		get
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			if (cachedCurrent == null)
			{
				GenericAdapterObject genericAdapterObject = new GenericAdapterObject(dataReader.FieldCount);
				for (int i = 0; i < dataReader.FieldCount; i++)
				{
					object obj = null;
					string name = dataReader.GetName(i);
					Type fieldType = dataReader.GetFieldType(i);
					try
					{
						obj = dataReader[name];
						if (obj == DBNull.Value)
						{
							obj = null;
						}
						int num = (int)SPUtility.GetObjectSize(obj);
						if (num > 0)
						{
							responseSize += num;
						}
						if (obj == null || obj.GetType().Equals(fieldType) || obj.GetType().IsSubclassOf(fieldType))
						{
							genericAdapterObject[name] = obj;
							continue;
						}
						if (fieldType.Equals(typeof(string)))
						{
							genericAdapterObject[name] = obj.ToString();
							continue;
						}
						throw new RuntimeException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbEntityInstanceEnumerator_MismatchedFieldTypes"), new object[3]
						{
							name,
							fieldType.FullName,
							obj.GetType().FullName
						}));
					}
					catch (IndexOutOfRangeException ex)
					{
						throw new RuntimeException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbEntityInstanceEnumerator_MissingField"), new object[1] { name }), (Exception)ex);
					}
				}
				cachedCurrent = genericAdapterObject;
			}
			return cachedCurrent;
		}
	}

	internal DbEntityInstanceEnumerator(IDataReader dataReader, ISharedEntityState sharedEntityState)
	{
		if (dataReader == null)
		{
			throw new ArgumentNullException("dataReader");
		}
		this.sharedEntityState = sharedEntityState;
		this.dataReader = dataReader;
		cachedCurrent = null;
	}

	~DbEntityInstanceEnumerator()
	{
		Dispose(disposing: false);
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}

	public virtual bool MoveNext()
	{
		cachedCurrent = null;
		bool flag = false;
		if (!dataReader.IsClosed)
		{
			flag = dataReader.Read();
			if (!flag)
			{
				dataReader.Close();
			}
		}
		return flag;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			disposed = true;
			SPBandwidthUsageMonitoredScope sPBandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null);
			sPBandwidthUsageMonitoredScope.RequestContentLen = 0;
			sPBandwidthUsageMonitoredScope.ResponseContentLen = (int)responseSize;
			sPBandwidthUsageMonitoredScope.Result = 200;
			SPBandwidthUsageMonitoredScope sPBandwidthUsageMonitoredScope2 = sPBandwidthUsageMonitoredScope;
			sPBandwidthUsageMonitoredScope2.Dispose();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void Close()
	{
		dataReader.Close();
	}
}
