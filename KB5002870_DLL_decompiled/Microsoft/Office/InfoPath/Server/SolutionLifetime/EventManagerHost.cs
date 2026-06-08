using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class EventManagerHost : EventManager, ISolutionComponent, IBinarySerializable
{
	private WeakReference _solution;

	private XmlEventsHost _xmlEvents;

	private ControlEvents _controlEvents;

	private FormEventsHost _formEvents;

	private Solution Solution => (Solution)_solution.Target;

	public override XmlEvents XmlEvents => (XmlEvents)(object)_xmlEvents;

	public override ControlEvents ControlEvents => _controlEvents;

	public override FormEvents FormEvents => (FormEvents)(object)_formEvents;

	internal bool AllowEventsHookup => Solution.BusinessLogicLoader.AllowEventsHookup;

	internal EventManagerHost(Solution solution)
	{
		_solution = new WeakReference(solution);
		_xmlEvents = new XmlEventsHost(this, solution);
		_controlEvents = (ControlEvents)(object)new ControlEventsHost(this, solution);
		_formEvents = new FormEventsHost(solution);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_xmlEvents);
		writer.Write(_formEvents);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_xmlEvents.Deserialize(reader);
		_formEvents.Deserialize(reader);
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		((ISolutionComponent)_formEvents).Parse(documentClassNode, solutionNamespaceManager, context);
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool flag = true;
		flag &= ((ISolutionComponent)_formEvents).ViewIsImmutableForFirstRequest();
		foreach (DataObject dataObject in Solution.DataObjects)
		{
			foreach (XmlEventExternal value in dataObject.ExternalOMSubscribers.Values)
			{
				if (value.HasValidatingListeners())
				{
					flag = false;
				}
			}
		}
		return flag;
	}
}
