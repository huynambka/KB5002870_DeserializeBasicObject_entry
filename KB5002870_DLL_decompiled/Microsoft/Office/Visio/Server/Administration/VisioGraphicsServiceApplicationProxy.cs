using System;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server.Administration;

[Guid("7A7A845B-3DBE-4270-A454-A320CD402E79")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[VisioGraphicsServiceApplicationProxyBackupBehavior]
internal sealed class VisioGraphicsServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	[Persisted]
	private VisioServiceLoadBalancer loadBalancer;

	private string cachedEndpointConfigurationName;

	private ChannelFactory<IVisioGraphicsService> cachedChannelFactory;

	private object cachedChannelFactoryLock = new object();

	public override string TypeName => StringResourceManager.GetString("VisioGraphicsServiceApplicationProxyName");

	public VisioGraphicsServiceApplicationProxy()
	{
	}

	internal VisioGraphicsServiceApplicationProxy(string name, VisioGraphicsServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		loadBalancer = new VisioServiceLoadBalancer(serviceApplicationAddress);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(2163264u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.Provision starting.");
		try
		{
			((SPServiceLoadBalancer)loadBalancer).Provision();
			ULS.SendTraceTag(2163265u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioServiceLoadBalancer.Provision starting.");
			((SPServiceApplicationProxy)this).Provision();
			ULS.SendTraceTag(2163266u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioServiceLoadBalancer.Provision complete.");
			((SPPersistedObject)this).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2163267u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplicationProxy.Provision failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2163268u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.Provision complete.");
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(2163269u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.Unprovision(deleteData={0}) starting.", deleteData);
		try
		{
			if (loadBalancer != null)
			{
				ULS.SendTraceTag(2163270u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioServiceLoadBalancer.Unprovision starting.");
				((SPServiceLoadBalancer)loadBalancer).Unprovision();
				ULS.SendTraceTag(2163271u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioServiceLoadBalancer.Unprovision complete.");
			}
			((SPServiceApplicationProxy)this).Unprovision(deleteData);
			((SPPersistedObject)this).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2163272u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "VisioGraphicsServiceApplicationProxy.Unprovision failed: Exception={0}", ex);
			throw;
		}
		ULS.SendTraceTag(2163273u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.Unprovision complete.");
	}

	internal void ResetLoadBalancer()
	{
		ULS.SendTraceTag(2429471u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "VisioGraphicsServiceApplicationProxy.ResetLoadBalancer");
		loadBalancer = new VisioServiceLoadBalancer(((SPIisWebServiceApplicationProxy)this).ServiceEndpointUri);
	}

	internal RasterDiagram GetRasterDiagram(RasterDiagramRequestContract rasterDiagramRequest)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(4015240u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterDiagram starting.");
		VisioServiceLoadBalancer.Context context = (VisioServiceLoadBalancer.Context)(object)((SPServiceLoadBalancer)loadBalancer).BeginOperation();
		context.AttachEndpoint(rasterDiagramRequest.FileUri);
		IVisioGraphicsService visioGraphicsService = null;
		SPMonitoredScope val = new SPMonitoredScope("VisioGraphicsService:GetRasterDiagram");
		try
		{
			SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				IChannel channel = null;
				try
				{
					visioGraphicsService = GetChannel(((SPServiceLoadBalancerContext)context).EndpointAddress);
					channel = (IChannel)visioGraphicsService;
					ULS.SendTraceTag(4015241u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterDiagram Opening the channel.");
					channel.Open();
					IAsyncResult asyncResult = visioGraphicsService.BeginGetRasterDiagram(rasterDiagramRequest, null, null);
					asyncResult.AsyncWaitHandle.WaitOne();
					ULS.SendTraceTag(4015242u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterDiagram getting the diagram from result.");
					RasterDiagram result = visioGraphicsService.EndGetRasterDiagram(asyncResult);
					ULS.SendTraceTag(4015243u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterDiagram closing the channel");
					channel.Close();
					return result;
				}
				catch
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				finally
				{
					((SPServiceLoadBalancerContext)context).EndOperation();
					if (channel != null && channel.State != CommunicationState.Closed)
					{
						ULS.SendTraceTag(4015244u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterDiagram aborting the channel.");
						channel.Abort();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal VectorDiagram GetVectorDiagram(VectorDiagramRequestContract vectorDiagramRequest)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(4015245u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetVectorDiagram starting.");
		VisioServiceLoadBalancer.Context context = (VisioServiceLoadBalancer.Context)(object)((SPServiceLoadBalancer)loadBalancer).BeginOperation();
		context.AttachEndpoint(vectorDiagramRequest.FileUri);
		IVisioGraphicsService visioGraphicsService = null;
		SPMonitoredScope val = new SPMonitoredScope("VisioGraphicsService:GetVectorDiagram");
		try
		{
			SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				IChannel channel = null;
				try
				{
					visioGraphicsService = GetChannel(((SPServiceLoadBalancerContext)context).EndpointAddress);
					channel = (IChannel)visioGraphicsService;
					ULS.SendTraceTag(4015246u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetVectorDiagram Opening the channel.");
					channel.Open();
					IAsyncResult asyncResult = visioGraphicsService.BeginGetVectorDiagram(vectorDiagramRequest, null, null);
					asyncResult.AsyncWaitHandle.WaitOne();
					ULS.SendTraceTag(4015247u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetVectorDiagram getting the diagram from result.");
					VectorDiagram result = visioGraphicsService.EndGetVectorDiagram(asyncResult);
					ULS.SendTraceTag(4015248u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetVectorDiagram closing the channel");
					channel.Close();
					return result;
				}
				catch
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				finally
				{
					((SPServiceLoadBalancerContext)context).EndOperation();
					if (channel != null && channel.State != CommunicationState.Closed)
					{
						ULS.SendTraceTag(4015249u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetVectorDiagram aborting the channel.");
						channel.Abort();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal RasterPageResponse GetRasterPage(RasterPageRequest request)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(4015251u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPage starting.");
		VisioServiceLoadBalancer.Context context = (VisioServiceLoadBalancer.Context)(object)((SPServiceLoadBalancer)loadBalancer).BeginOperation();
		context.AttachEndpoint(request.FileUrl);
		IVisioGraphicsService visioGraphicsService = null;
		SPMonitoredScope val = new SPMonitoredScope("VisioGraphicsService:GetRasterPage");
		try
		{
			SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				IChannel channel = null;
				try
				{
					visioGraphicsService = GetChannel(((SPServiceLoadBalancerContext)context).EndpointAddress);
					channel = (IChannel)visioGraphicsService;
					ULS.SendTraceTag(4015252u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPage Opening the channel.");
					channel.Open();
					ULS.SendTraceTag(4015253u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPage Getting the raster page");
					RasterPageResponse rasterPage = visioGraphicsService.GetRasterPage(request);
					ULS.SendTraceTag(4015254u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPage closing the channel");
					channel.Close();
					return rasterPage;
				}
				catch (CommunicationException)
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				catch (TimeoutException)
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				finally
				{
					((SPServiceLoadBalancerContext)context).EndOperation();
					if (channel != null && channel.State != CommunicationState.Closed)
					{
						ULS.SendTraceTag(4015255u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPage aborting the channel.");
						channel.Abort();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal RasterPageItemResponse GetRasterPageItem(RasterPageItemRequest request)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(4015256u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPageItem starting.");
		VisioServiceLoadBalancer.Context context = (VisioServiceLoadBalancer.Context)(object)((SPServiceLoadBalancer)loadBalancer).BeginOperation();
		context.AttachEndpoint(request.FileUrl);
		IVisioGraphicsService visioGraphicsService = null;
		SPMonitoredScope val = new SPMonitoredScope("VisioGraphicsService:GetRasterPageItem");
		try
		{
			SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				IChannel channel = null;
				try
				{
					visioGraphicsService = GetChannel(((SPServiceLoadBalancerContext)context).EndpointAddress);
					channel = (IChannel)visioGraphicsService;
					ULS.SendTraceTag(4015257u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPageItem Opening the channel.");
					channel.Open();
					ULS.SendTraceTag(4015258u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPageItem Getting the raster page item");
					RasterPageItemResponse rasterPageItem = visioGraphicsService.GetRasterPageItem(request);
					ULS.SendTraceTag(4015259u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPageItem closing the channel");
					channel.Close();
					return rasterPageItem;
				}
				catch (CommunicationException)
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				catch (TimeoutException)
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				finally
				{
					((SPServiceLoadBalancerContext)context).EndOperation();
					if (channel != null && channel.State != CommunicationState.Closed)
					{
						ULS.SendTraceTag(4015260u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.GetRasterPageItem aborting the channel.");
						channel.Abort();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal string SaveComments(Uri fileUrl, string comments, string fileGuid)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		ULS.SendTraceTag(4015261u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.SaveComments starting.");
		VisioServiceLoadBalancer.Context context = (VisioServiceLoadBalancer.Context)(object)((SPServiceLoadBalancer)loadBalancer).BeginOperation();
		context.AttachEndpoint(fileUrl);
		IVisioGraphicsService visioGraphicsService = null;
		SPMonitoredScope val = new SPMonitoredScope("VisioGraphicsService:SaveComments");
		try
		{
			SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				IChannel channel = null;
				try
				{
					visioGraphicsService = GetChannel(((SPServiceLoadBalancerContext)context).EndpointAddress);
					channel = (IChannel)visioGraphicsService;
					ULS.SendTraceTag(4015262u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.SaveComments Opening the channel.");
					channel.Open();
					ULS.SendTraceTag(4015263u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.SaveComments Saving comments");
					string result = visioGraphicsService.SaveComments(fileUrl, comments, fileGuid);
					ULS.SendTraceTag(4015264u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.SaveComments closing the channel");
					channel.Close();
					return result;
				}
				catch (CommunicationException)
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				catch (TimeoutException)
				{
					((SPServiceLoadBalancerContext)context).Status = (SPServiceLoadBalancerStatus)1;
					throw;
				}
				finally
				{
					((SPServiceLoadBalancerContext)context).EndOperation();
					if (channel != null && channel.State != CommunicationState.Closed)
					{
						ULS.SendTraceTag(4015265u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "VisioGraphicsServiceApplicationProxy.SaveComments aborting the channel.");
						channel.Abort();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetEndpointConfigurationName(Uri address)
	{
		string result = string.Empty;
		if (address.ToString().EndsWith("/secure", StringComparison.OrdinalIgnoreCase) || string.CompareOrdinal(address.Scheme, Uri.UriSchemeHttps) == 0)
		{
			result = "Secure";
		}
		return result;
	}

	private IVisioGraphicsService GetChannel(Uri endPoint)
	{
		EndpointAddress endpointAddress = new EndpointAddress(endPoint);
		string endpointConfigurationName = GetEndpointConfigurationName(endPoint);
		if (cachedChannelFactory == null || endpointConfigurationName != cachedEndpointConfigurationName)
		{
			lock (cachedChannelFactoryLock)
			{
				if (cachedChannelFactory == null || endpointConfigurationName != cachedEndpointConfigurationName)
				{
					if (cachedChannelFactory != null)
					{
						((IDisposable)cachedChannelFactory).Dispose();
					}
					cachedChannelFactory = CreateChannelFactory<IVisioGraphicsService>(endpointConfigurationName);
					cachedEndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		return SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<IVisioGraphicsService>(cachedChannelFactory, endpointAddress);
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(SPUtility.GetCurrentGenericSetupPath("WebClients\\VisioGraphicsServer"));
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		try
		{
			SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)configurationChannelFactory, (SPServiceAuthenticationMode)0);
			ConfigurationChannelFactory<T> result = configurationChannelFactory;
			configurationChannelFactory = null;
			return result;
		}
		finally
		{
			((IDisposable)configurationChannelFactory)?.Dispose();
		}
	}
}
