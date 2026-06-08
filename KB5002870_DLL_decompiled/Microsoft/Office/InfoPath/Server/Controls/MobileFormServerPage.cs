using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MobileFormServerPage : MobilePage, IRequiresCultureInfo, IXmlFormViewHost
{
	private const string _isMobileID = "_IPFSMObile";

	private Form _hostingForm;

	private MobileXmlFormView _formControl;

	protected MobileXmlFormView FormControl
	{
		get
		{
			return _formControl;
		}
		set
		{
			_formControl = value;
		}
	}

	protected Form HostingForm
	{
		get
		{
			return _hostingForm;
		}
		set
		{
			_hostingForm = value;
		}
	}

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	private void Initialize()
	{
		GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
		FormServerPageQueryParameters queryParameters = new FormServerPageQueryParameters(Context.Request);
		FormControl.NewEditingSession += NewEditingSession;
		FormControl.QueryParameters = queryParameters;
		FormControl.DataBind();
		Context.Items["_IPFSMObile"] = true;
	}

	internal static bool IsMobileRendering(HttpContext context)
	{
		if (context == null)
		{
			return false;
		}
		object obj = context.Items["_IPFSMObile"];
		if (obj == null)
		{
			context.Items["_IPFSMObile"] = false;
			return false;
		}
		return (bool)obj;
	}

	private Document NewEditingSession(SPSite contextSite, FormServerPageQueryParameters queryParameters)
	{
		Document result = null;
		using (new RoundTripTimeMonitoredScope(RoundTripType.FormLoad))
		{
			FormInvocation formInvocation = new FormInvocation();
			bool isClientOnlyCrossServer = false;
			if (!formInvocation.TryFetchMetaInformation(contextSite, queryParameters.XmlLocation, queryParameters.XsnLocation, queryParameters.SaveLocation, null, out var documentMetaInformation, out var solutionMetaInformation, out var absoluteSolutionLocation, out var error, out isClientOnlyCrossServer))
			{
				if (!isClientOnlyCrossServer)
				{
					InitializeRenderErrorMessage(error);
				}
				else
				{
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
					InitializeRenderErrorMessage(error);
				}
			}
			else if (!isClientOnlyCrossServer)
			{
				if (solutionMetaInformation.DeploymentModel == SolutionDeploymentModel.None)
				{
					error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantRenderSolution);
					InitializeRenderErrorMessage(error);
				}
				else
				{
					result = InitializeRenderInLine(solutionMetaInformation, documentMetaInformation, absoluteSolutionLocation);
				}
			}
			else if (isClientOnlyCrossServer)
			{
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossServer);
				InitializeRenderErrorMessage(error);
			}
		}
		return result;
	}

	private void InitializeRenderErrorMessage(InfoPathException error)
	{
		FormControl.Visible = true;
		error.BypassWatson = true;
		if (!FormControl.SetEditingError(error))
		{
			throw error;
		}
	}

	private Document InitializeRenderInLine(SolutionMetaInformation solutionMetaInformation, DocumentMetaInformation documentMetaInformation, string absoluteSolutionLocation)
	{
		FormControl.Visible = true;
		FormControl.DataBindInternal(solutionMetaInformation, documentMetaInformation, absoluteSolutionLocation, out var document);
		return document;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Initialize();
	}
}
