using System;
using Microsoft.Ceres.External.ContentApi;
using Microsoft.Ceres.External.ContentApi.DocumentFeeder;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.TenantMapping.TenantMove;

internal sealed class ContentApiDocumentFeeder : IDocumentFeeder, IDisposable
{
	private readonly ISearchServiceApplicationAccessor ssaAccessor;

	private DocumentFeeder feeder;

	private EventHandler<DocumentCallback> successHandler;

	private EventHandler<DocumentCallback> failureHandler;

	public ContentApiDocumentFeeder(ISearchServiceApplicationAccessor ssaAccessor)
	{
		this.ssaAccessor = ssaAccessor;
	}

	public void SetCallbackHandlers(EventHandler<DocumentCallback> success, EventHandler<DocumentCallback> failure)
	{
		failureHandler = failure;
		successHandler = success;
		if (feeder != null)
		{
			RegisterCallbackHandlers();
		}
	}

	public void Submit(Document document)
	{
		if (feeder == null)
		{
			SetupFeeder();
		}
		feeder.SubmitDocument(document);
	}

	private void SetupFeeder()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		string connectorProperty = ssaAccessor.SearchApi.GetConnectorProperty("ContentDistributor");
		ULS.SendTraceTag(4030988u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Tenant partioning: Initializing delete flow to: " + connectorProperty);
		DocumentFeederOptions val = new DocumentFeederOptions(connectorProperty.Split(','), "Microsoft.DeleteTenantFromIndexSystemFlow");
		feeder = new DocumentFeeder(val);
		RegisterCallbackHandlers();
	}

	private void RegisterCallbackHandlers()
	{
		if (successHandler != null)
		{
			feeder.CompletedCallbackHandlers += successHandler;
		}
		if (failureHandler != null)
		{
			feeder.FailedCallbackHandlers += failureHandler;
		}
	}

	public void Dispose()
	{
		if (feeder != null)
		{
			feeder.Dispose();
			feeder = null;
		}
	}
}
