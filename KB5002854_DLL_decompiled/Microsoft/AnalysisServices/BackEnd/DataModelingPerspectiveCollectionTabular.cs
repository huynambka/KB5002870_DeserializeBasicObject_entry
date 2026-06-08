using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingPerspectiveCollectionTabular : DataModelingPerspectiveCollection
{
	public DataModelingPerspectiveCollectionTabular(DataModelingSandbox sandbox)
		: base(sandbox)
	{
	}

	internal override DataModelingPerspective CreatePerspective()
	{
		return new DataModelingPerspectiveTabular(base.Sandbox, this);
	}

	protected override void OnItemRemoved(DataModelingPerspective item)
	{
		Model model = ((DataModelingSandboxTabular)base.Sandbox.Impl).Model;
		if (((NamedMetadataObjectCollection<Perspective, Model>)(object)model.Perspectives).ContainsName(item.Name))
		{
			((NamedMetadataObjectCollection<Perspective, Model>)(object)model.Perspectives).Remove(item.Name);
		}
		base.OnItemRemoved(item);
	}

	protected override IEnumerable<DataModelingPerspective> ReadFromServer()
	{
		IDataModelingPerspectiveReader dataModelingPerspectiveReader = new DataModelingPerspectiveReaderTabular();
		return dataModelingPerspectiveReader.Read(base.Sandbox);
	}

	protected override void WriteToServer(bool updateAmo)
	{
		IDataModelingPerspectiveWriter dataModelingPerspectiveWriter = new DataModelingPerspectiveWriterTabular();
		dataModelingPerspectiveWriter.Write(base.Sandbox);
	}

	internal override bool CheckForDeletedReferences()
	{
		if (this.Any((DataModelingPerspective perspective) => perspective.Any((IDataModelingObjectReference reference) => !reference.IsValid(base.Sandbox))))
		{
			SuspendUpdate();
			using (IEnumerator<DataModelingPerspective> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DataModelingPerspective current = enumerator.Current;
					HashSet<string> hashSet = new HashSet<string>();
					IDataModelingObjectReference[] array = current.Where((IDataModelingObjectReference reference) => !reference.IsValid(base.Sandbox)).ToArray();
					foreach (IDataModelingObjectReference dataModelingObjectReference in array)
					{
						hashSet.Add(DataModelingPerspective.GetParentTableName(dataModelingObjectReference));
						try
						{
							base.Sandbox.SuspendImpact();
							current.Remove(dataModelingObjectReference);
						}
						finally
						{
							base.Sandbox.ResumeImpact();
						}
					}
				}
			}
			ResumeUpdate();
			return true;
		}
		return false;
	}
}
