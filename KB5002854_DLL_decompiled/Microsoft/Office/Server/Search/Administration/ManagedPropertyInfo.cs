using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class ManagedPropertyInfo : BaseInfo, IEquatable<ManagedPropertyInfo>
{
	private RefinerConfiguration refinerConfiguration;

	private int entityExtractorBitMap;

	[DataMember]
	public int Pid { get; set; }

	[DataMember]
	public ManagedDataType ManagedType { get; set; }

	[DataMember]
	public bool EnabledForScoping { get; set; }

	[DataMember]
	public bool Refinable { get; set; }

	[DataMember]
	public bool Retrievable { get; set; }

	[DataMember]
	public bool Sortable { get; set; }

	[DataMember]
	public bool SafeForAnonymous { get; set; }

	[DataMember]
	public SortableType SortableType { get; set; }

	[DataMember]
	public bool TokenNormalization { get; set; }

	[DataMember]
	public bool CompleteMatching { get; set; }

	[DataMember]
	public bool DeleteDisallowed { get; set; }

	[DataMember]
	public string Description { get; set; }

	[DataMember]
	public bool Queryable { get; set; }

	[DataMember]
	public bool Searchable { get; set; }

	[DataMember]
	public bool MappingDisallowed { get; set; }

	[DataMember]
	public List<CrawledPropertyInfo> MappedCrawledProperties { get; set; }

	[DataMember]
	public List<string> Aliases { get; set; }

	[DataMember]
	public bool RespectPriority { get; set; }

	[DataMember]
	public bool RemoveDuplicates { get; set; }

	[DataMember]
	public bool HasMultipleValues { get; set; }

	[DataMember]
	public bool IsReadOnly { get; private set; }

	[DataMember]
	public RefinerConfiguration RefinerConfiguration
	{
		get
		{
			if (refinerConfiguration == null)
			{
				refinerConfiguration = new RefinerConfiguration();
			}
			return refinerConfiguration;
		}
		set
		{
			refinerConfiguration = value;
		}
	}

	[DataMember]
	public string UpdateGroup { get; set; }

	[DataMember]
	public int EntityExtractorBitMap
	{
		get
		{
			return entityExtractorBitMap;
		}
		set
		{
			entityExtractorBitMap = value;
		}
	}

	[DataMember]
	public int IndexOptions { get; set; }

	[DataMember]
	public string FullTextIndex { get; set; }

	[DataMember]
	public short Context { get; set; }

	[DataMember]
	public bool IsImplicit { get; set; }

	[DataMember]
	public bool ExpandSegments { get; set; }

	[DataMember]
	public bool LanguageNeutralWordBreaker { get; set; }

	public bool CompanyExtraction
	{
		get
		{
			return GetEntityExtractorFlag(1);
		}
		set
		{
			SetEntityExtractorFlag(1, value);
		}
	}

	public bool WordPartExactExtractionCustom
	{
		get
		{
			return GetEntityExtractorFlag(4);
		}
		set
		{
			SetEntityExtractorFlag(4, value);
		}
	}

	public bool WordPartExtractionCustom1
	{
		get
		{
			return GetEntityExtractorFlag(5);
		}
		set
		{
			SetEntityExtractorFlag(5, value);
		}
	}

	public bool WordPartExtractionCustom2
	{
		get
		{
			return GetEntityExtractorFlag(6);
		}
		set
		{
			SetEntityExtractorFlag(6, value);
		}
	}

	public bool WordPartExtractionCustom3
	{
		get
		{
			return GetEntityExtractorFlag(7);
		}
		set
		{
			SetEntityExtractorFlag(7, value);
		}
	}

	public bool WordPartExtractionCustom4
	{
		get
		{
			return GetEntityExtractorFlag(8);
		}
		set
		{
			SetEntityExtractorFlag(8, value);
		}
	}

	public bool WordPartExtractionCustom5
	{
		get
		{
			return GetEntityExtractorFlag(9);
		}
		set
		{
			SetEntityExtractorFlag(9, value);
		}
	}

	public bool WordExactExtractionCustom
	{
		get
		{
			return GetEntityExtractorFlag(10);
		}
		set
		{
			SetEntityExtractorFlag(10, value);
		}
	}

	public bool WordExtractionCustom1
	{
		get
		{
			return GetEntityExtractorFlag(11);
		}
		set
		{
			SetEntityExtractorFlag(11, value);
		}
	}

	public bool WordExtractionCustom2
	{
		get
		{
			return GetEntityExtractorFlag(12);
		}
		set
		{
			SetEntityExtractorFlag(12, value);
		}
	}

	public bool WordExtractionCustom3
	{
		get
		{
			return GetEntityExtractorFlag(13);
		}
		set
		{
			SetEntityExtractorFlag(13, value);
		}
	}

	public bool WordExtractionCustom4
	{
		get
		{
			return GetEntityExtractorFlag(14);
		}
		set
		{
			SetEntityExtractorFlag(14, value);
		}
	}

	public bool WordExtractionCustom5
	{
		get
		{
			return GetEntityExtractorFlag(15);
		}
		set
		{
			SetEntityExtractorFlag(15, value);
		}
	}

	public ManagedPropertyInfo()
	{
	}

	internal ManagedPropertyInfo(ManagedProperty managedProperty)
	{
		if (managedProperty == null)
		{
			throw new ArgumentNullException("managedProperty");
		}
		Pid = managedProperty.PID;
		Name = managedProperty.Name;
		EnabledForScoping = managedProperty.EnabledForScoping;
		ManagedType = managedProperty.ManagedType;
		Refinable = managedProperty.Refinable;
		Retrievable = managedProperty.Retrievable;
		Sortable = managedProperty.Sortable;
		SafeForAnonymous = managedProperty.SafeForAnonymous;
		ExpandSegments = managedProperty.ExpandSegments;
		LanguageNeutralWordBreaker = managedProperty.LanguageNeutralWordBreaker;
		SortableType = managedProperty.SortableType;
		Description = managedProperty.Description;
		DeleteDisallowed = managedProperty.DeleteDisallowed;
		MappingDisallowed = managedProperty.MappingDisallowed;
		RespectPriority = managedProperty.RespectPriority;
		RemoveDuplicates = managedProperty.RemoveDuplicates;
		HasMultipleValues = managedProperty.HasMultipleValues;
		IsReadOnly = managedProperty.IsReadOnly;
		RefinerConfiguration = managedProperty.RefinerConfiguration;
		UpdateGroup = managedProperty.UpdateGroup;
		Queryable = managedProperty.Queryable;
		Searchable = managedProperty.Searchable;
		TokenNormalization = managedProperty.TokenNormalization;
		CompleteMatching = managedProperty.NoWordBreaker;
		EntityExtractorBitMap = managedProperty.EntityExtractorBitMap;
		IndexOptions = managedProperty.IndexOptions;
		FullTextIndex = managedProperty.fullTextIndex;
		Context = managedProperty.context;
	}

	internal void FillOverriddenBackendManagedProperty(ref ManagedProperty property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		property.TokenNormalization = TokenNormalization;
		property.EntityExtractorBitMap = EntityExtractorBitMap;
	}

	internal void FillBackendManagedProperty(ref ManagedProperty property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		property.Name = Name;
		property.EnabledForScoping = EnabledForScoping;
		property.Refinable = Refinable;
		property.Retrievable = Retrievable;
		property.Sortable = Sortable;
		property.SafeForAnonymous = SafeForAnonymous;
		property.ExpandSegments = ExpandSegments;
		property.LanguageNeutralWordBreaker = LanguageNeutralWordBreaker;
		property.SortableType = SortableType;
		property.Description = Description;
		property.Queryable = Queryable;
		property.Searchable = Searchable;
		property.RespectPriority = RespectPriority;
		property.RemoveDuplicates = RemoveDuplicates;
		property.HasMultipleValues = HasMultipleValues;
		if (property.Refinable && !property.MappingDisallowed)
		{
			property.RefinerConfiguration = RefinerConfiguration;
		}
		property.UpdateGroup = UpdateGroup;
		property.TokenNormalization = TokenNormalization;
		property.NoWordBreaker = CompleteMatching;
		property.EntityExtractorBitMap = EntityExtractorBitMap;
		property.IndexOptions = IndexOptions;
		property.FullTextIndex = FullTextIndex;
		property.Context = Context;
	}

	private bool GetEntityExtractorFlag(int bit)
	{
		int num = 1 << bit - 1;
		return (entityExtractorBitMap & num) > 0;
	}

	private void SetEntityExtractorFlag(int bit, bool enabled)
	{
		int num = 1 << bit - 1;
		if (enabled)
		{
			entityExtractorBitMap |= num;
		}
		else
		{
			entityExtractorBitMap &= ~num;
		}
	}

	public bool HasChangedOwned(ManagedProperty property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		bool flag = property.Name == Name && property.EnabledForScoping == EnabledForScoping && property.Refinable == Refinable && property.Retrievable == Retrievable && property.Sortable == Sortable && property.SafeForAnonymous == SafeForAnonymous && property.ExpandSegments == ExpandSegments && property.LanguageNeutralWordBreaker == LanguageNeutralWordBreaker && property.SortableType == SortableType && property.Description == Description && property.Queryable == Queryable && property.Searchable == Searchable && property.RespectPriority == RespectPriority && property.RemoveDuplicates == RemoveDuplicates && property.IsReadOnly == IsReadOnly && property.HasMultipleValues == HasMultipleValues && property.UpdateGroup == UpdateGroup && property.TokenNormalization == TokenNormalization && property.NoWordBreaker == CompleteMatching && property.EntityExtractorBitMap == EntityExtractorBitMap && property.indexOptions == IndexOptions && property.FullTextIndex == FullTextIndex && property.Context == Context;
		if (property.Refinable && !property.MappingDisallowed)
		{
			flag &= property.RefinerConfiguration == RefinerConfiguration;
		}
		return !flag;
	}

	public bool HasChangedOverridden(ManagedProperty property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		bool flag = property.TokenNormalization == TokenNormalization && property.EntityExtractorBitMap == EntityExtractorBitMap;
		return !flag;
	}

	public bool EqualsWithOverride(ManagedPropertyInfo other, OverrideInfo @override)
	{
		if (other == null)
		{
			return false;
		}
		bool flag = string.Equals(Description, other.Description, StringComparison.CurrentCulture) || string.IsNullOrEmpty(other.Description);
		bool flag2 = string.Equals(Name, other.Name, StringComparison.CurrentCulture) && Pid.Equals(other.Pid) && ManagedType.Equals(other.ManagedType) && EnabledForScoping.Equals(other.EnabledForScoping) && Refinable.Equals(other.Refinable) && Retrievable.Equals(other.Retrievable) && Sortable.Equals(other.Sortable) && SafeForAnonymous.Equals(other.SafeForAnonymous) && ExpandSegments.Equals(other.ExpandSegments) && LanguageNeutralWordBreaker.Equals(other.LanguageNeutralWordBreaker) && SortableType.Equals(other.SortableType) && CompleteMatching.Equals(other.CompleteMatching) && flag && Queryable.Equals(other.Queryable) && Searchable.Equals(other.Searchable) && MappingDisallowed.Equals(other.MappingDisallowed) && RespectPriority.Equals(other.RespectPriority) && RemoveDuplicates.Equals(other.RemoveDuplicates) && HasMultipleValues.Equals(other.HasMultipleValues) && IsReadOnly.Equals(other.IsReadOnly) && RefinerConfiguration.Equals(other.RefinerConfiguration) && string.Equals(UpdateGroup, other.UpdateGroup, StringComparison.CurrentCulture);
		if (@override != null)
		{
			return flag2 & (other.TokenNormalization.Equals(@override.TokenNormalization) && other.EntityExtractorBitMap.Equals(@override.EntityExtractorBitMap));
		}
		return flag2 & (TokenNormalization.Equals(other.TokenNormalization) && EntityExtractorBitMap.Equals(other.EntityExtractorBitMap));
	}

	public bool Equals(ManagedPropertyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		return EqualsWithOverride(other, null);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ManagedPropertyInfo);
	}

	public override int GetHashCode()
	{
		int num = 0;
		num ^= ((Name != null) ? Name.GetHashCode() : 0);
		num ^= Pid.GetHashCode();
		num ^= ManagedType.GetHashCode();
		num ^= EnabledForScoping.GetHashCode();
		num ^= Refinable.GetHashCode();
		num ^= Retrievable.GetHashCode();
		num ^= Sortable.GetHashCode();
		num ^= SafeForAnonymous.GetHashCode();
		num ^= ExpandSegments.GetHashCode();
		num ^= LanguageNeutralWordBreaker.GetHashCode();
		num ^= SortableType.GetHashCode();
		num ^= TokenNormalization.GetHashCode();
		num ^= CompleteMatching.GetHashCode();
		num ^= DeleteDisallowed.GetHashCode();
		num ^= ((Description != null) ? Description.GetHashCode() : 0);
		num ^= Queryable.GetHashCode();
		num ^= Searchable.GetHashCode();
		num ^= MappingDisallowed.GetHashCode();
		num ^= RespectPriority.GetHashCode();
		num ^= RemoveDuplicates.GetHashCode();
		num ^= HasMultipleValues.GetHashCode();
		num ^= RefinerConfiguration.GetHashCode();
		num ^= ((UpdateGroup != null) ? UpdateGroup.GetHashCode() : 0);
		num ^= EntityExtractorBitMap.GetHashCode();
		return num ^ IsReadOnly.GetHashCode();
	}
}
