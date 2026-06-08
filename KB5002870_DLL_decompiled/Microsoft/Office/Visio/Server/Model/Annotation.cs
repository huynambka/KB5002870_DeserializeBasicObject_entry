using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Annotation : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Annotation), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty XProperty = MetaProperty.Register(0, "X", typeof(double), MetaTypeId);

	public static readonly MetaProperty YProperty = MetaProperty.Register(1, "Y", typeof(double), MetaTypeId);

	public static readonly MetaProperty ReviewerIDProperty = MetaProperty.Register(2, "ReviewerID", typeof(short), MetaTypeId);

	public static readonly MetaProperty MarkerIndexProperty = MetaProperty.Register(3, "MarkerIndex", typeof(short), MetaTypeId);

	public static readonly MetaProperty DateProperty = MetaProperty.Register(4, "Date", typeof(DateTime), MetaTypeId);

	public static readonly MetaProperty CommentProperty = MetaProperty.Register(5, "Comment", typeof(string), MetaTypeId);

	public static readonly MetaProperty LanguageIDProperty = MetaProperty.Register(6, "LangID", typeof(int), MetaTypeId, new PropertyMetadata(Lcid.EnUS));

	public double X
	{
		get
		{
			return GetDoubleValue(XProperty);
		}
		set
		{
			SetValue(XProperty, value);
		}
	}

	public double Y
	{
		get
		{
			return GetDoubleValue(YProperty);
		}
		set
		{
			SetValue(YProperty, value);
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

	public short MarkerIndex
	{
		get
		{
			return GetInt16Value(MarkerIndexProperty);
		}
		set
		{
			SetValue(MarkerIndexProperty, value);
		}
	}

	public DateTime Date
	{
		get
		{
			return (DateTime)GetValue(DateProperty);
		}
		set
		{
			SetValue(DateProperty, value);
		}
	}

	public string Comment
	{
		get
		{
			return (string)GetValue(CommentProperty);
		}
		set
		{
			SetValue(CommentProperty, value);
		}
	}

	public int LanguageID
	{
		get
		{
			return GetInt32Value(LanguageIDProperty);
		}
		set
		{
			SetValue(LanguageIDProperty, value);
		}
	}

	private Annotation(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Annotation(entry);
	}
}
