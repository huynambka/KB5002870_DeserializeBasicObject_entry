namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Reviewer : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Reviewer), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty NameProperty = MetaProperty.Register(0, "Name", typeof(string), MetaTypeId);

	public static readonly MetaProperty InitialsProperty = MetaProperty.Register(1, "Initials", typeof(string), MetaTypeId);

	public static readonly MetaProperty ColorProperty = MetaProperty.Register(2, "Color", typeof(Color), MetaTypeId);

	public static readonly MetaProperty ReviewerIDProperty = MetaProperty.Register(3, "ReviewerID", typeof(short), MetaTypeId);

	public static readonly MetaProperty CurrentIndexProperty = MetaProperty.Register(4, "CurrentIndex", typeof(short), MetaTypeId);

	public string Name
	{
		get
		{
			return (string)GetValue(NameProperty);
		}
		set
		{
			SetValue(NameProperty, value);
		}
	}

	public string Initials
	{
		get
		{
			return (string)GetValue(InitialsProperty);
		}
		set
		{
			SetValue(InitialsProperty, value);
		}
	}

	public Color Color
	{
		get
		{
			return GetColorValue(ColorProperty);
		}
		set
		{
			SetValue(ColorProperty, value);
		}
	}

	public short ReviewerID
	{
		get
		{
			return GetInt16Value(ReviewerIDProperty);
		}
		set
		{
			SetValue(ReviewerIDProperty, value);
		}
	}

	public short CurrentIndex
	{
		get
		{
			return GetInt16Value(CurrentIndexProperty);
		}
		set
		{
			SetValue(CurrentIndexProperty, value);
		}
	}

	private Reviewer(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Reviewer(entry);
	}
}
