using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ManagedProperty
{
	private const int maxSortedSqlColumnWChars = 2097152;

	internal const int maxPropertyBlobWChars = 2097152;

	private static readonly Guid ThrowIfSearchableAndNotTokenNormalizedKillSwitch = new Guid("b7b8a034-47f0-4024-bbf8-caa4e3820f44");

	private static readonly Guid KillSwitchDoNotThrowIfUpdatingAliasesOverriddenForReadOnlyMP = new Guid("a3d9f1dd-e028-49e1-b17d-2f7e24927b4e");

	internal int pid;

	internal string name;

	internal string description;

	internal ManagedDataType managedType;

	internal int schemaId;

	internal bool searchable;

	internal bool retrievable;

	internal bool enabledForScoping;

	internal bool queryable;

	internal bool respectPriority;

	internal bool removeDuplicates;

	internal bool noDelete;

	internal bool noMap;

	internal bool isReadOnly;

	internal bool hasMultipleValues;

	internal bool overrideHasMultipleValues;

	internal bool noWordBreaker;

	internal bool isNameNormalized;

	internal bool includeInAlertSignature;

	internal bool safeForAnonymous;

	internal bool expandSegments;

	internal bool languageNeutralWordBreaker;

	internal bool nicknameExpansion;

	internal bool mapped;

	internal bool pronunciation;

	internal int maxIndexedStringChars;

	internal int maxRetrievedChars;

	internal int decimalPlaces;

	internal bool refinable;

	internal RefinerConfiguration refinerConfiguration;

	internal bool sortable;

	internal SortableType sortableType;

	internal string fullTextIndex;

	internal short context;

	internal string updateGroup;

	internal string extraProperties;

	internal bool tokenNormalization;

	internal int maxNumberOfValues;

	internal int resultFallback;

	internal int entityExtractorBitMapMask;

	internal int entityExtractorBitMap;

	internal int indexOptions;

	internal bool hasOverride;

	internal bool aliasesOverridden;

	internal bool mappingsOverridden;

	internal bool urlNormalization;

	internal bool hidden;

	private Schema schema;

	private bool isPopulated;

	private bool isChanged;

	private bool isBacked;

	private bool isOverrideChanged;

	public string ID
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return name;
		}
	}

	public int PID
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return pid;
		}
	}

	public bool SystemDefined
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return IsSystemPid(PID);
		}
	}

	public string Name
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return name;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (!DataVerification.IsValidString(value, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustAvoidRestrictedCharacters, Schema.MaxCharactersInName, out var message))
			{
				message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectInvalidName_FormatMessage), new object[3]
				{
					StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
					value,
					message
				});
				ULS.SendTraceTag(1966672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid managed property name.");
				throw new InvalidNameException(message);
			}
			if (value != name)
			{
				ThrowIfReadOnly();
				ThrowIfNoMap();
				ThrowIfNoDelete();
				isChanged = true;
				name = value;
			}
		}
	}

	[Obsolete("This property is deprecated.")]
	public string SplitStringCharacters
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool SplitStringOnSpace
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string Description
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return description;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (!DataVerification.IsValidString(value, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, Schema.MaxCharactersInDescription, out var message))
			{
				message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, "Description", value, message);
				ULS.SendTraceTag(1966673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid managed property description.");
				throw new InvalidManagedPropertyValue(message);
			}
			if (value != description)
			{
				ThrowIfReadOnly();
				isChanged = true;
				description = value;
			}
		}
	}

	public ManagedDataType ManagedType
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return managedType;
		}
	}

	public bool Searchable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return searchable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != searchable)
			{
				isChanged = true;
				searchable = value;
			}
		}
	}

	[Obsolete("Use Searchable instead")]
	public bool FullTextQueriable
	{
		get
		{
			return Searchable;
		}
		set
		{
			Searchable = value;
		}
	}

	public bool Queryable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return queryable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != queryable)
			{
				isChanged = true;
				queryable = value;
				if (!value)
				{
					Refinable = false;
				}
			}
		}
	}

	public bool Retrievable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return retrievable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != retrievable)
			{
				isChanged = true;
				retrievable = value;
			}
		}
	}

	public bool Refinable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return refinable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != refinable)
			{
				isChanged = true;
				refinable = value;
				if (value)
				{
					Queryable = true;
				}
			}
		}
	}

	public bool Sortable
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return sortable;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != sortable)
			{
				isChanged = true;
				sortable = value;
			}
		}
	}

	public string FullTextIndex
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return fullTextIndex;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (!DataVerification.IsValidString(value, StringRestrictions.MustNotBeTooLong | StringRestrictions.MustAvoidRestrictedCharacters, Schema.MaxCharactersInName, out var message))
			{
				message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, "FullTextIndex", value, message);
				ULS.SendTraceTag(1966674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, message);
				throw new InvalidManagedPropertyValue(message);
			}
			if (string.IsNullOrEmpty(value))
			{
				value = null;
			}
			if (value != fullTextIndex)
			{
				isChanged = true;
				fullTextIndex = value;
			}
		}
	}

	public short Context
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return context;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != context)
			{
				isChanged = true;
				context = value;
			}
		}
	}

	public RefinerConfiguration RefinerConfiguration
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (!refinable)
			{
				return null;
			}
			if (refinerConfiguration == null)
			{
				refinerConfiguration = new RefinerConfiguration(this);
			}
			return refinerConfiguration;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (!refinable)
			{
				string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_RefinerConfigurationException), new object[1] { Name });
				throw new InvalidManagedPropertyValue(message);
			}
			if (value != refinerConfiguration)
			{
				isChanged = true;
				refinerConfiguration = value;
			}
		}
	}

	public SortableType SortableType
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return sortableType;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != sortableType)
			{
				isChanged = true;
				sortableType = value;
			}
		}
	}

	public bool UseAAMMapping
	{
		get
		{
			return mapped;
		}
		set
		{
			if (mapped != value)
			{
				isChanged = true;
				mapped = value;
			}
		}
	}

	public bool MappingDisallowed
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return noMap;
		}
	}

	public bool DeleteDisallowed
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (!noDelete)
			{
				return !schema.IsSchema(schemaId);
			}
			return true;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return isReadOnly;
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool QueryIndependentRankCustomizationDisallowed => false;

	public bool EnabledForScoping
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return enabledForScoping;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != enabledForScoping)
			{
				isChanged = true;
				enabledForScoping = value;
			}
		}
	}

	public bool NameNormalized
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return isNameNormalized;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != isNameNormalized)
			{
				isChanged = true;
				isNameNormalized = value;
			}
		}
	}

	public bool RespectPriority
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return respectPriority;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value == respectPriority)
			{
				return;
			}
			ThrowIfNoMap();
			isChanged = true;
			if (!overrideHasMultipleValues)
			{
				MappingCollection mappings = schema.Database.GetMappings(this);
				if (PotentiallyHasMultipleValues(mappings))
				{
					hasMultipleValues = true;
				}
				else
				{
					hasMultipleValues = false;
				}
			}
			respectPriority = value;
		}
	}

	public bool RemoveDuplicates
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return removeDuplicates;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != removeDuplicates)
			{
				isChanged = true;
				removeDuplicates = value;
			}
		}
	}

	public bool HasMultipleValues
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return hasMultipleValues;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != hasMultipleValues)
			{
				isChanged = true;
				hasMultipleValues = value;
			}
			overrideHasMultipleValues = true;
		}
	}

	public bool OverrideValueOfHasMultipleValues
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return overrideHasMultipleValues;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != overrideHasMultipleValues)
			{
				isChanged = true;
			}
			if (!value && overrideHasMultipleValues)
			{
				MappingCollection mappings = schema.Database.GetMappings(this);
				if (PotentiallyHasMultipleValues(mappings))
				{
					hasMultipleValues = true;
				}
				else
				{
					hasMultipleValues = false;
				}
			}
			overrideHasMultipleValues = value;
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool IsInDocProps
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool IncludeInMd5
	{
		get
		{
			return IncludeInAlertSignature;
		}
		set
		{
			IncludeInAlertSignature = value;
		}
	}

	public bool IncludeInAlertSignature
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return includeInAlertSignature;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != includeInAlertSignature)
			{
				isChanged = true;
				includeInAlertSignature = value;
			}
		}
	}

	public bool SafeForAnonymous
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return safeForAnonymous;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != safeForAnonymous)
			{
				isChanged = true;
				safeForAnonymous = value;
			}
		}
	}

	public bool ExpandSegments
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return expandSegments;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != expandSegments)
			{
				isChanged = true;
				expandSegments = value;
			}
		}
	}

	public bool LanguageNeutralWordBreaker
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return languageNeutralWordBreaker;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != languageNeutralWordBreaker)
			{
				isChanged = true;
				languageNeutralWordBreaker = value;
			}
		}
	}

	public bool NoWordBreaker
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return noWordBreaker;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != noWordBreaker)
			{
				isChanged = true;
				noWordBreaker = value;
			}
		}
	}

	public int EntityExtractorBitMap
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return entityExtractorBitMap;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != entityExtractorBitMap)
			{
				if (schema.IsSchema(schemaId))
				{
					isChanged = true;
				}
				else
				{
					isOverrideChanged = true;
					entityExtractorBitMapMask |= entityExtractorBitMap ^ value;
				}
				entityExtractorBitMap = value;
			}
		}
	}

	public int IndexOptions
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return indexOptions;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != indexOptions && schema.IsSchema(schemaId))
			{
				isChanged = true;
				indexOptions = value;
			}
		}
	}

	public bool IndexOptionsNoPrefix
	{
		get
		{
			return (IndexOptions & 1) > 0;
		}
		set
		{
			if (value)
			{
				IndexOptions |= 1;
			}
			else
			{
				IndexOptions &= -2;
			}
		}
	}

	public bool IndexOptionsNoPositions
	{
		get
		{
			return (IndexOptions & 2) > 0;
		}
		set
		{
			if (value)
			{
				IndexOptions |= 2;
			}
			else
			{
				IndexOptions &= -3;
			}
		}
	}

	[Obsolete("This property is deprecated.")]
	public short UserFlags
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated. It does not take effect on ranking, please use RankingModel class.")]
	public float Weight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated. It does not take effect on ranking, please use RankingModel class.")]
	public float LengthNormalization
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool EnabledForQueryIndependentRank
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public uint DefaultForQueryIndependentRank
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool IsInFixedColumnOptimizedResults
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool RetrievableForResultsOnly => false;

	[Obsolete("This property is deprecated.")]
	public bool PutInPropertyBlob
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("This property is deprecated.")]
	public bool QueryPropertyBlob
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool UsePronunciationString
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return pronunciation;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != pronunciation)
			{
				isChanged = true;
				pronunciation = value;
			}
		}
	}

	public int MaxCharactersInPropertyStoreIndex
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return maxIndexedStringChars;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != maxIndexedStringChars)
			{
				if (DataVerification.IsOutOfRange(value, 0, 2097152, out var message))
				{
					message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, "MaxCharactersInPropertyStoreIndex", value, message);
					ULS.SendTraceTag(1966677u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Value out of range for managed property. MaxCharactersInPropertyStoreIndex: {1}", value);
					throw new InvalidManagedPropertyValue(message);
				}
				isChanged = true;
				maxIndexedStringChars = value;
			}
		}
	}

	[Obsolete("This property is deprecated.")]
	public int MaxCharactersInPropertyStoreNonIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool EqualityMatchOnly
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			if (maxIndexedStringChars == 0)
			{
				return enabledForScoping;
			}
			return false;
		}
	}

	public int MaxCharactersInPropertyStoreForRetrieval
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return maxRetrievedChars;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != maxRetrievedChars)
			{
				if (DataVerification.IsOutOfRange(value, 0, 2097152, out var message))
				{
					message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, "MaxCharactersInPropertyStoreForRetrieval PutInPropertyBlob", value, message);
					ULS.SendTraceTag(1966678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Value out of range for managed property. MaxCharactersInPropertyStoreForRetrieval PutInPropertyBlob.");
					throw new InvalidManagedPropertyValue(message);
				}
				isChanged = true;
				maxRetrievedChars = value;
			}
		}
	}

	public int DecimalPlaces
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return decimalPlaces;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != decimalPlaces)
			{
				isChanged = true;
				decimalPlaces = value;
			}
		}
	}

	public string UpdateGroup
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return updateGroup;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != updateGroup)
			{
				isChanged = true;
				updateGroup = value;
			}
		}
	}

	public string ExtraProperties
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return extraProperties;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != extraProperties)
			{
				if (schema.IsSchema(schemaId))
				{
					isChanged = true;
				}
				else
				{
					isOverrideChanged = true;
				}
				extraProperties = value;
			}
		}
	}

	public bool NicknameExpansion
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return nicknameExpansion;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != nicknameExpansion)
			{
				isChanged = true;
				nicknameExpansion = value;
			}
		}
	}

	public bool TokenNormalization
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return tokenNormalization;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != tokenNormalization)
			{
				if (schema.IsSchema(schemaId))
				{
					isChanged = true;
				}
				else
				{
					isOverrideChanged = true;
				}
				tokenNormalization = value;
			}
		}
	}

	public int MaxNumberOfValues
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return maxNumberOfValues;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != maxNumberOfValues)
			{
				isChanged = true;
				maxNumberOfValues = value;
			}
		}
	}

	public int ResultFallback
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return resultFallback;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != resultFallback)
			{
				isChanged = true;
				resultFallback = value;
			}
		}
	}

	public bool URLNormalization
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return urlNormalization;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			if (value != urlNormalization)
			{
				isChanged = true;
				urlNormalization = value;
			}
		}
	}

	public bool AliasesOverridden
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return aliasesOverridden;
		}
		private set
		{
			if (value != aliasesOverridden)
			{
				isOverrideChanged = true;
				aliasesOverridden = value;
			}
		}
	}

	public bool MappingsOverridden
	{
		get
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			return mappingsOverridden;
		}
		set
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfNoMap();
			if (value && schema.IsCentralAdmin)
			{
				throw new PropertyCannotHaveMappingsException(StringResourceManager.GetString(LocStringId.CannotHaveMappingsMessage));
			}
			if (value != mappingsOverridden)
			{
				isOverrideChanged = true;
				mappingsOverridden = value;
			}
		}
	}

	internal ISchemaDatabase Database => schema.Database;

	internal Schema Schema => schema;

	internal bool Hidden => hidden;

	public bool IsBacked => isBacked;

	public static bool IsSystemPid(int pid)
	{
		if (pid > 999)
		{
			return pid >= 1000000000;
		}
		return true;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "ManagedProperty PID 0x{0}, {1}, {2} {3}", pid.ToString("x"), name, managedType.ToString(), description);
	}

	public List<CrawledProperty> GetMappedCrawledProperties(int resultsCount)
	{
		return schema.Database.GetMappedCrawledProperties(this, resultsCount);
	}

	public MappingCollection GetMappings()
	{
		ThrowIfNotBacked();
		EnsurePopulated();
		return schema.Database.GetMappings(this);
	}

	public void SetMappings(MappingCollection mappings)
	{
		SecurityCheckForWriters();
		SetMappingsInternal(mappings);
	}

	internal void SetMappingsInternal(MappingCollection mappings)
	{
		ThrowIfNotBacked();
		EnsurePopulated();
		ThrowIfNoMap();
		if (!schema.IsSchema(schemaId) && !MappingsOverridden)
		{
			throw new PropertyCannotHaveMappingsException(StringResourceManager.GetString(LocStringId.MustSetOverrideMappingsMessage));
		}
		if (mappings == null || mappings.Count == 0)
		{
			DeleteAllMappings(checkSecurity: false);
			return;
		}
		if (mappings.Count > 100)
		{
			ULS.SendTraceTag(2484232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Managed property has {0} mappings in the schema {1}. This exceeds the limit of {2}.", mappings.Count, schema.GetSchemaIdForRead(), 100);
		}
		if (schema.IsSchema(schemaId) && !overrideHasMultipleValues)
		{
			if (PotentiallyHasMultipleValues(mappings))
			{
				FixHasMultipleValues(hasMultipleValues: true);
			}
			else
			{
				FixHasMultipleValues(hasMultipleValues: false);
			}
		}
		schema.Database.DeleteAllPendingMappingsForManagedProperty(this, schema.GetSchemaIdForWrite());
		schema.Database.SetMappingsPending(this, mappings, schema.GetSchemaIdForWrite());
		schema.Database.SetMappingsCommit(this, schema.GetSchemaIdForWrite());
		foreach (Mapping mapping in mappings)
		{
			int count = schema.Database.GetMappingsForCrawledProperty(schema, schema.Database.GetCrawledProperty(schema, mapping.CrawledPropset, mapping.CrawledPropertyName)).Count;
			if (count > 10)
			{
				ULS.SendTraceTag(2484233u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Crawled property inproperty set 0} has {1} mappings in the schema {2}. This exceeds the limit of {3}.", mapping.CrawledPropset, count, schema.GetSchemaIdForRead(), 10);
			}
		}
	}

	public void DeleteAllMappings()
	{
		DeleteAllMappings(checkSecurity: true);
	}

	internal void DeleteAllMappings(bool checkSecurity)
	{
		if (checkSecurity)
		{
			SecurityCheckForWriters();
		}
		ThrowIfNoMap();
		if (!schema.IsSchemaWithoutModifications)
		{
			if (schema.IsSchema(schemaId) && !overrideHasMultipleValues)
			{
				FixHasMultipleValues(hasMultipleValues: false);
			}
			schema.Database.DeleteAllMappingsForManagedProperty(this, schema.GetSchemaIdForWrite());
		}
	}

	[Obsolete("Use Query API for this purpose")]
	public IEnumerable GetSamples(int sampleCount)
	{
		return new List<string>();
	}

	[Obsolete("Use Query API for this purpose")]
	public int GetDocumentsFound(ref bool exceedsLimit)
	{
		return 0;
	}

	public void Delete()
	{
		SecurityCheckForWriters();
		ThrowIfNotBacked();
		SecurityCheckForTenant();
		ThrowIfReadOnly();
		ThrowIfNoDelete();
		SearchObjectOwner searchObjectOwner = Schema.Owner;
		if (searchObjectOwner == null)
		{
			searchObjectOwner = new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
		}
		RankingManager rankingManager = new Ranking((SearchServiceApplication)Schema.SearchApplication, RankingFilter.AllInScope, searchObjectOwner);
		foreach (RankingModel rankingModel in rankingManager.RankingModels)
		{
			if (rankingModel.IsPropertyReferencedByModel(pid))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.RankingModel_PropertyReferenced_Message), new object[2] { pid, rankingModel.ID }));
			}
		}
		Database.DropManagedProperty(this);
		isBacked = false;
		schema.AllManagedProperties.Remove(this);
	}

	public void Update()
	{
		Update(isTenantMove: false);
	}

	public void Update(bool isTenantMove)
	{
		SecurityCheckForWriters();
		UpdateInternal(checkSecurity: true, isTenantMove);
	}

	internal void UpdateInternal(bool checkSecurity, bool isTenantMove)
	{
		ThrowIfWBConflict();
		ThrowIfNotBacked();
		if (!SPKillSwitch.IsActivated(ThrowIfSearchableAndNotTokenNormalizedKillSwitch, "10/03/2017", "ThrowIfSearchableAndNotTokenNormalizedKillSwitch"))
		{
			if (!isTenantMove)
			{
				ThrowIfSearchableAndNotTokennormalization();
			}
			if (searchable && !tokenNormalization)
			{
				ULS.SendTraceTag(24985600u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Importing a MP that is searchable but not tokenized, MP Name:{0}, Tenant:{1}, SiteCollection:{2}", Name, Schema.TenantId, Schema.SiteCollectionId);
			}
		}
		if (isChanged)
		{
			if (checkSecurity)
			{
				SecurityCheckForTenant();
			}
			Database.UpdateManagedProperty(this);
			isChanged = false;
		}
		if (isOverrideChanged)
		{
			Database.UpdateManagedPropertyOverride(this);
			isOverrideChanged = false;
			hasOverride = true;
		}
	}

	internal void ForceCreateOverride()
	{
		ThrowIfNotBacked();
		isOverrideChanged = true;
	}

	public void AddAlias(string aliasName)
	{
		SecurityCheckForWriters();
		ThrowIfNotBacked();
		EnsurePopulated();
		string text;
		if (schema.GetAllAliases().Any((ManagedPropertyAlias x) => x.Name.Equals(aliasName, StringComparison.OrdinalIgnoreCase) && schema.IsSchema(x.SchemaId)))
		{
			text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.An_Alias_Name),
				aliasName
			});
			text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, StringResourceManager.GetString(LocStringId.Alias_Name), aliasName, text);
			ULS.SendTraceTag(2115801u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Alias already exists");
			throw new InvalidManagedPropertyValue(text);
		}
		if (!DataVerification.IsValidString(aliasName, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustAvoidRestrictedCharacters, Schema.MaxCharactersInCrawledPropName, out text) && !IsFormerOOTBAlias(aliasName))
		{
			text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, StringResourceManager.GetString(LocStringId.Alias_Name), aliasName, text);
			ULS.SendTraceTag(1966675u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid alias name");
			throw new InvalidManagedPropertyValue(text);
		}
		schema.Database.AddAlias(pid, aliasName, schema.GetSchemaIdForWrite());
	}

	public void DeleteAlias(string aliasName)
	{
		SecurityCheckForWriters();
		ThrowIfNotBacked();
		EnsurePopulated();
		ThrowIfNoMap();
		if (!Schema.IsSchemaWithoutModifications)
		{
			schema.Database.DeleteAlias(pid, aliasName, schema.GetSchemaIdForWrite());
		}
	}

	public string[] GetAliases()
	{
		ThrowIfNotBacked();
		EnsurePopulated();
		return schema.Database.GetAliases(pid, schema.GetSchemaIdForRead());
	}

	public bool ContainsAlias(string aliasName)
	{
		if (!DataVerification.IsValidString(aliasName, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, Schema.MaxCharactersInCrawledPropName, out var message))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), Name, StringResourceManager.GetString(LocStringId.Alias_Name), aliasName, message);
			ULS.SendTraceTag(1966676u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid alias", aliasName, Name);
			throw new InvalidManagedPropertyValue(message);
		}
		return schema.Database.ContainsAlias(pid, aliasName, schema.GetSchemaIdForRead());
	}

	internal ManagedProperty(Schema schema, int schemaId, string name, ManagedDataType managedType)
	{
		this.schema = schema;
		this.name = name;
		description = "";
		this.managedType = managedType;
		this.schemaId = schemaId;
		searchable = true;
		retrievable = true;
		removeDuplicates = true;
		refinable = false;
		sortable = false;
		tokenNormalization = true;
		maxIndexedStringChars = 0;
		maxRetrievedChars = 65536;
		decimalPlaces = 4;
	}

	internal void MarkAsBacked()
	{
		isBacked = true;
	}

	internal void MarkAsChanged()
	{
		isChanged = true;
	}

	internal bool PotentiallyHasMultipleValues(MappingCollection mappings)
	{
		if (mappings == null || mappings.Count == 0 || respectPriority)
		{
			return false;
		}
		return mappings.Count > 1;
	}

	public void SetAliasesOverridden(bool aliasesOverridden, bool isTenantMove)
	{
		ULS.SendTraceTag(24937869u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "MangedProperty::SetAliasesOverridden isTenantMove: {0} aliasesOverridden:{1}", isTenantMove, aliasesOverridden);
		if (isTenantMove)
		{
			if (!SPKillSwitch.IsActivated(KillSwitchDoNotThrowIfUpdatingAliasesOverriddenForReadOnlyMP, "09/11/2017", "OM-3386223 Allow update of AliasesOverriden for read only managed properties on import."))
			{
				ThrowIfNotBacked();
				EnsurePopulated();
				AliasesOverridden = aliasesOverridden;
			}
			else
			{
				ThrowIfNotBacked();
				EnsurePopulated();
				ThrowIfReadOnly();
				AliasesOverridden = aliasesOverridden;
			}
		}
		else
		{
			ThrowIfNotBacked();
			EnsurePopulated();
			ThrowIfReadOnly();
			AliasesOverridden = aliasesOverridden;
		}
	}

	private void FixHasMultipleValues(bool hasMultipleValues)
	{
		SecurityCheckForTenant();
		schema.Database.SetHasMultipleValues(this, hasMultipleValues);
		this.hasMultipleValues = hasMultipleValues;
	}

	private void SecurityCheckForWriters()
	{
		schema.SecurityCheck(SearchObjectRight.Manage);
	}

	private void SecurityCheckForTenant()
	{
		if (!schema.IsSchema(schemaId))
		{
			ULS.SendTraceTag(1340642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not allowed to update managed property");
			throw new UnauthorizedAccessException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.NotAllowedToUpdateManagedProperty_FormatMessage), new object[1] { name }));
		}
	}

	private void ThrowIfWBConflict()
	{
		bool flag = false;
		string text = string.Empty;
		if (noWordBreaker && (languageNeutralWordBreaker || expandSegments))
		{
			flag = true;
			text += StringResourceManager.GetString(LocStringId.CompleteMatchingConflictMessage);
		}
		if (flag)
		{
			ULS.SendTraceTag(21320910u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
			string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.NotAllowedToUpdateManagedProperty_FormatMessage), new object[1] { name }) + ": " + text;
			throw new InvalidOperationException(message);
		}
	}

	private void ThrowIfSearchableAndNotTokennormalization()
	{
		bool flag = false;
		string text = string.Empty;
		if (searchable && !tokenNormalization)
		{
			flag = true;
			text += StringResourceManager.GetString(LocStringId.SearchableNotTokenNormalizationMessage);
		}
		if (flag)
		{
			ULS.SendTraceTag(24679523u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
			string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.NotAllowedToUpdateManagedProperty_FormatMessage), new object[1] { name }) + ": " + text;
			throw new InvalidOperationException(message);
		}
	}

	private void ThrowIfNotBacked()
	{
		if (!isBacked)
		{
			ULS.SendTraceTag(1684878190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Using deleted object");
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
				name
			}));
		}
	}

	private void ThrowIfNoMap()
	{
		if (noMap)
		{
			throw new PropertyCannotHaveMappingsException(StringResourceManager.GetString(LocStringId.CannotHaveMappingsMessage));
		}
	}

	private void ThrowIfNoDelete()
	{
		if (noDelete)
		{
			throw new PropertyIsReadOnlyException(StringResourceManager.GetString(LocStringId.ManagedPropertyChangesDisallowed));
		}
	}

	private void ThrowIfReadOnly()
	{
		if (isReadOnly)
		{
			throw new PropertyIsReadOnlyException(StringResourceManager.GetString(LocStringId.ManagedPropertyChangesDisallowed));
		}
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		isPopulated = true;
	}

	private bool IsFormerOOTBAlias(string aliasName)
	{
		if (IsSystemPid(PID) && AliasesOverridden)
		{
			return schema.Database.ContainsAlias(PID, aliasName, 0);
		}
		return false;
	}
}
