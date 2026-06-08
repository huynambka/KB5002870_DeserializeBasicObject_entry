using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("EDC3B258-25B0-45a1-80FC-7C8E0ED1E874")]
public sealed class DrillThroughAction : Action
{
	private bool isDefault;

	private BindingCollection columns;

	private long maximumRows = -1L;

	[DefaultValue(false)]
	public bool Default
	{
		get
		{
			return isDefault;
		}
		set
		{
			isDefault = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Column")]
	[XmlArray]
	public BindingCollection Columns => columns;

	[DefaultValue(-1L)]
	public long MaximumRows
	{
		get
		{
			return maximumRows;
		}
		set
		{
			maximumRows = value;
		}
	}

	private void Initialize()
	{
		columns = new BindingCollection(this);
	}

	public DrillThroughAction()
	{
		Initialize();
	}

	public DrillThroughAction(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public override Action Clone()
	{
		return CopyTo(new DrillThroughAction());
	}

	public DrillThroughAction CopyTo(DrillThroughAction obj)
	{
		CopyTo((Action)obj);
		obj.Default = Default;
		Columns.CopyTo(obj.Columns);
		obj.MaximumRows = MaximumRows;
		return obj;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
