using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ValueChangedEventArgs : EventArgs
{
	private VirtualEntry source;

	private PropertyRefCollection dependents;

	internal VirtualEntry Source => source;

	internal PropertyRefCollection Dependents => dependents;

	internal ValueChangedEventArgs(VirtualEntry source, PropertyRefCollection dependents)
	{
		this.source = source;
		this.dependents = dependents;
	}
}
