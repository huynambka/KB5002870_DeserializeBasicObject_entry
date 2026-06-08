using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;

namespace Cobalt;

public class FragmentAssemblingDataElementCollectionWithBinarySupport : FragmentAssemblingDataElementCollection
{
	private Dictionary<DataElementId, List<BinaryDataElementFragment>> _binaryFragments;

	protected override void OnAddFragment(DataElement dataElement)
	{
		if (dataElement is BinaryDataElementFragment binaryDataElementFragment)
		{
			if (_binaryFragments == null)
			{
				_binaryFragments = new Dictionary<DataElementId, List<BinaryDataElementFragment>>();
			}
			_binaryFragments.GetAddIfNot(binaryDataElementFragment.FragmentOfDataElementId).Add(binaryDataElementFragment);
		}
	}

	protected override void OnAssembleFragments(bool removeFragments)
	{
		if (_binaryFragments == null)
		{
			return;
		}
		foreach (KeyValuePair<DataElementId, List<BinaryDataElementFragment>> binaryFragment in _binaryFragments)
		{
			List<BinaryDataElementFragment> value = binaryFragment.Value;
			Atom atom = DataFragment.Combine(new List<DataFragment>(value.Select((BinaryDataElementFragment x) => x.Data)), delegate
			{
				throw new ErrorExceptionTag(23602887u, ErrorValue.FragmentSizeMismatch);
			}, delegate
			{
				throw new ErrorExceptionTag(23602888u, ErrorValue.FragmentInvalid);
			});
			if (atom != null)
			{
				DataElement dataElement = DataElementSerialization.Deserialize(atom, null);
				AddAssembledFragment(dataElement);
				foreach (BinaryDataElementFragment item in value)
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
				foreach (BinaryDataElementFragment item2 in value)
				{
					RemoveFragment(item2.Id);
				}
			}
		}
		_binaryFragments = null;
	}
}
