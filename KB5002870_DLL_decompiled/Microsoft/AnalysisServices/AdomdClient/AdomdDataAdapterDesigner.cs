using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class AdomdDataAdapterDesigner : IDesigner, IDisposable, IDesignerFilter
{
	private IComponent theComponent;

	private static readonly string[] propertiesToHide = new string[5] { "AcceptChangesDuringFill", "AcceptChangesDuringUpdate", "TableMappings", "UpdateBatchSize", "ContinueUpdateOnError" };

	IComponent IDesigner.Component => theComponent;

	DesignerVerbCollection IDesigner.Verbs => null;

	internal AdomdDataAdapterDesigner()
	{
		theComponent = null;
	}

	void IDesigner.DoDefaultAction()
	{
	}

	void IDesigner.Initialize(IComponent component)
	{
		theComponent = component;
	}

	void IDesignerFilter.PostFilterAttributes(IDictionary attributes)
	{
	}

	void IDesignerFilter.PostFilterEvents(IDictionary events)
	{
	}

	void IDesignerFilter.PostFilterProperties(IDictionary properties)
	{
		string[] array = propertiesToHide;
		foreach (string key in array)
		{
			if (properties.Contains(key))
			{
				properties.Remove(key);
			}
		}
	}

	void IDesignerFilter.PreFilterAttributes(IDictionary attributes)
	{
	}

	void IDesignerFilter.PreFilterEvents(IDictionary events)
	{
	}

	void IDesignerFilter.PreFilterProperties(IDictionary properties)
	{
	}

	void IDisposable.Dispose()
	{
		theComponent = null;
	}
}
