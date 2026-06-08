using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal class Document : VObject
{
	public new static readonly int MetaTypeId;

	public new static readonly MetaProperty CoreProperty;

	public new static readonly MetaProperty ScratchProperty;

	public new static readonly MetaProperty UserProperty;

	public new static readonly MetaProperty DataProperty;

	public new static readonly MetaProperty HyperlinksProperty;

	public new static readonly MetaProperty ReviewersProperty;

	private readonly string etag;

	private readonly DocumentInfo info;

	private readonly MetadataRegistry metadata;

	private readonly DocumentSettings settings;

	private readonly ColorTable colors;

	private readonly FontTable fonts;

	private readonly SchemeManager schemeManager;

	private readonly DataRecordsetList dataRecordsets;

	private readonly DataConnectionList dataConnections;

	[ThreadStatic]
	private static Document currentDocument;

	private StyleContainer styles;

	private MasterContainer masters;

	private PageContainer pages;

	public static Document Current
	{
		get
		{
			return currentDocument;
		}
		set
		{
			currentDocument = value;
			MetadataRegistry.Current = value.metadata;
		}
	}

	[Category("Identity")]
	public string ETag => etag;

	public override Document OwnerDocument => this;

	public bool HasUnsupportedFeatures => info.UnsupportedFeatures > UnsupportedFeatures.None;

	[TypeConverter(typeof(ExpandableObjectConverter))]
	public DocumentInfo Info => info;

	[Browsable(false)]
	public MetadataRegistry Metadata => metadata;

	[TypeConverter(typeof(ExpandableObjectConverter))]
	public DocumentSettings Settings => settings;

	[Browsable(false)]
	public ColorTable Colors => colors;

	[Browsable(false)]
	public FontTable Fonts => fonts;

	[Browsable(false)]
	public SchemeManager SchemeManager => schemeManager;

	[Browsable(false)]
	public StyleContainer Styles => styles;

	[Browsable(false)]
	public MasterContainer Masters => masters;

	[Browsable(false)]
	public PageContainer Pages => pages;

	[Browsable(false)]
	public DataRecordsetList DataRecordsets => dataRecordsets;

	[Browsable(false)]
	public DataConnectionList DataConnections => dataConnections;

	public override TreeRef TreeRef => new TreeRef(1);

	public override MetaType MetaType => MetaType.FromTypeId(MetaTypeId);

	[Browsable(false)]
	public DocumentProperties Properties
	{
		get
		{
			return (DocumentProperties)GetCoreValue(DocumentCore.DocPropsProperty);
		}
		set
		{
			SetCoreValue(DocumentCore.DocPropsProperty, value);
		}
	}

	[Browsable(false)]
	public ScratchItemList Scratch
	{
		get
		{
			return (ScratchItemList)GetValue(ScratchProperty);
		}
		set
		{
			SetValue(ScratchProperty, value);
		}
	}

	[Browsable(false)]
	public UserItemList User
	{
		get
		{
			return (UserItemList)GetValue(UserProperty);
		}
		set
		{
			SetValue(UserProperty, value);
		}
	}

	[Browsable(false)]
	public DataItemList Data
	{
		get
		{
			return (DataItemList)GetValue(DataProperty);
		}
		set
		{
			SetValue(DataProperty, value);
		}
	}

	[Browsable(false)]
	public HyperlinkList Hyperlinks
	{
		get
		{
			return (HyperlinkList)GetValue(HyperlinksProperty);
		}
		set
		{
			SetValue(HyperlinksProperty, value);
		}
	}

	[Browsable(false)]
	public ReviewerList Reviewers
	{
		get
		{
			return (ReviewerList)GetValue(ReviewersProperty);
		}
		set
		{
			SetValue(ReviewersProperty, value);
		}
	}

	internal override IIdContext IdContext => null;

	internal override INameContext NameContext => null;

	internal override IGuidContext GuidContext => null;

	public event EventHandler<ValueChangedEventArgs> RaiseValueChangedEvent;

	static Document()
	{
		MetaTypeId = MetaType.Register(typeof(Document), VObject.MetaTypeId).TypeId;
		CoreProperty = MetaProperty.Register(1, "Core", DocumentCore.MetaTypeId, MetaTypeId);
		ScratchProperty = MetaProperty.Register(VObject.ScratchProperty, MetaTypeId);
		UserProperty = MetaProperty.Register(VObject.UserProperty, MetaTypeId);
		DataProperty = MetaProperty.Register(VObject.DataProperty, MetaTypeId);
		HyperlinksProperty = MetaProperty.Register(VObject.HyperlinksProperty, MetaTypeId);
		ReviewersProperty = MetaProperty.Register(VObject.ReviewersProperty, MetaTypeId);
		PropertySheet.Initialize();
	}

	private Document(string etag)
		: this(0L)
	{
		this.etag = etag;
	}

	private Document(long id)
		: base(id, null, null)
	{
		info = new DocumentInfo();
		metadata = new MetadataRegistry();
		settings = new DocumentSettings();
		colors = ColorTable.Create();
		fonts = FontTable.Create();
		schemeManager = new SchemeManager();
		styles = new StyleContainer();
		masters = new MasterContainer();
		pages = new PageContainer();
		dataRecordsets = new DataRecordsetList();
		dataConnections = new DataConnectionList();
	}

	private Document(Document source)
		: base(source, null)
	{
		info = source.info;
		metadata = source.metadata;
		settings = source.settings;
		colors = source.colors;
		fonts = source.fonts;
		schemeManager = source.schemeManager;
		styles = source.styles;
		masters = source.masters;
		pages = new PageContainer(source.Pages);
		dataRecordsets = source.dataRecordsets;
		dataConnections = source.dataConnections;
		etag = source.etag;
	}

	public static Document Create(long id)
	{
		return new Document(id);
	}

	public static Document Create(string etag)
	{
		return new Document(etag);
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Document;
	}

	public Style AddStyle(long id)
	{
		if (styles.IdTable.ContainsKey(id))
		{
			throw new ArgumentException(null, "id");
		}
		Style style = new Style(id, this);
		styles.Add(style);
		return style;
	}

	public Master AddMaster(long id)
	{
		if (masters.IdTable.ContainsKey(id))
		{
			throw new ArgumentException(null, "id");
		}
		Master master = new Master(id, this);
		masters.Add(master);
		return master;
	}

	public Page AddPage(long id)
	{
		if (pages.IdTable.ContainsKey(id))
		{
			throw new ArgumentException(null, "id");
		}
		Page page = new Page(id, this);
		pages.Add(page);
		return page;
	}

	public DataConnection AddDataConnection(long id)
	{
		if (dataConnections.IdTable.ContainsKey(id))
		{
			throw new ArgumentException(null, "id");
		}
		DataConnection dataConnection = new DataConnection(id);
		dataConnections.Add(dataConnection);
		return dataConnection;
	}

	public DataRecordset AddDataRecordset(long id)
	{
		if (dataRecordsets.IdTable.ContainsKey(id))
		{
			throw new ArgumentException(null, "id");
		}
		DataRecordset dataRecordset = new DataRecordset(id, this);
		dataRecordsets.Add(dataRecordset);
		return dataRecordset;
	}

	public Page GetForegroundPage(int index)
	{
		PageContainer pageContainer = Pages;
		int num = 0;
		checked
		{
			for (int i = 0; i < pageContainer.Count; i++)
			{
				Page page = pageContainer[i];
				if (!page.IsBackground)
				{
					if (num == index)
					{
						return page;
					}
					num++;
				}
			}
			return null;
		}
	}

	internal static Document Clone(Document source)
	{
		Document document = new Document(source);
		PageContainer.Clone(source, document);
		return document;
	}

	internal static Document CloneAssociatedPages(Page page)
	{
		Document ownerDocument = page.OwnerDocument;
		Document document = new Document(ownerDocument);
		PageContainer.CloneAssociatedPages(ownerDocument, document, page);
		return document;
	}

	internal VirtualValueTree GetVObject(TreeRef treeRef)
	{
		switch (treeRef.TypeCode)
		{
		case 1:
			return this;
		case 2:
		{
			if (Masters.IdTable.TryGetItem(treeRef.ID1, out var item2))
			{
				if (treeRef.ID2 < 0)
				{
					return item2;
				}
				if (item2.Shapes.IdTable.TryGetItem(treeRef.ID2, out var item3))
				{
					return item3;
				}
			}
			return null;
		}
		case 3:
		{
			if (Pages.IdTable.TryGetItem(treeRef.ID1, out var item4))
			{
				if (treeRef.ID2 < 0)
				{
					return item4;
				}
				if (item4.Shapes.IdTable.TryGetItem(treeRef.ID2, out var item5))
				{
					return item5;
				}
			}
			return null;
		}
		case 4:
		{
			if (Styles.IdTable.TryGetItem(treeRef.ID1, out var item))
			{
				return item;
			}
			return null;
		}
		default:
			throw new InvalidOperationException();
		}
	}

	internal void OnValueChanged(VirtualEntry source, PropertyRefCollection dependents)
	{
		EventHandler<ValueChangedEventArgs> raiseValueChangedEvent = this.RaiseValueChangedEvent;
		if (raiseValueChangedEvent != null)
		{
			ValueChangedEventArgs e = new ValueChangedEventArgs(source, dependents);
			raiseValueChangedEvent(this, e);
		}
	}
}
