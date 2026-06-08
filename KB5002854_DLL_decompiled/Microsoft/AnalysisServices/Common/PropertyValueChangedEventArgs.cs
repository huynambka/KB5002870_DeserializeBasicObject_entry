using System.ComponentModel;

namespace Microsoft.AnalysisServices.Common;

public class PropertyValueChangedEventArgs : PropertyChangedEventArgs
{
	private object old;

	public object OldValue => old;

	public PropertyValueChangedEventArgs(string propertyName, object oldValue)
		: base(propertyName)
	{
		old = oldValue;
	}
}
