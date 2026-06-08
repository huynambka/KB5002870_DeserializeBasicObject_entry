namespace Microsoft.Office.Web.Common;

public class CallbackPropertySetDiffer : APropertySetDiffer
{
	public PropertySetDifferCallback AddedCallback;

	public PropertySetDifferCallback RemovedCallback;

	public PropertySetDifferCallback ChangedCallback;

	public CallbackPropertySetDiffer(IMergeablePropertySet derivedPropertySet, IMergeablePropertySet basePropertySet)
		: base(derivedPropertySet, basePropertySet)
	{
	}

	protected override void PropertyAdded(uint addedProperty, object newValue)
	{
		if (AddedCallback != null)
		{
			AddedCallback(addedProperty, null, newValue);
		}
	}

	protected override void PropertyRemoved(uint removedProperty, object oldValue)
	{
		if (RemovedCallback != null)
		{
			RemovedCallback(removedProperty, oldValue, null);
		}
	}

	protected override void PropertyChanged(uint changedProperty, object oldValue, object newValue)
	{
		if (ChangedCallback != null)
		{
			ChangedCallback(changedProperty, oldValue, newValue);
		}
	}
}
