using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DeferredUpdateSink
{
	[Flags]
	private enum UpdateObjects
	{
		None = 0,
		Cube = 1,
		Database = 2,
		MdxScript = 4
	}

	private readonly DataModelingSandbox sandbox;

	private readonly DataModelingSandboxAmo sandboxImpl;

	private readonly HashSet<Dimension> dimensions = new HashSet<Dimension>();

	private readonly HashSet<DataSource> dataSources = new HashSet<DataSource>();

	private readonly HashSet<MeasureGroup> measureGroups = new HashSet<MeasureGroup>();

	private UpdateObjects updateObjects;

	public bool IsEmpty
	{
		get
		{
			if (dimensions.Count == 0 && dataSources.Count == 0 && measureGroups.Count == 0)
			{
				return updateObjects == UpdateObjects.None;
			}
			return false;
		}
	}

	internal DeferredUpdateSink(DataModelingSandboxAmo sandboxImpl)
	{
		this.sandboxImpl = sandboxImpl;
		sandbox = sandboxImpl?.Sandbox;
		updateObjects = UpdateObjects.None;
	}

	public void RegisterDimension(Dimension dimension)
	{
		if (sandbox != null)
		{
			dimensions.Add(dimension);
		}
	}

	public void RegisterDataSource(DataSource dataSource)
	{
		if (sandbox != null)
		{
			dataSources.Add(dataSource);
		}
	}

	public void RegisterMeasureGroup(MeasureGroup mg)
	{
		if (sandbox != null)
		{
			measureGroups.Add(mg);
		}
	}

	public void RegisterMdxScript()
	{
		if (sandbox != null)
		{
			updateObjects |= UpdateObjects.MdxScript;
		}
	}

	public void RegisterDatabase()
	{
		if (sandbox != null)
		{
			updateObjects |= UpdateObjects.Database;
		}
	}

	public void RegisterCube()
	{
		if (sandbox != null)
		{
			updateObjects |= UpdateObjects.Cube;
		}
	}

	private void Clear()
	{
		dimensions.Clear();
		dataSources.Clear();
		measureGroups.Clear();
		updateObjects = UpdateObjects.None;
	}

	public void DoUpdates()
	{
		if (sandbox == null)
		{
			Util.DebugVerify(IsEmpty);
		}
		else if (!IsEmpty)
		{
			sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.Cancellable, delegate
			{
				DoUpdatesImpl();
			});
			Clear();
		}
	}

	private void DoUpdatesImpl()
	{
		bool flag = (updateObjects & UpdateObjects.Database) != 0;
		bool flag2 = (updateObjects & UpdateObjects.Cube) != 0;
		bool flag3 = (updateObjects & UpdateObjects.MdxScript) != 0;
		if (flag)
		{
			flag2 = false;
			flag3 = false;
		}
		if (flag2)
		{
			flag3 = false;
		}
		Database database = sandboxImpl.Database;
		Cube cube = sandboxImpl.Cube;
		if (!flag)
		{
			foreach (Dimension dimension in dimensions)
			{
				((MajorObject)dimension).Update((UpdateOptions)1);
			}
		}
		if (!flag && !flag2)
		{
			foreach (MeasureGroup measureGroup in measureGroups)
			{
				((MajorObject)measureGroup).Update((UpdateOptions)1);
			}
		}
		if (!flag)
		{
			foreach (DataSource dataSource in dataSources)
			{
				((MajorObject)dataSource).Update((UpdateOptions)1);
			}
		}
		if (flag3 && cube != null)
		{
			IDataModelingMeasureCollection measures = sandbox.Measures;
			measures.UpdateNowOrLater();
		}
		if (flag2)
		{
			((MajorObject)cube).Update((UpdateOptions)1);
		}
		if (flag)
		{
			((MajorObject)database).Update((UpdateOptions)1);
		}
	}
}
