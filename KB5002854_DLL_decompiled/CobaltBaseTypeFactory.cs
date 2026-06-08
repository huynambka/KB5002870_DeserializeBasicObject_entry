using System;
using Cobalt;
using Cobalt.Base;
using Cobalt.Serialization;

public class CobaltBaseTypeFactory : TypeFactory<CobaltBaseTypeFactory>
{
	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_3699950315 = new RegisterTypeFactoryInConstructor(CreateInstance_3699950315);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_3364104920 = new RegisterTypeFactoryInConstructor(CreateInstance_3364104920);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_86530918 = new RegisterTypeFactoryInConstructor(CreateInstance_86530918);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1921285768 = new RegisterTypeFactoryInConstructor(CreateInstance_1921285768);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1422916799 = new RegisterTypeFactoryInConstructor(CreateInstance_1422916799);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1987527438 = new RegisterTypeFactoryInConstructor(CreateInstance_1987527438);

	public static ICobaltSerializable CreateInstance_3699950315(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(BPlusTreeNodeData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new BPlusTreeLeafNodeData(polyReader), 
					2u => new BPlusTreeIntermediateNodeData(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_3364104920(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_86530918(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(LogRecord))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new LogScopeBeginRecord(polyReader), 
					2u => new LogScopeEndRecord(polyReader), 
					3u => new LogMessageRecord(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(SerializableLogConfig))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					2u => new LogConfigBasic(polyReader), 
					3u => new LogConfigAdvanced(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_1921285768(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(PropertyValue))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new UInt64PropertyValue(polyReader), 
					2u => new Int64PropertyValue(polyReader), 
					3u => new StringPropertyValue(polyReader), 
					4u => new BoolPropertyValue(polyReader), 
					5u => new DateTimePropertyValue(polyReader), 
					6u => new GuidPropertyValue(polyReader), 
					7u => new ExtendedGuidPropertyValue(polyReader), 
					8u => new PropertyBagPropertyValue(polyReader), 
					9u => new BinaryPropertyValue(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_1422916799(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_1987527438(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}
}
