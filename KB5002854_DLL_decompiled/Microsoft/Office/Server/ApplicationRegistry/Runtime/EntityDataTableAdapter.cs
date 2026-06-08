using System;
using System.Data;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EntityDataTableAdapter
{
	public const string ColNameSerializedId = "__serializedId";

	private const int ALL_ROWS_SENTINEL = -1;

	private SharedEntityState sharedEntityState;

	private IEntityInstanceEnumerator dataSource;

	private DataTable dataTable;

	private bool createSerializedIdColumn;

	public DataTable EntitiesAsDataTable => dataTable;

	public IEntityInstance this[int index]
	{
		get
		{
			IEntityInstance entityInstance = null;
			try
			{
				return (IEntityInstance)sharedEntityState.LobSystem.SystemEntityConstructor.Invoke(new object[2]
				{
					sharedEntityState,
					dataTable.Rows[index]
				});
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987694u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating IEntityInstance in EntityDataTableAdapter");
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(925987695u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(925987696u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num = checked(num + 1);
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

	private void Initialize(IEntityInstanceEnumerator dataSource, uint offsetFromStart, int rowCount)
	{
		sharedEntityState = dataSource.SharedEntityState;
		this.dataSource = dataSource;
		try
		{
			dataTable = dataSource.SharedEntityState.DataTableForm.Clone();
			if (createSerializedIdColumn)
			{
				dataTable.Columns.Add(new DataColumn("__serializedId", typeof(string)));
			}
			Populate(offsetFromStart, rowCount);
		}
		finally
		{
			dataSource.Close();
		}
	}

	protected void Populate(uint offsetFromStart, int rowCount)
	{
		if (rowCount < 0)
		{
			rowCount = int.MaxValue;
		}
		checked
		{
			for (int i = 0; i < offsetFromStart; i++)
			{
				if (!dataSource.MoveNext())
				{
					break;
				}
			}
			int num = 0;
			while (dataSource.MoveNext() && num < rowCount)
			{
				IEntityInstance current = dataSource.Current;
				current.EntityAsFormattedDataRow(dataTable);
				num++;
			}
		}
	}
}
