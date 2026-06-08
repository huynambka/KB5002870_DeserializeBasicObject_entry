using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Linq;

internal class DataServiceEntity : ITrackEntityState, ITrackOriginalValues, INotifyPropertyChanging, INotifyPropertyChanged
{
	public string Token { get; set; }

	public EntityState EntityState { get; set; }

	public IDictionary<string, object> OriginalValues { get; private set; }

	public IDictionary<string, object> Properties { get; private set; }

	public event PropertyChangingEventHandler PropertyChanging;

	public event PropertyChangedEventHandler PropertyChanged;

	public DataServiceEntity()
	{
		Properties = new Dictionary<string, object>();
	}

	public void OnPropertyChanged(string propertyName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void OnPropertyChanging(string propertyName, object value)
	{
		if (OriginalValues == null)
		{
			OriginalValues = new Dictionary<string, object>();
		}
		if (!OriginalValues.ContainsKey(propertyName))
		{
			OriginalValues.Add(propertyName, value);
		}
		if (this.PropertyChanging != null)
		{
			this.PropertyChanging(this, new PropertyChangingEventArgs(propertyName));
		}
	}
}
