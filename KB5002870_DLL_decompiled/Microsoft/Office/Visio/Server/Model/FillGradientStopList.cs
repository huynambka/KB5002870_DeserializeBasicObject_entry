namespace Microsoft.Office.Visio.Server.Model;

internal sealed class FillGradientStopList : MetaList<GradientStop>
{
	public const int MaxCount = 10;

	public static readonly int MetaTypeId = MetaType.Register(typeof(FillGradientStopList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty GradientStopProperty = MetaProperty.RegisterIndexer(0, 10, "GradientStop", GradientStop.MetaTypeId, MetaTypeId);

	private FillGradientStopList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return GradientStopProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new FillGradientStopList(entry);
	}
}
