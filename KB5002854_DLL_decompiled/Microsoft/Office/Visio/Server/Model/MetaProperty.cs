using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MetaProperty : Entry, IPositionProvider
{
	internal const int InvalidIndex = -1;

	private const ushort RegularMaxCount = 1;

	private const ushort IndexerMaxCount = ushort.MaxValue;

	private readonly MetaPropertyFlags flags;

	private readonly string name;

	private readonly Type systemType;

	private readonly int metaTypeId;

	private int index;

	private int maxCount;

	private int ownerTypeId;

	private Position position;

	private ILValueToken defaultToken;

	private bool themeable;

	private TokenType tokenType;

	private object defaultValue;

	private FormulaBase defaultFormula;

	private ushort byteOffset;

	private ushort refOffset;

	private ushort byteCount;

	private ushort refCount;

	private MetaPropertyPath path;

	public bool IsRegular => (flags & MetaPropertyFlags.Indexer) == 0;

	public bool IsIndexer => (flags & MetaPropertyFlags.Indexer) == MetaPropertyFlags.Indexer;

	public bool IsNameIndexer => (flags & MetaPropertyFlags.NameIndexer) == MetaPropertyFlags.NameIndexer;

	public bool IsCore => (flags & MetaPropertyFlags.Extension) == 0;

	public bool IsExtension => (flags & MetaPropertyFlags.Extension) == MetaPropertyFlags.Extension;

	public bool IsSimple => metaTypeId == -1;

	public bool IsComposite => metaTypeId != -1;

	public int Index
	{
		get
		{
			return index;
		}
		internal set
		{
			if (index != -1)
			{
				throw new InvalidOperationException();
			}
			if (value < 0 || value == -1)
			{
				throw new ArgumentException(null, "value");
			}
			index = value;
		}
	}

	public int MaxCount => maxCount;

	public string Name => name;

	public Position Position
	{
		get
		{
			return position;
		}
		internal set
		{
			if (Position.IsValid(position))
			{
				throw new InvalidOperationException();
			}
			position = value;
		}
	}

	public MetaPropertyPath Path
	{
		get
		{
			return path;
		}
		internal set
		{
			if (path == null)
			{
				path = value;
				return;
			}
			throw new InvalidOperationException();
		}
	}

	public PositionTreePath ValuePath => path.ValuePath;

	public Type SystemType => systemType;

	public int MetaTypeId => metaTypeId;

	public int OwnerTypeId
	{
		get
		{
			return ownerTypeId;
		}
		internal set
		{
			if (ownerTypeId != -1)
			{
				throw new InvalidOperationException();
			}
			ownerTypeId = value;
		}
	}

	public ILValueToken DefaultToken
	{
		get
		{
			return defaultToken;
		}
		internal set
		{
			if (defaultToken != null)
			{
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			defaultToken = value;
			tokenType = defaultToken.TokenType;
			defaultValue = defaultToken.GetTokenValue(EntryContext.Empty);
			defaultFormula = BasicFormula.Create(defaultToken);
			checked
			{
				byteCount = (ushort)(1 + defaultToken.GetByteCount());
				refCount = (ushort)defaultToken.GetRefCount();
			}
		}
	}

	public bool Themeable
	{
		get
		{
			return themeable;
		}
		internal set
		{
			themeable = value;
		}
	}

	public TokenType TokenType => tokenType;

	public object DefaultValue => defaultValue;

	public FormulaBase DefaultFormula => defaultFormula;

	public int ByteOffset
	{
		get
		{
			return byteOffset;
		}
		internal set
		{
			if (value == 0)
			{
				throw new ArgumentException("value cannot be zero", "value");
			}
			if (byteOffset != 0)
			{
				throw new InvalidOperationException();
			}
			byteOffset = checked((ushort)value);
		}
	}

	public int RefOffset
	{
		get
		{
			return refOffset;
		}
		internal set
		{
			if (byteOffset != 0)
			{
				throw new InvalidOperationException();
			}
			refOffset = checked((ushort)value);
		}
	}

	public int ByteCount => byteCount;

	public int RefCount => refCount;

	public override MetaProperty OwnerProperty => this;

	public override FormulaToken Token
	{
		get
		{
			return defaultToken;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override ValueToken ValueToken => defaultToken;

	public override object Value
	{
		get
		{
			return defaultValue;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override FormulaBase Formula
	{
		get
		{
			return BasicFormula.Create(ValueToken);
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override ErrorCode ErrorCode
	{
		get
		{
			return ErrorCode.NoError;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override PropertyRefCollection Dependents
	{
		get
		{
			return null;
		}
		internal set
		{
			throw new InvalidOperationException();
		}
	}

	private MetaProperty(MetaPropertyFlags flags, int index, int maxCount, string name, Type systemType, PropertyMetadata metadata)
	{
		this.flags = flags;
		this.index = index;
		this.maxCount = maxCount;
		this.name = name;
		ownerTypeId = -1;
		position = Position.Invalid;
		this.systemType = systemType;
		metaTypeId = -1;
		PropertyMetadata.Apply(metadata, this);
	}

	private MetaProperty(MetaPropertyFlags flags, int index, int maxCount, string name, int metaTypeId, PropertyMetadata metadata)
	{
		this.flags = flags;
		this.index = index;
		this.maxCount = maxCount;
		this.name = name;
		ownerTypeId = -1;
		position = Position.Invalid;
		systemType = MetaType.FromTypeId(metaTypeId).SystemType;
		this.metaTypeId = metaTypeId;
		PropertyMetadata.Apply(metadata, this);
	}

	public override EntryFlags TryGetValue(out bool value)
	{
		value = (bool)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out byte value)
	{
		value = (byte)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out short value)
	{
		value = (short)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out ushort value)
	{
		value = (ushort)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out int value)
	{
		value = (int)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out uint value)
	{
		value = (uint)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out double value)
	{
		value = (double)defaultValue;
		return EntryFlags.Value;
	}

	public override EntryFlags TryGetValue(out Color value)
	{
		value = (Color)defaultValue;
		return EntryFlags.Value;
	}

	public static MetaProperty Register(int index, string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register((MetaPropertyFlags)0, index, 1, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty Register(int index, string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register((MetaPropertyFlags)0, index, 1, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterIndexer(int index, string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Indexer, index, 65535, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterIndexer(int index, int maxCount, string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Indexer, index, maxCount, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterIndexer(int index, string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Indexer, index, 65535, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterIndexer(int index, int maxCount, string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Indexer, index, maxCount, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterNameIndexer(int index, string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.NameIndexer, index, 65535, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterNameIndexer(int index, string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.NameIndexer, index, 65535, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterEx(string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Extension, -1, 1, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterEx(string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Extension, -1, 1, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterIndexerEx(string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Indexer | MetaPropertyFlags.Extension, -1, 65535, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterIndexerEx(string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.Indexer | MetaPropertyFlags.Extension, -1, 65535, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterNameIndexerEx(string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.NameIndexer | MetaPropertyFlags.Extension, -1, 65535, name, metaTypeId, ownerTypeId, metadata);
	}

	public static MetaProperty RegisterNameIndexerEx(string name, Type systemType, int ownerTypeId, PropertyMetadata metadata = null)
	{
		return Register(MetaPropertyFlags.NameIndexer | MetaPropertyFlags.Extension, -1, 65535, name, systemType, ownerTypeId, metadata);
	}

	public static MetaProperty Register(MetaProperty metaProperty, int ownerTypeId)
	{
		MetaType metaType = MetaType.FromTypeId(ownerTypeId);
		metaType.RegisterProperty(metaProperty);
		return metaProperty;
	}

	public bool MatchHint(object hint)
	{
		switch (Type.GetTypeCode(hint.GetType()))
		{
		case TypeCode.Int32:
			return index == (int)hint;
		case TypeCode.String:
			return string.Compare(name, (string)hint, StringComparison.OrdinalIgnoreCase) == 0;
		case TypeCode.Object:
			if (hint is IPositionProvider positionProvider)
			{
				return position.Equals(positionProvider.Position);
			}
			break;
		}
		throw new ArgumentException(null, "hint");
	}

	public FormulaToken CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options = ConvertOptions.EvaluateFormula)
	{
		return defaultToken.CoerceValueToken(valueToken, context, options);
	}

	public Position CreatePosition(int positionIndex)
	{
		return new Position(position.Group, positionIndex);
	}

	public int GetBufferByteOffset(int byteIndex)
	{
		if (!IsIndexer)
		{
			return byteOffset;
		}
		return checked(byteOffset + byteCount * byteIndex);
	}

	public BufferPosition GetBufferPosition(int positionIndex)
	{
		if (!IsIndexer)
		{
			return new BufferPosition(byteOffset, refOffset);
		}
		return checked(new BufferPosition(byteOffset + byteCount * positionIndex, refOffset + refCount * positionIndex));
	}

	public override bool InsertDependent(PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	public override bool RemoveDependent(PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	public override Entry Clone()
	{
		throw new InvalidOperationException();
	}

	public override Position ResolveName(string nameToResolve)
	{
		throw new InvalidOperationException();
	}

	public override int CountEntries(int group)
	{
		throw new InvalidOperationException();
	}

	public override Entry GetEntryAtPosition(Position entryPosition)
	{
		throw new InvalidOperationException();
	}

	public override Entry GetEntryByName(string entryName)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out bool value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out byte value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out short value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out ushort value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out int value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out uint value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out double value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out Color value)
	{
		throw new InvalidOperationException();
	}

	public override object GetValueAtPosition(Position valuePosition)
	{
		throw new InvalidOperationException();
	}

	public override void SetValueAtPosition(Position valuePosition, object value)
	{
		throw new InvalidOperationException();
	}

	private static MetaProperty Register(MetaPropertyFlags flags, int index, int maxCount, string name, int metaTypeId, int ownerTypeId, PropertyMetadata metadata)
	{
		MetaType metaType = MetaType.FromTypeId(ownerTypeId);
		MetaProperty metaProperty = new MetaProperty(flags, index, maxCount, name, metaTypeId, metadata);
		metaType.RegisterProperty(metaProperty);
		return metaProperty;
	}

	private static MetaProperty Register(MetaPropertyFlags flags, int index, int maxCount, string name, Type systemType, int ownerTypeId, PropertyMetadata metadata)
	{
		MetaType metaType = MetaType.FromTypeId(ownerTypeId);
		MetaProperty metaProperty = new MetaProperty(flags, index, maxCount, name, systemType, metadata);
		metaType.RegisterProperty(metaProperty);
		return metaProperty;
	}
}
