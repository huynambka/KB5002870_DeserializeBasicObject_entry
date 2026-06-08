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

namespace Microsoft.SharePoint
{
	// Token: 0x020016DA RID: 5850
	[Obsolete("This class is obsolete.", false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTransformServer
	{
		// Token: 0x0600EDD6 RID: 60886 RVA: 0x005D2A57 File Offset: 0x005D0C57
		public SPTransformServer(string LoadBalancerLocation)
		{
			this.LoadBalancerUrl = LoadBalancerLocation;
		}

		// Token: 0x170048B3 RID: 18611
		// (get) Token: 0x0600EDD7 RID: 60887 RVA: 0x005D2A66 File Offset: 0x005D0C66
		// (set) Token: 0x0600EDD8 RID: 60888 RVA: 0x005D2A70 File Offset: 0x005D0C70
		private string LoadBalancerUrl
		{
			get
			{
				return this.m_strLoadBalancerUrl;
			}
			set
			{
				this.m_strLoadBalancerUrl = value;
				if (!this.m_strLoadBalancerUrl.EndsWith("/HtmlTrLoadBalancer"))
				{
					if (!this.m_strLoadBalancerUrl.EndsWith("/"))
					{
						this.m_strLoadBalancerUrl += "/HtmlTrLoadBalancer";
						return;
					}
					this.m_strLoadBalancerUrl += "HtmlTrLoadBalancer";
				}
			}
		}

		// Token: 0x170048B4 RID: 18612
		// (get) Token: 0x0600EDD9 RID: 60889 RVA: 0x005D2AD8 File Offset: 0x005D0CD8
		private IHtmlTrLoadBalancer LoadBalancer
		{
			get
			{
				if (!this.fTriedToGetLoadBalancer)
				{
					this.fTriedToGetLoadBalancer = true;
					try
					{
						this.m_LoadBalancer = (IHtmlTrLoadBalancer)Activator.GetObject(typeof(IHtmlTrLoadBalancer), this.LoadBalancerUrl);
					}
					catch (Exception ex)
					{
						this.m_LoadBalancer = null;
						ULSEvent.eventULS5474.Send(ex.Message);
					}
				}
				return this.m_LoadBalancer;
			}
		}

		// Token: 0x0600EDDA RID: 60890 RVA: 0x005D2B48 File Offset: 0x005D0D48
		private static bool ValidateLauncher(string strLauncher)
		{
			SPServerCollection servers = SPFarm.Local.Servers;
			bool flag = false;
			try
			{
				Uri uri = new Uri(strLauncher);
				if (servers[uri.Host] != null)
				{
					flag = true;
				}
			}
			catch (UriFormatException)
			{
			}
			return flag;
		}

		// Token: 0x0600EDDB RID: 60891 RVA: 0x005D2B98 File Offset: 0x005D0D98
		private IHtmlTrLauncher GetHtmlTrLauncher(string strTaskName, out string strLauncher, out bool fCurrentlyRunningTask)
		{
			fCurrentlyRunningTask = false;
			strLauncher = string.Empty;
			if (this.LoadBalancer == null)
			{
				return null;
			}
			IHtmlTrLauncher htmlTrLauncher;
			try
			{
				ULS.SendTraceTag(926246506U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Requesting launcher from load balancer" });
				strLauncher = this.LoadBalancer.StrGetLauncher(strTaskName);
				ULS.SendTraceTag(913586554U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Verbose, "StrGetLauncher returned: {0}", new object[] { strLauncher });
				if (strLauncher == "TransformCurrentlyRunning")
				{
					fCurrentlyRunningTask = true;
					htmlTrLauncher = null;
				}
				else if (string.IsNullOrEmpty(strLauncher))
				{
					htmlTrLauncher = null;
				}
				else if (!SPTransformServer.ValidateLauncher(strLauncher))
				{
					ULS.SendTraceTag(930493042U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "StrGetLauncher returned url {0} that is not member of the farm", new object[] { strLauncher });
					this.LoadBalancer.LauncherTaskCompleted(strLauncher, strTaskName);
					htmlTrLauncher = null;
				}
				else
				{
					htmlTrLauncher = (IHtmlTrLauncher)Activator.GetObject(typeof(IHtmlTrLauncher), strLauncher);
				}
			}
			catch (WebException ex)
			{
				ULSEvent.eventULS5475.Send(ex.Message);
				htmlTrLauncher = null;
			}
			return htmlTrLauncher;
		}

		// Token: 0x0600EDDC RID: 60892 RVA: 0x005D2CB4 File Offset: 0x005D0EB4
		private IDocumentConversionsLauncher GetDocConvLauncher(string strTaskName, out string strLauncher, out bool fCurrentlyRunningTask)
		{
			fCurrentlyRunningTask = false;
			strLauncher = string.Empty;
			if (this.LoadBalancer == null)
			{
				return null;
			}
			IDocumentConversionsLauncher documentConversionsLauncher;
			try
			{
				ULS.SendTraceTag(926246507U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Requesting launcher from load balancer" });
				strLauncher = this.LoadBalancer.StrGetLauncher(strTaskName);
				ULS.SendTraceTag(913596721U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Verbose, "StrGetLauncher returned: {0}", new object[] { strLauncher });
				if (strLauncher == "TransformCurrentlyRunning")
				{
					fCurrentlyRunningTask = true;
					documentConversionsLauncher = null;
				}
				else if (string.IsNullOrEmpty(strLauncher))
				{
					documentConversionsLauncher = null;
				}
				else if (!SPTransformServer.ValidateLauncher(strLauncher))
				{
					ULS.SendTraceTag(930493043U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "StrGetLauncher returned url {0} that is not member of the farm", new object[] { strLauncher });
					this.LoadBalancer.LauncherTaskCompleted(strLauncher, strTaskName);
					documentConversionsLauncher = null;
				}
				else
				{
					documentConversionsLauncher = (IDocumentConversionsLauncher)Activator.GetObject(typeof(IDocumentConversionsLauncher), strLauncher);
				}
			}
			catch (WebException ex)
			{
				ULSEvent.eventULS5476.Send(ex.Message);
				documentConversionsLauncher = null;
			}
			return documentConversionsLauncher;
		}

		// Token: 0x0600EDDD RID: 60893 RVA: 0x005D2DD0 File Offset: 0x005D0FD0
		[Obsolete("This member is obsolete.", false)]
		public CreateDCInfo ConvertFile(Guid transformerId, Guid webAppId, byte[] fileBits, string taskName, string configInfo, int timeout, bool fReturnFileBits)
		{
			SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>();
			foreach (SPWebApplication spwebApplication in value.WebApplications)
			{
				SPWebApplication spwebApplication2 = spwebApplication;
				if (spwebApplication2 != null && spwebApplication2.Id == webAppId)
				{
					SPDocumentConverter converter = spwebApplication2.DocumentConverters.GetConverter(transformerId);
					if (converter != null)
					{
						return this.ConvertFile(converter.App, converter.ConvertFrom, converter.ConvertTo, fileBits, taskName, configInfo, timeout, fReturnFileBits);
					}
				}
			}
			return new CreateDCInfo
			{
				ce = CreationErrorType.CE_BADINPUT
			};
		}

		// Token: 0x0600EDDE RID: 60894 RVA: 0x005D2E94 File Offset: 0x005D1094
		internal CreateDCInfo ConvertFile(string appExe, string convertFrom, string convertTo, byte[] fileBits, string taskName, string configInfo, int timeout, bool fReturnFileBits)
		{
			CreateDCInfo createDCInfo = new CreateDCInfo();
			bool flag = false;
			string empty = string.Empty;
			int num = 0;
			while (!flag && num < SPTransformServer.maxRetriesForLauncher)
			{
				try
				{
					ULS.SendTraceTag(926246508U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Trying to get launcher from load balancer" });
					bool flag2;
					IDocumentConversionsLauncher docConvLauncher = this.GetDocConvLauncher(taskName, out empty, out flag2);
					if (flag2)
					{
						createDCInfo.ce = CreationErrorType.CE_ALREADYRUNNING;
						return createDCInfo;
					}
					if (docConvLauncher == null)
					{
						ULS.SendTraceTag(926246509U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "{0}", new object[] { "Couldn't talk to Load Balancer or Launcher" });
						createDCInfo.ce = CreationErrorType.CE_BACKENDUNAVAILABLE;
						return createDCInfo;
					}
					ULS.SendTraceTag(926246510U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Executing method on launcher" });
					createDCInfo = docConvLauncher.ConvertFile(empty, appExe, convertFrom, convertTo, fileBits, taskName, configInfo, timeout, fReturnFileBits);
					flag = true;
				}
				catch (WebException)
				{
					ULS.SendTraceTag(913596725U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "Removing launcher: {0}", new object[] { empty });
					try
					{
						ULS.SendTraceTag(926246511U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Attempting to remove a dead launcher" });
						this.LoadBalancer.LauncherTaskCompleted(empty, taskName);
						this.LoadBalancer.UnRegisterLauncher(empty);
					}
					catch (Exception ex)
					{
						ULSEvent.eventULS5477.Send(ex.Message);
					}
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS5478.Send(ex2.Message);
					try
					{
						this.LoadBalancer.LauncherTaskCompleted(empty, taskName);
					}
					catch (Exception ex3)
					{
						ULSEvent.eventULS5479.Send(ex3.Message);
					}
				}
				num++;
			}
			if (!flag)
			{
				createDCInfo.ce = CreationErrorType.CE_BACKENDUNAVAILABLE;
				return createDCInfo;
			}
			return createDCInfo;
		}

		// Token: 0x0600EDDF RID: 60895 RVA: 0x005D30A0 File Offset: 0x005D12A0
		[Obsolete("This member is obsolete.", false)]
		public CreateHtmlInfo CreateHtml(byte[] fileBits, BrowserType bt, string requestFile, string taskName, int timeout, bool fReturnFileBits)
		{
			CreateHtmlInfo createHtmlInfo = new CreateHtmlInfo();
			bool flag = false;
			string empty = string.Empty;
			int num = 0;
			while (!flag && num < SPTransformServer.maxRetriesForLauncher)
			{
				try
				{
					ULS.SendTraceTag(926246512U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Trying to get launcher from load balancer" });
					bool flag2;
					IHtmlTrLauncher htmlTrLauncher = this.GetHtmlTrLauncher(taskName, out empty, out flag2);
					if (flag2)
					{
						createHtmlInfo.ce = CreationErrorType.CE_ALREADYRUNNING;
						return createHtmlInfo;
					}
					if (htmlTrLauncher == null)
					{
						ULS.SendTraceTag(926246513U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "{0}", new object[] { "Couldn't talk to Load Balancer or Launcher" });
						createHtmlInfo.ce = CreationErrorType.CE_BACKENDUNAVAILABLE;
						return createHtmlInfo;
					}
					ULS.SendTraceTag(926246514U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Executing method on launcher" });
					createHtmlInfo = htmlTrLauncher.CHICreateHtml(empty, fileBits, bt, requestFile, taskName, timeout, fReturnFileBits);
					flag = true;
				}
				catch (WebException)
				{
					ULS.SendTraceTag(913596769U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.High, "Removing launcher: {0}", new object[] { empty });
					try
					{
						ULS.SendTraceTag(926246515U, ULSCat.msoulscat_DocConv_Communication, ULSTraceLevel.Medium, "{0}", new object[] { "Attempting to remove a dead launcher" });
						this.LoadBalancer.LauncherTaskCompleted(empty, taskName);
						this.LoadBalancer.UnRegisterLauncher(empty);
					}
					catch (Exception ex)
					{
						ULSEvent.eventULS5480.Send(ex.Message);
					}
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS5481.Send(ex2.Message);
					try
					{
						this.LoadBalancer.LauncherTaskCompleted(empty, taskName);
					}
					catch
					{
					}
				}
				num++;
			}
			if (!flag)
			{
				createHtmlInfo.ce = CreationErrorType.CE_BACKENDUNAVAILABLE;
				return createHtmlInfo;
			}
			return createHtmlInfo;
		}

		// Token: 0x0600EDE0 RID: 60896 RVA: 0x005D3298 File Offset: 0x005D1498
		[Obsolete("This member is obsolete.", false)]
		public void TriggerConversionEventReceivers(SPFile ParentFile, SPFile ChildFile, SPUser User)
		{
			if (ParentFile == null || ParentFile.Files == null || ParentFile.Files.Web == null || ParentFile.Item == null || ParentFile.Item.ParentList == null || User == null)
			{
				return;
			}
			SPList parentList = ParentFile.Item.ParentList;
			ArrayList arrayList = new ArrayList(parentList.EventReceivers.Count);
			foreach (object obj in parentList.EventReceivers)
			{
				SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
				if (speventReceiverDefinition.Type == SPEventReceiverType.ItemFileConverted)
				{
					arrayList.Add(speventReceiverDefinition);
				}
			}
			if (arrayList.Count == 0)
			{
				return;
			}
			object[,] array = new object[9, arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				SPEventReceiverDefinition speventReceiverDefinition2 = (SPEventReceiverDefinition)arrayList[i];
				array[0, i] = speventReceiverDefinition2.Assembly;
				array[1, i] = speventReceiverDefinition2.Class;
				array[2, i] = speventReceiverDefinition2.Data;
				array[3, i] = null;
				array[4, i] = null;
				array[5, i] = null;
				array[6, i] = null;
				array[7, i] = null;
				array[8, i] = null;
			}
			ItemEventReceiverParams itemEventReceiverParams = default(ItemEventReceiverParams);
			itemEventReceiverParams.eventType = EventReceiverType.ListItemFileConverted;
			itemEventReceiverParams.bstrUserDisplayName = User.Name;
			itemEventReceiverParams.bstrUserLoginName = User.LoginName;
			itemEventReceiverParams.bstrAbsWebUrl = SPResourcePath.GetDecodedUrlOrDefault(ParentFile.Files.Web.Path);
			itemEventReceiverParams.bstrRelWebUrl = SPResourcePath.GetDecodedUrlOrDefault(ParentFile.Files.Web.Path);
			itemEventReceiverParams.bstrListTitle = ParentFile.Item.ParentList.Title;
			itemEventReceiverParams.guidListId = ParentFile.Item.ParentList.ID;
			itemEventReceiverParams.iListItemId = ParentFile.Item.ID;
			itemEventReceiverParams.bstrUrlPre = SPResourcePath.ToUri(SPUrlUtility.CombineUrl(ParentFile.Files.Web.Path, ParentFile.Path)).ToString();
			if (ChildFile != null)
			{
				itemEventReceiverParams.bstrUrlPost = SPResourcePath.ToUri(SPUrlUtility.CombineUrl(ChildFile.Files.Web.Path, ChildFile.Path)).ToString();
			}
			else
			{
				itemEventReceiverParams.bstrUrlPost = string.Empty;
			}
			SPEventManager speventManager = new SPEventManager();
			object obj2 = array;
			byte[] binaryToken = User.UserToken.BinaryToken;
			speventManager.EnqueueItemEventReceivers(ref binaryToken, ref obj2, ref itemEventReceiverParams);
		}

		// Token: 0x04009553 RID: 38227
		private IHtmlTrLoadBalancer m_LoadBalancer;

		// Token: 0x04009554 RID: 38228
		private string m_strLoadBalancerUrl;

		// Token: 0x04009555 RID: 38229
		private bool fTriedToGetLoadBalancer;

		// Token: 0x04009556 RID: 38230
		private static int maxRetriesForLauncher = 3;
	}
}
