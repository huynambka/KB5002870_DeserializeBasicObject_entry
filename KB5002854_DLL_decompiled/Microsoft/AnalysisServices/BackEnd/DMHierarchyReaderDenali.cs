using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyReaderDenali : IReader<DataModelingHierarchyCollection, DataModelingHierarchy>
{
	public IEnumerable<DataModelingHierarchy> ReadFromServer(DataModelingHierarchyCollection collection, DataModelingSandbox sandbox)
	{
		foreach (DataModelingHierarchy item in DMHierarchyUtils.ReadNonEmptyHierarchies(collection, (DataModelingTableAmo)collection.Table))
		{
			yield return item;
		}
		foreach (DataModelingHierarchy item2 in ReadEmptyHierarchiesDenali(collection, (DataModelingTableAmo)collection.Table))
		{
			yield return item2;
		}
	}

	private static IEnumerable<DataModelingHierarchy> ReadEmptyHierarchiesDenali(DataModelingHierarchyCollection collection, DataModelingTableAmo table)
	{
		IEnumerable<string> emptyHierarchyNames = TryLoadAnnotatedHierarchyNamesForDenali(((ModelComponent)table.Dimension).Annotations);
		foreach (string emptyHierarchyName in emptyHierarchyNames)
		{
			yield return DMHierarchyUtils.LoadEmptyHierarchy(collection, emptyHierarchyName, table);
		}
	}

	private static IEnumerable<string> TryLoadAnnotatedHierarchyNamesForDenali(AnnotationCollection annotations)
	{
		string[] result = new string[0];
		if (annotations == null)
		{
			return result;
		}
		Annotation val = annotations.Find("EmptyHierarchyNames");
		if (val != null)
		{
			result = val.Value.Value.Split(',');
		}
		return result;
	}
}
