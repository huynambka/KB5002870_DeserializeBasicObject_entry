using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingPerspectiveCollectionAmo : DataModelingPerspectiveCollection
{
	public DataModelingPerspectiveCollectionAmo(DataModelingSandbox sandbox)
		: base(sandbox)
	{
	}

	internal override DataModelingPerspective CreatePerspective()
	{
		return new DataModelingPerspective(base.Sandbox, this);
	}

	protected override IEnumerable<DataModelingPerspective> ReadFromServer()
	{
		IDataModelingPerspectiveReader dataModelingPerspectiveReader = new DataModelingPerspectiveReaderAmo();
		return dataModelingPerspectiveReader.Read(base.Sandbox);
	}

	protected override void WriteToServer(bool updateAmo)
	{
		IDataModelingPerspectiveWriter dataModelingPerspectiveWriter = new DataModelingPerspectiveWriterAmo();
		dataModelingPerspectiveWriter.Write(base.Sandbox);
	}

	internal override bool CheckForDeletedReferences()
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		if (((DataModelingSandboxAmo)base.Sandbox.Impl).Cube == null)
		{
			if (base.Count != 0)
			{
				SuspendUpdate();
				Clear();
				ResumeUpdate();
			}
			return true;
		}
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
					HashSet<string> second = new HashSet<string>(current.Select((IDataModelingObjectReference remainingRef) => DataModelingPerspective.GetParentTableName(remainingRef)));
					foreach (string item in hashSet.Except(second))
					{
						RegisterImpactObjectChangedInPerspective(current, new ObjectPath(new string[2] { "Tables", item }), NotifyCollectionChangedAction.Remove);
					}
				}
			}
			ResumeUpdate();
			return true;
		}
		return false;
	}
}
