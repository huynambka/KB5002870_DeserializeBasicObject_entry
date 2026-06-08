using System;
using System.Data.Services;
using System.Data.Services.Common;
using System.Data.Services.Providers;
using System.Globalization;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Odata;

public abstract class OdataService : DataService<object>, IServiceProvider
{
	private readonly IODataContext context;

	private IDataServiceMetadataProvider metadata;

	private IDataServiceQueryProvider provider;

	internal static readonly DataServiceProtocolVersion MAX_PROTOCOL_VERSION = (DataServiceProtocolVersion)2;

	private IDataServiceMetadataProvider LazyInitializedMetadataProvider
	{
		get
		{
			if (metadata == null)
			{
				metadata = ODataMetadataProvider.GetInstance(context);
			}
			return metadata;
		}
	}

	private IDataServiceQueryProvider LazyInitializedQueryProvider
	{
		get
		{
			if (provider == null)
			{
				provider = ServiceQueryProvider.GetInstance(context);
			}
			return provider;
		}
	}

	protected OdataService(object context)
	{
		this.context = (IODataContext)context;
	}

	protected static void InitializeServiceForSpecifiedCulture(DataServiceConfiguration config, CultureInfo requestedCulture)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(82587u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Setting the configuration for the ODATA service");
		config.SetEntitySetAccessRule("*", (EntitySetRights)3);
		config.DataServiceBehavior.MaxProtocolVersion = MAX_PROTOCOL_VERSION;
		OdataConfiguration odataServiceConfiguration = PsiService.Local.OdataServiceConfiguration;
		config.DataServiceBehavior.InvokeInterceptorsOnLinkDelete = odataServiceConfiguration.InvokeInterceptorsOnLinkDelete;
		ULS.SendTraceTag(144202u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "InvokeInterceptorsOnLinkDelete = '{0}'", config.DataServiceBehavior.InvokeInterceptorsOnLinkDelete);
		config.DataServiceBehavior.AcceptCountRequests = odataServiceConfiguration.AcceptCountRequests;
		ULS.SendTraceTag(144203u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "AcceptCountRequests = '{0}'", config.DataServiceBehavior.AcceptCountRequests);
		config.DataServiceBehavior.AcceptProjectionRequests = odataServiceConfiguration.AcceptProjectionRequests;
		ULS.SendTraceTag(144204u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "AcceptProjectionRequests = '{0}'", config.DataServiceBehavior.AcceptProjectionRequests);
		if (odataServiceConfiguration.MaxResultsPerCollection.HasValue)
		{
			config.MaxResultsPerCollection = odataServiceConfiguration.MaxResultsPerCollection.Value;
			ULS.SendTraceTag(144205u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "MaxResultsPerCollection = {0}", config.MaxResultsPerCollection);
		}
		else if (odataServiceConfiguration.DefaultMaxPageSize.HasValue)
		{
			config.SetEntitySetPageSize("*", odataServiceConfiguration.DefaultMaxPageSize.Value);
			ULS.SendTraceTag(144206u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "DefaultMaxPageSize = {0}", odataServiceConfiguration.DefaultMaxPageSize);
		}
		config.UseVerboseErrors = odataServiceConfiguration.UseVerboseErrors;
		ULS.SendTraceTag(144207u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "UseVerboseErrors = '{0}'", config.UseVerboseErrors);
		string[] entitySetsWithMaxPageSizeOverride = odataServiceConfiguration.EntitySetsWithMaxPageSizeOverride;
		foreach (string text in entitySetsWithMaxPageSizeOverride)
		{
			int maxPageSizeOverride = odataServiceConfiguration.GetMaxPageSizeOverride(text);
			string stringValue = OdataResourceManager.Instance.GetStringValue(text, requestedCulture);
			ULS.SendTraceTag(144208u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "MaxPageSize override for '{0}' = {1}", stringValue, maxPageSizeOverride);
			config.SetEntitySetPageSize(stringValue, maxPageSizeOverride);
		}
		ULS.SendTraceTag(82588u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully set the configuration for the ODATA service");
	}

	public object GetService(Type serviceType)
	{
		if (serviceType == typeof(IDataServiceMetadataProvider))
		{
			return LazyInitializedMetadataProvider;
		}
		if (serviceType == typeof(IDataServiceQueryProvider))
		{
			return LazyInitializedQueryProvider;
		}
		context.Error.SendTraceTag(82589u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, ".Net Framework checked if we have a custom implementation for '{0}'. We do not, so GetService({0}) returned null. The default implementation will be used", serviceType.FullName);
		return null;
	}
}
