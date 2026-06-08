using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("D94D3947-7CDA-40b0-B897-A4E6D5166697")]
public sealed class DimensionBinding : Binding
{
	private string dataSourceID;

	private string dimensionID;

	private PersistenceType persistence;

	private RefreshPolicy refreshPolicy;

	private TimeSpan refreshInterval = Defaults.DimensionBinding_RefreshInterval;

	[LocalizedDescription("PropertyDescription_DimensionBinding_DataSourceID")]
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

	[LocalizedDescription("PropertyDescription_DimensionBinding_DimensionID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DimensionID
	{
		get
		{
			return dimensionID;
		}
		set
		{
			dimensionID = Utils.Trim(value);
		}
	}

	[DefaultValue(PersistenceType.NotPersisted)]
	[LocalizedDescription("PropertyDescription_DimensionBinding_Persistence")]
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
	[LocalizedDescription("PropertyDescription_DimensionBinding_RefreshPolicy")]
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

	[LocalizedDescription("PropertyDescription_DimensionBinding_RefreshInterval")]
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

	public DimensionBinding()
	{
	}

	public DimensionBinding(string dataSourceId, string dimensionId)
	{
		DataSourceID = dataSourceId;
		DimensionID = dimensionId;
	}

	public DimensionBinding CopyTo(DimensionBinding obj)
	{
		CopyTo((Binding)obj);
		obj.DataSourceID = DataSourceID;
		obj.DimensionID = DimensionID;
		obj.Persistence = Persistence;
		obj.RefreshPolicy = RefreshPolicy;
		obj.RefreshInterval = RefreshInterval;
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new DimensionBinding());
	}

	public override string ToString()
	{
		return DataSourceID + "." + DimensionID;
	}

	internal void Validate(ModelComponent obj, string propertyName, ValidationErrorCollection errors, DataSource dataSource, Dimension dimension, ServerEdition serverEdition)
	{
		if (dataSourceID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.DataSource));
		}
		else if (dataSource == null && dataSourceID != ".")
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.DataSource, dataSourceID));
		}
		if (dimensionID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.Dimension));
		}
		else if (dataSourceID == "." && dimension == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.Dimension, dimensionID));
		}
	}
}
