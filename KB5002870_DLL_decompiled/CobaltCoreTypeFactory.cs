using System;
using Cobalt;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Cobalt.DataElementStorage;
using Cobalt.DataElementStorage.GenericStore;
using Cobalt.DataElementSync;
using Cobalt.Serialization;
using Cobalt.StreamStorage;

public class CobaltCoreTypeFactory : TypeFactory<CobaltCoreTypeFactory>
{
	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2348180533 = new RegisterTypeFactoryInConstructor(CreateInstance_2348180533);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2335312959 = new RegisterTypeFactoryInConstructor(CreateInstance_2335312959);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_3464135364 = new RegisterTypeFactoryInConstructor(CreateInstance_3464135364);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_111810400 = new RegisterTypeFactoryInConstructor(CreateInstance_111810400);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_358791807 = new RegisterTypeFactoryInConstructor(CreateInstance_358791807);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1362998508 = new RegisterTypeFactoryInConstructor(CreateInstance_1362998508);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_185572289 = new RegisterTypeFactoryInConstructor(CreateInstance_185572289);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_882748222 = new RegisterTypeFactoryInConstructor(CreateInstance_882748222);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2722195719 = new RegisterTypeFactoryInConstructor(CreateInstance_2722195719);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_5762907 = new RegisterTypeFactoryInConstructor(CreateInstance_5762907);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2417657325 = new RegisterTypeFactoryInConstructor(CreateInstance_2417657325);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1556761415 = new RegisterTypeFactoryInConstructor(CreateInstance_1556761415);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2921506121 = new RegisterTypeFactoryInConstructor(CreateInstance_2921506121);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_257869456 = new RegisterTypeFactoryInConstructor(CreateInstance_257869456);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_426259689 = new RegisterTypeFactoryInConstructor(CreateInstance_426259689);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_942189570 = new RegisterTypeFactoryInConstructor(CreateInstance_942189570);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_897117287 = new RegisterTypeFactoryInConstructor(CreateInstance_897117287);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_4096439811 = new RegisterTypeFactoryInConstructor(CreateInstance_4096439811);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_58323401 = new RegisterTypeFactoryInConstructor(CreateInstance_58323401);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2125790895 = new RegisterTypeFactoryInConstructor(CreateInstance_2125790895);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1619435451 = new RegisterTypeFactoryInConstructor(CreateInstance_1619435451);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2197009415 = new RegisterTypeFactoryInConstructor(CreateInstance_2197009415);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_4285130540 = new RegisterTypeFactoryInConstructor(CreateInstance_4285130540);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1840694865 = new RegisterTypeFactoryInConstructor(CreateInstance_1840694865);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_151739869 = new RegisterTypeFactoryInConstructor(CreateInstance_151739869);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_2621184489 = new RegisterTypeFactoryInConstructor(CreateInstance_2621184489);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1929533027 = new RegisterTypeFactoryInConstructor(CreateInstance_1929533027);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_1150656188 = new RegisterTypeFactoryInConstructor(CreateInstance_1150656188);

	private static readonly RegisterTypeFactoryInConstructor _registerCreateInstance_3303676404 = new RegisterTypeFactoryInConstructor(CreateInstance_3303676404);

