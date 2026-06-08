using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting.Lifetime;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class ConversionAppDomain
{
	[Serializable]
	public class ConversionAppDomainSponsor : ISponsor
	{
		private int timesToRenew = 55;

		public ConversionAppDomainSponsor()
		{
			ULS.SendTraceTag(1831959158u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomainSponsor created on AppDomain {0}, will renew {1} times.", AppDomain.CurrentDomain.FriendlyName, 55);
		}

		public TimeSpan Renewal(ILease lease)
		{
			ULS.SendTraceTag(1831959159u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomainSponsor:Renewal() called in AppDomain {0}. (Current time remaining: {1}, State: {2}).", AppDomain.CurrentDomain.FriendlyName, (lease == null) ? "null" : lease.CurrentLeaseTime.ToString(), (lease == null) ? "null" : lease.CurrentState.ToString());
			if (timesToRenew > 0)
			{
				ULS.SendTraceTag(1831959160u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomainSponsor:Renewal() has {0} renewals left; renewing with time: {1}", timesToRenew, RemotingLeaseTime.ToString());
				timesToRenew--;
				return RemotingLeaseTime;
			}
			ULS.SendTraceTag(1831959161u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomainSponsor:Renewal() has no renewals left; failing to renew.");
			return TimeSpan.Zero;
		}
	}

	internal class OperationRunner : MarshalByRefObject
	{
		internal byte[] ExecuteConversion(ref ConversionContext context, SolutionCabinet solutionCabinet, SolutionIdentity solutionId, bool executeVerification)
		{
			GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: true);
			GlobalStorage.SetItem(GlobalItems.IsVerificationInProgress, executeVerification);
			try
			{
				Solution solution = null;
				byte[] convertedData = null;
				ULS.SendTraceTag(1832005683u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Converting solution");
				if (!context.ConverterLog.Failed())
				{
					solution = Solution.ConstructFromXsnFile(context, solutionCabinet, solutionId);
					solution.Information.SetSolutionId(solutionId);
					if (solution.Information.RequestedSecurityLevel == SecurityLevel.FullTrust)
					{
						context.ConverterLog.Add(ConverterLogId.ConverterBusinessLogicRequiresFullTrust, ConverterLogLocation.NoInformation());
					}
					ULS.SendWatsonOnExceptionTag(1832005684u, ULSCat.msoulscat_formservices_deployment, "Conversion AppDomain unhandled exception", fRethrowException: true, delegate
					{
						ULS.SendTraceTag(1832005685u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ConversionAppDomain: Creating converted stream - begin");
						using (MemoryStream memoryStream = new MemoryStream())
						{
							SolutionStreams.WritableSolutionStreams writableSolutionStreams = new SolutionStreams.WritableSolutionStreams();
							using (EnhancedBinaryWriter writer = new EnhancedBinaryWriter(memoryStream))
							{
								try
								{
									solution.Serialize(writer, writableSolutionStreams);
								}
								catch (Exception ex2)
								{
									ULS.ShipAssertTag(1832005686u, ULSCat.msoulscat_formservices_deployment, false, "ConversionAppDomain: Exception during solution serialization. {0}", ex2.ToString());
									throw;
								}
							}
							memoryStream.Flush();
							byte[] data = memoryStream.ToArray();
							writableSolutionStreams.SetStreamData(string.Empty, data, isCompressed: false);
							convertedData = writableSolutionStreams.GetBytes();
						}
						ULS.SendTraceTag(1832005687u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ConversionAppDomain: Creating converted stream - end");
					}, null, null);
				}
				if (context.Mode == ConversionContext.ConversionMode.Conversion)
				{
					int num = solution.Complexity();
					ULS.SendTraceTag(1832005688u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Conversion of solution finished. Solution ID={0}, complexity={1}", solution.Information.SolutionId.DisplayValue, num);
				}
				return convertedData;
			}
			catch (ConverterException)
			{
				return null;
			}
			finally
			{
				GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
			}
		}
	}

	internal const string ConversionAppdomainNamePrefix = "ConversionAppDomain-";

	private const int MaxRemotingRenewals = 55;

	private static readonly TimeSpan RemotingLeaseTime = new TimeSpan(0, 1, 0);

	internal static byte[] RunConversion(ConversionContext context, SolutionCabinet solutionCabinet, SolutionIdentity solutionId)
	{
		byte[] array = TryRunConversion(context, solutionCabinet, solutionId, null, null);
		if (array == null || context.ConverterLog.Failed())
		{
			throw new ConverterException(context.ConverterLog);
		}
		return array;
	}

	internal static byte[] TryRunConversion(ConversionContext context, SolutionCabinet solutionCabinet, SolutionIdentity solutionId, byte[] solutionData, WspSolutionInfo wspSolution)
	{
		SolutionInformation solutionInformation;
		try
		{
			solutionInformation = FormTemplate.AnalyzeXsnForInformation(solutionCabinet, "solution.xsn");
		}
		catch (InfoPathException)
		{
			context.ConverterLog.Add(ConverterLogId.ConverterErrorGenericCorruptXsn, ConverterLogLocation.NoInformation());
			solutionInformation = null;
			return null;
		}
		try
		{
			context.OnAfterSolutionInformationParse(solutionInformation);
		}
		catch (ConverterException ex2)
		{
			if (ex2.ConverterLog != context.ConverterLog)
			{
				ULS.SendTraceTag(1831959144u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Unexpected converter log during verification/conversion");
				throw;
			}
		}
		if (context.ConverterLog.Failed())
		{
			return null;
		}
		bool useSeparateAppDomain = context.UseSeparateAppDomain;
		byte[] result = null;
		TemporaryFolder temporaryFolder = null;
		try
		{
			if (solutionInformation.ClrVersion != ClrVersion.None && solutionInformation.RequestedSecurityLevel == SecurityLevel.Domain && context is NonAdminConversionContext && context.Mode != ConversionContext.ConversionMode.Verification)
			{
				result = ExecuteInRemote(context, solutionData, solutionId, wspSolution);
			}
			else
			{
				if (useSeparateAppDomain && !solutionCabinet.HasAssemblyPath)
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
				}
				if (!useSeparateAppDomain)
				{
					result = ExecuteInRemote(context, AppDomain.CurrentDomain, solutionCabinet, solutionId);
				}
				else
				{
					AppDomainSetup info = new AppDomainSetup();
					info.ApplicationBase = "file:///" + solutionCabinet.GetAssemblyRoot();
					info.LoaderOptimization = LoaderOptimization.MultiDomainHost;
					List<string> list = new List<string>();
					list.Add("NetFx40_LegacySecurityPolicy");
					info.SetCompatibilitySwitches(list);
					temporaryFolder = TemporaryFolder.Create();
					info.ConfigurationFile = temporaryFolder.Location + "\\web.config";
					using (StreamWriter sr = File.CreateText(info.ConfigurationFile))
					{
						WebConfigModifications.WriteIpfsConfig(sr);
					}
					AppDomain domain = null;
					ULS.SendWatsonOnExceptionTag(1831959148u, ULSCat.msoulscat_formservices_deployment, "TryRunConversion failed with unhandled exception", fRethrowException: true, delegate
					{
						ULS.SendTraceTag(1831959149u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomain: Creating new AppDomain for conversion");
						domain = AppDomain.CreateDomain("ConversionAppDomain-" + Guid.NewGuid().ToString(), null, info);
						ULS.SendTraceTag(1831959150u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ConversionAppDomain: Call ExecuteInRemote - begin");
						result = ExecuteInRemote(context, domain, solutionCabinet, solutionId);
						ULS.SendTraceTag(1831959151u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ConversionAppDomain: Call ExecuteInRemote - end");
					}, null, delegate
					{
						TryUnloadAppdomain(domain);
						try
						{
							File.Delete(info.ConfigurationFile);
						}
						catch (IOException)
						{
						}
					});
				}
			}
		}
		finally
		{
			((IDisposable)temporaryFolder)?.Dispose();
		}
		return result;
	}

	private static void TryUnloadAppdomain(AppDomain domain)
	{
		ULS.SendTraceTag(1831959153u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ConversionAppDomain: Unload AppDomain - begin");
		try
		{
			AppDomain.Unload(domain);
		}
		catch (CannotUnloadAppDomainException ex)
		{
			ULS.ShipAssertTag(1831959154u, ULSCat.msoulscat_formservices_deployment, false, "ConversionAppDomain: Leaking AppDomain because of CannotUnloadAppDomainException");
			ULS.SendExceptionTag(1831959155u, ULSCat.msoulscat_formservices_deployment, ex, "ConversionAppDomain: Collecting dump for CannotUnloadAppDomainException", null);
		}
		catch (AppDomainUnloadedException)
		{
			ULS.ShipAssertTag(1831959156u, ULSCat.msoulscat_formservices_deployment, false, "ConversionAppDomain: Leaking AppDomain becasue of AppDomainUnloadedException");
		}
		ULS.SendTraceTag(1831959157u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomain: Unload AppDomain - end.");
	}

	internal static byte[] ExecuteInRemote(ConversionContext context, AppDomain domain, SolutionCabinet solutionCabinet, SolutionIdentity solutionId)
	{
		using (new GlobalStorageSingleContext())
		{
			OperationRunner operationRunner = domain.CreateInstanceAndUnwrap(Assembly.GetExecutingAssembly().FullName, typeof(OperationRunner).FullName) as OperationRunner;
			ILease lease = (ILease)operationRunner.GetLifetimeService();
			if (lease != null)
			{
				ULS.SendTraceTag(1831959162u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomain is adding a sponsor to an initial lease: {0}", lease.InitialLeaseTime.ToString());
				lease.Register(new ConversionAppDomainSponsor());
			}
			else
			{
				ULS.SendTraceTag(1832005680u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ConversionAppDomain is not adding a lease due to a non-cross-domain scenario.");
			}
			ConversionContext context2 = context;
			byte[] result = operationRunner.ExecuteConversion(ref context2, solutionCabinet, solutionId, context.Mode == ConversionContext.ConversionMode.Verification);
			context.CopyFrom(context2);
			return result;
		}
	}

	private static byte[] ExecuteInRemote(ConversionContext context, byte[] solutionData, SolutionIdentity solutionId, WspSolutionInfo wspSolution)
	{
		RemoteConversionResult remoteConversionResult = null;
		using (new GlobalStorageSingleContext())
		{
			RemoteConversionContext remoteContext = new RemoteConversionContext(context, solutionData, solutionId, wspSolution.Id);
			try
			{
				remoteConversionResult = PartialTrustExecutorHelper.ExecuteConversionInRemote(remoteContext, wspSolution);
				if (remoteConversionResult == null || remoteConversionResult.Context == null)
				{
					ULS.SendTraceTag(1832005681u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Converting solution ID={0} failed in remote process, returned conversion context is not available.", solutionId.DisplayValue);
					context.ConverterLog.Add(ConverterLogId.ConverterErrorGenericCorruptXsn, ConverterLogLocation.NoInformation());
				}
				else
				{
					context.CopyFrom(remoteConversionResult.Context);
					if (context.ConverterLog.Failed())
					{
						ULS.SendTraceTag(1832005682u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Converting solution ID={0} failed in remote process", solutionId.DisplayValue);
					}
				}
			}
			catch (UserCodeExecutionException ex)
			{
				context.ConverterLog.Add(ConverterLogId.UserSolutionActivationFailure, ConverterLogLocation.NoInformation(), ex.Message);
			}
			if (remoteConversionResult == null)
			{
				return null;
			}
			return remoteConversionResult.HasConvertedStream ? remoteConversionResult.ConvertedStream : null;
		}
	}
}
