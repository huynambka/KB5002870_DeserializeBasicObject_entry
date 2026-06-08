using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public class OutOfLineBinding
{
	public class Entry
	{
		public MetadataObject Object { get; private set; }

		public string PropertyName { get; private set; }

		public object PropertyValue { get; private set; }

		public Entry(MetadataObject obj, string propertyName, object propertyValue)
		{
			Object = obj;
			PropertyName = propertyName;
			PropertyValue = propertyValue;
		}

		public override string ToString()
		{
			return $"{Object}.{PropertyName}={PropertyValue}";
		}
	}

	private List<Entry> entries;

	public MetadataObject TargetObject { get; private set; }

	public IEnumerable<Entry> Entries => entries;

	public OutOfLineBinding()
		: this(null)
	{
	}

	public OutOfLineBinding(MetadataObject targetObject)
	{
		TargetObject = targetObject;
		entries = new List<Entry>();
	}

	public void Add(MetadataObject obj, string propertyName, object propertyValue)
	{
		entries.Add(new Entry(obj, propertyName, propertyValue));
	}

	public override string ToString()
	{
		return $"Bindings for {TargetObject}";
	}
}
