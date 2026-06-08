using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class TabularImpactTranslator
{
	private const string PROPERTY_NAME_STATE = "State";

	public static IEnumerable<ObjectPathImpactItem> GetTransactionImpact(ObjectImpact objectImpact)
	{
		List<ObjectPathImpactItem> list = new List<ObjectPathImpactItem>();
		list.AddRange(GetMovedObjectsImpact(objectImpact.PropertyChanges.Where((PropertyChangeEntry e) => e.PropertyName == "Name")));
		list.AddRange(GetDeletedObjectsImpact(objectImpact.RemovedSubtreeRoots));
		list.AddRange(GetCreatedObjectsImpact(objectImpact.AddedSubtreeRoots));
		list.AddRange(GetModifiedObjectsImpact(objectImpact.PropertyChanges));
		return list;
	}

	public static IEnumerable<string> GetProcessedTables(ObjectImpact objectImpact)
	{
		IEnumerable<PropertyChangeEntry> source = from i in objectImpact.PropertyChanges
			where i.PropertyName == "State"
			where 1 == (int)(ObjectState)Enum.Parse(typeof(ObjectState), i.NewValue.ToString(), ignoreCase: true) || 8 == (int)(ObjectState)Enum.Parse(typeof(ObjectState), i.NewValue.ToString(), ignoreCase: true)
			select i;
		return (from p in source
			select new
			{
				P = p,
				T = GetTranslator(p.Object.ObjectType)
			} into pair
			where pair.T != null
			select pair.T.GetProcessedTable(pair.P) into t
			where t != null
			select t).Distinct();
	}

	private static IEnumerable<ObjectPathImpactItem> GetCreatedObjectsImpact(IEnumerable<MetadataObject> addedMetadataObjects)
	{
		return (from p in addedMetadataObjects
			select new
			{
				P = p,
				T = GetTranslator(p.ObjectType)
			} into pair
			where pair.T != null
			select pair.T.GetCreatedObjectImpact(pair.P) into t
			where t != null
			select t).Distinct();
	}

	private static IEnumerable<ObjectPathImpactItem> GetDeletedObjectsImpact(IEnumerable<RemovedSubtreeEntry> removedSubtreeEntries)
	{
		return (from p in removedSubtreeEntries
			select new
			{
				P = p,
				T = GetTranslator(p.RemovedObject.ObjectType)
			} into pair
			where pair.T != null
			select pair.T.GetDeletedObjectImpact(pair.P) into t
			where t != null
			select t).Distinct();
	}

	private static IEnumerable<ObjectPathImpactItem> GetModifiedObjectsImpact(IEnumerable<PropertyChangeEntry> propertyChangeEntries)
	{
		return (from p in propertyChangeEntries
			select new
			{
				P = p,
				T = GetTranslator(p.Object.ObjectType)
			} into pair
			where pair.T != null
			select pair.T.GetModifiedObjectImpact(pair.P) into t
			where t != null
			select t).Distinct();
	}

	private static IEnumerable<ObjectPathImpactItem> GetMovedObjectsImpact(IEnumerable<PropertyChangeEntry> propertyChangeEntries)
	{
		return (from p in propertyChangeEntries
			select new
			{
				P = p,
				T = GetTranslator(p.Object.ObjectType)
			} into pair
			where pair.T != null
			select pair.T.GetMovedObjectImpact(pair.P) into t
			where t != null
			select t).Distinct();
	}

	private static TabularObjectImpactTranslator GetTranslator(ObjectType objectType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return TabularObjectTranslatorFactory.GetTranslator(objectType);
	}
}