	public static ICobaltSerializable CreateInstance_2348180533(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					36u => new QueryChangesRequest.InputType(polyReader), 
					34u => new PutChangesRequest.InputType(polyReader), 
					39u => new QueryExpectedAccessRequest.InputType(polyReader), 
					40u => new QueryTotalDataElementSizeRequest.InputType(polyReader), 
					2u => new AllocateExtendedGuidRangeRequest.InputType(polyReader), 
					38u => new QueryDiagnosticStorageDumpRequest.InputType(polyReader), 
					35u => new PutDiagnosticStorageDumpRequest.InputType(polyReader), 
					37u => new QueryDiagnosticInfoRequest.InputType(polyReader), 
					65u => new GetCollabVectorClockRequest.InputType(polyReader), 
					22u => new GetStoreConfigurationRequest.InputType(polyReader), 
					51u => new SetStoreConfigurationRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					36u => new QueryChangesRequest.OutputType(polyReader), 
					34u => new PutChangesRequest.OutputType(polyReader), 
					39u => new QueryExpectedAccessRequest.OutputType(polyReader), 
					40u => new QueryTotalDataElementSizeRequest.OutputType(polyReader), 
					2u => new AllocateExtendedGuidRangeRequest.OutputType(polyReader), 
					38u => new QueryDiagnosticStorageDumpRequest.OutputType(polyReader), 
					35u => new PutDiagnosticStorageDumpRequest.OutputType(polyReader), 
					37u => new QueryDiagnosticInfoRequest.OutputType(polyReader), 
					65u => new GetCollabVectorClockRequest.OutputType(polyReader), 
					22u => new GetStoreConfigurationRequest.OutputType(polyReader), 
					51u => new SetStoreConfigurationRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_2335312959(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(ContentProperty))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 1)
				{
					return new ContentProperty(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_3464135364(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 3)
				{
					return new AmIAloneRequest.InputType(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 3)
				{
					return new AmIAloneRequest.OutputType(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_111810400(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					4u => new CheckCoauthLockAvailabilityRequest.InputType(polyReader), 
					9u => new ConvertCoauthLockToExclusiveLockRequest.InputType(polyReader), 
					26u => new JoinCoauthoringRequest.InputType(polyReader), 
					17u => new ExitCoauthoringRequest.InputType(polyReader), 
					18u => new GetCoauthoringStatusRequest.InputType(polyReader), 
					41u => new RefreshCoauthoringSessionRequest.InputType(polyReader), 
					30u => new MarkCoauthTransitionCompleteRequest.InputType(polyReader), 
					6u => new CheckSchemaLockAvailabilityRequest.InputType(polyReader), 
					21u => new GetSchemaLockRequest.InputType(polyReader), 
					44u => new RefreshSchemaLockRequest.InputType(polyReader), 
					46u => new ReleaseSchemaLockRequest.InputType(polyReader), 
					12u => new ConvertSchemaLockToExclusiveLockRequest.InputType(polyReader), 
					5u => new CheckExclusiveLockAvailabilityRequest.InputType(polyReader), 
					19u => new GetExclusiveLockRequest.InputType(polyReader), 
					43u => new RefreshExclusiveLockRequest.InputType(polyReader), 
					45u => new ReleaseExclusiveLockRequest.InputType(polyReader), 
					11u => new ConvertExclusiveLockWithCoauthTransitionRequest.InputType(polyReader), 
					10u => new ConvertExclusiveLockToSchemaLockRequest.InputType(polyReader), 
					50u => new ServerTimeRequest.InputType(polyReader), 
					60u => new WhoAmIRequest.InputType(polyReader), 
					29u => new LockStatusRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					4u => new CheckCoauthLockAvailabilityRequest.OutputType(polyReader), 
					9u => new ConvertCoauthLockToExclusiveLockRequest.OutputType(polyReader), 
					26u => new JoinCoauthoringRequest.OutputType(polyReader), 
					17u => new ExitCoauthoringRequest.OutputType(polyReader), 
					18u => new GetCoauthoringStatusRequest.OutputType(polyReader), 
					41u => new RefreshCoauthoringSessionRequest.OutputType(polyReader), 
					30u => new MarkCoauthTransitionCompleteRequest.OutputType(polyReader), 
					6u => new CheckSchemaLockAvailabilityRequest.OutputType(polyReader), 
					21u => new GetSchemaLockRequest.OutputType(polyReader), 
					44u => new RefreshSchemaLockRequest.OutputType(polyReader), 
					46u => new ReleaseSchemaLockRequest.OutputType(polyReader), 
					12u => new ConvertSchemaLockToExclusiveLockRequest.OutputType(polyReader), 
					5u => new CheckExclusiveLockAvailabilityRequest.OutputType(polyReader), 
					19u => new GetExclusiveLockRequest.OutputType(polyReader), 
					43u => new RefreshExclusiveLockRequest.OutputType(polyReader), 
					45u => new ReleaseExclusiveLockRequest.OutputType(polyReader), 
					11u => new ConvertExclusiveLockWithCoauthTransitionRequest.OutputType(polyReader), 
					10u => new ConvertExclusiveLockToSchemaLockRequest.OutputType(polyReader), 
					50u => new ServerTimeRequest.OutputType(polyReader), 
					60u => new WhoAmIRequest.OutputType(polyReader), 
					29u => new LockStatusRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_358791807(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(BlobStore.BlobProperties))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 1)
				{
					return new BlobStore.BlobProperties(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(SupplementalStoreObject))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 1)
				{
					return new SupplementalStoreObject(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(AggregatorBlob))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue3 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue3 == 1)
				{
					return new AggregatorBlob(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(AggregatorHostBlob))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new AggregatorHostBlob(polyReader), 
					2u => new AggregatorRootHostBlob(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RootHostBlobSerializationHeader))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue4 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue4 == 1)
				{
					return new RootHostBlobSerializationHeader(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_1362998508(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(IndexRootSerialization))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 1)
				{
					return new IndexRootSerialization(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_185572289(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(NewNodeMetadata))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 10)
				{
					return new NewIndexNodeMetadata(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(VersionInfo))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 1)
				{
					return new VersionInfo(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(UpdateInfo))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue3 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue3 == 1)
				{
					return new UpdateInfo(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(RootEdgeInfo))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue4 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue4 == 1)
				{
					return new RootEdgeInfo(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(SerialNumberInfo))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue5 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue5 == 1)
				{
					return new SerialNumberInfo(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_882748222(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(SyncFragment))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new GraphRootSyncFragment(polyReader), 
					3u => new CompleteDataElementNodeSyncFragment(polyReader), 
					4u => new PartialDataElementNodeSyncFragment(polyReader), 
					6u => new IndexNodeTypeSyncFragment(polyReader), 
					7u => new IndexNodeEdgeSyncFragment(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_2722195719(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					68u => new GetDataElementsRequest.InputType(polyReader), 
					69u => new PutDataElementsRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					68u => new GetDataElementsRequest.OutputType(polyReader), 
					69u => new PutDataElementsRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_5762907(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(DiffBlock))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new InlineBlock(polyReader), 
					2u => new ReferenceBlock(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_2417657325(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					59u => new VersionsRequest.InputType(polyReader), 
					14u => new DocMetaInfoRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					59u => new VersionsRequest.OutputType(polyReader), 
					14u => new DocMetaInfoRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_1556761415(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					27u => new JoinEditingSessionRequest.InputType(polyReader), 
					42u => new RefreshEditingSessionRequest.InputType(polyReader), 
					28u => new LeaveEditingSessionRequest.InputType(polyReader), 
					58u => new UpdateEditorMetadataRequest.InputType(polyReader), 
					47u => new RemoveEditorMetadataRequest.InputType(polyReader), 
					15u => new EnumerateEditorsRequest.InputType(polyReader), 
					70u => new EditorsPropertyCheckRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					27u => new JoinEditingSessionRequest.OutputType(polyReader), 
					42u => new RefreshEditingSessionRequest.OutputType(polyReader), 
					28u => new LeaveEditingSessionRequest.OutputType(polyReader), 
					58u => new UpdateEditorMetadataRequest.OutputType(polyReader), 
					47u => new RemoveEditorMetadataRequest.OutputType(polyReader), 
					15u => new EnumerateEditorsRequest.OutputType(polyReader), 
					70u => new EditorsPropertyCheckRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_2921506121(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					48u => new RenameFileRequest.InputType(polyReader), 
					66u => new DeleteFileRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					48u => new RenameFileRequest.OutputType(polyReader), 
					66u => new DeleteFileRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_257869456(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 67)
				{
					return new CapabilitiesRequest.InputType(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 67)
				{
					return new CapabilitiesRequest.OutputType(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_426259689(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 31)
				{
					return new NoOpRequest.InputType(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 31)
				{
					return new NoOpRequest.OutputType(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_942189570(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_897117287(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					20u => new GetPriorPerformanceTraceRequest.InputType(polyReader), 
					33u => new PropertyGetRequest.InputType(polyReader), 
					32u => new PropertyEnumerateRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					20u => new GetPriorPerformanceTraceRequest.OutputType(polyReader), 
					33u => new PropertyGetRequest.OutputType(polyReader), 
					32u => new PropertyEnumerateRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_4096439811(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_58323401(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_2125790895(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestBatchOptionInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					4u => new GenericRequestBatchOption.InputType(polyReader), 
					3u => new DiagnosticRequestBatchOption.InputType(polyReader), 
					2u => new CoreRequestBatchOption.InputType(polyReader), 
					1u => new CellRequestBatchOption.InputType(polyReader), 
					6u => new DataElementRequestBatchOption.InputType(polyReader), 
					5u => new GenericPropertiesRequestBatchOption.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestBatchOptionOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					4u => new GenericRequestBatchOption.OutputType(polyReader), 
					3u => new DiagnosticRequestBatchOption.OutputType(polyReader), 
					2u => new CoreRequestBatchOption.OutputType(polyReader), 
					1u => new CellRequestBatchOption.OutputType(polyReader), 
					6u => new DataElementRequestBatchOption.OutputType(polyReader), 
					5u => new GenericPropertiesRequestBatchOption.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_1619435451(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestOptionInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new CoreRequestOption.InputType(polyReader), 
					2u => new DiagnosticRequestOption.InputType(polyReader), 
					4u => new ServerDiagnosticOption.InputType(polyReader), 
					3u => new WssCellRequestOption.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOptionOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new CoreRequestOption.OutputType(polyReader), 
					2u => new DiagnosticRequestOption.OutputType(polyReader), 
					4u => new ServerDiagnosticOption.OutputType(polyReader), 
					3u => new WssCellRequestOption.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_2197009415(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_4285130540(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(NodeMetadata))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					1u => new StreamIndexMetadata(polyReader), 
					2u => new StreamNodeMetadata(polyReader), 
					3u => new StreamNodeBaseMetadata(polyReader), 
					4u => new CompositeBlobNodeMetadata(polyReader), 
					5u => new DataBlobNodeMetadata(polyReader), 
					6u => new DictionaryObjectMetadata(polyReader), 
					7u => new ExpiryDictionaryObjectMetadata(polyReader), 
					8u => new ExpiryDictionaryValueNodeMetadata(polyReader), 
					9u => new IndexNodeMetadata(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(NodeCompleteSyncContents))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					2u => new StreamNodeContents(polyReader), 
					3u => new StreamNodeBaseContents(polyReader), 
					4u => new CompositeBlobNodeContents(polyReader), 
					5u => new DataBlobNodeContents(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(SupplementalStoreObject))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 2)
				{
					return new StreamGraphRootSupplementalStoreObject(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(NewNodeMetadata))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 9)
				{
					return new NewExpiryDictionaryValueNodeMetadata(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_1840694865(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					16u => new EnumerateStreamsRequest.InputType(polyReader), 
					63u => new GetStreamInfoRequest.InputType(polyReader), 
					23u => new GetStreamDataRequest.InputType(polyReader), 
					52u => new SetStreamDataRequest.InputType(polyReader), 
					53u => new SetMultipleStreamsDataRequest.InputType(polyReader), 
					64u => new RemoveStreamsRequest.InputType(polyReader), 
					13u => new CreateStreamUpdateSessionRequest.InputType(polyReader), 
					54u => new StreamFragmentUpdateRequest.InputType(polyReader), 
					7u => new CommitStreamUpdateRequest.InputType(polyReader), 
					1u => new AbortStreamUpdateRequest.InputType(polyReader), 
					24u => new GetStreamUpdateStatusRequest.InputType(polyReader), 
					61u => new GetStreamManifestRequest.InputType(polyReader), 
					62u => new GetStreamDiffGramRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					16u => new EnumerateStreamsRequest.OutputType(polyReader), 
					63u => new GetStreamInfoRequest.OutputType(polyReader), 
					23u => new GetStreamDataRequest.OutputType(polyReader), 
					52u => new SetStreamDataRequest.OutputType(polyReader), 
					53u => new SetMultipleStreamsDataRequest.OutputType(polyReader), 
					64u => new RemoveStreamsRequest.OutputType(polyReader), 
					13u => new CreateStreamUpdateSessionRequest.OutputType(polyReader), 
					54u => new StreamFragmentUpdateRequest.OutputType(polyReader), 
					7u => new CommitStreamUpdateRequest.OutputType(polyReader), 
					1u => new AbortStreamUpdateRequest.OutputType(polyReader), 
					24u => new GetStreamUpdateStatusRequest.OutputType(polyReader), 
					61u => new GetStreamManifestRequest.OutputType(polyReader), 
					62u => new GetStreamDiffGramRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_151739869(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_2621184489(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_1929533027(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		return null;
	}

	public static ICobaltSerializable CreateInstance_1150656188(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue == 56)
				{
					return new UnsupportedRequest.InputType(polyReader);
				}
				return null;
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				uint integerFromCombinedValue2 = IdSpaceUtils.GetIntegerFromCombinedValue(typeId);
				if (integerFromCombinedValue2 == 56)
				{
					return new UnsupportedRequest.OutputType(polyReader);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	public static ICobaltSerializable CreateInstance_3303676404(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		if (baseType == typeof(RequestInputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					25u => new GetVersionListRequest.InputType(polyReader), 
					49u => new RestoreVersionRequest.InputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		if (baseType == typeof(RequestOutputData))
		{
			if (IdSpaceUtils.GetIdSpaceFromCombinedValue(typeId) == IdSpace.Core)
			{
				return IdSpaceUtils.GetIntegerFromCombinedValue(typeId) switch
				{
					25u => new GetVersionListRequest.OutputType(polyReader), 
					49u => new RestoreVersionRequest.OutputType(polyReader), 
					_ => null, 
				};
			}
			return null;
		}
		return null;
	}
}
