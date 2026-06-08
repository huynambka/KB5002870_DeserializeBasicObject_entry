using System;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementManifest;

namespace Cobalt.FragmentStorage;

public class ObjectGroupManifest : DataElementManifest
{
	private readonly ObjectPartitionIdDictionary<FragmentObjectManifest> _objectManifests = new ObjectPartitionIdDictionary<FragmentObjectManifest>();

	public override bool IsComplete => _objectManifests.Values.All((FragmentObjectManifest x) => x.IsComplete);

	public override bool IsEmpty => false;

	public ObjectGroupManifest()
	{
	}

	public override void AddFragment(DataElementFragmentBase fragment)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!(fragment is ObjectGroupFragment objectGroupFragment))
		{
			throw new ErrorExceptionTag(23660313u, ErrorValue.FragmentSizeMismatch);
		}
		Enumerator<ObjectStateInObjectGroup> enumerator = objectGroupFragment.ObjectStates.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ObjectStateInObjectGroup current = enumerator.Current;
				if (!(current is ObjectStateOdbData))
				{
					ObjectStateInlinedData objectStateInlinedData = current as ObjectStateInlinedData;
					ObjectStatePartialData objectStatePartialData = current as ObjectStatePartialData;
					if (!(current is ObjectStateNoData) && objectStateInlinedData == null && objectStatePartialData == null)
					{
						throw new ArgumentException("ObjectGroupFragment contains invalid object states");
					}
					if (!_objectManifests.TryGetValue(current.ObjectPartitionId, out var value))
					{
						value = new FragmentObjectManifest(current.ObjectPartitionId, current.StateSize);
						_objectManifests.Add(current.ObjectPartitionId, value);
					}
					if (objectStateInlinedData != null)
					{
						value.DataRange = RangeSet.Union(value.DataRange, Range.CreateFromFirstAndSize(0, checked((ulong)objectStateInlinedData.Data.Length)));
					}
					if (objectStatePartialData != null)
					{
						value.DataRange = RangeSet.Union(value.DataRange, objectStatePartialData.Data.FragmentRange);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	public ObjectGroupManifest(BaseElement element)
		: base(element)
	{
		ObjectGroupManifestElement objectGroupManifestElement = element.FindChild<ObjectGroupManifestElement>();
		foreach (FragmentObjectManifest objectManifest in objectGroupManifestElement.ObjectManifests)
		{
			_objectManifests.Add(objectManifest.ObjectPartitionId, objectManifest);
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new ObjectGroupManifestElement
		{
			ObjectManifests = _objectManifests.Values.ToList()
		});
	}

	public override object ToDiagnosticDump()
	{
		return _objectManifests;
	}
}
