namespace Microsoft.Office.Visio.Server.Model;

internal sealed class GradientEffect : MetaObject
{
	public const int GradientStopMaxCount = 25;

	public static readonly int MetaTypeId = MetaType.Register(typeof(GradientEffect), -1).TypeId;

	public static readonly MetaProperty GradientProperty = MetaProperty.Register(0, "Gradient", Gradient.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty LineGradientStopProperty = MetaProperty.RegisterIndexer(1, 25, "LineGradientStop", GradientStop.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty FillGradientStopProperty = MetaProperty.RegisterIndexer(26, 25, "FillGradientStop", GradientStop.MetaTypeId, MetaTypeId);

	public GradientEffect(Entry entry)
		: base(entry)
	{
	}
}
