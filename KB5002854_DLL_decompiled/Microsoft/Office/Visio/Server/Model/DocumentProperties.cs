namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DocumentProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(DocumentProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty OutputFormatProperty = MetaProperty.Register(0, "OutputFormat", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LockPreviewProperty = MetaProperty.Register(1, "LockPreview", typeof(bool), MetaTypeId);

	public static readonly MetaProperty AddMarkupProperty = MetaProperty.Register(3, "AddMarkup", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ViewMarkupProperty = MetaProperty.Register(4, "ViewMarkup", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoCoauthoringProperty = MetaProperty.Register(6, "NoCoauth", typeof(bool), MetaTypeId);

	public static readonly MetaProperty DocLockDuplicatePageProperty = MetaProperty.Register(7, "DocLockDuplicatePage", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PreviewQualityProperty = MetaProperty.Register(9, "PreviewQuality", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PreviewScopeProperty = MetaProperty.Register(10, "PreviewScope", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DocLastEditProperty = MetaProperty.Register(12, "DocLastEditTrigger", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DocLastSaveProperty = MetaProperty.Register(13, "DocLastSaveTrigger", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DocSummaryProperty = MetaProperty.Register(15, "DocSummaryTrigger", typeof(byte), MetaTypeId);

	public static readonly MetaProperty DocPathProperty = MetaProperty.Register(16, "DocPathTrigger", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LanguageIDProperty = MetaProperty.Register(19, "DocLangID", typeof(int), MetaTypeId, new PropertyMetadata(Lcid.EnUS));

	public static readonly MetaProperty LockReplaceProperty = MetaProperty.Register(22, "DocLockReplace", typeof(bool), MetaTypeId);

	public byte OutputFormat
	{
		get
		{
			return GetByteValue(OutputFormatProperty);
		}
		set
		{
			SetValue(OutputFormatProperty, value);
		}
	}

	public bool LockPreview
	{
		get
		{
			return GetBooleanValue(LockPreviewProperty);
		}
		set
		{
			SetValue(LockPreviewProperty, value);
		}
	}

	public bool AddMarkup
	{
		get
		{
			return GetBooleanValue(AddMarkupProperty);
		}
		set
		{
			SetValue(AddMarkupProperty, value);
		}
	}

	public bool ViewMarkup
	{
		get
		{
			return GetBooleanValue(ViewMarkupProperty);
		}
		set
		{
			SetValue(ViewMarkupProperty, value);
		}
	}

	public bool NoCoauthoring
	{
		get
		{
			return GetBooleanValue(NoCoauthoringProperty);
		}
		set
		{
			SetValue(NoCoauthoringProperty, value);
		}
	}

	public bool DocLockDuplicatePage
	{
		get
		{
			return GetBooleanValue(DocLockDuplicatePageProperty);
		}
		set
		{
			SetValue(DocLockDuplicatePageProperty, value);
		}
	}

	public byte PreviewQuality
	{
		get
		{
			return GetByteValue(PreviewQualityProperty);
		}
		set
		{
			SetValue(PreviewQualityProperty, value);
		}
	}

	public byte PreviewScope
	{
		get
		{
			return GetByteValue(PreviewScopeProperty);
		}
		set
		{
			SetValue(PreviewScopeProperty, value);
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

	public bool LockReplace
	{
		get
		{
			return GetBooleanValue(LockReplaceProperty);
		}
		set
		{
			SetValue(LockReplaceProperty, value);
		}
	}

	internal DocumentProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new DocumentProperties(entry);
	}
}
