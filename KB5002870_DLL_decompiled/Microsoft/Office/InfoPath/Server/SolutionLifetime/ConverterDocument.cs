using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ConverterDocument : IRenderContext
{
	private View _currentView;

	private ErrorBoard _errorBoard;

	private MultipleBindingState _multipleBindingState;

	private Solution _solution;

	private Browser _browser;

	private Signatures _signatures;

	private int _latestStableId;

	public Solution Solution => _solution;

	public List<int> ConditionalFormattings => null;

	public CustomControlsState CustomControls => null;

	public Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapters DataAdapters => null;

	public bool IsPostBack => false;

	public bool CurrentSessionTerminated => false;

	public View CurrentView
	{
		get
		{
			return _currentView;
		}
		set
		{
			_currentView = value;
		}
	}

	public bool RenderReadOnly => false;

	public Browser Browser
	{
		get
		{
			return _browser;
		}
		set
		{
			_browser = value;
		}
	}

	public ErrorBoard ErrorBoard => _errorBoard;

	public MultipleBindingState MultipleBindingState => _multipleBindingState;

	public TemplateType TemplateType => TemplateType.Editing;

	bool IRenderContext.IsAccessibleModeEnabled => false;

	internal ConverterDocument(Solution solution)
	{
		_errorBoard = new ErrorBoard(null);
		_signatures = new Signatures((Document)null);
		_multipleBindingState = new MultipleBindingState();
		_solution = solution;
	}

	public List<Signature> GetSignatures(string dataDefinitionName)
	{
		if (_signatures.SignatureItems.TryGetValue(dataDefinitionName, out var value))
		{
			return value;
		}
		return null;
	}

	int IRenderContext.GetStableId(XPathNavigator navigator)
	{
		int result = 1;
		InfoPathNodeMetadata metadata = ((IInfoPathNodeMetadata)navigator).Metadata;
		if (metadata != null)
		{
			result = metadata.EnsureStableId(this);
		}
		return result;
	}

	public int GetNextStableId()
	{
		return ++_latestStableId;
	}
}
