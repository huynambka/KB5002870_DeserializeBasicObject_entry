using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("3EF61487-13C3-46dc-8BBD-7E51B30DC991")]
public sealed class DataSourceViewBinding : Binding
{
	private string dataSourceViewID;

	[Editor("Microsoft.AnalysisServices.Design.DataSourceViewIDPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataSourceViewIDTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DataSourceViewID
	{
		get
		{
			return dataSourceViewID;
		}
		set
		{
			dataSourceViewID = value;
		}
	}

	public DataSourceViewBinding()
	{
	}

	public DataSourceViewBinding(string dataSourceViewId)
	{
		DataSourceViewID = dataSourceViewId;
	}

	public override Binding Clone()
	{
		return new DataSourceViewBinding(DataSourceViewID);
	}

	internal void Validate(ModelComponent obj, string propertyName, ValidationErrorCollection errors, DataSourceView dataSourceView, ServerEdition serverEdition)
	{
		if (dataSourceViewID == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnspecifiedReference(propertyName, SR.DataSourceView));
		}
		else if (dataSourceViewID != "." && dataSourceView == null)
		{
			errors.Add((IModelComponent)(object)obj, ValidationSR.BindingProperty_UnknownReference(propertyName, SR.DataSourceView, dataSourceViewID));
		}
	}
}
