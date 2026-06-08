using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EditingContext
{
	private ComponentType _componentType;

	private InsertAction _insertAction;

	private XmlToEdit _xmlToEdit;

	private XPathNavigator _contextNode;

	private XPathNavigator _containerNode;

	private XPathNavigator _selectionContextNode;

	private BindingServices _bindingServices;

	private XmlNotificationManager _xmlEventNotifier;

	private Document _document;

	internal ComponentType ComponentType => _componentType;

	internal InsertAction InsertAction => _insertAction;

	internal XmlToEdit XmlToEdit => _xmlToEdit;

	internal XPathNavigator ContextNode => _contextNode;

	internal XPathNavigator ContainerNode => _containerNode;

	internal XPathNavigator SelectionContextNode => _selectionContextNode;

	internal BindingServices BindingServices => _bindingServices;

	internal XmlNotificationManager XmlNotificationManager => _xmlEventNotifier;

	internal Document Document => _document;

	internal EditingContext(ComponentType componentTypeIn, InsertAction insertActionIn, XmlToEdit xmlToEditIn, XPathNavigator containerNodeIn, XPathNavigator contextNodeIn, BindingServices bindingServicesIn, XmlNotificationManager xmlEventNotifier, Document document)
	{
		_componentType = componentTypeIn;
		_insertAction = insertActionIn;
		_xmlToEdit = xmlToEditIn;
		_xmlEventNotifier = xmlEventNotifier;
		_containerNode = containerNodeIn.CreateNavigator();
		_document = document;
		if (contextNodeIn != null)
		{
			_contextNode = contextNodeIn.CreateNavigator();
			_selectionContextNode = contextNodeIn.CreateNavigator();
		}
		else
		{
			_selectionContextNode = containerNodeIn.CreateNavigator();
		}
		_bindingServices = bindingServicesIn;
	}
}
