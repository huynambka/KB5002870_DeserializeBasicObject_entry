namespace Microsoft.Office.Web.Common;

public abstract class APropertySetDiffer
{
	protected readonly IMergeablePropertySet DerivedPropertySet;

	protected readonly IMergeablePropertySet BasePropertySet;

	protected APropertySetDiffer(IMergeablePropertySet derivedPropertySet, IMergeablePropertySet basePropertySet)
	{
		DerivedPropertySet = derivedPropertySet;
		BasePropertySet = basePropertySet;
	}

	public virtual bool ProcessChanges()
	{
		bool result = false;
		uint[] array = BasePropertySet.ListProperties();
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			uint num = array[i];
			if (!BasePropertySet.HasProperty(num))
			{
				Log.TraceTag(18638236u, (LogCategory)807, Log.Level.Warning, "Base property {0} was removed during process changes.", num);
				continue;
			}
			object mergeableProperty = BasePropertySet.GetMergeableProperty(num);
			if (DerivedPropertySet.HasProperty(num))
			{
				object mergeableProperty2 = DerivedPropertySet.GetMergeableProperty(num);
				if (!num.AreValuesEqual(mergeableProperty, mergeableProperty2))
				{
					PropertyChanged(num, mergeableProperty, mergeableProperty2);
					result = true;
				}
			}
			else
			{
				PropertyRemoved(array[i], mergeableProperty);
				result = true;
			}
		}
		uint[] array2 = DerivedPropertySet.ListProperties();
		foreach (uint num2 in array2)
		{
			if (!DerivedPropertySet.HasProperty(num2))
			{
				Log.TraceTag(18638237u, (LogCategory)807, Log.Level.Warning, "Derived property {0} was removed during process changes.", num2);
			}
			else if (!BasePropertySet.HasProperty(num2))
			{
				object mergeableProperty3 = DerivedPropertySet.GetMergeableProperty(num2);
				PropertyAdded(num2, mergeableProperty3);
				result = true;
			}
		}
		return result;
	}

	protected abstract void PropertyAdded(uint addedProperty, object newValue);

	protected abstract void PropertyRemoved(uint removedProperty, object oldValue);

	protected abstract void PropertyChanged(uint changedProperty, object oldValue, object newValue);
}
