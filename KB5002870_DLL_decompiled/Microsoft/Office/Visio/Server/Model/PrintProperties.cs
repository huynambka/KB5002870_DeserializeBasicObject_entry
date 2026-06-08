namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PrintProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(PrintProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty PageLeftMarginProperty = MetaProperty.Register(0, "PageLeftMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty PageRightMarginProperty = MetaProperty.Register(1, "PageRightMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty PageTopMarginProperty = MetaProperty.Register(2, "PageTopMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty PageBottomMarginProperty = MetaProperty.Register(3, "PageBottomMargin", typeof(double), MetaTypeId);

	public static readonly MetaProperty ScaleXProperty = MetaProperty.Register(4, "ScaleX", typeof(double), MetaTypeId);

	public static readonly MetaProperty ScaleYProperty = MetaProperty.Register(5, "ScaleY", typeof(double), MetaTypeId);

	public static readonly MetaProperty PagesXProperty = MetaProperty.Register(6, "PagesX", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty PagesYProperty = MetaProperty.Register(7, "PagesY", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty CenterXProperty = MetaProperty.Register(8, "CenterX", typeof(bool), MetaTypeId);

	public static readonly MetaProperty CenterYProperty = MetaProperty.Register(9, "CenterY", typeof(bool), MetaTypeId);

	public static readonly MetaProperty OnPageProperty = MetaProperty.Register(10, "OnPage", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PrintGridProperty = MetaProperty.Register(11, "PrintGrid", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PrintPageOrientationProperty = MetaProperty.Register(16, "PrintPageOrientation", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PaperKindProperty = MetaProperty.Register(17, "PaperKind", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty PaperSourceProperty = MetaProperty.Register(18, "PaperSource", typeof(ushort), MetaTypeId);

	public double PageLeftMargin
	{
		get
		{
			return GetDoubleValue(PageLeftMarginProperty);
		}
		set
		{
			SetValue(PageLeftMarginProperty, value);
		}
	}

	public double PageRightMargin
	{
		get
		{
			return GetDoubleValue(PageRightMarginProperty);
		}
		set
		{
			SetValue(PageRightMarginProperty, value);
		}
	}

	public double PageTopMargin
	{
		get
		{
			return GetDoubleValue(PageTopMarginProperty);
		}
		set
		{
			SetValue(PageTopMarginProperty, value);
		}
	}

	public double PageBottomMargin
	{
		get
		{
			return GetDoubleValue(PageBottomMarginProperty);
		}
		set
		{
			SetValue(PageBottomMarginProperty, value);
		}
	}

	public double ScaleX
	{
		get
		{
			return GetDoubleValue(ScaleXProperty);
		}
		set
		{
			SetValue(ScaleXProperty, value);
		}
	}

	public double ScaleY
	{
		get
		{
			return GetDoubleValue(ScaleYProperty);
		}
		set
		{
			SetValue(ScaleYProperty, value);
		}
	}

	public ushort PagesX
	{
		get
		{
			return GetUInt16Value(PagesXProperty);
		}
		set
		{
			SetValue(PagesXProperty, value);
		}
	}

	public ushort PagesY
	{
		get
		{
			return GetUInt16Value(PagesYProperty);
		}
		set
		{
			SetValue(PagesYProperty, value);
		}
	}

	public bool CenterX
	{
		get
		{
			return GetBooleanValue(CenterXProperty);
		}
		set
		{
			SetValue(CenterXProperty, value);
		}
	}

	public bool CenterY
	{
		get
		{
			return GetBooleanValue(CenterYProperty);
		}
		set
		{
			SetValue(CenterYProperty, value);
		}
	}

	public bool OnPage
	{
		get
		{
			return GetBooleanValue(OnPageProperty);
		}
		set
		{
			SetValue(OnPageProperty, value);
		}
	}

	public bool PrintGrid
	{
		get
		{
			return GetBooleanValue(PrintGridProperty);
		}
		set
		{
			SetValue(PrintGridProperty, value);
		}
	}

	public byte PrintPageOrientation
	{
		get
		{
			return GetByteValue(PrintPageOrientationProperty);
		}
		set
		{
			SetValue(PrintPageOrientationProperty, value);
		}
	}

	public ushort PaperKind
	{
		get
		{
			return GetUInt16Value(PaperKindProperty);
		}
		set
		{
			SetValue(PaperKindProperty, value);
		}
	}

	public ushort PaperSource
	{
		get
		{
			return GetUInt16Value(PaperSourceProperty);
		}
		set
		{
			SetValue(PaperSourceProperty, value);
		}
	}

	internal PrintProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new PrintProperties(entry);
	}
}
