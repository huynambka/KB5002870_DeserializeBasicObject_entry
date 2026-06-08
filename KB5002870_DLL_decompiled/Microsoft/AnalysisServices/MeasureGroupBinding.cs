using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("0141559E-FC6F-4144-932F-56710E7B3416")]
public sealed class MeasureGroupBinding : Binding
{
	private string dataSourceID;

	private string cubeID;

	private string measureGroupID;

	private PersistenceType persistence;

	private RefreshPolicy refreshPolicy;

	private TimeSpan refreshInterval = Defaults.MeasureGroupBinding_RefreshInterval;

	private string filter;

	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_DataSourceID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DataSourceID
	{
		get
		{
			return dataSourceID;
		}
		set
		{
			dataSourceID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_CubeID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string CubeID
	{
		get
		{
			return cubeID;
		}
		set
		{
			cubeID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_MeasureGroupID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string MeasureGroupID
	{
		get
		{
			return measureGroupID;
		}
		set
		{
			measureGroupID = Utils.Trim(value);
		}
	}

	[DefaultValue(PersistenceType.NotPersisted)]
	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_Persistence")]
	[ReadOnly(true)]
	public PersistenceType Persistence
	{
		get
		{
			return persistence;
		}
		set
		{
			persistence = value;
		}
	}

	[DefaultValue(RefreshPolicy.ByQuery)]
	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_RefreshPolicy")]
	public RefreshPolicy RefreshPolicy
	{
		get
		{
			return refreshPolicy;
		}
		set
		{
			refreshPolicy = value;
		}
	}

	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_RefreshInterval")]
	public TimeSpan RefreshInterval
	{
		get
		{
			return refreshInterval;
		}
		set
		{
			refreshInterval = value;
		}
	}

	[LocalizedDescription("PropertyDescription_MeasureGroupBinding_Filter")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
		}
	}

	public MeasureGroupBinding()
	{
	}

	public MeasureGroupBinding(string dataSourceId, string cubeId, string measureGroupId)
	{
		DataSourceID = dataSourceId;
		CubeID = cubeId;
		MeasureGroupID = measureGroupId;
	}

	public MeasureGroupBinding CopyTo(MeasureGroupBinding obj)
	{
		CopyTo((Binding)obj);
		obj.DataSourceID = DataSourceID;
		obj.CubeID = CubeID;
		obj.MeasureGroupID = MeasureGroupID;
		obj.Persistence = Persistence;
		obj.RefreshPolicy = RefreshPolicy;
		obj.RefreshInterval = RefreshInterval;
		obj.Filter = Filter;
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new MeasureGroupBinding());
	}

	public override string ToString()
	{
		return DataSourceID + "." + CubeID + "." + MeasureGroupID;
	}

	internal bool Validate(ModelComponent obj, string propertyName, Database parentDatabase, ValidationErrorCollection errors, ServerEdition serverEdition)
	{
		bool flag = dataSourceID == ".";
		Cube cube = null;
		int count = errors.Count;
		if (dataSourceID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.DataSource));
		}
		else if (!flag)
		{
			if (parentDatabase == null)
			{
				errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_CannotCheckReference(propertyName, SR.DataSource, SR.Database));
			}
			else if (!parentDatabase.DataSources.Contains(dataSourceID))
			{
				errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.DataSource, dataSourceID));
			}
		}
		if (cubeID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.Cube));
		}
		else if (flag)
		{
			if (parentDatabase == null)
			{
				errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_CannotCheckReference(propertyName, SR.Cube, SR.Database));
			}
			else
			{
				cube = parentDatabase.Cubes.Find(cubeID);
				if (cube == null)
				{
					errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.Cube, cubeID));
				}
			}
		}
		if (measureGroupID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.MeasureGroup));
		}
		else if (cube != null && !cube.MeasureGroups.Contains(measureGroupID))
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.MeasureGroup, measureGroupID));
		}
		return count == errors.Count;
	}
}
