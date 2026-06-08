using System.ComponentModel;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SubmitEventArgsHost : SubmitEventArgs
{
	private XmlFormCancelEventArgs _cancel;

	public override XmlFormCancelEventArgs CancelableArgs
	{
		get
		{
			if (_cancel == null)
			{
				_cancel = (XmlFormCancelEventArgs)(object)new XmlFormCancelEventArgsHost();
			}
			return _cancel;
		}
	}

	internal SubmitEventArgsHost()
	{
		((CancelEventArgs)(object)((SubmitEventArgs)this).CancelableArgs).Cancel = true;
	}
}
