using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class EffectScheme : ValueTree, IMetaObject
{
	public const int MaxEffectCount = 7;

	public static byte FallbackEffectIndex = 1;

	public static readonly int MetaTypeId = MetaType.Register(typeof(EffectScheme), -1).TypeId;

	public static readonly MetaProperty LineEffectProperty = MetaProperty.RegisterIndexer(0, 7, "LineEffect", LineFormat.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty FillEffectProperty = MetaProperty.RegisterIndexer(7, 7, "FillEffect", FillFormat.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty GradientEffectProperty = MetaProperty.RegisterIndexer(14, 7, "GradientEffect", GradientEffect.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty FontEffectProperty = MetaProperty.RegisterIndexer(21, 7, "FontEffect", CharacterFormat.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty BevelEffectProperty = MetaProperty.RegisterIndexer(28, 7, "BevelEffect", Bevel.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty OtherEffectProperty = MetaProperty.RegisterIndexer(35, 7, "OtherEffect", Effects.MetaTypeId, MetaTypeId);

	private string name;

	public string Name => name;

	public override TreeRef TreeRef
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public override MetaType MetaType => MetaType.FromTypeId(MetaTypeId);

	[Browsable(false)]
	public Entry ValueEntry => new VirtualEntry(this, PositionTreePath.Empty);

	public EffectScheme(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(null, "name");
		}
		this.name = name;
	}

	public object GetValue(MetaProperty property)
	{
		return MetaObject.GetValue(this, property);
	}

	public void SetValue(MetaProperty property, object value)
	{
		MetaObject.SetValue(this, property, value);
	}
}
