namespace Microsoft.Office.Visio.Server.Model;

internal sealed class LineGradientStopList : MetaList<GradientStop>
{
	public const int MaxCount = 10;

	public static readonly int MetaTypeId = MetaType.Register(typeof(LineGradientStopList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty GradientStopProperty = MetaProperty.RegisterIndexer(0, 10, "GradientStop", GradientStop.MetaTypeId, MetaTypeId);

	internal LineGradientStopList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return GradientStopProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new LineGradientStopList(entry);
	}
}
