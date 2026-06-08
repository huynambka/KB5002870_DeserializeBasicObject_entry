using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class ButtonClickedEventArgsHost : ClickedEventArgs
{
	private XPathNavigator _source;

	private string _controlID;

	private WeakReference _solution;

	private Solution Solution => (Solution)_solution.Target;

	public override string ControlId
	{
		get
		{
			if (_controlID == null)
			{
				return string.Empty;
			}
			return _controlID;
		}
	}

	public override XPathNavigator Source => XPathNavigatorHost.Wrap(_source.Clone(), Solution);

	public ButtonClickedEventArgsHost(XPathNavigator source, string controlID, Solution solution)
	{
		_controlID = controlID;
		_source = source.Clone();
		_solution = new WeakReference(solution);
	}
}
