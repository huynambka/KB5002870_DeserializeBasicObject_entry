using System;
using System.Collections;
using System.Net;
using System.Security.Permissions;
using Microsoft.HtmlTrans;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Obsolete("This class is obsolete.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTransformServer
{
	private IHtmlTrLoadBalancer m_LoadBalancer;

	private string m_strLoadBalancerUrl;

	private bool fTriedToGetLoadBalancer;

	private static int maxRetriesForLauncher = 3;

	private string LoadBalancerUrl
	{
		get
		{
			return m_strLoadBalancerUrl;
		}
		set
		{
			m_strLoadBalancerUrl = value;
			if (!m_strLoadBalancerUrl.EndsWith("/HtmlTrLoadBalancer"))
			{
				if (!m_strLoadBalancerUrl.EndsWith("/"))
				{
					m_strLoadBalancerUrl += "/HtmlTrLoadBalancer";
				}
				else
				{
					m_strLoadBalancerUrl += "HtmlTrLoadBalancer";
				}
			}
		}
	}

	private IHtmlTrLoadBalancer LoadBalancer
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			if (!fTriedToGetLoadBalancer)
			{
				fTriedToGetLoadBalancer = true;
				try
				{
					m_LoadBalancer = (IHtmlTrLoadBalancer)Activator.GetObject(typeof(IHtmlTrLoadBalancer), LoadBalancerUrl);
				}
				catch (Exception ex)
				{
					m_LoadBalancer = null;
					ULSEvent.eventULS5474.Send(ex.Message);
				}
			}
			return m_LoadBalancer;
		}
	}

	public SPTransformServer(string LoadBalancerLocation)
	{
		LoadBalancerUrl = LoadBalancerLocation;
	}

	private static bool ValidateLauncher(string strLauncher)
	{
		SPServerCollection servers = SPFarm.Local.Servers;
		bool result = false;
		try
		{
			Uri uri = new Uri(strLauncher);
			if (servers[uri.Host] != null)
			{
				result = true;
			}
		}
		catch (UriFormatException)
		{
		}
		return result;
	}

	private IHtmlTrLauncher GetHtmlTrLauncher(string strTaskName, out string strLauncher, out bool fCurrentlyRunningTask)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		fCurrentlyRunningTask = false;
		strLauncher = string.Empty;
		if (LoadBalancer == null)
		{
			return null;
		}
		try
		{
			ULS.SendTraceTag(926246506u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Requesting launcher from load balancer");
			strLauncher = LoadBalancer.StrGetLauncher(strTaskName);
			ULS.SendTraceTag(913586554u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Verbose, "StrGetLauncher returned: {0}", strLauncher);
			if (strLauncher == "TransformCurrentlyRunning")
			{
				fCurrentlyRunningTask = true;
				return null;
			}
			if (string.IsNullOrEmpty(strLauncher))
			{
				return null;
			}
			if (!ValidateLauncher(strLauncher))
			{
				ULS.SendTraceTag(930493042u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "StrGetLauncher returned url {0} that is not member of the farm", strLauncher);
				LoadBalancer.LauncherTaskCompleted(strLauncher, strTaskName);
				return null;
			}
			return (IHtmlTrLauncher)Activator.GetObject(typeof(IHtmlTrLauncher), strLauncher);
		}
		catch (WebException ex)
		{
			ULSEvent.eventULS5475.Send(ex.Message);
			return null;
		}
	}

	private IDocumentConversionsLauncher GetDocConvLauncher(string strTaskName, out string strLauncher, out bool fCurrentlyRunningTask)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		fCurrentlyRunningTask = false;
		strLauncher = string.Empty;
		if (LoadBalancer == null)
		{
			return null;
		}
		try
		{
			ULS.SendTraceTag(926246507u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Requesting launcher from load balancer");
			strLauncher = LoadBalancer.StrGetLauncher(strTaskName);
			ULS.SendTraceTag(913596721u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Verbose, "StrGetLauncher returned: {0}", strLauncher);
			if (strLauncher == "TransformCurrentlyRunning")
			{
				fCurrentlyRunningTask = true;
				return null;
			}
			if (string.IsNullOrEmpty(strLauncher))
			{
				return null;
			}
			if (!ValidateLauncher(strLauncher))
			{
				ULS.SendTraceTag(930493043u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "StrGetLauncher returned url {0} that is not member of the farm", strLauncher);
				LoadBalancer.LauncherTaskCompleted(strLauncher, strTaskName);
				return null;
			}
			return (IDocumentConversionsLauncher)Activator.GetObject(typeof(IDocumentConversionsLauncher), strLauncher);
		}
		catch (WebException ex)
		{
			ULSEvent.eventULS5476.Send(ex.Message);
			return null;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	public CreateDCInfo ConvertFile(Guid transformerId, Guid webAppId, byte[] fileBits, string taskName, string configInfo, int timeout, bool fReturnFileBits)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>();
		foreach (SPWebApplication webApplication in value.WebApplications)
		{
			SPWebApplication sPWebApplication = webApplication;
			if (sPWebApplication != null && sPWebApplication.Id == webAppId)
			{
				SPDocumentConverter converter = sPWebApplication.DocumentConverters.GetConverter(transformerId);
				if (converter != null)
				{
					return ConvertFile(converter.App, converter.ConvertFrom, converter.ConvertTo, fileBits, taskName, configInfo, timeout, fReturnFileBits);
				}
			}
		}
		CreateDCInfo val = new CreateDCInfo();
		val.ce = (CreationErrorType)8;
		return val;
	}

	internal CreateDCInfo ConvertFile(string appExe, string convertFrom, string convertTo, byte[] fileBits, string taskName, string configInfo, int timeout, bool fReturnFileBits)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CreateDCInfo val = new CreateDCInfo();
		bool flag = false;
		string strLauncher = string.Empty;
		int num = 0;
		while (!flag && num < maxRetriesForLauncher)
		{
			try
			{
				ULS.SendTraceTag(926246508u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Trying to get launcher from load balancer");
				bool fCurrentlyRunningTask;
				IDocumentConversionsLauncher docConvLauncher = GetDocConvLauncher(taskName, out strLauncher, out fCurrentlyRunningTask);
				if (fCurrentlyRunningTask)
				{
					val.ce = (CreationErrorType)10;
					return val;
				}
				if (docConvLauncher == null)
				{
					ULS.SendTraceTag(926246509u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "{0}", "Couldn't talk to Load Balancer or Launcher");
					val.ce = (CreationErrorType)9;
					return val;
				}
				ULS.SendTraceTag(926246510u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Executing method on launcher");
				val = docConvLauncher.ConvertFile(strLauncher, appExe, convertFrom, convertTo, fileBits, taskName, configInfo, timeout, fReturnFileBits);
				flag = true;
			}
			catch (WebException)
			{
				ULS.SendTraceTag(913596725u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "Removing launcher: {0}", strLauncher);
				try
				{
					ULS.SendTraceTag(926246511u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Attempting to remove a dead launcher");
					LoadBalancer.LauncherTaskCompleted(strLauncher, taskName);
					LoadBalancer.UnRegisterLauncher(strLauncher);
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS5477.Send(ex2.Message);
				}
			}
			catch (Exception ex3)
			{
				ULSEvent.eventULS5478.Send(ex3.Message);
				try
				{
					LoadBalancer.LauncherTaskCompleted(strLauncher, taskName);
				}
				catch (Exception ex4)
				{
					ULSEvent.eventULS5479.Send(ex4.Message);
				}
			}
			num++;
		}
		if (!flag)
		{
			val.ce = (CreationErrorType)9;
			return val;
		}
		return val;
	}

	[Obsolete("This member is obsolete.", false)]
	public CreateHtmlInfo CreateHtml(byte[] fileBits, BrowserType bt, string requestFile, string taskName, int timeout, bool fReturnFileBits)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		CreateHtmlInfo val = new CreateHtmlInfo();
		bool flag = false;
		string strLauncher = string.Empty;
		int num = 0;
		while (!flag && num < maxRetriesForLauncher)
		{
			try
			{
				ULS.SendTraceTag(926246512u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Trying to get launcher from load balancer");
				bool fCurrentlyRunningTask;
				IHtmlTrLauncher htmlTrLauncher = GetHtmlTrLauncher(taskName, out strLauncher, out fCurrentlyRunningTask);
				if (fCurrentlyRunningTask)
				{
					val.ce = (CreationErrorType)10;
					return val;
				}
				if (htmlTrLauncher == null)
				{
					ULS.SendTraceTag(926246513u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "{0}", "Couldn't talk to Load Balancer or Launcher");
					val.ce = (CreationErrorType)9;
					return val;
				}
				ULS.SendTraceTag(926246514u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Executing method on launcher");
				val = htmlTrLauncher.CHICreateHtml(strLauncher, fileBits, bt, requestFile, taskName, timeout, fReturnFileBits);
				flag = true;
			}
			catch (WebException)
			{
				ULS.SendTraceTag(913596769u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "Removing launcher: {0}", strLauncher);
				try
				{
					ULS.SendTraceTag(926246515u, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", "Attempting to remove a dead launcher");
					LoadBalancer.LauncherTaskCompleted(strLauncher, taskName);
					LoadBalancer.UnRegisterLauncher(strLauncher);
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS5480.Send(ex2.Message);
				}
			}
			catch (Exception ex3)
			{
				ULSEvent.eventULS5481.Send(ex3.Message);
				try
				{
					LoadBalancer.LauncherTaskCompleted(strLauncher, taskName);
				}
				catch
				{
				}
			}
			num++;
		}
		if (!flag)
		{
			val.ce = (CreationErrorType)9;
			return val;
		}
		return val;
	}

	[Obsolete("This member is obsolete.", false)]
	public void TriggerConversionEventReceivers(SPFile ParentFile, SPFile ChildFile, SPUser User)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		if (ParentFile == null || ParentFile.Files == null || ParentFile.Files.Web == null || ParentFile.Item == null || ParentFile.Item.ParentList == null || User == null)
		{
			return;
		}
		SPList parentList = ParentFile.Item.ParentList;
		ArrayList arrayList = new ArrayList(parentList.EventReceivers.Count);
		foreach (SPEventReceiverDefinition eventReceiver in parentList.EventReceivers)
		{
			if (eventReceiver.Type == SPEventReceiverType.ItemFileConverted)
			{
				arrayList.Add(eventReceiver);
			}
		}
		if (arrayList.Count != 0)
		{
			object[,] array = new object[9, arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				SPEventReceiverDefinition sPEventReceiverDefinition2 = (SPEventReceiverDefinition)arrayList[i];
				array[0, i] = sPEventReceiverDefinition2.Assembly;
				array[1, i] = sPEventReceiverDefinition2.Class;
				array[2, i] = sPEventReceiverDefinition2.Data;
				array[3, i] = null;
				array[4, i] = null;
				array[5, i] = null;
				array[6, i] = null;
				array[7, i] = null;
				array[8, i] = null;
			}
			ItemEventReceiverParams itemEventParams = new ItemEventReceiverParams
			{
				eventType = (EventReceiverType)10010,
				bstrUserDisplayName = User.Name,
				bstrUserLoginName = User.LoginName,
				bstrAbsWebUrl = SPResourcePath.GetDecodedUrlOrDefault(ParentFile.Files.Web.Path),
				bstrRelWebUrl = SPResourcePath.GetDecodedUrlOrDefault(ParentFile.Files.Web.Path),
				bstrListTitle = ParentFile.Item.ParentList.Title,
				guidListId = ParentFile.Item.ParentList.ID,
				iListItemId = ParentFile.Item.ID,
				bstrUrlPre = SPResourcePath.ToUri(SPUrlUtility.CombineUrl(ParentFile.Files.Web.Path, ParentFile.Path)).ToString()
			};
			if (ChildFile != null)
			{
				itemEventParams.bstrUrlPost = SPResourcePath.ToUri(SPUrlUtility.CombineUrl(ChildFile.Files.Web.Path, ChildFile.Path)).ToString();
			}
			else
			{
				itemEventParams.bstrUrlPost = string.Empty;
			}
			SPEventManager sPEventManager = new SPEventManager();
			object receivers = array;
			byte[] userToken = User.UserToken.BinaryToken;
			sPEventManager.EnqueueItemEventReceivers(ref userToken, ref receivers, ref itemEventParams);
		}
	}
}
