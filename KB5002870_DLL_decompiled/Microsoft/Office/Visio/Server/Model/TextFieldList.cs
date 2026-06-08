namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TextFieldList : MetaList<TextField>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(TextFieldList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty TextFieldProperty = MetaProperty.RegisterIndexer(0, "TextField", TextField.MetaTypeId, MetaTypeId);

	internal TextFieldList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return TextFieldProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new TextFieldList(entry);
	}
}
