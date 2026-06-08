using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EntityDataTableAdapter
{
	public const string ColNameSerializedId = "BdcIdentity";

	private const int ALL_ROWS_SENTINEL = -1;

	private ISharedEntityState sharedEntityState;

	private IEntityInstanceEnumerator dataSource;

	private DataTable dataTable;

	private bool createSerializedIdColumn;

	public DataTable EntitiesAsDataTable => dataTable;

	public IEntityInstance this[int index]
	{
		get
		{
			IEntityInstance val = null;
			try
			{
				return (IEntityInstance)(object)new AbstractEntityInstance((SharedEntityState)(object)sharedEntityState, dataTable.Rows[index]);
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating IEntityInstance in EntityDataTableAdapter");
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num++;
					}
				}
				throw ex.InnerException;
			}
		}
	}

	public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		Initialize(dataSource, 0u, -1);
	}

	public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, bool createSerializedIdColumn)
	{
		this.createSerializedIdColumn = createSerializedIdColumn;
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		Initialize(dataSource, 0u, -1);
	}

	public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, int rowCount)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		Initialize(dataSource, 0u, rowCount);
	}

	public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, int rowCount, bool createSerializedIdColumn)
	{
		this.createSerializedIdColumn = createSerializedIdColumn;
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		Initialize(dataSource, 0u, rowCount);
	}

	public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, uint offsetFromStart, int rowCount)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		Initialize(dataSource, offsetFromStart, rowCount);
	}

	public EntityDataTableAdapter(IEntityInstanceEnumerator dataSource, uint offsetFromStart, int rowCount, bool createSerializedIdColumn)
	{
		this.createSerializedIdColumn = createSerializedIdColumn;
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		Initialize(dataSource, offsetFromStart, rowCount);
	}

	private void Initialize(IEntityInstanceEnumerator givenDataSource, uint offsetFromStart, int rowCount)
	{
		sharedEntityState = givenDataSource.SharedEntityState;
		dataSource = givenDataSource;
		try
		{
			dataTable = givenDataSource.SharedEntityState.DataTableForm.Clone();
			if (createSerializedIdColumn)
			{
				dataTable.Columns.Add(new DataColumn("BdcIdentity", typeof(string)));
			}
			Populate(offsetFromStart, rowCount);
		}
		finally
		{
			((ICloseable)givenDataSource).Close();
		}
	}

	private void Populate(uint offsetFromStart, int rowCount)
	{
		if (rowCount < 0)
		{
			rowCount = int.MaxValue;
		}
		for (int i = 0; i < offsetFromStart; i++)
		{
			if (!((IEnumerator)dataSource).MoveNext())
			{
				break;
			}
		}
		int num = 0;
		while (((IEnumerator)dataSource).MoveNext() && num < rowCount)
		{
			IDataRowProvider dataRowProvider = ((IEnumerator<IEntityInstance>)dataSource).Current as IDataRowProvider;
			dataRowProvider.EntityAsFormattedDataRow(dataTable);
			num++;
		}
	}
}
