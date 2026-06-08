namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CharacterFormatList : MetaList<CharacterFormat>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(CharacterFormatList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty CharacterFormatProperty = MetaProperty.RegisterIndexer(0, "CharacterFormat", CharacterFormat.MetaTypeId, MetaTypeId);

	internal CharacterFormatList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return CharacterFormatProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new CharacterFormatList(entry);
	}
}
