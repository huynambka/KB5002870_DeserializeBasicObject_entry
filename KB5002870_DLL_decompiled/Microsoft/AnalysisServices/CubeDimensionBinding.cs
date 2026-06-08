using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("72245140-F8BD-4705-AE23-6DFABA51F92D")]
public sealed class CubeDimensionBinding : Binding
{
	private string dataSourceID;

	private string cubeID;

	private string cubeDimensionID;

	private string filter;

	[LocalizedDescription("PropertyDescription_CubeDimensionBinding_DataSourceID")]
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

	[LocalizedDescription("PropertyDescription_CubeDimensionBinding_CubeID")]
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

	[LocalizedDescription("PropertyDescription_CubeDimensionBinding_CubeDimensionID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string CubeDimensionID
	{
		get
		{
			return cubeDimensionID;
		}
		set
		{
			cubeDimensionID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CubeDimensionBinding_Filter")]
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

	public CubeDimensionBinding()
	{
	}

	public CubeDimensionBinding(string dataSourceId, string cubeId, string cubeDimensionId)
	{
		DataSourceID = dataSourceId;
		CubeID = cubeId;
		CubeDimensionID = cubeDimensionId;
	}

	public CubeDimensionBinding CopyTo(CubeDimensionBinding obj)
	{
		CopyTo((Binding)obj);
		obj.DataSourceID = DataSourceID;
		obj.CubeID = CubeID;
		obj.CubeDimensionID = CubeDimensionID;
		obj.Filter = Filter;
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new CubeDimensionBinding());
	}

	public override string ToString()
	{
		return DataSourceID + "." + CubeID + "." + CubeDimensionID;
	}

	internal void Validate(ModelComponent obj, string propertyName, Database parentDatabase, ValidationErrorCollection errors, ServerEdition serverEdition)
	{
		bool flag = dataSourceID == ".";
		Cube cube = null;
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
		if (cubeDimensionID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.CubeDimension));
		}
		else if (cube != null && !cube.Dimensions.Contains(cubeDimensionID))
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.CubeDimension, cubeDimensionID));
		}
	}
}
