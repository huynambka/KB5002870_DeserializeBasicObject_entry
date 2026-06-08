using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyWriterDenali : IWriter<ICollection<DataModelingHierarchy>, DataModelingHierarchy>
{
	private DataModelingTableAmo dmTable;

	public DMHierarchyWriterDenali(DataModelingTableAmo table)
	{
		dmTable = table;
	}

	public void WriteToServer(ICollection<DataModelingHierarchy> objectCollection, DataModelingSandbox sandbox)
	{
		DMHierarchyUtils.WriteNonEmptyHierarchies(dmTable, objectCollection);
		WriteEmptyHierarchiesDenali(objectCollection, sandbox);
	}

	public void WriteEmptyHierarchiesDenali(ICollection<DataModelingHierarchy> hierarchies, DataModelingSandbox sandbox)
	{
		((ModelComponent)dmTable.Dimension).Annotations.Remove("EmptyHierarchyNames");
		List<string> list = new List<string>();
		foreach (string emptyHierarchy in DMHierarchyUtils.GetEmptyHierarchies(hierarchies))
		{
			list.Add(emptyHierarchy);
		}
		WriteHierarchyNamesIntoAnnotationForDenali(((ModelComponent)dmTable.Dimension).Annotations, list);
		((DataModelingSandboxAmo)sandbox.Impl).UpdateServerObject((MajorObject)(object)dmTable.Dimension, (UpdateOptions)0);
	}

	private static void WriteHierarchyNamesIntoAnnotationForDenali(AnnotationCollection annotations, IList<string> hierarchyNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string hierarchyName in hierarchyNames)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", hierarchyName, ',');
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			annotations.Add("EmptyHierarchyNames", stringBuilder.ToString());
		}
	}
}
