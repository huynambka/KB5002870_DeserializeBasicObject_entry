using System;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingObject
{
	string Name { get; }

	string Description { get; }

	event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;
}
