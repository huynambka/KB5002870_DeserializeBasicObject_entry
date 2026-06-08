using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class LoadingEventArgsHost : LoadingEventArgs
{
	private XmlFormCancelEventArgsHost _cancelableArgs;

	private IDictionary<string, string> _inputParameters;

	private ViewInfoCollectionHost _views;

	public override XmlFormCancelEventArgs CancelableArgs => (XmlFormCancelEventArgs)(object)_cancelableArgs;

	public override IDictionary<string, string> InputParameters => _inputParameters;

	public LoadingEventArgsHost(IDictionary<string, string> inputParameters, ViewInfoCollectionHost views)
	{
		_cancelableArgs = new XmlFormCancelEventArgsHost();
		_inputParameters = inputParameters;
		_views = views;
	}

	public override void SetDefaultView(ViewInfo view)
	{
		((ViewInfoHost)(object)view).Default = true;
	}

	public override void SetDefaultView(string view)
	{
		((ViewInfoHost)(object)((ViewInfoCollection)_views)[view]).Default = true;
	}
}
