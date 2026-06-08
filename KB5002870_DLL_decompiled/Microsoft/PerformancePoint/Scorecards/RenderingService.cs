using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace Microsoft.PerformancePoint.Scorecards;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[WebServiceBinding(Name = "RenderingServiceSoap", Namespace = "http://www.microsoft.com/performancepoint/scorecards")]
public class RenderingService : SoapHttpClientProtocol
{
	private SendOrPostCallback AspNetDeployOperationCompleted;

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if (string.IsNullOrEmpty(value) || !BpmPropertyLinkBase.ValidateHyperlink(value))
			{
				throw new BpmException(Helper.GetString("InvalidServerUri", Helper.GetCurrentUICulture()), ErrorCode.InvalidUrl);
			}
			base.Url = value;
			AuthenticationManager.Instance.AuthenticateWebService(this);
		}
	}

	public event AspNetDeployCompletedEventHandler AspNetDeployCompleted;

	public RenderingService(string url)
	{
		Url = url;
	}

	[SoapDocumentMethod("http://www.microsoft.com/performancepoint/scorecards/AspNetDeploy", RequestNamespace = "http://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "http://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string AspNetDeploy(string dashboardId)
	{
		object[] array = Invoke("AspNetDeploy", new object[1] { dashboardId });
		return (string)array[0];
	}

	public IAsyncResult BeginAspNetDeploy(string dashboardId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AspNetDeploy", new object[1] { dashboardId }, callback, asyncState);
	}

	public string EndAspNetDeploy(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void AspNetDeployAsync(string dashboardId)
	{
		AspNetDeployAsync(dashboardId, null);
	}

	public void AspNetDeployAsync(string dashboardId, object userState)
	{
		if (AspNetDeployOperationCompleted == null)
		{
			AspNetDeployOperationCompleted = OnAspNetDeployOperationCompleted;
		}
		InvokeAsync("AspNetDeploy", new object[1] { dashboardId }, AspNetDeployOperationCompleted, userState);
	}

	private void OnAspNetDeployOperationCompleted(object arg)
	{
		if (this.AspNetDeployCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.AspNetDeployCompleted(this, new AspNetDeployCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
