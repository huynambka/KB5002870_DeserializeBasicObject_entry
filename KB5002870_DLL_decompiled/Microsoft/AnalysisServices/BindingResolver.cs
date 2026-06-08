using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("BDC0F126-F68C-445d-8045-62AED2B5BC8F")]
internal sealed class BindingResolver
{
	private BindingResolver()
	{
	}

	public static Cube GetCube(IMajorObject obj, Binding binding)
	{
		if (obj == null || binding == null)
		{
			return null;
		}
		string text = null;
		Database parentDatabase = obj.ParentDatabase;
		if (parentDatabase == null)
		{
			return null;
		}
		if (binding is CubeAttributeBinding)
		{
			text = ((CubeAttributeBinding)binding).CubeID;
		}
		else if (binding is CubeDimensionBinding)
		{
			if (((CubeDimensionBinding)binding).DataSourceID == ".")
			{
				text = ((CubeDimensionBinding)binding).CubeID;
			}
		}
		else if (binding is MeasureGroupBinding && ((MeasureGroupBinding)binding).DataSourceID == ".")
		{
			text = ((MeasureGroupBinding)binding).CubeID;
		}
		if (text == null)
		{
			return null;
		}
		return parentDatabase.Cubes.Find(text);
	}

	public static Cube GetCube(Database db, MeasureGroupBinding binding)
	{
		if (db == null || binding == null || !(binding.DataSourceID == "."))
		{
			return null;
		}
		return db.Cubes.Find(binding.CubeID);
	}

	public static MeasureGroup GetMeasureGroup(Database db, MeasureGroupBinding binding)
	{
		if (db != null && binding != null && binding.DataSourceID == ".")
		{
			Cube cube = db.Cubes.Find(binding.CubeID);
			if (cube != null)
			{
				return cube.MeasureGroups.Find(binding.MeasureGroupID);
			}
		}
		return null;
	}

	public static DataSource GetDataSource(Database database, Binding binding, bool followReferences)
	{
		if (binding == null || database == null)
		{
			return null;
		}
		if (binding is DataSourceViewBinding)
		{
			if (followReferences)
			{
				return database.DataSourceViews.Find(((DataSourceViewBinding)binding).DataSourceViewID)?.DataSourceOrNull;
			}
		}
		else if (binding is DsvTableBinding)
		{
			if (followReferences)
			{
				return database.DataSourceViews.Find(((DsvTableBinding)binding).DataSourceViewID)?.DataSourceOrNull;
			}
		}
		else
		{
			string text = null;
			if (binding is DimensionBinding)
			{
				text = ((DimensionBinding)binding).DataSourceID;
			}
			else if (binding is CubeDimensionBinding)
			{
				text = ((CubeDimensionBinding)binding).DataSourceID;
			}
			else if (binding is MeasureGroupBinding)
			{
				text = ((MeasureGroupBinding)binding).DataSourceID;
			}
			else if (binding is TableBinding)
			{
				text = ((TableBinding)binding).DataSourceID;
			}
			else if (binding is QueryBinding)
			{
				text = ((QueryBinding)binding).DataSourceID;
			}
			if (text != null)
			{
				return database.DataSources.Find(text);
			}
		}
		return null;
	}

	public static DataSourceView GetDataSourceView(Database database, Binding binding, bool followReferences)
	{
		if (binding == null || database == null)
		{
			return null;
		}
		if (binding is DataSourceViewBinding)
		{
			return database.DataSourceViews.Find(((DataSourceViewBinding)binding).DataSourceViewID);
		}
		if (binding is DsvTableBinding)
		{
			return database.DataSourceViews.Find(((DsvTableBinding)binding).DataSourceViewID);
		}
		return null;
	}

	public static Dimension GetDimension(Database database, Binding binding)
	{
		if (database == null || binding == null)
		{
			return null;
		}
		if (binding is DimensionBinding && ((DimensionBinding)binding).DataSourceID == ".")
		{
			return database.Dimensions.Find(((DimensionBinding)binding).DimensionID);
		}
		return null;
	}

	public static CubeDimension GetCubeDimension(IMajorObject obj, Binding binding)
	{
		if (obj == null || binding == null)
		{
			return null;
		}
		if (binding is CubeDimensionBinding)
		{
			return GetCube(obj, binding)?.Dimensions.Find(((CubeDimensionBinding)binding).CubeDimensionID);
		}
		return null;
	}

	public static CubeAttribute GetCubeAttribute(Cube cube, CubeAttributeBinding binding)
	{
		if (cube != null && binding != null && Utils.AreIDsEqual(((NamedComponent)cube).ID, binding.CubeID))
		{
			return cube.Dimensions.Find(binding.CubeDimensionID)?.Attributes.Find(binding.AttributeID);
		}
		return null;
	}

	public static CubeAttribute GetCubeAttribute(CubeDimension cubeDimension, CubeAttributeBinding binding)
	{
		if (cubeDimension != null && binding != null && Utils.AreIDsEqual(((NamedComponent)cubeDimension).ID, binding.CubeDimensionID))
		{
			Cube parentOrNull = cubeDimension.ParentOrNull;
			if (parentOrNull == null || !Utils.AreIDsEqual(((NamedComponent)parentOrNull).ID, binding.CubeID))
			{
				return null;
			}
			return cubeDimension.Attributes.Find(binding.AttributeID);
		}
		return null;
	}

	public static Measure GetMeasure(Cube cube, MeasureBinding binding)
	{
		if (cube == null || binding == null)
		{
			return null;
		}
		Measure measure = null;
		foreach (MeasureGroup item in (ModelComponentCollection)cube.MeasureGroups)
		{
			measure = item.Measures.Find(binding.MeasureID);
			if (measure != null)
			{
				return measure;
			}
		}
		return null;
	}

	public static DataTable GetDataTable(DataTableCollection tables, Binding binding)
	{
		if (tables == null || binding == null)
		{
			return null;
		}
		if (binding is ColumnBinding)
		{
			return tables[((ColumnBinding)binding).TableID];
		}
		if (binding is RowBinding)
		{
			return tables[((RowBinding)binding).TableID];
		}
		if (binding is DsvTableBinding)
		{
			return tables[((DsvTableBinding)binding).TableID];
		}
		return null;
	}

	public static DataColumn GetDataColumn(DataTableCollection tables, Binding binding)
	{
		if (tables == null || binding == null)
		{
			return null;
		}
		if (binding is ColumnBinding columnBinding)
		{
			DataTable dataTable = tables[columnBinding.TableID];
			if (dataTable != null)
			{
				return dataTable.Columns[columnBinding.ColumnID];
			}
		}
		return null;
	}
}
