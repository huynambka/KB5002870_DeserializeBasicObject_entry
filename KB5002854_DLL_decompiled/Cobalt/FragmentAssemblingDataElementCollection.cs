using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt;

public class FragmentAssemblingDataElementCollection : DataElementCollection
{
	private Dictionary<DataElementId, ObjectGroup.BuilderFromFragments> _objectGroupFragments;

	private Dictionary<DataElementId, ObjectDataBlob.BuilderFromFragments> _objectDataBlobFragments;

	private bool _assembledFragments;

	public void AssembleFragments(bool removeFragments = false, Action<DataElementFragment> onRemoveFragment = null, Func<DataElementFragment, bool> funcIsOkayToUseExcludedStateInThisFragment = null)
	{
		if (_assembledFragments)
		{
			throw new InvalidOperationException("AssembleFragments can only be called once");
		}
		try
		{
			if (_objectGroupFragments != null)
			{
				foreach (KeyValuePair<DataElementId, ObjectGroup.BuilderFromFragments> objectGroupFragment in _objectGroupFragments)
				{
					IList<ObjectGroupFragment> fragments = objectGroupFragment.Value.Fragments;
					ObjectGroup objectGroup = objectGroupFragment.Value.FinishBuild(nullIfIncomplete: true, funcIsOkayToUseExcludedStateInThisFragment);
					if (objectGroup != null)
					{
						AddAssembledFragment(objectGroup);
						foreach (ObjectGroupFragment item in fragments)
						{
							RemoveFragment(item.Id);
						}
					}
					else
					{
						if (!removeFragments)
						{
							continue;
						}
						foreach (ObjectGroupFragment item2 in fragments)
						{
							RemoveFragment(item2.Id);
							onRemoveFragment?.Invoke(item2);
						}
					}
				}
				_objectGroupFragments = null;
			}
			if (_objectDataBlobFragments != null)
			{
				foreach (KeyValuePair<DataElementId, ObjectDataBlob.BuilderFromFragments> objectDataBlobFragment in _objectDataBlobFragments)
				{
					IList<ObjectDataBlobFragment> fragments2 = objectDataBlobFragment.Value.Fragments;
					ObjectDataBlob objectDataBlob = objectDataBlobFragment.Value.FinishBuild(nullIfIncomplete: true, funcIsOkayToUseExcludedStateInThisFragment);
					if (objectDataBlob != null)
					{
						AddAssembledFragment(objectDataBlob);
						foreach (ObjectDataBlobFragment item3 in fragments2)
						{
							RemoveFragment(item3.Id);
						}
					}
					else
					{
						if (!removeFragments)
						{
							continue;
						}
						foreach (ObjectDataBlobFragment item4 in fragments2)
						{
							RemoveFragment(item4.Id);
							onRemoveFragment?.Invoke(item4);
						}
					}
				}
				_objectDataBlobFragments = null;
			}
			OnAssembleFragments(removeFragments);
		}
		finally
		{
			_assembledFragments = true;
		}
	}

	protected override void OnAfterAddDataElement(DataElement dataElement)
	{
		if (_assembledFragments)
		{
			return;
		}
		ObjectGroupFragment asObjectGroupFragment = dataElement as ObjectGroupFragment;
		if (asObjectGroupFragment != null)
		{
			if (_objectGroupFragments == null)
			{
				_objectGroupFragments = new Dictionary<DataElementId, ObjectGroup.BuilderFromFragments>();
			}
			ObjectGroup.BuilderFromFragments addIfNot = ((IDictionary<DataElementId, ObjectGroup.BuilderFromFragments>)_objectGroupFragments).GetAddIfNot(asObjectGroupFragment.FragmentOf, (Func<ObjectGroup.BuilderFromFragments>)(() => new ObjectGroup.BuilderFromFragments(asObjectGroupFragment.FragmentOf)));
			addIfNot.AddFragment(asObjectGroupFragment);
			return;
		}
		ObjectDataBlobFragment asObjectDataBlobFragment = dataElement as ObjectDataBlobFragment;
		if (asObjectDataBlobFragment != null)
		{
			if (_objectDataBlobFragments == null)
			{
				_objectDataBlobFragments = new Dictionary<DataElementId, ObjectDataBlob.BuilderFromFragments>();
			}
			ObjectDataBlob.BuilderFromFragments addIfNot2 = ((IDictionary<DataElementId, ObjectDataBlob.BuilderFromFragments>)_objectDataBlobFragments).GetAddIfNot(asObjectDataBlobFragment.FragmentOf, (Func<ObjectDataBlob.BuilderFromFragments>)(() => new ObjectDataBlob.BuilderFromFragments(asObjectDataBlobFragment.FragmentOf)));
			addIfNot2.AddFragment(asObjectDataBlobFragment);
		}
		else
		{
			OnAddFragment(dataElement);
		}
	}

	protected virtual void OnAddFragment(DataElement dataElement)
	{
	}

	protected virtual void OnAssembleFragments(bool removeFragments)
	{
	}
}
