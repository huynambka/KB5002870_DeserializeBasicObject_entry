using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class ResolverPickerBDCAccessor
{
	private const short BUILTIN_COLUMN_COUNT = 3;

	private const string showInPickerProperty = "ShowInPicker";

	private const string usedForDisambiguationPropertyName = "UsedForDisambiguation";

	private const int maxEntityInstances = 10000;

	private ResolverPickerBDCAccessor()
	{
	}

	private static OperationMode GetOperationMode(PickerTargetMode nPickerTargetMode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		CacheUsage val = (CacheUsage)0;
		switch ((int)nPickerTargetMode)
		{
		case 1:
			val = (CacheUsage)3;
			break;
		case 2:
			val = (CacheUsage)1;
			break;
		case 3:
			val = (CacheUsage)1;
			break;
		case 0:
			val = (CacheUsage)2;
			break;
		}
		return new OperationMode(val);
	}

	private static IEntityInstanceEnumerator CacheIfNecessaryThenExecuteFinder(IEntity entity, IFilterCollection filters, IMethodInstance finderMethodInstance, ILobSystemInstance lobSystemInstance, OperationMode operationMode, uint refreshInterval)
	{
		IEntityInstanceEnumerator val = null;
		return entity.FindFiltered(filters, ((IMetadataStruct)finderMethodInstance).Name, lobSystemInstance, operationMode);
	}

	public static uint GetEntityInstances(PickerTargetMode nPickerTargetMode, IMetadataCatalog catalog, string siteId, string systemInstanceName, string entityNamespace, string entityName, string finderName, string displayFieldName, string searchToken, bool usedForPicking, uint maxResults, uint refreshInterval, out string[] columnNames, out string[] localizedColumnNames, out bool[] showInPicker, out string[] values, out bool hasEntityMetadata, out string message, out bool success)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		OperationMode operationMode = GetOperationMode(nPickerTargetMode);
		uint entityInstanceCount = 0u;
		bool hasMaxResultsExceeded = false;
		Collection<IEntityInstance> collection = new Collection<IEntityInstance>();
		IFieldCollection val = null;
		IEntity entity = null;
		columnNames = new string[0];
		localizedColumnNames = new string[0];
		showInPicker = new bool[0];
		values = new string[0];
		hasEntityMetadata = false;
		message = null;
		success = false;
		IView entityView = GetEntityView(catalog, entityNamespace, entityName, finderName, out entity);
		if (entity == null)
		{
			ULS.SendTraceTag(1681157490u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Could not identify the External Content Type with name: {0}, namespace:{1}, finder name: {2}", new object[3] { entity, entityName, finderName });
			message = GetResource("BusinessDataItemPicker_ObjectNotFound");
			return 0u;
		}
		hasEntityMetadata = true;
		ILobSystemInstance val2 = default(ILobSystemInstance);
		if (!((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances()).TryGetValue(systemInstanceName, ref val2))
		{
			ULS.SendTraceTag(1681157491u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Could not identify the System Instance: {0}", new object[1] { systemInstanceName });
			message = GetResource("BusinessDataItemPicker_ObjectNotFound");
			return 0u;
		}
		if (usedForPicking)
		{
			val = entityView.Fields;
			IMethodInstance methodInstance = ((IDataClass)entity).GetMethodInstance(entityView.Name, (MethodInstanceType)1);
			if (methodInstance == null)
			{
				ULS.SendTraceTag(1681157492u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Could not identify the Finder MethodInstance: {0}", new object[1] { entityView.Name });
				message = GetResource("BusinessDataItemPicker_ObjectNotFound");
				return 0u;
			}
			IFilterCollection filters = methodInstance.GetFilters();
			int count = ((IReadOnlyCollection<IFilter>)(object)filters).Count;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				IFilter filter = ((IReadOnlyCollection<IFilter>)(object)filters)[i];
				if (ReplaceFilterValue(filter, searchToken))
				{
					num++;
				}
			}
			if (num == 0)
			{
				ULS.SendTraceTag(1681157493u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "No Filters are defined for the Finder MethodInstance: {0}", new object[1] { ((IMetadataStruct)methodInstance).Name });
				if (entity.EstimatedInstanceCount > 10000)
				{
					message = GetResource("BusinessDataItemPicker_NoFilters_Error");
					return 0u;
				}
				IEntityInstanceEnumerator val3 = null;
				try
				{
					val3 = CacheIfNecessaryThenExecuteFinder(entity, filters, methodInstance, val2, operationMode, refreshInterval);
					MergeEntityInstances(collection, val3, maxResults, out hasMaxResultsExceeded);
					if (!string.IsNullOrEmpty(searchToken))
					{
						message = GetResource("BusinessDataItemPicker_NoFilters_Warning");
					}
				}
				finally
				{
					if (val3 != null)
					{
						((ICloseable)val3).Close();
					}
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					filters = methodInstance.GetFilters();
					SetLimitFilterValue(filters, maxResults);
					IFilter filter2 = ((IReadOnlyCollection<IFilter>)(object)filters)[j];
					if (!ReplaceFilterValue(filter2, searchToken))
					{
						continue;
					}
					IEntityInstanceEnumerator val4 = null;
					try
					{
						val4 = CacheIfNecessaryThenExecuteFinder(entity, filters, methodInstance, val2, operationMode, refreshInterval);
						MergeEntityInstances(collection, val4, maxResults, out hasMaxResultsExceeded);
					}
					finally
					{
						if (val4 != null)
						{
							((ICloseable)val4).Close();
						}
					}
				}
			}
		}
		else
		{
			IView defaultSpecificFinderView = entity.GetDefaultSpecificFinderView();
			string name = defaultSpecificFinderView.Name;
			IEntityInstance val5 = null;
			val = defaultSpecificFinderView.Fields;
			IIdentifierCollection identifiers = entity.GetIdentifiers();
			if (((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count == 1)
			{
				try
				{
					val5 = BdcClientUtil.FindEntity(entity, name, (object[])new string[1] { searchToken }, val2, operationMode);
				}
				catch (ObjectNotFoundException)
				{
					val5 = null;
				}
			}
			else
			{
				ULS.SendTraceTag(1681157494u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "The External Content Type {0} has multiple Identifier fields, hence skipping the Specific Finder.", new object[1] { ((IMetadataStruct)entity).Name });
			}
			if (val5 != null)
			{
				collection.Add(val5);
			}
			if (collection.Count == 0)
			{
				IMethodInstance methodInstance2 = ((IDataClass)entity).GetMethodInstance(entityView.Name, (MethodInstanceType)1);
				if (methodInstance2 == null)
				{
					ULS.SendTraceTag(1681157495u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Could not identify the Finder MethodInstance: {0}", new object[1] { entityView.Name });
					message = GetResource("BusinessDataItemPicker_ObjectNotFound");
					return 0u;
				}
				IFilterCollection filters2 = methodInstance2.GetFilters();
				int count2 = ((IReadOnlyCollection<IFilter>)(object)filters2).Count;
				for (int k = 0; k < count2; k++)
				{
					if (hasMaxResultsExceeded)
					{
						break;
					}
					filters2 = methodInstance2.GetFilters();
					SetLimitFilterValue(filters2, maxResults);
					IFilter val6 = ((IReadOnlyCollection<IFilter>)(object)filters2)[k];
					ComparisonFilter val7 = (ComparisonFilter)(object)((val6 is ComparisonFilter) ? val6 : null);
					if (!IsComparisonFilter(val6) || (int)val7.Operator != 0 || !((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)val6.FilterDescriptor).GetProperties()).ContainsKey("UsedForDisambiguation") || !ReplaceFilterValue(val6, searchToken))
					{
						continue;
					}
					IEntityInstanceEnumerator val8 = null;
					try
					{
						val8 = CacheIfNecessaryThenExecuteFinder(entity, filters2, methodInstance2, val2, operationMode, refreshInterval);
						MergeEntityInstances(collection, val8, maxResults, out hasMaxResultsExceeded);
					}
					finally
					{
						if (val8 != null)
						{
							((ICloseable)val8).Close();
						}
					}
				}
				if (collection.Count == 0)
				{
					for (int l = 0; l < count2; l++)
					{
						if (hasMaxResultsExceeded)
						{
							break;
						}
						filters2 = methodInstance2.GetFilters();
						SetLimitFilterValue(filters2, maxResults);
						IFilter val9 = ((IReadOnlyCollection<IFilter>)(object)filters2)[l];
						if (!IsWildcardFilter(val9) || !((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)val9.FilterDescriptor).GetProperties()).ContainsKey("UsedForDisambiguation") || !ReplaceFilterValue(val9, searchToken))
						{
							continue;
						}
						IEntityInstanceEnumerator val10 = null;
						try
						{
							val10 = CacheIfNecessaryThenExecuteFinder(entity, filters2, methodInstance2, val2, operationMode, refreshInterval);
							MergeEntityInstances(collection, val10, maxResults, out hasMaxResultsExceeded);
						}
						finally
						{
							if (val10 != null)
							{
								((ICloseable)val10).Close();
							}
						}
					}
				}
				if (collection.Count > 0)
				{
					val = entityView.Fields;
				}
			}
		}
		if (hasMaxResultsExceeded)
		{
			if (!string.IsNullOrEmpty(message))
			{
				message += Environment.NewLine;
			}
			message += GetResource("BusinessDataItemPicker_TooManyResults_Error");
		}
		PackageResults(entity, collection, val, displayFieldName, out columnNames, out localizedColumnNames, out showInPicker, out values, out entityInstanceCount);
		success = true;
		return entityInstanceCount;
	}

	public static string[] DecodeEntityInstanceId(PickerTargetMode pickerTargetMode, IMetadataCatalog catalog, string bstrSiteId, string bstrEntityInstanceId, bool fFormatAsXml, out string message, out bool success)
	{
		string[] array = null;
		object[] array2 = null;
		message = null;
		success = false;
		if (bstrEntityInstanceId != null)
		{
			EntityInstanceReference val = EntityInstanceReference.Deserialize(bstrEntityInstanceId, catalog);
			if (val != null)
			{
				array2 = val.Identity.GetIdentifierValues();
				array = ((val.Identity.IdentifierCount == 0) ? null : new string[val.Identity.IdentifierCount]);
			}
			if (array != null && array2 != null)
			{
				int num = 0;
				object[] array3 = array2;
				foreach (object id in array3)
				{
					array[num] = ConvertToString(id, fFormatAsXml);
					num++;
				}
			}
		}
		return array;
	}

	private static string ConvertToString(object id, bool fFormatAsXml)
	{
		string result = null;
		if (fFormatAsXml)
		{
			Type type = id?.GetType();
			if (null != type)
			{
				result = ((typeof(DateTime) == type) ? XmlConvert.ToString((DateTime)id, "yyyy-MM-ddTHH:mm:sszzzzzz") : ((!(typeof(TimeSpan) == type)) ? id.ToString() : XmlConvert.ToString((TimeSpan)id)));
			}
		}
		else if (id != null)
		{
			result = id.ToString();
		}
		return result;
	}

	private static string GetFieldStringValue(IEntityInstance iei, string fieldName)
	{
		string result = null;
		if (!string.IsNullOrEmpty(fieldName))
		{
			result = BdcClientUtil.IfDateTimeConvertToString(iei.GetFormatted(fieldName))?.ToString();
		}
		return result;
	}

	public static string GetDisplayName(IEntityInstance iei, string displayFieldName, string defaultDisplayName)
	{
		string text = null;
		if (!string.IsNullOrEmpty(displayFieldName))
		{
			text = GetFieldStringValue(iei, displayFieldName);
		}
		if (text == null)
		{
			INamedPropertyDictionary properties = ((IMetadataObject)iei.Entity).GetProperties();
			object obj = null;
			if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("Title", ref obj) && obj != null && typeof(string) == obj.GetType())
			{
				string fieldName = (string)obj;
				text = GetFieldStringValue(iei, fieldName);
			}
		}
		if (text == null)
		{
			text = defaultDisplayName;
		}
		return text;
	}

	public static bool ReadEntityInstance(PickerTargetMode pickerTargetMode, IMetadataCatalog catalog, string siteId, string entityInstanceReference, string displayFieldName, bool fFormatAsXml, out string[] ids, out string displayName, out string message, out bool success)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		object[] array = null;
		ids = new string[0];
		displayName = null;
		message = null;
		success = false;
		if (!string.IsNullOrEmpty(entityInstanceReference) && catalog != null)
		{
			EntityInstanceReference val = EntityInstanceReference.Deserialize(entityInstanceReference, catalog);
			if (val != null)
			{
				IEntityInstance val2 = val.Materialize(GetOperationMode(pickerTargetMode));
				array = val2.GetIdentity().GetIdentifierValues();
				ids = ((val.Identity.IdentifierCount == 0) ? new string[0] : new string[val.Identity.IdentifierCount]);
				result = true;
				if (ids != null && array != null)
				{
					int num = 0;
					object[] array2 = array;
					foreach (object id in array2)
					{
						ids[num] = ConvertToString(id, fFormatAsXml);
						num++;
					}
				}
				displayName = GetDisplayName(val2, displayFieldName, (ids != null && ids.Length > 0) ? ids[0] : null);
			}
		}
		return result;
	}

	private static IView GetEntityView(IMetadataCatalog catalog, string entityNamespace, string entityName, string finderName, out IEntity entity)
	{
		IView val = null;
		entity = null;
		INamespacedEntityDictionaryDictionary entities = catalog.GetEntities(entityName);
		if (entities != null && ((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)entities).ContainsKey(entityNamespace))
		{
			entity = ((IReadOnlyDictionary<string, IEntity>)(object)((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)entities)[entityNamespace])[entityName];
			if (entity != null)
			{
				val = ((!string.IsNullOrEmpty(finderName)) ? entity.GetFinderView(finderName) : BdcClientUtil.GetDefaultView(entity));
				if (val == null)
				{
					entity = null;
					ULS.SendTraceTag(1681157498u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Finder method not found: {0}", new object[1] { finderName });
				}
			}
			else
			{
				ULS.SendTraceTag(1681157680u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Entity not found with name: {0}, namespace: {1}", new object[2] { entityName, entityNamespace });
			}
		}
		return val;
	}

	private static string GetLocalizedColumnName(IField field)
	{
		ITypeDescriptor typeDescriptor = field.TypeDescriptor;
		if (((IMetadataObject)typeDescriptor).ContainsLocalizedDisplayName())
		{
			return ((IMetadataObject)typeDescriptor).GetLocalizedDisplayName();
		}
		return ((IMetadataObject)typeDescriptor).GetDefaultDisplayName();
	}

	private static bool IsArrayField(IField field)
	{
		bool result = false;
		ITypeDescriptor typeDescriptor = field.TypeDescriptor;
		Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
		if (dotNetType.IsArray)
		{
			result = true;
		}
		return result;
	}

	private static void PackageResults(IEntity entity, Collection<IEntityInstance> entityInstances, IFieldCollection columns, string displayFieldName, out string[] columnNames, out string[] localizedColumnNames, out bool[] showInPicker, out string[] values, out uint entityInstanceCount)
	{
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		List<IEntityInstance> list = new List<IEntityInstance>(entityInstances);
		string text = null;
		columnNames = new string[0];
		localizedColumnNames = new string[0];
		showInPicker = new bool[0];
		values = new string[0];
		entityInstanceCount = 0u;
		INamedPropertyDictionary properties = ((IMetadataObject)entity).GetProperties();
		object obj = null;
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("Title", ref obj))
		{
			text = obj as string;
			EntityInstanceComparer comparer = new EntityInstanceComparer(text);
			list.Sort(comparer);
		}
		if (list != null && columns != null && ((IReadOnlyCollection<IField>)(object)columns).Count > 0)
		{
			entityInstanceCount = (uint)list.Count;
			int num = 0;
			int num2 = 3 + ((IReadOnlyCollection<IField>)(object)columns).Count;
			for (int i = 0; i < ((IReadOnlyCollection<IField>)(object)columns).Count; i++)
			{
				if (!IsArrayField(((IReadOnlyCollection<IField>)(object)columns)[i]))
				{
					num++;
				}
			}
			num += 3;
			columnNames = new string[num];
			localizedColumnNames = new string[num];
			showInPicker = new bool[num];
			columnNames[0] = "___identities";
			localizedColumnNames[0] = "IF YOU SEE THIS, ENTER A BUG";
			showInPicker[0] = false;
			columnNames[1] = "___entityInstanceReference";
			localizedColumnNames[1] = "IF YOU SEE THIS, ENTER A BUG";
			showInPicker[1] = false;
			columnNames[2] = "___displayName";
			localizedColumnNames[2] = "IF YOU SEE THIS, ENTER A BUG";
			showInPicker[2] = false;
			bool flag = false;
			int j = 3;
			int num3 = 3;
			for (; j < num2; j++)
			{
				IField val = ((IReadOnlyCollection<IField>)(object)columns)[j - 3];
				if (!IsArrayField(val))
				{
					string name = val.Name;
					columnNames[num3] = name;
					localizedColumnNames[num3] = GetLocalizedColumnName(val);
					showInPicker[num3] = (name != null && name == text) || BdcClientUtil.CheckPropertyValue((IMetadataObject)(object)val.TypeDescriptor, "ShowInPicker", typeof(bool), (object)true);
					flag = flag || showInPicker[num3];
					num3++;
				}
			}
			if (!flag)
			{
				int k = 3;
				int num4 = 3;
				for (; k < num2; k++)
				{
					IField field = ((IReadOnlyCollection<IField>)(object)columns)[k - 3];
					if (!IsArrayField(field))
					{
						showInPicker[num4] = true;
						num4++;
					}
				}
			}
			values = new string[num * entityInstanceCount];
			int num5 = 0;
			{
				foreach (IEntityInstance item in list)
				{
					int num6 = num5 * num;
					object[] identifierValues = item.GetIdentity().GetIdentifierValues();
					values[num6] = EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
					EntityInstanceReference val2 = new EntityInstanceReference(item);
					values[num6 + 1] = val2.Serialize();
					values[num6 + 2] = GetDisplayName(item, displayFieldName, (identifierValues != null && identifierValues.Length > 0 && identifierValues[0] != null) ? identifierValues[0].ToString() : null);
					int l = 3;
					int num7 = 3;
					for (; l < num2; l++)
					{
						if (!IsArrayField(((IReadOnlyCollection<IField>)(object)columns)[l - 3]))
						{
							object obj2 = BdcClientUtil.IfDateTimeConvertToString(item.GetFormatted(((IReadOnlyCollection<IField>)(object)columns)[l - 3]));
							values[num6 + num7] = obj2?.ToString();
							num7++;
						}
					}
					num5++;
				}
				return;
			}
		}
		ULS.SendTraceTag(1681157681u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Error occured while packaging the results");
	}

	private static void SetLimitFilterValue(IFilterCollection filters, uint maxResults)
	{
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			LimitFilter val = (LimitFilter)(object)((item is LimitFilter) ? item : null);
			if (val != null)
			{
				val.Value = Math.Min(maxResults + 1, val.Value);
			}
		}
	}

	private static bool IsComparisonFilter(IFilter filter)
	{
		if (filter != null)
		{
			return filter.FilterDescriptor.FilterType == typeof(ComparisonFilter);
		}
		return false;
	}

	private static bool IsWildcardFilter(IFilter filter)
	{
		if (filter != null)
		{
			return filter.FilterDescriptor.FilterType == typeof(WildcardFilter);
		}
		return false;
	}

	private static bool ReplaceFilterValue(IFilter filter, string filterValue)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		try
		{
			WildcardFilter val = (WildcardFilter)(object)((filter is WildcardFilter) ? filter : null);
			ComparisonFilter val2 = (ComparisonFilter)(object)((filter is ComparisonFilter) ? filter : null);
			if (IsWildcardFilter((IFilter)(object)val))
			{
				string text = "*";
				val.SystemIndependentValue = text + filterValue + text;
				result = true;
			}
			else if (IsComparisonFilter((IFilter)(object)val2) && (int)val2.Operator == 0)
			{
				val2.Value = BdcClientUtil.ChangeValueType(filterValue, ((UserInputFilter)val2).GetValueType(), (IFormatProvider)CultureInfo.CurrentCulture);
				result = true;
			}
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(1681157682u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, ex.ToString());
		}
		catch (FormatException ex2)
		{
			if (!string.IsNullOrEmpty(filterValue))
			{
				ULS.SendTraceTag(1681157683u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, ex2.ToString());
			}
		}
		catch (OverflowException ex3)
		{
			ULS.SendTraceTag(1681157684u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, ex3.ToString());
		}
		return result;
	}

	private static void MergeEntityInstances(Collection<IEntityInstance> entityInstances, IEntityInstanceEnumerator entityInstanceEnumerator, uint maxResults, out bool hasMaxResultsExceeded)
	{
		hasMaxResultsExceeded = false;
		try
		{
			while (((IEnumerator)entityInstanceEnumerator).MoveNext())
			{
				IEntityInstance current = ((IEnumerator<IEntityInstance>)entityInstanceEnumerator).Current;
				bool flag = false;
				foreach (IEntityInstance entityInstance in entityInstances)
				{
					if (((object)entityInstance.GetIdentity()).Equals((object)current.GetIdentity()))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					if (entityInstances.Count >= maxResults)
					{
						hasMaxResultsExceeded = true;
						break;
					}
					entityInstances.Add(current);
				}
			}
		}
		finally
		{
			if (entityInstanceEnumerator != null)
			{
				((ICloseable)entityInstanceEnumerator).Close();
			}
		}
	}

	private static string GetResource(string resourceName)
	{
		string empty = string.Empty;
		return SPResource.GetString(resourceName, new object[0]);
	}
}
